namespace CuidadosLeo.Models;

// Linha única (singleton) com o controle de lavagem do edredom.
public class Higiene
{
    public int Id { get; set; }
    public DateTime? EdredomUltimaLavagem { get; set; }
    public string? RegistradoPor { get; set; }
}
