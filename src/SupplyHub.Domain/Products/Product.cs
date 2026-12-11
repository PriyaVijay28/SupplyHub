using SupplyHub.Domain.Common;
using SupplyHub.Domain.Suppliers;

namespace SupplyHub.Domain.Products;

public class Product
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid SupplierId { get; private set; }
    public Supplier Supplier { get; private set; } = default!;   // navigation property
    public string Sku { get; private set; } = default!;
    public string Name { get; private set; } = default!;
    public string? Description { get; private set; }             // "?" = optional
    public decimal Price { get; private set; }
    public ProductStatus Status { get; private set; } = ProductStatus.Draft;

    private Product() { }

    public Product(Guid supplierId, string sku, string name, string? description, decimal price)
    {
        if (price <= 0)
            throw new DomainException("Price must be greater than zero.");

        SupplierId = supplierId;
        Sku = sku.Trim().ToUpperInvariant();
        Name = name.Trim();
        Description = description?.Trim();
        Price = price;
    }
}