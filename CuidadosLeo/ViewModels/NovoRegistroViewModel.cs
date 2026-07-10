using CuidadosLeo.Models;

namespace CuidadosLeo.ViewModels;

public class NovoRegistroViewModel
{
    public string Tipo { get; set; } = TipoRegistro.Vitais;
    public string? TaskId { get; set; }

    // vitais / temperatura
    public int? Spo2 { get; set; }
    public int? Fc { get; set; }
    public string Estado { get; set; } = "parado";
    public byte Esforco { get; set; }
    public decimal? Temp { get; set; }

    // alimentação
    public string? Refeicao { get; set; }
    public string Aceitacao { get; set; } = "tudo";
    public string? OQue { get; set; }

    // sono
    public string Modo { get; set; } = "deitar";
    public string? HoraDormiu { get; set; } = "19:00";
    public string? HoraAcordou { get; set; }
    public bool Monitor { get; set; } = true;
    public bool BombinhaPreSono { get; set; } = true;

    // evento
    public string Subtipo { get; set; } = "bombinha";

    // peso
    public decimal? Peso { get; set; }
    public decimal? Altura { get; set; }

    public string? Obs { get; set; }

    public List<ConfigRefeicao> RefeicoesDisponiveis { get; set; } = new();
    public string? RegistradoPor { get; set; }
    public List<string> CuidadorasConhecidas { get; set; } = new();
}
