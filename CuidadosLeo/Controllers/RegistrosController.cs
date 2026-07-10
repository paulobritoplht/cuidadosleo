using System.Text;
using CuidadosLeo.Data;
using CuidadosLeo.Models;
using CuidadosLeo.Services;
using CuidadosLeo.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CuidadosLeo.Controllers;

public class RegistrosController : Controller
{
    private readonly AppDbContext _db;
    public RegistrosController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(int mes = 0, int ano = 0)
    {
        var hoje = DateTime.Now;
        if (mes == 0) mes = hoje.Month;
        if (ano == 0) ano = hoje.Year;
        var inicio = new DateTime(ano, mes, 1);
        var fim = inicio.AddMonths(1);

        var registros = await _db.Registros
            .Where(r => r.Timestamp >= inicio && r.Timestamp < fim)
            .OrderByDescending(r => r.Timestamp)
            .ToListAsync();

        ViewBag.Mes = mes;
        ViewBag.Ano = ano;
        return View(registros);
    }

    public async Task<IActionResult> ExportarCsv(int mes = 0, int ano = 0)
    {
        var hoje = DateTime.Now;
        if (mes == 0) mes = hoje.Month;
        if (ano == 0) ano = hoje.Year;
        var inicio = new DateTime(ano, mes, 1);
        var fim = inicio.AddMonths(1);

        var registros = await _db.Registros
            .Where(r => r.Timestamp >= inicio && r.Timestamp < fim)
            .OrderBy(r => r.Timestamp)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("data_hora,registrado_por,tipo,spo2,fc,estado,esforco,temp,refeicao,aceitacao,o_que,subtipo,peso_kg,altura_cm,hora_dormiu,hora_acordou,monitor,obs");
        foreach (var r in registros)
        {
            string C(string? s) => (s ?? "").Replace(",", " ").Replace("\n", " ");
            sb.AppendLine(string.Join(",", r.Timestamp.ToString("O"), C(r.RegistradoPor), r.Tipo,
                r.Spo2?.ToString() ?? "", r.Fc?.ToString() ?? "", r.Estado ?? "", r.Esforco?.ToString() ?? "", r.Temp?.ToString() ?? "",
                r.Refeicao ?? "", r.Aceitacao ?? "", C(r.OQue), r.Subtipo ?? "",
                r.Peso?.ToString() ?? "", r.Altura?.ToString() ?? "", r.HoraDormiu ?? "", r.HoraAcordou ?? "", r.Monitor?.ToString() ?? "", C(r.Obs)));
        }
        return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", $"cuidados-leo-{ano}-{mes:00}.csv");
    }

    public async Task<IActionResult> Novo(string tipo = "vitais", string? taskId = null, string? refeicao = null)
    {
        var vm = new NovoRegistroViewModel
        {
            Tipo = tipo,
            TaskId = taskId,
            Refeicao = refeicao,
            RefeicoesDisponiveis = await _db.ConfigRefeicoes.Where(r => r.ConfiguracaoId == 1).OrderBy(r => r.Ordem).ToListAsync(),
            CuidadorasConhecidas = await _db.Cuidadoras.Select(c => c.Nome).OrderBy(n => n).ToListAsync(),
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Novo(NovoRegistroViewModel vm)
    {
        var agora = DateTime.Now;
        var porQuem = string.IsNullOrWhiteSpace(vm.RegistradoPor) ? null : vm.RegistradoPor.Trim();

        if (porQuem != null && !await _db.Cuidadoras.AnyAsync(c => c.Nome == porQuem))
            _db.Cuidadoras.Add(new Cuidadora { Nome = porQuem });

        var alertas = new List<string>();

        switch (vm.Tipo)
        {
            case TipoRegistro.Vitais:
                var rv = new Registro
                {
                    Tipo = TipoRegistro.Vitais, Timestamp = agora, RegistradoPor = porQuem, TaskId = vm.TaskId,
                    Spo2 = vm.Spo2, Fc = vm.Fc, Estado = vm.Estado, Esforco = vm.Esforco, Temp = vm.Temp, Obs = vm.Obs,
                };
                _db.Registros.Add(rv);
                var config = await _db.Configuracoes.FirstAsync(c => c.Id == 1);
                alertas = AlertaService.AvaliarVitais(rv, config);
                break;

            case TipoRegistro.Alimentacao:
                _db.Registros.Add(new Registro
                {
                    Tipo = TipoRegistro.Alimentacao, Timestamp = agora, RegistradoPor = porQuem, TaskId = vm.TaskId,
                    Refeicao = vm.Refeicao, Aceitacao = vm.Aceitacao, OQue = vm.OQue, Obs = vm.Obs,
                });
                break;

            case TipoRegistro.Sono:
                _db.Registros.Add(new Registro
                {
                    Tipo = TipoRegistro.Sono, Timestamp = agora, RegistradoPor = porQuem, TaskId = vm.TaskId,
                    Evento = vm.Modo,
                    HoraDormiu = vm.Modo == "soneca" || vm.Modo == "deitar" ? vm.HoraDormiu : null,
                    HoraAcordou = vm.Modo != "deitar" ? vm.HoraAcordou : null,
                    Monitor = vm.Modo == "deitar" ? vm.Monitor : null,
                    Obs = vm.Obs,
                });
                if (vm.Modo == "deitar" && vm.BombinhaPreSono)
                    _db.Registros.Add(new Registro { Tipo = TipoRegistro.Evento, Timestamp = agora, RegistradoPor = porQuem, Subtipo = "bombinha", Origem = "pre-sono" });
                break;

            case TipoRegistro.Evento:
                _db.Registros.Add(new Registro
                {
                    Tipo = TipoRegistro.Evento, Timestamp = agora, RegistradoPor = porQuem, TaskId = vm.TaskId,
                    Subtipo = vm.Subtipo, Obs = vm.Obs,
                });
                break;

            case TipoRegistro.Peso:
                _db.Registros.Add(new Registro
                {
                    Tipo = TipoRegistro.Peso, Timestamp = agora, RegistradoPor = porQuem,
                    Peso = vm.Peso, Altura = vm.Altura,
                });
                break;
        }

        await _db.SaveChangesAsync();

        TempData["Toast"] = alertas.Count > 0 ? string.Join(" | ", alertas) : "Salvo! Feito com amor é melhor que perfeito 💙";
        return RedirectToAction(nameof(Novo), new { tipo = vm.Tipo });
    }
}
