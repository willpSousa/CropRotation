using CropRotation.Application.Commands.Optimizations.CreateOptimizationRun;
using CropRotation.Application.DTOs;
using CropRotation.Application.Interfaces;
using CropRotation.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CropRotation.Api.Controllers.v1;

[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
public class OptimizationRunsController(IOptimizationService optimizationService, ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IList<OptimizationRunDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] int? farmId, CancellationToken ct)
    {
        var userId = currentUser.IsAdmin ? (int?)null : currentUser.UserId;
        return Ok(await optimizationService.GetAllAsync(farmId, userId, ct));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OptimizationRunDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await optimizationService.GetByIdAsync(id, ct);
        if (result is null)
        {
            return NotFound();
        }

        if (!currentUser.IsAdmin && result.FarmUserId != currentUser.UserId)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(OptimizationRunDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create([FromBody] CreateOptimizationRunRequest request, CancellationToken ct)
    {
        var farmService = HttpContext.RequestServices.GetRequiredService<IFarmService>();
        var farm = await farmService.GetByIdAsync(request.FarmId, ct);
        if (farm is null)
        {
            return NotFound("Fazenda não encontrada.");
        }

        if (!currentUser.IsAdmin && farm.UserId != currentUser.UserId)
        {
            return NotFound("Fazenda não encontrada.");
        }

        var run = await optimizationService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetEfficientFrontier), new { id = run.Id }, run);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var run = await optimizationService.GetByIdAsync(id, ct);
        if (run is null)
        {
            return NotFound();
        }

        if (!currentUser.IsAdmin && run.FarmUserId != currentUser.UserId)
        {
            return NotFound();
        }

        await optimizationService.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpPost("{id:int}/run")]
    [ProducesResponseType(typeof(EfficientFrontierDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Run(int id, CancellationToken ct)
    {
        var run = await optimizationService.GetByIdAsync(id, ct);
        if (run is null)
        {
            return NotFound();
        }

        if (!currentUser.IsAdmin && run.FarmUserId != currentUser.UserId)
        {
            return NotFound();
        }

        return Ok(await optimizationService.RunAsync(id, ct));
    }

    [HttpGet("{id:int}/frontier")]
    [ProducesResponseType(typeof(EfficientFrontierDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEfficientFrontier(int id, CancellationToken ct)
    {
        var result = await optimizationService.GetFrontierAsync(id, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("solutions/{solutionId:int}")]
    [ProducesResponseType(typeof(OptimizationSolutionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSolution(int solutionId, CancellationToken ct)
    {
        var result = await optimizationService.GetSolutionDetailAsync(solutionId, ct);
        return result is null ? NotFound() : Ok(result);
    }
}
