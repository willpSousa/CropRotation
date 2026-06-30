using CropRotation.Domain.Common;
using CropRotation.Domain.Exceptions;

namespace CropRotation.Domain.Aggregates.Users;

public enum UserRole { Common, Admin }

public class User : AggregateRoot
{
    public string Email { get; private set; } = default;
    public string Name { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = default;
    public UserRole Role { get; private set; }
    public DateTime CreatedAt { get; private set; }

    protected User() { }

    public static User Create(string email, string passwordHash, string name = "", UserRole role = UserRole.Common)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new DomainException("E-mail é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new DomainException("Senha é obrigatória.");
        }

        return new User
        {
            Email = email.Trim().ToLowerInvariant(),
            Name = name.Trim(),
            PasswordHash = passwordHash,
            Role = role,
            CreatedAt = DateTime.UtcNow
        };
    }
}
