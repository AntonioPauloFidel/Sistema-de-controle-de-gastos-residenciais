using ExpenseControl.Api.DTOs;

namespace ExpenseControl.Api.Services;

public interface ISummaryService
{
    Task<GeneralSummaryResponse> GetSummaryAsync();
}
