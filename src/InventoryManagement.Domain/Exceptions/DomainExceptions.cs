namespace InventoryManagement.Domain.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
    public DomainException(string message, Exception innerException) : base(message, innerException) { }
}

public class InvalidReceiptOperationException : DomainException
{
    public InvalidReceiptOperationException(string message) : base(message) { }
}

public class InvalidItemOperationException : DomainException
{
    public InvalidItemOperationException(string message) : base(message) { }
}
