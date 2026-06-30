using CropRotation.Domain.Common;

namespace CropRotation.Domain.Events;

public record OptimizationCompletedEvent(int RunId, int SolutionCount) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}
