using ConsultorioAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace ConsultorioAPI.Controllers;

public class PacientesController : Controller
{
    private readonly HttpClient _apiClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public PacientesController(IHttpClientFactory httpClientFactory)
    {
        _apiClient = httpClientFactory.CreateClient("ConsultorioApi");
        // Ignora a diferença entre maiusculas e minusculas
        _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }
    public async Task<IActionResult> Index()
    {
        var resp = await _apiClient.GetAsync("api/Pacientes");
        if (!resp.IsSuccessStatusCode)
        {
            return View(new List<PacienteView>());
        }
        var json = await resp.Content.ReadAsStringAsync();
        var pacientes = JsonSerializer.Deserialize<List<PacienteView>>(json, _jsonOptions);
        return View(pacientes);
    }

    public async Task<IActionResult> CriarPaciente()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CriarPaciente(PacienteView p)
    {
        if (!ModelState.IsValid) return View(p);

        var content = new StringContent(JsonSerializer.Serialize(p), Encoding.UTF8, "application/json");

        var resp = await _apiClient.PostAsync("api/Pacientes", content);

        if (!resp.IsSuccessStatusCode) { ModelState.AddModelError("", "Erro ao cadastrar paciente."); return View(p); }

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> DeletarPaciente(int id)
    {
        var response = await _apiClient.GetAsync($"api/Pacientes/{id}");

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            var paciente = JsonSerializer.Deserialize<PacienteView>(json, _jsonOptions);
            return View(paciente);
        }
        return NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Deletar(int id)
    {
        var response = await _apiClient.DeleteAsync($"api/Pacientes/{id}");

        if (response.IsSuccessStatusCode)
        {
            return RedirectToAction("Index");
        }
        return RedirectToAction(nameof(DeletarPaciente), new { id });
    }

    public async Task<IActionResult> EditarPaciente(int id)
    {
        var response = await _apiClient.GetAsync($"api/Pacientes/{id}");

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            var paciente = JsonSerializer.Deserialize<PacienteView>(json, _jsonOptions);
            return View(paciente);
        }
        return NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> EditarPaciente(PacienteView p)
    {
        //if (id != p.Id) return BadRequest();
        if (!ModelState.IsValid) return View(p);

        var content = new StringContent(JsonSerializer.Serialize(p), Encoding.UTF8, "application/json");

        var resp = await _apiClient.PutAsync("api/Pacientes", content);

        if (resp.IsSuccessStatusCode) return RedirectToAction("Index");

        ModelState.AddModelError("", "Erro ao cadastrar paciente.");

        return View(p);
    }
}
