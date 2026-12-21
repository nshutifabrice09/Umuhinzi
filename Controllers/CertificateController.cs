using Microsoft.AspNetCore.Mvc;
using Umuhinzi.Dtos;
using Umuhinzi.Models;
using Umuhinzi.Services;

namespace Umuhinzi.Controller;

[ApiController]
[Route("api/certificates")]
public class CertificateController(ICertificateService certificateService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CertificateResponse>>> GetAll([FromQuery] long? farmId, CancellationToken ct = default) =>
        Ok(await certificateService.GetAllAsync(farmId, ct));

    [HttpGet("{id:long}")]
    public async Task<ActionResult<CertificateController>> GetById(long id, CancellationToken ct = default) =>
        Ok(await certificateService.GetByIdAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<CreateCertificateRequest>> Create(CreateCertificateRequest createCertificateRequest, CancellationToken ct = default)
    {
        var created = await certificateService.CreateAsync(createCertificateRequest, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id: long}")]
    public async Task<ActionResult<UpdateCertificateRequest>> Update(long id, UpdateCertificateRequest updateCertificateRequest, CancellationToken ct = default) =>
        Ok(await certificateService.UpdateAsync(id, updateCertificateRequest, ct));

    [HttpDelete]
    public async Task<IActionResult> Delete(long id, CancellationToken ct = default)
    {
        await certificateService.DeleteAsync(id, ct);
        return NoContent();
    }
}