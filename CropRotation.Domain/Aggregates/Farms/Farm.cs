using CropRotation.Domain.Common;
using CropRotation.Domain.Exceptions;

namespace CropRotation.Domain.Aggregates.Farms;

public class Farm : AggregateRoot
{
    public int UserId { get; private set; }
    public string Name { get; private set; } = default;
    public decimal TotalAreaHa { get; private set; }
    public string UF { get; private set; } = default;
    public string? Location { get; private set; }
    public DateTime CreatedAt { get; private set; }

    protected Farm() { }

    public static Farm Create(string name, decimal totalAreaHa, string uf, string? location, int userId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Farm name cannot be empty.");
        }

        if (totalAreaHa <= 0)
        {
            throw new DomainException($"Total area must be greater than zero. Got: {totalAreaHa}");
        }

        if (string.IsNullOrWhiteSpace(uf) || uf.Trim().Length != 2)
        {
            throw new DomainException($"Invalid UF: '{uf}'. Must be a 2-character Brazilian state code.");
        }

        return new Farm
        {
            UserId = userId,
            Name = name.Trim(),
            TotalAreaHa = totalAreaHa,
            UF = uf.Trim().ToUpperInvariant(),
            Location = location?.Trim(),
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(string name, decimal totalAreaHa, string uf, string? location)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Farm name cannot be empty.");
        }

        if (totalAreaHa <= 0)
        {
            throw new DomainException($"Total area must be greater than zero. Got: {totalAreaHa}");
        }

        if (string.IsNullOrWhiteSpace(uf) || uf.Trim().Length != 2)
        {
            throw new DomainException($"Invalid UF: '{uf}'. Must be a 2-character Brazilian state code.");
        }

        Name = name.Trim();
        TotalAreaHa = totalAreaHa;
        UF = uf.Trim().ToUpperInvariant();
        Location = location?.Trim();
    }


}
