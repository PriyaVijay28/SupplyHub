using System;

namespace SupplyHub.Domain.Products;

public enum ProductStatus
{
    Draft,
    PendingApproval,
    Approved,
    Rejected
}
