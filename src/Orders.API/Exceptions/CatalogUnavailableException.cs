namespace Orders.API.Exceptions;

public class CatalogUnavailableException : Exception
{
    public CatalogUnavailableException(string message, Exception? inner = null)
        : base(message, inner)
    {
    }
}