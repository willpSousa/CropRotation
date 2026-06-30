namespace CropRotation.Application.DTOs;

public record AuthResponseDto(string Token, string Email, string Name, string Role);
public record UserDto(int Id, string Email, string Name, string Role, DateTime CreatedAt);
