namespace CuidadosLeo.ViewModels;

public class PontoSerie { public string X { get; set; } = ""; public decimal? Y { get; set; } }

public class RelatorioViewModel
{
    public int Dias { get; set; }
    public List<PontoSerie> Spo2 { get; set; } = new();
    public List<PontoSerie> Fc { get; set; } = new();
    public List<PontoSerie> Peso { get; set; } = new();
    public List<string> DiasEventos { get; set; } = new();
    public List<int> BombinhaPorDia { get; set; } = new();
    public List<int> OxigenioPorDia { get; set; } = new();

    public double? Spo2Media { get; set; }
    public int? Spo2Min { get; set; }
    public double? FcMedia { get; set; }
    public int FcAcima { get; set; }
    public int NBombinha { get; set; }
    public int NOxigenio { get; set; }
    public double? EsforcoMedio { get; set; }
    public int? PctAceitacao { get; set; }
    public decimal? DeltaPeso { get; set; }

    public List<string> Frases { get; set; } = new();
}
