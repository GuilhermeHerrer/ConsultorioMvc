using System.ComponentModel.DataAnnotations;

namespace ConsultorioAPI.Models;

public class PacienteView
{
    public int Id { get; set; }
    [Required(ErrorMessage ="Nome Obrigatório")]
    public string Nome { get; set; }
    [Required(ErrorMessage = "Email Obrigatório")]
    [EmailAddress(ErrorMessage = "Email inválido")]
    public string Email{ get; set; }
    [Required(ErrorMessage = "CPF Obrigatório")]
    public string CPF { get; set; }

}
