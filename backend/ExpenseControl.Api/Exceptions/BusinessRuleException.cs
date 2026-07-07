namespace ExpenseControl.Api.Exceptions;

/// <summary>
/// Lançada quando uma regra de negócio é violada (ex.: menor de idade tentando
/// cadastrar uma receita). Tratada pelo <see cref="Middleware.ExceptionHandlingMiddleware"/>
/// e convertida em HTTP 400.
/// </summary>
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message)
    {
    }
}
