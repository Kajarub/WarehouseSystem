namespace WarehouseSystem.Exceptions;

// Własny wyjątek rzucany, gdy szukany zasób nie istnieje (middleware zamienia go na 404 Not Found)
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}
