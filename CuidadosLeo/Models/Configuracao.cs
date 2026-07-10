namespace CuidadosLeo.Models;

// Linha única (singleton) com os parâmetros clínicos e de rotina do app.
public class Configuracao
{
    public int Id { get; set; }

    public int FcBombinha { get; set; } = 130;
    public int FcOxigenio { get; set; } = 140;
    public int Spo2Alvo { get; set; } = 92;

    public TimeSpan HoraDeitar { get; set; } = new(19, 0, 0);
    public int EdredomIntervaloDias { get; set; } = 15;
    public bool Notificacoes { get; set; } = true;

    public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;

    public List<ConfigVitaisHorario> VitaisHorarios { get; set; } = new();
    public List<ConfigTempHorario> TempHorarios { get; set; } = new();
    public List<ConfigRefeicao> Refeicoes { get; set; } = new();
}

public class ConfigVitaisHorario
{
    public int Id { get; set; }
    public int ConfiguracaoId { get; set; }
    public Configuracao? Configuracao { get; set; }
    public TimeSpan Horario { get; set; }
}

public class ConfigTempHorario
{
    public int Id { get; set; }
    public int ConfiguracaoId { get; set; }
    public Configuracao? Configuracao { get; set; }
    public TimeSpan Horario { get; set; }
}

public class ConfigRefeicao
{
    public int Id { get; set; }
    public int ConfiguracaoId { get; set; }
    public Configuracao? Configuracao { get; set; }

    // código estável usado para casar registros de alimentação (ex.: "cafe", "mamadeira")
    public string RefeicaoCodigo { get; set; } = "";
    public string Nome { get; set; } = "";
    public TimeSpan Hora { get; set; }
    public bool Obrigatoria { get; set; }
    public int Ordem { get; set; }
}
