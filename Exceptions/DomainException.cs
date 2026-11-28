namespace WarehouseSystem.Exceptions;

// Własny wyjątek rzucany przy złamaniu reguły biznesowej (middleware zamienia go na 400 Bad Request)
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}
