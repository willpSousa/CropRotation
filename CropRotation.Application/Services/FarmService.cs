using AutoMapper;
using CropRotation.Application.Commands.Farms.CreateFarm;
using CropRotation.Application.Commands.Farms.UpdateFarm;
using CropRotation.Application.DTOs;
using CropRotation.Application.Interfaces;
using CropRotation.Domain.Aggregates.Farms;
using CropRotation.Domain.Exceptions;
using CropRotation.Domain.Interfaces.Repositories;
using FluentValidation;

namespace CropRotation.Application.Services;

public class FarmService(
    IFarmRepository repository,
    ICurrentUserService currentUser,
    IMapper mapper,
    IValidator<CreateFarmRequest> createValidator,
    IValidator<UpdateFarmRequest> updateValidator) : IFarmService
{
    public async Task<IList<FarmDto>> GetAllAsync(int? userId, CancellationToken ct = default)
    {
        var farms = userId.HasValue
            ? await repository.GetAllByUserAsync(userId.Value, ct)
            : await repository.GetAllAsync(ct);

        return mapper.Map<IList<FarmDto>>(farms);
    }

    public async Task<FarmDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var farm = await repository.GetByIdAsync(id, ct);
        return farm is null ? null : mapper.Map<FarmDto>(farm);
    }

    public async Task<FarmDto> CreateAsync(CreateFarmRequest request, CancellationToken ct = default)
    {
        await createValidator.ValidateAndThrowAsync(request, ct);

        var farm = Farm.Create(request.Name, request.TotalAreaHa, request.UF, request.Location, currentUser.UserId);
        repository.Add(farm);
        await repository.SaveChangesAsync(ct);
        return mapper.Map<FarmDto>(farm);
    }

    public async Task UpdateAsync(UpdateFarmRequest request, CancellationToken ct = default)
    {
        await updateValidator.ValidateAndThrowAsync(request, ct);

        var farm = await repository.GetByIdAsync(request.Id, ct)
            ?? throw new DomainException($"Farm {request.Id} not found.");

        farm.Update(request.Name, request.TotalAreaHa, request.UF, request.Location);
        repository.Update(farm);
        await repository.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var farm = await repository.GetByIdAsync(id, ct)
            ?? throw new DomainException($"Farm {id} not found.");

        repository.Remove(farm);
        await repository.SaveChangesAsync(ct);
    }
}
