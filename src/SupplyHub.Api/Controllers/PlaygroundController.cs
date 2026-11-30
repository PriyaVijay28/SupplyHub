using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupplyHub.Domain.Suppliers;
using SupplyHub.Infrastructure.Persistence;

namespace SupplyHub.Api.Controllers
{
    [ApiController]
[Route("api/playground")]
public class PlaygroundController(SupplyHubDbContext db) : ControllerBase
{
    // POST /api/playground/suppliers?code=sup-001&name=...&email=...
    [HttpPost("suppliers")]
    public async Task<IActionResult> CreateSupplier(string code, string name, string email)
    {
        var supplier = new Supplier(code, name, email);
        db.Suppliers.Add(supplier);          // tracked as "Added"; no SQL yet
        await db.SaveChangesAsync();         // INSERT runs now
        return Ok(supplier);
    }

    // GET /api/playground/suppliers
    [HttpGet("suppliers")]
    public async Task<IActionResult> GetSuppliers()
    {
        var suppliers = await db.Suppliers
            .AsNoTracking()                  // read-only: skip change tracking
            .Where(s => s.IsActive)
            .OrderBy(s => s.SupplierCode)
            .ToListAsync();                  // SQL runs here
        return Ok(suppliers);
    }

    // PUT /api/playground/suppliers/{id}/name?name=...
    [HttpPut("suppliers/{id:guid}/name")]
    public async Task<IActionResult> Rename(Guid id, string name)
    {
        var supplier = await db.Suppliers.FindAsync(id);   // loaded AND tracked
        if (supplier is null) return NotFound();

        supplier.UpdateDetails(name, supplier.ContactEmail);
        await db.SaveChangesAsync();         // EF detects which column changed
        return Ok(supplier);
    }
}
}
