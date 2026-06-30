using CropRotation.Application.Commands.Auth.Login;
using CropRotation.Application.Commands.Auth.Register;
using CropRotation.Application.DTOs;

namespace CropRotation.Application.Services;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<AuthResponseDto> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
}
