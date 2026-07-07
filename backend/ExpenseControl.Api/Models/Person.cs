namespace ExpenseControl.Api.Models;

/// <summary>
/// Representa uma pessoa cadastrada no sistema de controle de gastos residenciais.
/// </summary>
public class Person
{
    /// <summary>Identificador único, gerado automaticamente no momento do cadastro.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Nome completo da pessoa.</summary>
    public string Nome { get; set; } = string.Empty;

    /// <summary>Idade da pessoa. É usada para aplicar a regra de negócio de menores de idade.</summary>
    public int Idade { get; set; }

    /// <summary>
    /// Transações associadas a esta pessoa.
    /// O relacionamento é configurado com delete em cascata no <see cref="Data.AppDbContext"/>:
    /// ao remover a pessoa, todas as transações vinculadas a ela são removidas também.
    /// </summary>
    public List<Transaction> Transactions { get; set; } = new();

    /// <summary>
    /// Indica se a pessoa é menor de idade, segundo a regra de negócio do desafio
    /// (menor de 18 anos). Usado para restringir o cadastro de transações a apenas despesas.
    /// </summary>
    public bool IsMinor => Idade < 18;
}
