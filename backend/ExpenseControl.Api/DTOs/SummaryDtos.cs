namespace ExpenseControl.Api.DTOs;

/// <summary>Resumo financeiro de uma pessoa: total de receitas, despesas e saldo.</summary>
public class PersonSummaryResponse
{
    public Guid PessoaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int Idade { get; set; }
    public decimal TotalReceitas { get; set; }
    public decimal TotalDespesas { get; set; }

    /// <summary>Saldo = total de receitas - total de despesas.</summary>
    public decimal Saldo { get; set; }
}

/// <summary>Resumo financeiro geral: resumo de cada pessoa + totais consolidados de todas elas.</summary>
public class GeneralSummaryResponse
{
    public List<PersonSummaryResponse> Pessoas { get; set; } = new();
    public decimal TotalGeralReceitas { get; set; }
    public decimal TotalGeralDespesas { get; set; }
    public decimal SaldoGeral { get; set; }
}
