namespace DocumentAPI.Infrastructure.Exceptions;

public abstract class InfrastructureException : Exception
{
    public virtual string Code => "INFRASTRUCTURE_ERROR";

    protected InfrastructureException(string message) : base(message)
    {
    }
}

public class ConnectionStringNotFoundException : InfrastructureException
{
    public override string Code => "CONNECTION_STRING_NOT_FOUND";

    public ConnectionStringNotFoundException(string name) 
        : base($"Connection string '{name}' was not found in the configuration.")
    {
    }
}
