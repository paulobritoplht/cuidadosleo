using CuidadosLeo.Data;
using CuidadosLeo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CuidadosLeo.Controllers;

public class ConfiguracoesController : Controller
{
    private readonly AppDbContext _db;
    public ConfiguracoesController(AppDbContext db) => _db = db;

    private Task<Configuracao> CarregarAsync() => _db.Configuracoes
        .Include(c => c.VitaisHorarios).Include(c => c.TempHorarios).Include(c => c.Refeicoes)
        .FirstAsync(c => c.Id == 1);

    public async Task<IActionResult> Index() => View(await CarregarAsync());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Salvar(int fcBombinha, int fcOxigenio, int spo2Alvo, string horaDeitar, int edredomIntervaloDias, bool notificacoes)
    {
        var c = await _db.Configuracoes.FirstAsync(x => x.Id == 1);
        c.FcBombinha = fcBombinha;
        c.FcOxigenio = fcOxigenio;
        c.Spo2Alvo = spo2Alvo;
        c.HoraDeitar = TimeSpan.Parse(horaDeitar);
        c.EdredomIntervaloDias = edredomIntervaloDias;
        c.Notificacoes = notificacoes;
        c.AtualizadoEm = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        TempData["Toast"] = "Configurações salvas!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdicionarVitaisHorario(string horario)
    {
        _db.ConfigVitaisHorarios.Add(new ConfigVitaisHorario { ConfiguracaoId = 1, Horario = TimeSpan.Parse(horario) });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoverVitaisHorario(int id)
    {
        var h = await _db.ConfigVitaisHorarios.FindAsync(id);
        if (h != null) { _db.ConfigVitaisHorarios.Remove(h); await _db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdicionarTempHorario(string horario)
    {
        _db.ConfigTempHorarios.Add(new ConfigTempHorario { ConfiguracaoId = 1, Horario = TimeSpan.Parse(horario) });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoverTempHorario(int id)
    {
        var h = await _db.ConfigTempHorarios.FindAsync(id);
        if (h != null) { _db.ConfigTempHorarios.Remove(h); await _db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdicionarRefeicao(string codigo, string nome, string hora, bool obrigatoria)
    {
        var maxOrdem = await _db.ConfigRefeicoes.Where(r => r.ConfiguracaoId == 1).MaxAsync(r => (int?)r.Ordem) ?? 0;
        _db.ConfigRefeicoes.Add(new ConfigRefeicao { ConfiguracaoId = 1, RefeicaoCodigo = codigo, Nome = nome, Hora = TimeSpan.Parse(hora), Obrigatoria = obrigatoria, Ordem = maxOrdem + 1 });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoverRefeicao(int id)
    {
        var r = await _db.ConfigRefeicoes.FindAsync(id);
        if (r != null) { _db.ConfigRefeicoes.Remove(r); await _db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
