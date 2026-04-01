using ConsultorioAPI.Models;
using ConsultorioAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace ConsultorioAPI.Controllers;

public class ConsultoriosController : Controller
{
    private readonly HttpClient _apiClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public ConsultoriosController(IHttpClientFactory httpClientFactory)
    {
        _apiClient = httpClientFactory.CreateClient("ConsultorioApi");
        _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }
    public async Task<IActionResult> Index()
    {
        var resp = await _apiClient.GetAsync("api/Consultorios");
        if (!resp.IsSuccessStatusCode)
        {
            return View(new List<ConsultorioView>());
        }
        var json = await resp.Content.ReadAsStringAsync();
        var consultorios = JsonSerializer.Deserialize<List<ConsultorioView>>(json, _jsonOptions);
        return View(consultorios);
    }

    public async Task<IActionResult> CriarConsultorio()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CriarConsultorio(ConsultorioView c)
    {
        if (!ModelState.IsValid) return View(c);

        var content = new StringContent(JsonSerializer.Serialize(c), Encoding.UTF8, "application/json");

        var resp = await _apiClient.PostAsync("api/Consultorios", content);

        if (!resp.IsSuccessStatusCode) { ModelState.AddModelError("", "Erro ao cadastrar consultório."); return View(c); }

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> DeletarConsultorio(int id)
    {
        var response = await _apiClient.GetAsync($"api/Consultorios/{id}");

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            var consultorio = JsonSerializer.Deserialize<ConsultorioView>(json, _jsonOptions);
            return View(consultorio);
        }
        return NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Deletar(int id)
    {
        var response = await _apiClient.DeleteAsync($"api/Consultorios/{id}");

        if (response.IsSuccessStatusCode)
        {
            return RedirectToAction("Index");
        }
        return RedirectToAction(nameof(DeletarConsultorio), new { id });
    }

    public async Task<IActionResult> EditarConsultorio(int id)
    {
        var response = await _apiClient.GetAsync($"api/Consultorios/{id}");

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            var consultorio = JsonSerializer.Deserialize<ConsultorioView>(json, _jsonOptions);
            return View(consultorio);
        }
        return NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> EditarConsultorio(ConsultorioView c)
    {
        if (!ModelState.IsValid) return View(c);

        var content = new StringContent(JsonSerializer.Serialize(c), Encoding.UTF8, "application/json");

        var resp = await _apiClient.PutAsync($"api/Consultorios/{c.Id}", content);

        if (resp.IsSuccessStatusCode) return RedirectToAction("Index");

        ModelState.AddModelError("", "Erro ao cadastrar consultório.");

        return View(c);
    }
}
