namespace CropRotation.Application.DTOs;

public record FarmDto(
    int Id,
    int UserId,
    string Name,
    decimal TotalAreaHa,
    string UF,
    string? Location,
    DateTime CreatedAt);
