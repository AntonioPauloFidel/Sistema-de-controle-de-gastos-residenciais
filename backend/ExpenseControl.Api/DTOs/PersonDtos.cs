using System.ComponentModel.DataAnnotations;

namespace ExpenseControl.Api.DTOs;

/// <summary>Dados necessários para cadastrar uma nova pessoa.</summary>
public class CreatePersonRequest
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MinLength(1, ErrorMessage = "O nome não pode ser vazio.")]
    [MaxLength(200, ErrorMessage = "O nome deve ter no máximo 200 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Range(0, 130, ErrorMessage = "A idade deve estar entre 0 e 130.")]
    public int Idade { get; set; }
}

/// <summary>Dados de uma pessoa retornados pela API.</summary>
public class PersonResponse
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int Idade { get; set; }
}
