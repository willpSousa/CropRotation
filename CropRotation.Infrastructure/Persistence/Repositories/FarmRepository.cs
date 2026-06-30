using CropRotation.Domain.Aggregates.Farms;
using CropRotation.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CropRotation.Infrastructure.Persistence.Repositories;

public class FarmRepository(AppDbContext context) : IFarmRepository
{
    public Task<Farm?> GetByIdAsync(int id, CancellationToken ct = default) =>
        context.Farms.FirstOrDefaultAsync(f => f.Id == id, ct);

    public async Task<IList<Farm>> GetAllAsync(CancellationToken ct = default) =>
        await context.Farms.OrderBy(f => f.Name).ToListAsync(ct);

    public async Task<IList<Farm>> GetAllByUserAsync(int userId, CancellationToken ct = default) =>
        await context.Farms
            .Where(f => f.UserId == userId)
            .OrderBy(f => f.Name).ToListAsync(ct);

    public Task<bool> ExistsAsync(int id, CancellationToken ct = default) =>
        context.Farms.AnyAsync(f => f.Id == id, ct);

    public void Add(Farm farm) => context.Farms.Add(farm);
    public void Update(Farm farm) => context.Farms.Update(farm);
    public void Remove(Farm farm) => context.Farms.Remove(farm);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        context.SaveChangesAsync(ct);
}
