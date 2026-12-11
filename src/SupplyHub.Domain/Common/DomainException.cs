using System;

namespace SupplyHub.Domain.Common;

public class DomainException(String message) : Exception(message)
{

}
