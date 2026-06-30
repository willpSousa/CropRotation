using CropRotation.Application.Commands.Auth.Login;
using CropRotation.Application.Commands.Auth.Register;
using CropRotation.Application.DTOs;
using CropRotation.Application.Interfaces;
using CropRotation.Domain.Aggregates.Users;
using CropRotation.Domain.Exceptions;
using CropRotation.Domain.Interfaces.Repositories;
using FluentValidation;

namespace CropRotation.Application.Services;

public class AuthService(
    IUserRepository userRepository,
    IJwtTokenService jwtTokenService,
    IValidator<LoginRequest> loginValidator,
    IValidator<RegisterRequest> registerValidator) : IAuthService
{
    public async Task<AuthResponseDto> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        await loginValidator.ValidateAndThrowAsync(request, ct);

        var user = await userRepository.GetByEmailAsync(request.Email, ct)
            ?? throw new DomainException("Credenciais inválidas.");

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new DomainException("Credenciais inválidas.");
        }

        var token = jwtTokenService.GenerateToken(user);
        return new AuthResponseDto(token, user.Email, user.Name, user.Role.ToString());
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        await registerValidator.ValidateAndThrowAsync(request, ct);

        if (await userRepository.ExistsAsync(request.Email, ct))
        {
            throw new DomainException("Já existe uma conta com este e-mail.");
        }

        var hash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        var user = User.Create(request.Email, hash, request.Name, UserRole.Common);

        userRepository.Add(user);
        await userRepository.SaveChangesAsync(ct);

        var token = jwtTokenService.GenerateToken(user);
        return new AuthResponseDto(token, user.Email, user.Name, user.Role.ToString());
    }
}
