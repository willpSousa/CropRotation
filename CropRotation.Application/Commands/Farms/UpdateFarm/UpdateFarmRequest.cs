namespace CropRotation.Application.Commands.Farms.UpdateFarm;

public record UpdateFarmRequest(int Id, string Name, decimal TotalAreaHa, string UF, string? Location);
