using System.ComponentModel.DataAnnotations;

namespace TrabalhoApi.Models;

public class Produto
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "O nome do produto é obrigatório.")]
    [MaxLength(120, ErrorMessage = "O nome não pode ter mais que 120 caracteres.")]
    [MinLength(3, ErrorMessage = "O nome não pode ter menos que 3 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Range(0.01, 99999999999.99, ErrorMessage = "Preço deve ser maior que zero.")]
    public decimal Preco { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Estoque não pode ser negativo.")]
    public int Estoque { get; set; }
}