using ExpenseControl.Api.DTOs;

namespace ExpenseControl.Api.Services;

public interface ITransactionService
{
    Task<List<TransactionResponse>> GetAllAsync();
    Task<TransactionResponse> CreateAsync(CreateTransactionRequest request);
}
