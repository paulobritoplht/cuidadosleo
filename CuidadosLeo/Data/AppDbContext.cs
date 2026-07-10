using CuidadosLeo.Models;
using Microsoft.EntityFrameworkCore;

namespace CuidadosLeo.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Cuidadora> Cuidadoras => Set<Cuidadora>();
    public DbSet<Configuracao> Configuracoes => Set<Configuracao>();
    public DbSet<ConfigVitaisHorario> ConfigVitaisHorarios => Set<ConfigVitaisHorario>();
    public DbSet<ConfigTempHorario> ConfigTempHorarios => Set<ConfigTempHorario>();
    public DbSet<ConfigRefeicao> ConfigRefeicoes => Set<ConfigRefeicao>();
    public DbSet<MochilaItem> MochilaItens => Set<MochilaItem>();
    public DbSet<Higiene> Higienes => Set<Higiene>();
    public DbSet<Nota> Notas => Set<Nota>();
    public DbSet<Plantao> Plantoes => Set<Plantao>();
    public DbSet<Registro> Registros => Set<Registro>();

    private static readonly DateTime Seed = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    protected override void OnModelCreating(ModelBuilder b)
    {
        // ---- Cuidadora ----
        b.Entity<Cuidadora>().HasIndex(c => c.Nome).IsUnique();

        // ---- Configuracao (singleton, Id = 1) ----
        b.Entity<Configuracao>().HasData(new Configuracao
        {
            Id = 1,
            FcBombinha = 130,
            FcOxigenio = 140,
            Spo2Alvo = 92,
            HoraDeitar = new TimeSpan(19, 0, 0),
            EdredomIntervaloDias = 15,
            Notificacoes = true,
            AtualizadoEm = Seed,
        });

        b.Entity<ConfigVitaisHorario>().HasData(
            new ConfigVitaisHorario { Id = 1, ConfiguracaoId = 1, Horario = new TimeSpan(7, 0, 0) },
            new ConfigVitaisHorario { Id = 2, ConfiguracaoId = 1, Horario = new TimeSpan(10, 0, 0) },
            new ConfigVitaisHorario { Id = 3, ConfiguracaoId = 1, Horario = new TimeSpan(13, 0, 0) },
            new ConfigVitaisHorario { Id = 4, ConfiguracaoId = 1, Horario = new TimeSpan(16, 0, 0) },
            new ConfigVitaisHorario { Id = 5, ConfiguracaoId = 1, Horario = new TimeSpan(19, 0, 0) }
        );

        b.Entity<ConfigTempHorario>().HasData(
            new ConfigTempHorario { Id = 1, ConfiguracaoId = 1, Horario = new TimeSpan(8, 0, 0) },
            new ConfigTempHorario { Id = 2, ConfiguracaoId = 1, Horario = new TimeSpan(15, 0, 0) }
        );

        b.Entity<ConfigRefeicao>().HasData(
            new ConfigRefeicao { Id = 1, ConfiguracaoId = 1, RefeicaoCodigo = "cafe", Nome = "Café da manhã", Hora = new TimeSpan(7, 30, 0), Obrigatoria = true, Ordem = 1 },
            new ConfigRefeicao { Id = 2, ConfiguracaoId = 1, RefeicaoCodigo = "r1030", Nome = "Refeição das 10:30", Hora = new TimeSpan(10, 30, 0), Obrigatoria = true, Ordem = 2 },
            new ConfigRefeicao { Id = 3, ConfiguracaoId = 1, RefeicaoCodigo = "possoneca", Nome = "Refeição pós-soneca", Hora = new TimeSpan(16, 0, 0), Obrigatoria = true, Ordem = 3 },
            new ConfigRefeicao { Id = 4, ConfiguracaoId = 1, RefeicaoCodigo = "r1800", Nome = "Refeição das 18:00", Hora = new TimeSpan(18, 0, 0), Obrigatoria = true, Ordem = 4 },
            new ConfigRefeicao { Id = 5, ConfiguracaoId = 1, RefeicaoCodigo = "mamadeira", Nome = "Mamadeira (suco ou leite reduzida)", Hora = new TimeSpan(18, 40, 0), Obrigatoria = true, Ordem = 5 }
        );

        b.Entity<Configuracao>()
            .HasMany(c => c.VitaisHorarios).WithOne(v => v.Configuracao!).HasForeignKey(v => v.ConfiguracaoId);
        b.Entity<Configuracao>()
            .HasMany(c => c.TempHorarios).WithOne(v => v.Configuracao!).HasForeignKey(v => v.ConfiguracaoId);
        b.Entity<Configuracao>()
            .HasMany(c => c.Refeicoes).WithOne(v => v.Configuracao!).HasForeignKey(v => v.ConfiguracaoId);

        // ---- Mochila (itens padrão, MOCHILA_PADRAO) ----
        b.Entity<MochilaItem>().HasIndex(m => m.ItemCodigo).IsUnique().HasFilter("[ItemCodigo] IS NOT NULL");
        b.Entity<MochilaItem>().HasData(
            new MochilaItem { Id = 1, ItemCodigo = "bico", Nome = "Bico", Obrigatorio = true, Checked = false, Ordem = 1, AtualizadoEm = Seed },
            new MochilaItem { Id = 2, ItemCodigo = "mam1", Nome = "Mamadeira com água (1)", Obrigatorio = true, Checked = false, Ordem = 2, AtualizadoEm = Seed },
            new MochilaItem { Id = 3, ItemCodigo = "mam2", Nome = "Mamadeira com água (2)", Obrigatorio = false, Checked = false, Ordem = 3, AtualizadoEm = Seed },
            new MochilaItem { Id = 4, ItemCodigo = "fruta", Nome = "🍌 Banana, 🍎 maçã ou um lanche", Obrigatorio = true, Checked = false, Ordem = 4, AtualizadoEm = Seed },
            new MochilaItem { Id = 5, ItemCodigo = "casaco", Nome = "Casaco bom", Obrigatorio = true, Checked = false, Ordem = 5, AtualizadoEm = Seed },
            new MochilaItem { Id = 6, ItemCodigo = "bombinhas", Nome = "Bombinhas + espaçador", Obrigatorio = true, Checked = false, Ordem = 6, AtualizadoEm = Seed },
            new MochilaItem { Id = 7, ItemCodigo = "capacarrinho", Nome = "Capa anti-ácaro do carrinho", Obrigatorio = true, Checked = false, Ordem = 7, AtualizadoEm = Seed },
            new MochilaItem { Id = 8, ItemCodigo = "oximetro", Nome = "Oxímetro portátil", Obrigatorio = true, Checked = false, Ordem = 8, AtualizadoEm = Seed },
            new MochilaItem { Id = 9, ItemCodigo = "cartao", Nome = "Cartão de emergência (diagnóstico + contatos + hospital)", Obrigatorio = true, Checked = false, Ordem = 9, AtualizadoEm = Seed },
            new MochilaItem { Id = 10, ItemCodigo = "medicacoes", Nome = "Medicações de uso contínuo", Obrigatorio = false, Checked = false, Ordem = 10, AtualizadoEm = Seed },
            new MochilaItem { Id = 11, ItemCodigo = "troca", Nome = "Troca de roupa", Obrigatorio = false, Checked = false, Ordem = 11, AtualizadoEm = Seed },
            new MochilaItem { Id = 12, ItemCodigo = "lencos", Nome = "Lenços umedecidos", Obrigatorio = false, Checked = false, Ordem = 12, AtualizadoEm = Seed }
        );

        // ---- Higiene (singleton, Id = 1) ----
        b.Entity<Higiene>().HasData(new Higiene { Id = 1, EdredomUltimaLavagem = null });

        // ---- Plantao: um registro por data ----
        b.Entity<Plantao>().HasIndex(p => p.Data).IsUnique();

        // ---- Registro: índices para as consultas mais comuns do app ----
        b.Entity<Registro>().HasIndex(r => r.Timestamp);
        b.Entity<Registro>().HasIndex(r => new { r.Tipo, r.Timestamp });
    }
}
