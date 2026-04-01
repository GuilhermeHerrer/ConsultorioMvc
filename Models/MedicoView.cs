using System.ComponentModel.DataAnnotations;

namespace ConsultorioAPI.Models;

public class MedicoView
{
    public int Id { get; set; }
    [Required]
    public string Nome { get; set; }
    [Required]
    [Display(Name = "CRM")]
    public string Crm { get; set; }
    [Required]
    public int ConsultorioId { get; set; }
    public string? NomeConsultorio { get; set; }
}
