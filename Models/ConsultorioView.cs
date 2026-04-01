using System.ComponentModel.DataAnnotations;

namespace ConsultorioAPI.Models;

public class ConsultorioView
{
    public int Id { get; set; }
    [Required]
    public string Nome { get; set; }
    [Required]
    [Display(Name = "CEP")]
    public string Cep { get; set; }
    public string? Logradouro { get; set; }
    public string? Bairro { get; set; }
    public string? Localidade { get; set; }
    [Display(Name = "Unidade Federal")]
    public string? Uf { get; set; }
    public string Numero { get; set; }
}
