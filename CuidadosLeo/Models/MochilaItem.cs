namespace CuidadosLeo.Models;

public class MochilaItem
{
    public int Id { get; set; }

    // código estável do item padrão (ex.: "bico", "oximetro"); nulo para itens criados pela equipe
    public string? ItemCodigo { get; set; }

    public string Nome { get; set; } = "";
    public bool Obrigatorio { get; set; }
    public bool Checked { get; set; }
    public int Ordem { get; set; }

    public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;
    public string? AtualizadoPor { get; set; }
}
