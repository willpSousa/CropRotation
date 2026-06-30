using CropRotation.Domain.Aggregates.Users;

namespace CropRotation.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}
