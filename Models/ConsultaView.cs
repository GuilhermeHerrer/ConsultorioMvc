using ConsultorioMVC.Validations;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ConsultorioAPI.Models;

public class ConsultaView
{
    public int Id { get; set; }
    [Display(Name = "Data e Hora")]
    [DataFutura(ErrorMessage = "Selecione uma data maior que a atual")]
    public DateTime DataHora { get; set; }
    [Display(Name = "Observações")]
    public string Observacoes { get; set; } = string.Empty;
    public int PacienteId { get; set; }
    public int MedicoId { get; set; }
    public string? PacienteNome { get; set; }
    public string? MedicoNome { get; set; }
}
