using Microsoft.AspNetCore.Mvc;
using Umuhinzi.Dtos;
using Umuhinzi.Services;

namespace Umuhinzi.Controller;

[ApiController]
[Route("api/harvestRecords")]
public class HarvestRecordController(IHarvestRecordService harvestRecordservice) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<HarvestRecordResponse>>> GetAll([FromQuery] long? batchId = null, CancellationToken ct = default) =>
        Ok(await harvestRecordservice.GetAllAsync(batchId, ct));

    [HttpGet("{id:long}")]
    public async Task<ActionResult<HarvestRecordResponse>> GetById(long id, CancellationToken ct = default) =>
        Ok(await harvestRecordservice.GetByIdAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<HarvestRecordResponse>> Create(CreateHarvestRecordRequest createHarvestRecordRequest, CancellationToken ct = default)
    {
        var created = await harvestRecordservice.CreateAsync(createHarvestRecordRequest, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<HarvestRecordResponse>> UpdateAsync(long id, UpdateHarvestRecordRequest updateHarvestRecordRequest, CancellationToken ct = default) =>
        Ok(await harvestRecordservice.UpdateAsync(id, updateHarvestRecordRequest, ct));
    
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken ct = default)
    {
        await harvestRecordservice.DeleteAsync(id, ct);
        return NoContent();
    }
}
