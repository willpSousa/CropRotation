using CropRotation.Domain.Aggregates.Crops;

namespace CropRotation.Domain.Interfaces.Repositories;

public interface ICropRepository
{
    Task<Crop?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Crop?> GetByIdWithHistoryAsync(int id, CancellationToken ct = default);
    Task<IList<Crop>> GetAllAsync(bool activeOnly = true, CancellationToken ct = default);
    Task<IList<Crop>> GetByIdsWithHistoryAsync(IEnumerable<int> ids, CancellationToken ct = default);
    Task<bool> ExistsAsync(int id, CancellationToken ct = default);
    Task<bool> CodeExistsAsync(string code, int? excludeId = null, CancellationToken ct = default);
    Task<Crop?> GetByCodeWithHistoryAsync(string code, CancellationToken ct = default);
    void Add(Crop crop);
    void Update(Crop crop);
    void Remove(Crop crop);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
