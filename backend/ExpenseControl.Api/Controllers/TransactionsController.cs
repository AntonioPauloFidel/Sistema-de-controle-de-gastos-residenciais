using ExpenseControl.Api.DTOs;
using ExpenseControl.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseControl.Api.Controllers;

/// <summary>
/// Endpoints REST para o cadastro de transações financeiras (receitas e despesas).
/// Por especificação do desafio, não há edição nem remoção de transações.
/// </summary>
[ApiController]
[Route("api/transacoes")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _transactionService;

    public TransactionsController(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    /// <summary>Lista todas as transações cadastradas, da mais recente para a mais antiga.</summary>
    /// <response code="200">Lista de transações retornada com sucesso.</response>
    [HttpGet]
    public async Task<ActionResult<List<TransactionResponse>>> GetAll()
    {
        return Ok(await _transactionService.GetAllAsync());
    }

    /// <summary>
    /// Cadastra uma nova transação para uma pessoa já existente.
    /// </summary>
    /// <response code="201">Transação criada com sucesso.</response>
    /// <response code="400">
    /// Dados inválidos, ou violação da regra de negócio de menor de idade
    /// (menores de 18 anos só podem cadastrar despesas).
    /// </response>
    /// <response code="404">A pessoa informada não foi encontrada.</response>
    [HttpPost]
    public async Task<ActionResult<TransactionResponse>> Create([FromBody] CreateTransactionRequest request)
    {
        var created = await _transactionService.CreateAsync(request);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }
}
