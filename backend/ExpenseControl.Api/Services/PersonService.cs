using ExpenseControl.Api.Data;
using ExpenseControl.Api.DTOs;
using ExpenseControl.Api.Exceptions;
using ExpenseControl.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseControl.Api.Services;

/// <summary>
/// Serviço responsável pelas regras de negócio relacionadas ao cadastro de pessoas:
/// criação, listagem e remoção (com exclusão em cascata das transações).
/// </summary>
public class PersonService : IPersonService
{
    private readonly AppDbContext _context;

    public PersonService(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>Lista todas as pessoas cadastradas, ordenadas por nome.</summary>
    public async Task<List<PersonResponse>> GetAllAsync()
    {
        return await _context.Pessoas
            .OrderBy(p => p.Nome)
            .Select(p => new PersonResponse
            {
                Id = p.Id,
                Nome = p.Nome,
                Idade = p.Idade
            })
            .ToListAsync();
    }

    /// <summary>Cadastra uma nova pessoa. O identificador é gerado automaticamente (Guid).</summary>
    public async Task<PersonResponse> CreateAsync(CreatePersonRequest request)
    {
        var person = new Person
        {
            Id = Guid.NewGuid(),
            Nome = request.Nome.Trim(),
            Idade = request.Idade
        };

        _context.Pessoas.Add(person);
        await _context.SaveChangesAsync();

        return new PersonResponse { Id = person.Id, Nome = person.Nome, Idade = person.Idade };
    }

    /// <summary>
    /// Remove uma pessoa do cadastro. Regra de negócio: todas as transações
    /// pertencentes a essa pessoa são removidas junto (exclusão em cascata).
    /// </summary>
    /// <exception cref="NotFoundException">Quando a pessoa informada não existe.</exception>
    public async Task DeleteAsync(Guid id)
    {
        var person = await _context.Pessoas
            .Include(p => p.Transactions)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (person is null)
            throw new NotFoundException($"Pessoa com id '{id}' não foi encontrada.");

        // Remoção explícita das transações antes de remover a pessoa. Isso garante
        // o comportamento de cascata de forma explícita no código, independentemente
        // da configuração de FK do banco.
        _context.Transacoes.RemoveRange(person.Transactions);
        _context.Pessoas.Remove(person);

        await _context.SaveChangesAsync();
    }
}
