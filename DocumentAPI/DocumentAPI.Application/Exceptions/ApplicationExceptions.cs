namespace DocumentAPI.Application.Exceptions;

public abstract class AppException : Exception
{
    public virtual string Code => "APPLICATION_ERROR";

    protected AppException(string message) : base(message)
    {
    }
}

public class DocumentNotFoundException : AppException
{
    public override string Code => "DOCUMENT_NOT_FOUND";

    public DocumentNotFoundException(Guid id) 
        : base($"Document with id '{id}' was not found.")
    {
    }
}

public class DocumentConcurrencyException : AppException
{
    public override string Code => "CONCURRENCY_CONFLICT";

    public DocumentConcurrencyException() 
        : base("The document has been modified by another process. Please reload it.")
    {
    }

    protected DocumentConcurrencyException(string message) : base(message)
    {
    }
}

public class DocumentDatabaseConcurrencyException : DocumentConcurrencyException
{
    public override string Code => "DB_CONCURRENCY_CONFLICT";

    public DocumentDatabaseConcurrencyException() 
        : base("The document was modified by another process (likely integrated) since you last retrieved it. Please reload it.")
    {
    }
}

public class TransactionAlreadyInProgressException : AppException
{
    public override string Code => "TRANSACTION_ALREADY_IN_PROGRESS";
    public TransactionAlreadyInProgressException() 
        : base("A database transaction is already in progress.")
    {
    }
}
