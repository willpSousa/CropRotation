using CropRotation.Application.Commands.Farms.CreateFarm;
using CropRotation.Application.Commands.Farms.UpdateFarm;
using CropRotation.Application.DTOs;
using CropRotation.Application.Interfaces;
using CropRotation.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CropRotation.Api.Controllers.v1;

[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
public class FarmsController(IFarmService farmService, ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IList<FarmDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var userId = currentUser.IsAdmin ? (int?)null : currentUser.UserId;
        return Ok(await farmService.GetAllAsync(userId, ct));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(FarmDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await farmService.GetByIdAsync(id, ct);
        if (result is null)
        {
            return NotFound();
        }

        if (!currentUser.IsAdmin && result.UserId != currentUser.UserId)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(FarmDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateFarmRequest request, CancellationToken ct)
    {
        var farm = await farmService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = farm.Id }, farm);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateFarmRequest request, CancellationToken ct)
    {
        var existing = await farmService.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return NotFound();
        }

        if (!currentUser.IsAdmin && existing.UserId != currentUser.UserId)
        {
            return NotFound();
        }

        await farmService.UpdateAsync(request with { Id = id }, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var existing = await farmService.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return NotFound();
        }

        if (!currentUser.IsAdmin && existing.UserId != currentUser.UserId)
        {
            return NotFound();
        }

        await farmService.DeleteAsync(id, ct);
        return NoContent();
    }
}
