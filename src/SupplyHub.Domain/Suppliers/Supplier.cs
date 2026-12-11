using SupplyHub.Domain.Common; 

namespace SupplyHub.Domain.Suppliers;

public class Supplier
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string SupplierCode { get; private set; } = default!;
    public string Name { get; private set; } = default!;
    public string ContactEmail { get; private set; } = default!;
    public bool IsActive { get; private set; } = true;

    private Supplier() { }   // EF Core uses this when loading rows from the database

    public Supplier(string supplierCode, string name, string contactEmail)
    {
        if (string.IsNullOrWhiteSpace(supplierCode))
            throw new DomainException("Supplier code is required.");

        SupplierCode = supplierCode.Trim().ToUpperInvariant();   // "sup-001 " → "SUP-001"
        Name = name.Trim();
        ContactEmail = contactEmail.Trim();
    }

    public void UpdateDetails(string name, string contactEmail)
    {
        Name = name.Trim();
        ContactEmail = contactEmail.Trim();
    }

    public void Deactivate() => IsActive = false;
}