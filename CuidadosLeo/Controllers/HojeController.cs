using CuidadosLeo.Data;
using CuidadosLeo.Models;
using CuidadosLeo.Services;
using CuidadosLeo.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CuidadosLeo.Controllers;

public class HojeController : Controller
{
    private readonly AppDbContext _db;
    public HojeController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var config = await _db.Configuracoes
            .Include(c => c.VitaisHorarios).Include(c => c.TempHorarios).Include(c => c.Refeicoes)
            .FirstOrDefaultAsync(c => c.Id == 1) ?? new Configuracao();

        var hoje = DateTime.Now.Date;
        var registrosHoje = await _db.Registros
            .Where(r => r.Timestamp >= hoje && r.Timestamp < hoje.AddDays(1))
            .ToListAsync();

        var agenda = TarefasService.MontarAgenda(config);
        var agora = DateTime.Now.TimeOfDay;
        foreach (var t in agenda)
        {
            t.Feita = TarefasService.TarefaFeita(t, registrosHoje);
            t.Atrasada = !t.Feita && agora - t.Hora > TimeSpan.FromMinutes(90);
        }

        var higiene = await _db.Higienes.FirstOrDefaultAsync(h => h.Id == 1);
        int? edredomDias = null;
        if (higiene?.EdredomUltimaLavagem != null)
            edredomDias = config.EdredomIntervaloDias - (hoje - higiene.EdredomUltimaLavagem.Value.Date).Days;

        var plantaoHoje = await _db.Plantoes.FirstOrDefaultAsync(p => p.Data == DateOnly.FromDateTime(hoje));

        var vm = new HojeViewModel
        {
            Agenda = agenda,
            ProximaTarefa = agenda.FirstOrDefault(t => !t.Feita && (t.Hora - agora) > TimeSpan.FromMinutes(-90)),
            EdredomDiasRestantes = edredomDias,
            EdredomVencido = edredomDias is <= 0,
            PlantaoHoje = plantaoHoje?.CuidadoraNome,
            TotalHoje = registrosHoje.Count,
        };
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> RegistroRapido(string subtipo)
    {
        _db.Registros.Add(new Registro { Tipo = TipoRegistro.Evento, Subtipo = subtipo, Origem = "alerta", Timestamp = DateTime.Now });
        await _db.SaveChangesAsync();
        TempData["Toast"] = subtipo == "bombinha" ? "💨 Bombinha registrada!" : "🫧 Oxigênio registrado!";
        return RedirectToAction(nameof(Index));
    }
}
