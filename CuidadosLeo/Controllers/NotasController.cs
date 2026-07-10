using CuidadosLeo.Data;
using CuidadosLeo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CuidadosLeo.Controllers;

public class NotasController : Controller
{
    private readonly AppDbContext _db;
    public NotasController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var notas = await _db.Notas.OrderByDescending(n => n.CriadoEm).ToListAsync();
        return View(notas);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Adicionar(string texto, string? por)
    {
        if (!string.IsNullOrWhiteSpace(texto))
        {
            _db.Notas.Add(new Nota { Texto = texto.Trim(), CriadoPor = por, CriadoEm = DateTime.Now });
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remover(int id)
    {
        var nota = await _db.Notas.FindAsync(id);
        if (nota != null) { _db.Notas.Remove(nota); await _db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
