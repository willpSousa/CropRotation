namespace CropRotation.Application.Commands.Auth.Register;

public record RegisterRequest(string Email, string Password, string Name = "");
