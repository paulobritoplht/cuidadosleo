namespace CuidadosLeo.Models;

// Quem está de plantão em um determinado dia. Um registro por data.
public class Plantao
{
    public int Id { get; set; }
    public DateOnly Data { get; set; }
    public string CuidadoraNome { get; set; } = "";
}
