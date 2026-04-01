using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace TrabalhoApi.Models;

public class Categoria
{

    public int Id { get; set; }

    [Required(ErrorMessage = "Nome da categoria é obrigatório.")]
    [MaxLength(80, ErrorMessage = "O nome não pode ter mais que 80 caracteres.")]
    [MinLength(3, ErrorMessage = "O nome não pode ter menos que 3 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(200, ErrorMessage = "Descrição deve ter no máximo 200 caracteres.")]
    public string Descricao { get; set; } = string.Empty;

}