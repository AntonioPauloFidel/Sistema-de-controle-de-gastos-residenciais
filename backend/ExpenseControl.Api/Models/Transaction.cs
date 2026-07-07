namespace ExpenseControl.Api.Models;

/// <summary>
/// Representa uma transação financeira (receita ou despesa) associada a uma pessoa.
/// </summary>
public class Transaction
{
    /// <summary>Identificador único, gerado automaticamente no momento do cadastro.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Descrição da transação (ex.: "Salário", "Supermercado").</summary>
    public string Descricao { get; set; } = string.Empty;

    /// <summary>Valor monetário da transação. Sempre positivo; o sinal é dado pelo campo <see cref="Tipo"/>.</summary>
    public decimal Valor { get; set; }

    /// <summary>Tipo da transação: Receita ou Despesa.</summary>
    public TransactionType Tipo { get; set; }

    /// <summary>Chave estrangeira para a pessoa dona da transação.</summary>
    public Guid PersonId { get; set; }

    /// <summary>Propriedade de navegação para a pessoa dona da transação.</summary>
    public Person? Person { get; set; }

    /// <summary>
    /// Data/hora de criação da transação (UTC), usada para ordenar a listagem
    /// da mais recente para a mais antiga. Preenchida automaticamente pelo serviço.
    /// </summary>
    public DateTime CriadaEm { get; set; } = DateTime.UtcNow;
}
