using System.ComponentModel.DataAnnotations;

namespace TrabalhoApi.Models;

public class Cliente
{

    public int Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório.")]
    [MaxLength(100, ErrorMessage = "O nome não pode ter mais que 100 caracteres.")]
    [MinLength(3, ErrorMessage = "O nome não pode ter menos que 3 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O email é obrigatório.")]
    [EmailAddress(ErrorMessage = "Email em formato inválido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "A idade é obrigatória.")]
    [Range(18, 120, ErrorMessage = "Idade mínima é 18 anos.")]
    public int Idade { get; set; }
}