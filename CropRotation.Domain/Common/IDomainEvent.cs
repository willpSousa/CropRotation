namespace CropRotation.Domain.Common;

public interface IDomainEvent
{
    DateTime OccurredAt { get; }
}
