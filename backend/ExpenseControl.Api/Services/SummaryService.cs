using ExpenseControl.Api.Data;
using ExpenseControl.Api.DTOs;
using ExpenseControl.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseControl.Api.Services;

/// <summary>
/// Serviço responsável por consolidar, para cada pessoa cadastrada, o total de
/// receitas, o total de despesas e o saldo (receita - despesa), além do total
/// geral considerando todas as pessoas do sistema.
/// </summary>
public class SummaryService : ISummaryService
{
    private readonly AppDbContext _context;

    public SummaryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<GeneralSummaryResponse> GetSummaryAsync()
    {
        // Carrega todas as pessoas (mesmo as sem transação, que aparecem com totais zerados)
        // junto com suas transações, para calcular os totais em memória.
        var pessoas = await _context.Pessoas
            .Include(p => p.Transactions)
            .OrderBy(p => p.Nome)
            .ToListAsync();

        var resumoPessoas = pessoas.Select(p =>
        {
            var totalReceitas = p.Transactions
                .Where(t => t.Tipo == TransactionType.Receita)
                .Sum(t => t.Valor);

            var totalDespesas = p.Transactions
                .Where(t => t.Tipo == TransactionType.Despesa)
                .Sum(t => t.Valor);

            return new PersonSummaryResponse
            {
                PessoaId = p.Id,
                Nome = p.Nome,
                Idade = p.Idade,
                TotalReceitas = totalReceitas,
                TotalDespesas = totalDespesas,
                Saldo = totalReceitas - totalDespesas
            };
        }).ToList();

        return new GeneralSummaryResponse
        {
            Pessoas = resumoPessoas,
            TotalGeralReceitas = resumoPessoas.Sum(r => r.TotalReceitas),
            TotalGeralDespesas = resumoPessoas.Sum(r => r.TotalDespesas),
            SaldoGeral = resumoPessoas.Sum(r => r.Saldo)
        };
    }
}
