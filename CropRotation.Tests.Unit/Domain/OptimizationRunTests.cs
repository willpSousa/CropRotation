using CropRotation.Domain.Aggregates.Optimizations;
using CropRotation.Domain.Exceptions;
using FluentAssertions;

namespace CropRotation.Tests.Unit.Domain;

public class OptimizationRunTests
{
    private static OptimizationRun CreateRun() =>
        OptimizationRun.Create(farmId: 1, name: "Test Run", targetIncome: 400_000m,
            cropIds: [1, 2, 3], riskSteps: 5);

    [Fact]
    public void Create_ValidArgs_StatusIsPending()
    {
        var run = CreateRun();
        run.Status.Should().Be(OptimizationStatus.Pending);
    }

    [Fact]
    public void Create_EmptyName_ThrowsDomainException()
    {
        var act = () => OptimizationRun.Create(1, "", 400_000m, [1, 2]);
        act.Should().Throw<DomainException>().WithMessage("*name*");
    }

    [Fact]
    public void Create_NegativeTarget_ThrowsDomainException()
    {
        var act = () => OptimizationRun.Create(1, "Run", -1m, [1, 2]);
        act.Should().Throw<DomainException>().WithMessage("*Target*");
    }

    [Fact]
    public void Create_LessThanTwoCrops_ThrowsDomainException()
    {
        var act = () => OptimizationRun.Create(1, "Run", 400_000m, [1]);
        act.Should().Throw<DomainException>().WithMessage("*2 crops*");
    }

    [Fact]
    public void Create_LessThanTwoSteps_ThrowsDomainException()
    {
        var act = () => OptimizationRun.Create(1, "Run", 400_000m, [1, 2], riskSteps: 1);
        act.Should().Throw<DomainException>().WithMessage("*2 risk*");
    }

    [Fact]
    public void MarkRunning_FromPending_StatusBecomesRunning()
    {
        var run = CreateRun();
        run.MarkRunning();
        run.Status.Should().Be(OptimizationStatus.Running);
    }

    [Fact]
    public void MarkRunning_FromCompleted_ThrowsDomainException()
    {
        var run = CreateRun();
        run.MarkRunning();
        run.Complete([BuildSolution(1)]);
        var act = () => run.MarkRunning();
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Complete_FromRunning_StatusBecomesCompleted()
    {
        var run = CreateRun();
        run.MarkRunning();
        run.Complete([BuildSolution(1), BuildSolution(2)]);
        run.Status.Should().Be(OptimizationStatus.Completed);
        run.Solutions.Should().HaveCount(2);
        run.CompletedAt.Should().NotBeNull();
    }

    [Fact]
    public void Complete_RaisesOptimizationCompletedEvent()
    {
        var run = CreateRun();
        run.MarkRunning();
        run.Complete([BuildSolution(1)]);
        run.DomainEvents.Should().ContainSingle(e => e.GetType().Name == "OptimizationCompletedEvent");
    }

    [Fact]
    public void Fail_SetsStatusAndMessage()
    {
        var run = CreateRun();
        run.Fail("Infeasible LP");
        run.Status.Should().Be(OptimizationStatus.Failed);
        run.ErrorMessage.Should().Be("Infeasible LP");
    }

    private static OptimizationSolution BuildSolution(int number) =>
        OptimizationSolution.Create(
            optimizationRunId: 1,
            solutionNumber: number,
            totalIncome: 400_000m,
            riskMeasureH: 50_000m,
            allocations: []);
}
