using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SupplyHub.Application.Suppliers;

namespace SupplyHub.Api.Controllers
{
    [Route("api/v1/suppliers")]
    [ApiController]
    public class SuppliersController(ISupplierService suppliers) : ApiControllerBase
    {
        
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        CancellationToken ct = default)
        {
             return Ok(await suppliers.GetPagedAsync(page, pageSize, search, ct));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        {
            var result = await suppliers.GetByIdAsync(id,ct);
            return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error!);
        }
        // POST /api/v1/suppliers
    [HttpPost]
    public async Task<IActionResult> Create(CreateSupplierRequest request, CancellationToken ct)
    {
        var result = await suppliers.CreateAsync(request, ct);
        if (!result.IsSuccess) return ToProblem(result.Error!);

        // 201 + a Location header pointing to the new resource
        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    // PUT /api/v1/suppliers/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateSupplierRequest request, CancellationToken ct)
    {
        var result = await suppliers.UpdateAsync(id, request, ct);
        return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error!);
    }

    // DELETE /api/v1/suppliers/{id}   (soft delete)
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
    {
        var error = await suppliers.DeactivateAsync(id, ct);
        return error is null ? NoContent() : ToProblem(error);
    }
    }
}
