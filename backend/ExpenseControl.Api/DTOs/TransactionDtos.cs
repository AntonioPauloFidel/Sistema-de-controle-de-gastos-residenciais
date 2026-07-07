using System.ComponentModel.DataAnnotations;
using ExpenseControl.Api.Models;

namespace ExpenseControl.Api.DTOs;

/// <summary>Dados necessários para cadastrar uma nova transação.</summary>
public class CreateTransactionRequest
{
    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [MinLength(1, ErrorMessage = "A descrição não pode ser vazia.")]
    [MaxLength(300, ErrorMessage = "A descrição deve ter no máximo 300 caracteres.")]
    public string Descricao { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero.")]
    public decimal Valor { get; set; }

    /// <summary>Tipo da transação (Receita ou Despesa).</summary>
    [Required(ErrorMessage = "O tipo é obrigatório.")]
    public TransactionType Tipo { get; set; }

    /// <summary>Identificador da pessoa dona da transação. Precisa existir no cadastro de pessoas.</summary>
    [Required(ErrorMessage = "A pessoa é obrigatória.")]
    public Guid PessoaId { get; set; }
}

/// <summary>Dados de uma transação retornados pela API.</summary>
public class TransactionResponse
{
    public Guid Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public TransactionType Tipo { get; set; }
    public Guid PessoaId { get; set; }
    public string PessoaNome { get; set; } = string.Empty;
}
