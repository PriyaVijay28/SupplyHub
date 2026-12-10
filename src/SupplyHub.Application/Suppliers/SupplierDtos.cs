using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using SupplyHub.Domain.Suppliers;

namespace SupplyHub.Application.Suppliers;

// What the API returns
public sealed record SupplierDto(Guid Id, string SupplierCode, string Name, string ContactEmail, bool IsActive)
{
    // For EF Core queries: an Expression can be translated into SQL
    public static readonly Expression<Func<Supplier, SupplierDto>> Projection =
        s => new SupplierDto(s.Id, s.SupplierCode, s.Name, s.ContactEmail, s.IsActive);

    // For an entity already in memory (e.g. one you just created)
    public static SupplierDto FromEntity(Supplier s) =>
        new(s.Id, s.SupplierCode, s.Name, s.ContactEmail, s.IsActive);
}

// What the caller sends to create a supplier
public sealed record CreateSupplierRequest(
    [Required, StringLength(20, MinimumLength = 3)] string SupplierCode,
    [Required, StringLength(200)] string Name,
    [Required, EmailAddress, StringLength(256)] string ContactEmail);

// What the caller sends to update one. Notice: no SupplierCode, so it can't be changed
public sealed record UpdateSupplierRequest(
    [Required, StringLength(200)] string Name,
    [Required, EmailAddress, StringLength(256)] string ContactEmail);