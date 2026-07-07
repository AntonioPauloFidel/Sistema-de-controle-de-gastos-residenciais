namespace ExpenseControl.Api.Exceptions;

/// <summary>
/// Lançada quando um recurso solicitado não é encontrado (ex.: pessoa inexistente).
/// Tratada pelo <see cref="Middleware.ExceptionHandlingMiddleware"/> e convertida em HTTP 404.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}
