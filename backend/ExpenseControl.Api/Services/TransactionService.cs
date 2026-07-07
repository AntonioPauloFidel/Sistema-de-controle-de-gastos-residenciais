using ExpenseControl.Api.Data;
using ExpenseControl.Api.DTOs;
using ExpenseControl.Api.Exceptions;
using ExpenseControl.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseControl.Api.Services;

/// <summary>
/// Serviço responsável pelas regras de negócio relacionadas ao cadastro de transações.
/// </summary>
public class TransactionService : ITransactionService
{
    private readonly AppDbContext _context;

    public TransactionService(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>Lista todas as transações cadastradas, incluindo o nome da pessoa associada.</summary>
    public async Task<List<TransactionResponse>> GetAllAsync()
    {
        return await _context.Transacoes
            .Include(t => t.Person)
            .OrderByDescending(t => t.CriadaEm) // mais recentes primeiro
            .Select(t => new TransactionResponse
            {
                Id = t.Id,
                Descricao = t.Descricao,
                Valor = t.Valor,
                Tipo = t.Tipo,
                PessoaId = t.PersonId,
                PessoaNome = t.Person!.Nome
            })
            .ToListAsync();
    }

    /// <summary>
    /// Cadastra uma nova transação, aplicando as regras de negócio:
    /// 1) a pessoa informada precisa existir no cadastro de pessoas;
    /// 2) pessoas menores de 18 anos só podem cadastrar despesas (nunca receitas).
    /// </summary>
    /// <exception cref="NotFoundException">Quando a pessoa informada não existe.</exception>
    /// <exception cref="BusinessRuleException">Quando um menor de idade tenta cadastrar uma receita.</exception>
    public async Task<TransactionResponse> CreateAsync(CreateTransactionRequest request)
    {
        var person = await _context.Pessoas.FirstOrDefaultAsync(p => p.Id == request.PessoaId);

        if (person is null)
            throw new NotFoundException($"Pessoa com id '{request.PessoaId}' não foi encontrada.");

        // Regra de negócio central do desafio: menores de 18 anos só podem
        // cadastrar despesas, nunca receitas.
        if (person.IsMinor && request.Tipo == TransactionType.Receita)
        {
            throw new BusinessRuleException(
                "Pessoas menores de idade (menores de 18 anos) só podem cadastrar despesas.");
        }

        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            Descricao = request.Descricao.Trim(),
            Valor = request.Valor,
            Tipo = request.Tipo,
            PersonId = person.Id,
            CriadaEm = DateTime.UtcNow
        };

        _context.Transacoes.Add(transaction);
        await _context.SaveChangesAsync();

        return new TransactionResponse
        {
            Id = transaction.Id,
            Descricao = transaction.Descricao,
            Valor = transaction.Valor,
            Tipo = transaction.Tipo,
            PessoaId = person.Id,
            PessoaNome = person.Nome
        };
    }
}
