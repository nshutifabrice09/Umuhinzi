
using Microsoft.AspNetCore.Mvc;
using Umuhinzi.Dtos;
using Umuhinzi.Services;

namespace Umuhinzi.Controller;

[ApiController]
[Route("api/audit-reports")]

public class AuditResponseController(IAuditReportService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AuditReportResponse>>> GetAll([FromQuery] long? farmId, CancellationToken ct) =>
        Ok(await service.GetAllAsync(farmId, ct));

    [HttpGet("{id:long}")]
    public async Task<ActionResult<AuditReportResponse>> GetById(long id, CancellationToken ct) =>
        Ok(await service.GetByIdAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<AuditReportResponse>> Create(CreateAuditReportRequest request, CancellationToken ct)
    {
        var created = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<AuditReportResponse>> Update(long id, UpdateAuditReportRequest request, CancellationToken ct) =>
        Ok(await service.UpdateAsync(id, request, ct));

    [HttpDelete("{id:long}")]
    public async Task<ActionResult> Delete(long id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return NoContent();
    }
}
