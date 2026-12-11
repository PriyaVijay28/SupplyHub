using Microsoft.EntityFrameworkCore;
using SupplyHub.Application.Common.Interfaces;
using SupplyHub.Application.Common.Models;
using SupplyHub.Application.Common.Results;
using SupplyHub.Domain.Suppliers;
using Microsoft.Extensions.Logging; 

namespace SupplyHub.Application.Suppliers;

public sealed class SupplierService(IApplicationDbContext db,ILogger<SupplierService> logger) : ISupplierService
{
    public async Task<PagedResult<SupplierDto>> GetPagedAsync(int page, int pageSize, string? search, CancellationToken ct)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);         // never let a caller ask for 1,000,000 rows

        IQueryable<Supplier> query = db.Suppliers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(s => s.Name.Contains(term) || s.SupplierCode.Contains(term));
        }

        var total = await query.CountAsync(ct);          // SELECT COUNT(*) ... (same filters)

        var items = await query
            .OrderBy(s => s.SupplierCode)                // paging REQUIRES a stable order
            .Skip((page - 1) * pageSize)                 // → OFFSET
            .Take(pageSize)                              // → FETCH NEXT
            .Select(SupplierDto.Projection)              // only the columns the DTO needs
            .ToListAsync(ct);                            // SQL runs here

        return new PagedResult<SupplierDto>(items, page, pageSize, total);
    }

    public async Task<Result<SupplierDto>> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var dto = await db.Suppliers
            .AsNoTracking()
            .Where(s => s.Id == id)
            .Select(SupplierDto.Projection)
            .FirstOrDefaultAsync(ct);

        if (dto is null)
            return Error.NotFound($"Supplier '{id}' was not found.");

        return dto;
    }

    public async Task<Result<SupplierDto>> CreateAsync(CreateSupplierRequest request, CancellationToken ct)
    {
        var code = request.SupplierCode.Trim().ToUpperInvariant();

         if (await db.Suppliers.AnyAsync(s => s.SupplierCode == code, ct))
        {
            logger.LogWarning("Supplier creation rejected: code {SupplierCode} already exists", code);
            return Error.Conflict($"Supplier code '{code}' is already in use.");
        }
        var supplier = new Supplier(request.SupplierCode, request.Name, request.ContactEmail);
        db.Suppliers.Add(supplier);
         try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // Race condition: another request created the same code between our check and our save
            if (await db.Suppliers.AnyAsync(s => s.SupplierCode == code, ct))
            {
                logger.LogWarning("Supplier creation lost a race for code {SupplierCode}", code);
                return Error.Conflict($"Supplier code '{code}' is already in use.");
            }
            throw;   // something else went wrong → the global handler logs it and returns 500
        }

        logger.LogInformation("Supplier {SupplierCode} created with id {SupplierId}", supplier.SupplierCode, supplier.Id);
        return SupplierDto.FromEntity(supplier);
    }

    public async Task<Result<SupplierDto>> UpdateAsync(Guid id, UpdateSupplierRequest request, CancellationToken ct)
    {
        var supplier = await db.Suppliers.FirstOrDefaultAsync(s => s.Id == id, ct);   // tracked: we'll modify it
        if (supplier is null)
            return Error.NotFound($"Supplier '{id}' was not found.");

        supplier.UpdateDetails(request.Name, request.ContactEmail);
        await db.SaveChangesAsync(ct);                   // UPDATE only the changed columns

        return SupplierDto.FromEntity(supplier);
    }

    public async Task<Error?> DeactivateAsync(Guid id, CancellationToken ct)
    {
        var supplier = await db.Suppliers.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (supplier is null)
            return Error.NotFound($"Supplier '{id}' was not found.");

        supplier.Deactivate();                           // soft delete: history and orders stay intact
        await db.SaveChangesAsync(ct);
         logger.LogInformation("Supplier {SupplierCode} deactivated", supplier.SupplierCode);
        return null;
    }
}