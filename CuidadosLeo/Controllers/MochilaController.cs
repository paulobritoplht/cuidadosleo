using CuidadosLeo.Data;
using CuidadosLeo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CuidadosLeo.Controllers;

public class MochilaController : Controller
{
    private readonly AppDbContext _db;
    public MochilaController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var itens = await _db.MochilaItens.OrderBy(i => i.Ordem).ThenBy(i => i.Id).ToListAsync();
        return View(itens);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id, string? por)
    {
        var item = await _db.MochilaItens.FindAsync(id);
        if (item != null)
        {
            item.Checked = !item.Checked;
            item.AtualizadoEm = DateTime.UtcNow;
            item.AtualizadoPor = por;
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Adicionar(string nome)
    {
        if (!string.IsNullOrWhiteSpace(nome))
        {
            var maxOrdem = await _db.MochilaItens.MaxAsync(i => (int?)i.Ordem) ?? 0;
            _db.MochilaItens.Add(new MochilaItem { Nome = nome.Trim(), Obrigatorio = false, Ordem = maxOrdem + 1 });
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReiniciarTudo()
    {
        var itens = await _db.MochilaItens.ToListAsync();
        foreach (var i in itens) i.Checked = false;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remover(int id)
    {
        var item = await _db.MochilaItens.FindAsync(id);
        if (item != null) { _db.MochilaItens.Remove(item); await _db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
