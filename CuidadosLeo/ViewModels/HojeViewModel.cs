using CuidadosLeo.Services;

namespace CuidadosLeo.ViewModels;

public class HojeViewModel
{
    public List<Tarefa> Agenda { get; set; } = new();
    public Tarefa? ProximaTarefa { get; set; }
    public int? EdredomDiasRestantes { get; set; }
    public bool EdredomVencido { get; set; }
    public string? PlantaoHoje { get; set; }
    public int TotalHoje { get; set; }
}
