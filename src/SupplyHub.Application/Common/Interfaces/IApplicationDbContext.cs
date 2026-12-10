using Microsoft.EntityFrameworkCore;
using SupplyHub.Domain.Products;
using SupplyHub.Domain.Suppliers;

namespace SupplyHub.Application.Common.Interfaces;

public interface IApplicationDbContext
{
DbSet<Supplier> Suppliers {get;}
DbSet<Product> Products { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
