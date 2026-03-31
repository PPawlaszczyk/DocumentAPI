namespace DocumentAPI.Domain.Exceptions;

public abstract class DomainException : Exception
{
    public virtual string Code => "DOMAIN_ERROR";

    protected DomainException(string message) : base(message)
    {
    }
}

public class DocumentIntegratedException : DomainException
{
    public override string Code => "DOCUMENT_INTEGRATED";
    public DocumentIntegratedException() : base("Cannot modify a document that has already been integrated.") { }
}

public class DocumentMissingItemsException : DomainException
{
    public override string Code => "DOCUMENT_MISSING_ITEMS";
    public DocumentMissingItemsException() : base("Document must have at least one item.") { }
}

public class PositiveNetValueRequiredException : DomainException
{
    public override string Code => "POSITIVE_VALUE_REQUIRED";
    public PositiveNetValueRequiredException() : base("Invoice/Receipt items must have positive net value.") { }
}

public class NegativeNetValueRequiredException : DomainException
{
    public override string Code => "NEGATIVE_VALUE_REQUIRED";
    public NegativeNetValueRequiredException() : base("Return items must have negative net value.") { }
}

public class DocumentItemEmptyNameException : DomainException
{
    public override string Code => "ITEM_NAME_EMPTY";
    public DocumentItemEmptyNameException() : base("Article name cannot be empty.") { }
}

public class DescriptiveNoRequiredException : DomainException
{
    public override string Code => "DESCRIPTIVE_NO_EMPTY";
    public DescriptiveNoRequiredException() : base("Descriptive number cannot be empty.") { }
}

public class DocumentItemNotFoundException : DomainException
{
    public override string Code => "ITEM_NOT_FOUND";
    public DocumentItemNotFoundException(Guid itemId) 
        : base($"Item with id {itemId} not found on this document.") { }
}

public class InvalidTaxRateException : DomainException
{
    public override string Code => "INVALID_TAX_RATE";
    public InvalidTaxRateException() : base("Tax rate cannot be negative.") { }
}
