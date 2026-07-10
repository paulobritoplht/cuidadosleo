namespace CuidadosLeo.ViewModels;

public class HigieneViewModel
{
    public DateTime? UltimaLavagem { get; set; }
    public int? DiasRestantes { get; set; }
    public bool Vencido { get; set; }
    public int IntervaloDias { get; set; }
    public List<(string Icone, string Titulo, string Texto)> Lembretes { get; set; } = new();
}
