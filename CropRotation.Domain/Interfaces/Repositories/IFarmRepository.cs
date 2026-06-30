using CropRotation.Domain.Aggregates.Farms;

namespace CropRotation.Domain.Interfaces.Repositories;

public interface IFarmRepository
{
    Task<Farm?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IList<Farm>> GetAllAsync(CancellationToken ct = default);
    Task<IList<Farm>> GetAllByUserAsync(int userId, CancellationToken ct = default);
    Task<bool> ExistsAsync(int id, CancellationToken ct = default);
    void Add(Farm farm);
    void Update(Farm farm);
    void Remove(Farm farm);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
