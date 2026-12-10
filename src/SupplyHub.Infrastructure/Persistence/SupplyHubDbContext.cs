using System;
using SupplyHub.Application.Common.Interfaces;  
using Microsoft.EntityFrameworkCore;
using SupplyHub.Domain.Products;
using SupplyHub.Domain.Suppliers;

namespace SupplyHub.Infrastructure.Persistence;

public class SupplyHubDbContext(DbContextOptions<SupplyHubDbContext> options) : DbContext(options),IApplicationDbContext
{
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Finds every IEntityTypeConfiguration class in this project and applies it
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SupplyHubDbContext).Assembly);
    }
}
