using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CuidadosLeo.Models;

public static class TipoRegistro
{
    public const string Vitais = "vitais";
    public const string Temperatura = "temperatura";
    public const string Alimentacao = "alimentacao";
    public const string Sono = "sono";
    public const string Evento = "evento";
    public const string Peso = "peso";
}

// Tabela única "larga" que guarda todos os tipos de registro (vitais, alimentação,
// sono, eventos e peso), espelhando o formato plano que o app original já usava
// (mesmas colunas do export CSV). Cada linha só preenche os campos do seu tipo.
public class Registro
{
    public long Id { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? RegistradoPor { get; set; }

    [Required, MaxLength(20)]
    public string Tipo { get; set; } = "";

    // id da tarefa da agenda do dia que este registro concluiu (ex.: "vitais-07:00")
    public string? TaskId { get; set; }

    // ---- vitais / temperatura ----
    public int? Spo2 { get; set; }
    public int? Fc { get; set; }
    public string? Estado { get; set; }   // "parado" | "choro" | "atividade" ...
    public byte? Esforco { get; set; }    // 0-3

    [Column(TypeName = "decimal(4,1)")]
    public decimal? Temp { get; set; }

    // ---- alimentação ----
    public string? Refeicao { get; set; }     // código da refeição (ConfigRefeicao.RefeicaoCodigo)
    public string? Aceitacao { get; set; }    // "tudo" | "maioria" | "pouco" | "recusou"
    public string? OQue { get; set; }

    // ---- sono ----
    public string? Evento { get; set; }       // "deitar" | "soneca" | "acordou"
    public string? HoraDormiu { get; set; }
    public string? HoraAcordou { get; set; }
    public bool? Monitor { get; set; }

    // ---- evento (bombinha / oxigênio / medicação / intercorrência) ----
    public string? Subtipo { get; set; }
    public string? Origem { get; set; }       // "alerta" | "pre-sono" | null

    // ---- peso ----
    [Column(TypeName = "decimal(5,2)")]
    public decimal? Peso { get; set; }
    [Column(TypeName = "decimal(5,1)")]
    public decimal? Altura { get; set; }

    public string? Obs { get; set; }
}
