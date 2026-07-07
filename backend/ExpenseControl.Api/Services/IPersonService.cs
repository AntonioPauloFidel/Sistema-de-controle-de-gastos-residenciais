using ExpenseControl.Api.DTOs;

namespace ExpenseControl.Api.Services;

public interface IPersonService
{
    Task<List<PersonResponse>> GetAllAsync();
    Task<PersonResponse> CreateAsync(CreatePersonRequest request);
    Task DeleteAsync(Guid id);
}
