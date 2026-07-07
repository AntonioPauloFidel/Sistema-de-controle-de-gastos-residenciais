using ExpenseControl.Api.DTOs;
using ExpenseControl.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseControl.Api.Controllers;

/// <summary>
/// Endpoints REST para o cadastro de pessoas: criação, listagem e remoção.
/// </summary>
[ApiController]
[Route("api/pessoas")]
public class PeopleController : ControllerBase
{
    private readonly IPersonService _personService;

    public PeopleController(IPersonService personService)
    {
        _personService = personService;
    }

    /// <summary>Lista todas as pessoas cadastradas.</summary>
    /// <response code="200">Lista de pessoas retornada com sucesso.</response>
    [HttpGet]
    public async Task<ActionResult<List<PersonResponse>>> GetAll()
    {
        return Ok(await _personService.GetAllAsync());
    }

    /// <summary>Cadastra uma nova pessoa, com identificador gerado automaticamente.</summary>
    /// <response code="201">Pessoa criada com sucesso.</response>
    /// <response code="400">Dados inválidos (nome vazio ou idade fora do intervalo permitido).</response>
    [HttpPost]
    public async Task<ActionResult<PersonResponse>> Create([FromBody] CreatePersonRequest request)
    {
        var created = await _personService.CreateAsync(request);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }

    /// <summary>
    /// Remove uma pessoa do cadastro. Todas as transações associadas a ela
    /// são removidas automaticamente (exclusão em cascata).
    /// </summary>
    /// <response code="204">Pessoa (e suas transações) removidas com sucesso.</response>
    /// <response code="404">Nenhuma pessoa foi encontrada com o id informado.</response>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _personService.DeleteAsync(id);
        return NoContent();
    }
}
