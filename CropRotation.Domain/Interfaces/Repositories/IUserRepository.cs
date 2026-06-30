using CropRotation.Domain.Aggregates.Users;

namespace CropRotation.Domain.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<bool> ExistsAsync(string email, CancellationToken ct = default);
    void Add(User user);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
