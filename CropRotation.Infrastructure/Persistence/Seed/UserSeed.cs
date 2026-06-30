using CropRotation.Domain.Aggregates.Users;

namespace CropRotation.Infrastructure.Persistence.Seed;

public static class UserSeed
{
    public static async Task SeedAsync(AppDbContext context)
    {
        var admin = User.Create("admin@admin", BCrypt.Net.BCrypt.HashPassword("admin"), "Administrador", UserRole.Admin);
        var demo = User.Create("demo@demo", BCrypt.Net.BCrypt.HashPassword("demo"), "Usuário Demo", UserRole.Common);

        context.Users.AddRange(admin, demo);
        await context.SaveChangesAsync();
    }
}
