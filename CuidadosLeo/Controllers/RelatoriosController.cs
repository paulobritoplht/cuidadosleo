using CuidadosLeo.Data;
using CuidadosLeo.Models;
using CuidadosLeo.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CuidadosLeo.Controllers;

public class RelatoriosController : Controller
{
    private readonly AppDbContext _db;
    public RelatoriosController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(int dias = 7)
    {
        var config = await _db.Configuracoes.FirstAsync(c => c.Id == 1);
        var corte = DateTime.Now.AddDays(-dias);
        var regs = await _db.Registros.Where(r => r.Timestamp >= corte).OrderBy(r => r.Timestamp).ToListAsync();
        var pesosTodos = await _db.Registros.Where(r => r.Tipo == TipoRegistro.Peso).OrderBy(r => r.Timestamp).ToListAsync();

        var vm = new RelatorioViewModel { Dias = dias };

        var vitais = regs.Where(r => r.Tipo == TipoRegistro.Vitais).ToList();
        vm.Spo2 = vitais.Where(r => r.Spo2 != null).Select(r => new PontoSerie { X = r.Timestamp.ToString("dd/MM HH:mm"), Y = r.Spo2 }).ToList();
        vm.Fc = vitais.Where(r => r.Fc != null).Select(r => new PontoSerie { X = r.Timestamp.ToString("dd/MM HH:mm"), Y = r.Fc }).ToList();

        var porDia = regs.GroupBy(r => r.Timestamp.ToString("dd/MM")).OrderBy(g => DateTime.ParseExact(g.Key, "dd/MM", null));
        vm.DiasEventos = porDia.Select(g => g.Key).ToList();
        vm.BombinhaPorDia = porDia.Select(g => g.Count(r => r.Tipo == TipoRegistro.Evento && r.Subtipo == "bombinha")).ToList();
        vm.OxigenioPorDia = porDia.Select(g => g.Count(r => r.Tipo == TipoRegistro.Evento && r.Subtipo == "oxigenio")).ToList();

        vm.Peso = pesosTodos.Select(r => new PontoSerie { X = r.Timestamp.ToString("dd/MM"), Y = r.Peso }).ToList();

        var totRef = regs.Where(r => r.Tipo == TipoRegistro.Alimentacao).ToList();
        vm.PctAceitacao = totRef.Count > 0 ? (int)Math.Round(100.0 * totRef.Count(r => r.Aceitacao == "tudo" || r.Aceitacao == "maioria") / totRef.Count) : null;

        vm.NBombinha = regs.Count(r => r.Tipo == TipoRegistro.Evento && r.Subtipo == "bombinha");
        vm.NOxigenio = regs.Count(r => r.Tipo == TipoRegistro.Evento && r.Subtipo == "oxigenio");

        var fcParado = vitais.Where(r => r.Estado == "parado" && r.Fc != null).ToList();
        vm.FcMedia = fcParado.Count > 0 ? fcParado.Average(r => r.Fc!.Value) : null;
        vm.FcAcima = fcParado.Count(r => r.Fc >= config.FcBombinha);

        var spo2Vals = vitais.Where(r => r.Spo2 != null).ToList();
        vm.Spo2Media = spo2Vals.Count > 0 ? spo2Vals.Average(r => r.Spo2!.Value) : null;
        vm.Spo2Min = spo2Vals.Count > 0 ? spo2Vals.Min(r => r.Spo2!.Value) : null;

        var esf = vitais.Where(r => r.Esforco != null).ToList();
        vm.EsforcoMedio = esf.Count > 0 ? esf.Average(r => r.Esforco!.Value) : null;

        var pesosPeriodo = pesosTodos.Where(r => r.Timestamp >= corte).ToList();
        vm.DeltaPeso = pesosPeriodo.Count >= 2 ? pesosPeriodo.Last().Peso - pesosPeriodo.First().Peso : null;

        if (vm.Spo2Media != null)
            vm.Frases.Add($"SpO₂ média de {vm.Spo2Media:F0}% (mínima {vm.Spo2Min}%) em {spo2Vals.Count} medições{(vm.Spo2Media < config.Spo2Alvo ? " — abaixo do alvo, discutir com a equipe médica" : "")}.");
        if (vm.FcMedia != null)
            vm.Frases.Add($"FC média em repouso de {vm.FcMedia:F0} bpm em {fcParado.Count} medições, com {vm.FcAcima} leitura(s) acima do limite de {config.FcBombinha}.");
        vm.Frases.Add($"Foram {vm.NBombinha} bombinha(s) e {vm.NOxigenio} uso(s) de oxigênio no período{(vm.NOxigenio > 0 ? " — indicador de dias de maior esforço" : "")}.");
        if (vm.EsforcoMedio != null)
            vm.Frases.Add($"Esforço respiratório médio observado: {vm.EsforcoMedio:F1} (escala 0-3).");
        if (vm.PctAceitacao != null)
            vm.Frases.Add($"Aceitação alimentar de {vm.PctAceitacao}% nas {totRef.Count} refeições registradas{(vm.PctAceitacao < 60 ? " — atenção ao ganho de peso" : "")}.");
        if (vm.DeltaPeso != null)
            vm.Frases.Add($"Peso {(vm.DeltaPeso >= 0 ? "subiu" : "caiu")} {Math.Abs(vm.DeltaPeso.Value) * 1000:F0} g no período.");

        return View(vm);
    }
}
