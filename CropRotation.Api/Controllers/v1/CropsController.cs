using CropRotation.Application.Commands.Crops.AddCropHistoricalData;
using CropRotation.Application.Commands.Crops.CreateCrop;
using CropRotation.Application.Commands.Crops.ImportCrops;
using CropRotation.Application.Commands.Crops.RotationAdjustment;
using CropRotation.Application.Commands.Crops.UpdateCropHistoricalData;
using CropRotation.Application.DTOs;
using CropRotation.Application.Interfaces;
using CropRotation.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CropRotation.Api.Controllers.v1;

[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
public class CropsController(ICropService cropService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IList<CropDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] bool activeOnly = true, CancellationToken ct = default) =>
        Ok(await cropService.GetAllAsync(activeOnly, ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CropDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var (crop, _) = await cropService.GetWithHistoryAsync(id, ct);
        return crop is null ? NotFound() : Ok(crop);
    }

    [HttpGet("{id:int}/history")]
    [ProducesResponseType(typeof(IList<CropHistoricalDataDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetHistory(int id, CancellationToken ct)
    {
        var (_, history) = await cropService.GetWithHistoryAsync(id, ct);
        return Ok(history);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(CropDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateCropRequest request, CancellationToken ct)
    {
        var crop = await cropService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = crop.Id }, crop);
    }

    [HttpPost("{id:int}/history")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(CropHistoricalDataDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> AddHistory(
        int id, [FromBody] AddCropHistoricalDataRequest request, CancellationToken ct)
    {
        var data = await cropService.AddHistoricalDataAsync(request with { CropId = id }, ct);
        return Created($"api/v1/crops/{id}/history/{data.Id}", data);
    }

    [HttpPut("{id:int}/history/{historyId:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(CropHistoricalDataDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateHistory(
        int id, int historyId, [FromBody] UpdateCropHistoricalDataRequest request, CancellationToken ct)
    {
        var data = await cropService.UpdateHistoricalDataAsync(request with { CropId = id, HistoryId = historyId }, ct);
        return Ok(data);
    }

    [HttpDelete("{id:int}/history/{historyId:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteHistory(int id, int historyId, CancellationToken ct)
    {
        await cropService.DeleteHistoricalDataAsync(id, historyId, ct);
        return NoContent();
    }

    [HttpPost("import")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ImportCropsResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Import(IFormFile file, CancellationToken ct)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest("Arquivo não fornecido.");
        }

        using var ms = new MemoryStream();
        await file.CopyToAsync(ms, ct);
        var result = await cropService.ImportAsync(new ImportCropsRequest(ms.ToArray()), ct);
        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await cropService.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpGet("{id:int}/rotation-adjustments")]
    [ProducesResponseType(typeof(IList<RotationYieldAdjustmentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRotationAdjustments(int id, CancellationToken ct) =>
        Ok(await cropService.GetRotationAdjustmentsAsync(id, ct));

    [HttpPost("{id:int}/rotation-adjustments")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(RotationYieldAdjustmentDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> AddRotationAdjustment(
        int id, [FromBody] AddRotationAdjustmentRequest request, CancellationToken ct)
    {
        var adj = await cropService.AddRotationAdjustmentAsync(request with { CropId = id }, ct);
        return Created($"api/v1/crops/{id}/rotation-adjustments/{adj.Id}", adj);
    }

    [HttpPut("{id:int}/rotation-adjustments/{adjId:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(RotationYieldAdjustmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateRotationAdjustment(
        int id, int adjId, [FromBody] UpdateRotationAdjustmentRequest request, CancellationToken ct)
    {
        var adj = await cropService.UpdateRotationAdjustmentAsync(request with { CropId = id, AdjustmentId = adjId }, ct);
        return Ok(adj);
    }

    [HttpDelete("{id:int}/rotation-adjustments/{adjId:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteRotationAdjustment(int id, int adjId, CancellationToken ct)
    {
        await cropService.DeleteRotationAdjustmentAsync(id, adjId, ct);
        return NoContent();
    }

    [HttpGet("import/template")]
    [Authorize(Roles = "Admin")]
    public IActionResult DownloadTemplate([FromServices] IExcelImportService excelService)
    {
        var bytes = excelService.GenerateImportTemplate();
        return File(bytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "template_culturas.xlsx");
    }
}
