using System.ComponentModel.DataAnnotations;

namespace CuidadosLeo.Models;

public class Cuidadora
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Nome { get; set; } = "";

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
