using AutoMapper;
using CropRotation.Application.Commands.Optimizations.CreateOptimizationRun;
using CropRotation.Application.DTOs;
using CropRotation.Domain.Aggregates.Optimizations;
using CropRotation.Domain.Exceptions;
using CropRotation.Domain.Interfaces.Repositories;
using CropRotation.Domain.Interfaces.Services;
using CropRotation.Domain.Services;
using FluentValidation;

namespace CropRotation.Application.Services;

public class OptimizationService(
    IOptimizationRunRepository runRepository,
    IFarmRepository farmRepository,
    ICropRepository cropRepository,
    ICropRotationSolver solver,
    NetReturnCalculatorService netReturnCalculator,
    IMapper mapper,
    IValidator<CreateOptimizationRunRequest> createValidator) : IOptimizationService
{
    public async Task<IList<OptimizationRunDto>> GetAllAsync(int? farmId, int? userId, CancellationToken ct = default)
    {
        var runs = farmId.HasValue
            ? await runRepository.GetAllByFarmAsync(farmId.Value, ct)
            : userId.HasValue
                ? await runRepository.GetAllByUserAsync(userId.Value, ct)
                : await runRepository.GetAllAsync(ct);

        return mapper.Map<IList<OptimizationRunDto>>(runs);
    }

    public async Task<OptimizationRunDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var run = await runRepository.GetByIdAsync(id, ct);
        return run is null ? null : mapper.Map<OptimizationRunDto>(run);
    }

    public async Task<OptimizationRunDto> CreateAsync(CreateOptimizationRunRequest request, CancellationToken ct = default)
    {
        await createValidator.ValidateAndThrowAsync(request, ct);

        if (!await farmRepository.ExistsAsync(request.FarmId, ct))
        {
            throw new DomainException($"Farm {request.FarmId} not found.");
        }

        var run = OptimizationRun.Create(
            request.FarmId, request.Name, request.TargetIncome,
            request.CropIds, request.RiskSteps, request.Notes);

        if (!request.AllowMonoculture)
        {
            run.AddConstraint(RotationConstraint.CreateNoMonoculture(0));
        }

        foreach (var minArea in request.MinAreaConstraints?.Where(c => c.MinAreaHa > 0) ?? [])
        {
            run.AddConstraint(RotationConstraint.CreateMinTotalAreaPerCrop(0, minArea.CropId, minArea.MinAreaHa));
        }

        runRepository.Add(run);
        await runRepository.SaveChangesAsync(ct);
        return mapper.Map<OptimizationRunDto>(run);
    }

    public async Task<EfficientFrontierDto> RunAsync(int runId, CancellationToken ct = default)
    {
        var run = await runRepository.GetByIdAsync(runId, ct)
            ?? throw new DomainException($"Optimization run {runId} not found.");

        var farm = await farmRepository.GetByIdAsync(run.FarmId, ct)
            ?? throw new DomainException($"Farm {run.FarmId} not found.");

        var crops = await cropRepository.GetByIdsWithHistoryAsync(run.CropIds, ct);

        if (crops.Count < 2)
        {
            run.MarkInsufficientData("São necessárias ao menos 2 culturas com dados históricos para executar a otimização.");
            await runRepository.SaveChangesAsync(ct);
            throw new DomainException(run.ErrorMessage!);
        }

        foreach (var crop in crops)
        {
            crop.PrepareHistoryForOptimization(farm.UF);
        }

        var cropsWithData = crops.Where(c => c.HistoricalData.Count > 0).ToList();
        if (cropsWithData.Count < 2)
        {
            run.MarkInsufficientData(
                $"Nenhuma cultura possui dados históricos suficientes para a UF '{farm.UF}'. Importe dados para este estado antes de executar.");
            await runRepository.SaveChangesAsync(ct);
            throw new DomainException(run.ErrorMessage!);
        }

        run.MarkRunning();
        await runRepository.SaveChangesAsync(ct);

        try
        {
            var meanNr = netReturnCalculator.ComputeMeanNetReturns(cropsWithData);
            var historicalNr = netReturnCalculator.ComputeHistoricalNetReturns(cropsWithData);

            var solverRequest = new SolverRequest
            {
                TotalAreaHa = (double)farm.TotalAreaHa,
                TargetIncome = (double)run.TargetIncome,
                Crops = cropsWithData,
                MeanNetReturns = meanNr,
                HistoricalNetReturns = historicalNr,
                Steps = run.RiskSteps,
                Constraints = run.Constraints
            };

            var points = solver.Solve(solverRequest);

            var cropNameMap = cropsWithData.ToDictionary(c => c.Id, c => c.Name);

            var solutions = points
                .Where(p => p.IsOptimal)
                .Select((p, idx) =>
                {
                    var allocations = p.AreaByRotation
                        .Where(kv => kv.Value > 0.01)
                        .Select(kv => SolutionAllocation.Create(
                            0,
                            kv.Key.i, cropNameMap.GetValueOrDefault(kv.Key.i, "?"),
                            kv.Key.j, cropNameMap.GetValueOrDefault(kv.Key.j, "?"),
                            (decimal)kv.Value,
                            meanNr.TryGetValue(kv.Key, out var nr) ? (decimal)nr : 0))
                        .ToList();

                    return OptimizationSolution.Create(
                        run.Id,
                        p.SolutionNumber,
                        (decimal)p.TotalIncome,
                        (decimal)p.RiskMeasureH,
                        allocations);
                });

            run.Complete(solutions);
        }
        catch (Exception ex)
        {
            run.Fail(ex.Message);
            await runRepository.SaveChangesAsync(ct);
            throw;
        }

        await runRepository.SaveChangesAsync(ct);
        return mapper.Map<EfficientFrontierDto>(run);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var run = await runRepository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Optimization run {id} not found.");

        runRepository.Remove(run);
        await runRepository.SaveChangesAsync(ct);
    }

    public async Task<EfficientFrontierDto?> GetFrontierAsync(int runId, CancellationToken ct = default)
    {
        var run = await runRepository.GetByIdWithSolutionsAsync(runId, ct);
        return run is null ? null : mapper.Map<EfficientFrontierDto>(run);
    }

    public async Task<OptimizationSolutionDto?> GetSolutionDetailAsync(int solutionId, CancellationToken ct = default)
    {
        var solution = await runRepository.GetSolutionByIdAsync(solutionId, ct);
        if (solution is null)
        {
            return null;
        }

        var cropIds = solution.Allocations
            .SelectMany(a => new[] { a.CropYear1Id, a.CropYear2Id })
            .Distinct();

        var crops = await cropRepository.GetByIdsWithHistoryAsync(cropIds, ct);
        var cropNameMap = crops.ToDictionary(c => c.Id, c => c.Name);

        var allocationsDto = solution.Allocations.Select(a => new SolutionAllocationDto(
            a.Id,
            a.CropYear1Id,
            !string.IsNullOrEmpty(a.CropYear1Name) ? a.CropYear1Name : cropNameMap.GetValueOrDefault(a.CropYear1Id, "?"),
            a.CropYear2Id,
            !string.IsNullOrEmpty(a.CropYear2Name) ? a.CropYear2Name : cropNameMap.GetValueOrDefault(a.CropYear2Id, "?"),
            a.AreaHa,
            a.NetReturnPerHa,
            a.TotalNetReturn,
            a.IsMonoculture)).ToList();

        return new OptimizationSolutionDto(
            solution.Id,
            solution.OptimizationRunId,
            solution.SolutionNumber,
            solution.TotalIncome,
            solution.RiskMeasureH,
            solution.MeanAbsoluteDeviation,
            solution.IsEfficientFrontier,
            allocationsDto);
    }
}
