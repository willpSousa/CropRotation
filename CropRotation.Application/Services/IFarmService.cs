using CropRotation.Application.Commands.Farms.CreateFarm;
using CropRotation.Application.Commands.Farms.UpdateFarm;
using CropRotation.Application.DTOs;

namespace CropRotation.Application.Services;

public interface IFarmService
{
    Task<IList<FarmDto>> GetAllAsync(int? userId, CancellationToken ct = default);
    Task<FarmDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<FarmDto> CreateAsync(CreateFarmRequest request, CancellationToken ct = default);
    Task UpdateAsync(UpdateFarmRequest request, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
