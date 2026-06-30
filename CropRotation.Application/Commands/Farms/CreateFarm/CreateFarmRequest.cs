namespace CropRotation.Application.Commands.Farms.CreateFarm;

public record CreateFarmRequest(string Name, decimal TotalAreaHa, string UF, string? Location);
