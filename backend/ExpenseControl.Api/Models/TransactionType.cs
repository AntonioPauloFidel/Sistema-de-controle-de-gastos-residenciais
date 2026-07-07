namespace ExpenseControl.Api.Models;

/// <summary>
/// Tipo de uma transação financeira. Serializado como texto ("Receita"/"Despesa")
/// na API para facilitar a leitura pelo front-end (ver configuração em Program.cs).
/// </summary>
public enum TransactionType
{
    Receita = 0,
    Despesa = 1
}
