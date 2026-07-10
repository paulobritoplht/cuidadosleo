using CuidadosLeo.Models;

namespace CuidadosLeo.ViewModels;

public class PlantaoViewModel
{
    public List<Cuidadora> Equipe { get; set; } = new();
    public List<Plantao> Plantoes { get; set; } = new();
    public DateOnly Hoje { get; set; }
}
