using CropRotation.Domain.Aggregates.Crops;
using CropRotation.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CropRotation.Infrastructure.Persistence.Repositories;

public class CropRepository(AppDbContext context) : ICropRepository
{
    public Task<Crop?> GetByIdAsync(int id, CancellationToken ct = default) =>
        context.Crops.FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<Crop?> GetByIdWithHistoryAsync(int id, CancellationToken ct = default) =>
        context.Crops
            .Include(c => c.HistoricalData)
            .Include(c => c.RotationAdjustments)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<IList<Crop>> GetAllAsync(bool activeOnly = true, CancellationToken ct = default)
    {
        var query = context.Crops.AsQueryable();
        if (activeOnly)
        {
            query = query.Where(c => c.IsActive);
        }

        return await query.OrderBy(c => c.Name).ToListAsync(ct);
    }

    public async Task<IList<Crop>> GetByIdsWithHistoryAsync(
        IEnumerable<int> ids, CancellationToken ct = default)
    {
        var idList = ids.ToList();
        return await context.Crops
            .AsNoTracking()
            .Include(c => c.HistoricalData)
            .Include(c => c.RotationAdjustments)
            .Where(c => idList.Contains(c.Id))
            .ToListAsync(ct);
    }

    public Task<bool> ExistsAsync(int id, CancellationToken ct = default) =>
        context.Crops.AnyAsync(c => c.Id == id, ct);

    public Task<bool> CodeExistsAsync(string code, int? excludeId = null, CancellationToken ct = default)
    {
        var query = context.Crops.Where(c => c.Code == code.ToUpperInvariant());
        if (excludeId.HasValue)
        {
            query = query.Where(c => c.Id != excludeId.Value);
        }

        return query.AnyAsync(ct);
    }

    public Task<Crop?> GetByCodeWithHistoryAsync(string code, CancellationToken ct = default) =>
        context.Crops
            .Include(c => c.HistoricalData)
            .FirstOrDefaultAsync(c => c.Code == code.ToUpperInvariant(), ct);

    public void Add(Crop crop) => context.Crops.Add(crop);
    public void Update(Crop crop) => context.Crops.Update(crop);
    public void Remove(Crop crop) => context.Crops.Remove(crop);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        context.SaveChangesAsync(ct);
}
