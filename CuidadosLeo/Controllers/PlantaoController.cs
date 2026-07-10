using CuidadosLeo.Data;
using CuidadosLeo.Models;
using CuidadosLeo.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CuidadosLeo.Controllers;

public class PlantaoController : Controller
{
    private readonly AppDbContext _db;
    public PlantaoController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var limite = DateOnly.FromDateTime(DateTime.Now.AddDays(-60));
        var vm = new PlantaoViewModel
        {
            Equipe = await _db.Cuidadoras.OrderBy(c => c.Nome).ToListAsync(),
            Plantoes = await _db.Plantoes.Where(p => p.Data >= limite).OrderByDescending(p => p.Data).ToListAsync(),
            Hoje = DateOnly.FromDateTime(DateTime.Now),
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DefinirPlantao(DateOnly data, string nome)
    {
        if (!string.IsNullOrWhiteSpace(nome))
        {
            nome = nome.Trim();
            if (!await _db.Cuidadoras.AnyAsync(c => c.Nome == nome))
                _db.Cuidadoras.Add(new Cuidadora { Nome = nome });

            var existente = await _db.Plantoes.FirstOrDefaultAsync(p => p.Data == data);
            if (existente == null) _db.Plantoes.Add(new Plantao { Data = data, CuidadoraNome = nome });
            else existente.CuidadoraNome = nome;

            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdicionarCuidadora(string nome)
    {
        if (!string.IsNullOrWhiteSpace(nome) && !await _db.Cuidadoras.AnyAsync(c => c.Nome == nome.Trim()))
        {
            _db.Cuidadoras.Add(new Cuidadora { Nome = nome.Trim() });
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
