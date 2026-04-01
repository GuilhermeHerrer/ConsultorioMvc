using ConsultorioAPI.Models;
using ConsultorioAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsultorioAPI.Controllers;

public class ConsultasController : Controller
{
    private readonly HttpClient _apiClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public ConsultasController(IHttpClientFactory httpClientFactory)
    {
        _apiClient = httpClientFactory.CreateClient("ConsultorioApi");
        _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }
    public async Task<IActionResult> Index()
    {
        var resp = await _apiClient.GetAsync("api/Consultas");
        if (!resp.IsSuccessStatusCode)
        {
            return View(new List<ConsultaView>());
        }
        var json = await resp.Content.ReadAsStringAsync();
        var consultas = JsonSerializer.Deserialize<List<ConsultaView>>(json, _jsonOptions);
        return View(consultas);
    }

    public async Task<IActionResult> CriarConsulta()
    {
        await PreencherViewBag();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CriarConsulta(ConsultaView c)
    {
        if (!ModelState.IsValid) { await PreencherViewBag(); return View(c);  }; 

        var content = new StringContent(JsonSerializer.Serialize(c), Encoding.UTF8, "application/json");

        var resp = await _apiClient.PostAsync("api/Consultas", content);

        if (!resp.IsSuccessStatusCode) { 
            ModelState.AddModelError("", "Erro ao cadastrar consulta.");
            var erro = await resp.Content.ReadAsStringAsync();
            ModelState.AddModelError("", $"Erro: {resp.StatusCode} - {erro}");
            await PreencherViewBag(); 
            return View(c);
        }

        return RedirectToAction("Index");
    }

        public async Task<IActionResult> DeletarConsulta(int id)
        {
            var response = await _apiClient.GetAsync($"api/Consultas/{id}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var consulta = JsonSerializer.Deserialize<ConsultaView>(json, _jsonOptions);

                return View(consulta);
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Deletar(int id)
        {
            var response = await _apiClient.DeleteAsync($"api/Consultas/{id}");

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return RedirectToAction(nameof(DeletarConsulta), new { id });
        }

    public async Task<IActionResult> EditarConsulta(int id)
    {
        var response = await _apiClient.GetAsync($"api/Consultas/{id}");

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            var consulta = JsonSerializer.Deserialize<ConsultaView>(json, _jsonOptions);

            await PreencherViewBag();

            return View(consulta);
        }
        return NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> EditarConsulta(ConsultaView c)
    {
        if (!ModelState.IsValid) return View(c);

        var content = new StringContent(JsonSerializer.Serialize(c), Encoding.UTF8, "application/json");

        var resp = await _apiClient.PutAsync($"api/Consultas/{c.Id}", content);

        await PreencherViewBag();

        if (resp.IsSuccessStatusCode) return RedirectToAction("Index");

        ModelState.AddModelError("", "Erro ao cadastrar consulta.");

        return View(c);
    }

    private async Task PreencherViewBag()
    {
        var respMedicos = await _apiClient.GetAsync("api/Medicos");
        var jsonMedicos = await respMedicos.Content.ReadAsStringAsync();

        var respPacientes = await _apiClient.GetAsync("api/Pacientes");
        var jsonPacientes = await respPacientes.Content.ReadAsStringAsync();

        ViewBag.Medicos = JsonSerializer.Deserialize<List<MedicoView>>(jsonMedicos, _jsonOptions);
        ViewBag.Pacientes = JsonSerializer.Deserialize<List<PacienteView>>(jsonPacientes, _jsonOptions);
    }
}
