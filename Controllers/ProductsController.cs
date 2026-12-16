using Microsoft.AspNetCore.Mvc;
using Umuhinzi.Dtos;
using Umuhinzi.Services;

namespace Umuhinzi.Controller;

[ApiController]
[Route("api/products")]

public class ProductsController(IProductService productService) : ControllerBase
{
	[HttpGet]
	public async Task<ActionResult<IReadOnlyList<ProductResponse>>> GetAll(CancellationToken ct = default) =>
		Ok(await productService.GetAllAsync(ct));

	[HttpGet("{id:long}")]
	public async Task<ActionResult<ProductResponse>> GetById(long id, CancellationToken ct = default) =>
		Ok(await productService.GetByIdAsync(id, ct));

	[HttpPost]
	public async Task<ActionResult<ProductResponse>> Create(CreateProductRequest createProductRequest, CancellationToken ct = default)
	{
		var created = await productService.CreateAsync(createProductRequest, ct);
		return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
	}

	[HttpPut("{id:long}")]
	public async Task<ActionResult<ProductResponse>> Update(long id, UpdateProductRequest updateProductRequest, CancellationToken ct = default) =>
		Ok(await productService.UpdateAsync(id, updateProductRequest, ct));

	[HttpDelete("{id:long}")]
	public async Task<ActionResult> Delete(long id, CancellationToken ct = default)
	{
		await productService.DeleteAsync(id, ct);
		return NoContent();
	}

}

