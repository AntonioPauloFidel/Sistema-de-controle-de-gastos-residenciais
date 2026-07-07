using ExpenseControl.Api.DTOs;
using ExpenseControl.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseControl.Api.Controllers;

/// <summary>
/// Endpoint de consulta dos totais financeiros: receitas, despesas e saldo
/// por pessoa, além do total geral do sistema.
/// </summary>
[ApiController]
[Route("api/resumo")]
public class SummaryController : ControllerBase
{
    private readonly ISummaryService _summaryService;

    public SummaryController(ISummaryService summaryService)
    {
        _summaryService = summaryService;
    }

    /// <summary>
    /// Retorna o resumo financeiro de cada pessoa cadastrada (total de receitas,
    /// despesas e saldo) e, ao final, o total geral considerando todas as pessoas.
    /// </summary>
    /// <response code="200">Resumo calculado com sucesso.</response>
    [HttpGet]
    public async Task<ActionResult<GeneralSummaryResponse>> Get()
    {
        return Ok(await _summaryService.GetSummaryAsync());
    }
}
