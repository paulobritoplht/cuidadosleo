namespace CuidadosLeo.Models;

// Lembrete/nota personalizada criada pela equipe (além dos LEMBRETES_FIXOS do app original).
public class Nota
{
    public int Id { get; set; }
    public string Texto { get; set; } = "";
    public string? CriadoPor { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
