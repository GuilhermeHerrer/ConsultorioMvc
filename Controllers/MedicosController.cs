using ConsultorioAPI.Models;
using ConsultorioAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace ConsultorioAPI.Controllers;

public class MedicosController : Controller
{
    private readonly HttpClient _apiClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public MedicosController(IHttpClientFactory httpClientFactory)
    {
        _apiClient = httpClientFactory.CreateClient("ConsultorioApi");
        _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }
    public async Task<IActionResult> Index()
    {
        var resp = await _apiClient.GetAsync("api/Medicos");
        if (!resp.IsSuccessStatusCode)
        {
            return View(new List<MedicoView>());
        }
        var json = await resp.Content.ReadAsStringAsync();
        var medicos = JsonSerializer.Deserialize<List<MedicoView>>(json, _jsonOptions);
        return View(medicos);
    }

    public async Task<IActionResult> CriarMedico()
    {
        var resp = await _apiClient.GetAsync("api/Consultorios");
        var json = await resp.Content.ReadAsStringAsync();
        ViewBag.Consultorios = JsonSerializer.Deserialize<List<ConsultorioView>>(json, _jsonOptions);
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CriarMedico(MedicoView m)
    {
        if (!ModelState.IsValid) return View(m);

        var content = new StringContent(JsonSerializer.Serialize(m), Encoding.UTF8, "application/json");

        var resp = await _apiClient.PostAsync("api/Medicos", content);

        var respConsultorios = await _apiClient.GetAsync("api/Consultorios");
        var jsonConsultorios = await respConsultorios.Content.ReadAsStringAsync();
        ViewBag.Consultorios = JsonSerializer.Deserialize<List<ConsultorioView>>(jsonConsultorios, _jsonOptions);

        if (!resp.IsSuccessStatusCode) { ModelState.AddModelError("", "Erro ao cadastrar médico."); return View(m); }

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> DeletarMedico(int id)
    {
        var response = await _apiClient.GetAsync($"api/Medicos/{id}");

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            var medico = JsonSerializer.Deserialize<MedicoView>(json, _jsonOptions);

            return View(medico);
        }
        return NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Deletar(int id)
    {
        var response = await _apiClient.DeleteAsync($"api/Medicos/{id}");

        if (response.IsSuccessStatusCode)
        {
            return RedirectToAction("Index");
        }
        return RedirectToAction(nameof(DeletarMedico), new { id });
    }

    public async Task<IActionResult> EditarMedico(int id)
    {
        var response = await _apiClient.GetAsync($"api/Medicos/{id}");

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            var medico = JsonSerializer.Deserialize<MedicoView>(json, _jsonOptions);

            var respConsultorio = await _apiClient.GetAsync("api/Consultorios");
            var jsonConsultorios = await respConsultorio.Content.ReadAsStringAsync();
            ViewBag.Consultorios = JsonSerializer.Deserialize<List<ConsultorioView>>(jsonConsultorios, _jsonOptions);

            return View(medico);
        }
        return NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> EditarMedico(MedicoView m)
    {
        if (!ModelState.IsValid) return View(m);

        var content = new StringContent(JsonSerializer.Serialize(m), Encoding.UTF8, "application/json");

        var resp = await _apiClient.PutAsync($"api/Medicos/{m.Id}", content);

        var respConsultorio = await _apiClient.GetAsync("api/Consultorios");
        var jsonConsultorios = await respConsultorio.Content.ReadAsStringAsync();
        ViewBag.Consultorios = JsonSerializer.Deserialize<List<ConsultorioView>>(jsonConsultorios, _jsonOptions);

        if (resp.IsSuccessStatusCode) return RedirectToAction("Index");

        ModelState.AddModelError("", "Erro ao cadastrar médico.");

        return View(m);
    }
}
