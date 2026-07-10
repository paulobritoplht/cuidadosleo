using CuidadosLeo.Data;
using CuidadosLeo.Models;
using CuidadosLeo.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CuidadosLeo.Controllers;

public class HigieneController : Controller
{
    private readonly AppDbContext _db;
    public HigieneController(AppDbContext db) => _db = db;

    public static readonly List<(string Icone, string Titulo, string Texto)> LembretesFixos = new()
    {
        ("🐶", "Alergia severa — atenção máxima", "O Leléo tem alergia severa a CACHORROS, ÁCAROS e MOFO. Antes de entrar em qualquer ambiente, verificar: sem cachorro, sem cheiro de mofo, sem poeira acumulada. Na dúvida, não entrar."),
        ("🏠", "Ambientes", "Manter os ambientes sempre arejados, sem mofo, sem cheiro forte e sem poeira. Observar cantos, cortinas, ar-condicionado e tapetes."),
        ("🛏️", "Edredom — lavar a cada 15 dias", "O edredom do Leléo deve ser lavado a cada 15 dias. Registre cada lavagem no botão abaixo para o app avisar quando vencer."),
        ("🛡️", "Capas anti-ácaro", "Colchões e travesseiros sempre com capa anti-ácaro. O carrinho de passeio também deve ser coberto com capa anti-ácaro."),
        ("🛁", "Banho", "Shampoo: usar uma quantidade pequena, somente no cabelo. Corpo: evitar sabão — aplicar apenas nas partes íntimas. Pele de bebê alérgico agradece 💙"),
    };

    public async Task<IActionResult> Index()
    {
        var higiene = await _db.Higienes.FirstOrDefaultAsync(h => h.Id == 1) ?? new Higiene { Id = 1 };
        var config = await _db.Configuracoes.FirstAsync(c => c.Id == 1);

        int? dias = null;
        if (higiene.EdredomUltimaLavagem != null)
            dias = config.EdredomIntervaloDias - (DateTime.Now.Date - higiene.EdredomUltimaLavagem.Value.Date).Days;

        var vm = new HigieneViewModel
        {
            UltimaLavagem = higiene.EdredomUltimaLavagem,
            DiasRestantes = dias,
            Vencido = dias is <= 0,
            IntervaloDias = config.EdredomIntervaloDias,
            Lembretes = LembretesFixos,
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarLavagem(string? por)
    {
        var higiene = await _db.Higienes.FirstOrDefaultAsync(h => h.Id == 1);
        if (higiene == null) { higiene = new Higiene { Id = 1 }; _db.Higienes.Add(higiene); }
        higiene.EdredomUltimaLavagem = DateTime.Now;
        higiene.RegistradoPor = por;
        await _db.SaveChangesAsync();
        TempData["Toast"] = "🛏️ Lavagem do edredom registrada!";
        return RedirectToAction(nameof(Index));
    }
}
