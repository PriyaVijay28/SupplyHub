using System;
using SupplyHub.Application.Common.Models;
using SupplyHub.Application.Common.Results;

namespace SupplyHub.Application.Suppliers;

public interface ISupplierService
{
    Task<PagedResult<SupplierDto>> GetPagedAsync(int page, int pageSize, string? search, CancellationToken ct);
    Task<Result<SupplierDto>> GetByIdAsync(Guid id, CancellationToken ct);
    Task<Result<SupplierDto>> CreateAsync(CreateSupplierRequest request, CancellationToken ct);
    Task<Result<SupplierDto>> UpdateAsync(Guid id, UpdateSupplierRequest request, CancellationToken ct);
    Task<Error?> DeactivateAsync(Guid id, CancellationToken ct);

}
