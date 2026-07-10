using CuidadosLeo.Models;

namespace CuidadosLeo.Services;

public class Tarefa
{
    public string Id { get; set; } = "";
    public TimeSpan Hora { get; set; }
    public string Tipo { get; set; } = "";
    public string? RefeicaoCodigo { get; set; }
    public string Nome { get; set; } = "";
    public string Detalhe { get; set; } = "";
    public string Icone { get; set; } = "";
    public bool Feita { get; set; }
    public bool Atrasada { get; set; }
}

// Monta a agenda do dia a partir da Configuracao e confere quais tarefas
// já foram cumpridas com base nos registros de hoje. Espelha a lógica de
// tarefasHoje/tarefaFeita do app original (cuidados-leo-v2.tsx linhas 353-386).
public static class TarefasService
{
    public static List<Tarefa> MontarAgenda(Configuracao config)
    {
        var t = new List<Tarefa>();

        foreach (var h in config.VitaisHorarios.OrderBy(x => x.Horario))
            t.Add(new Tarefa { Id = $"vitais-{h.Horario:hh\\:mm}", Hora = h.Horario, Tipo = TipoRegistro.Vitais, Nome = "Oxigenação + batimentos", Detalhe = "Leléo parado na medição", Icone = "🫁" });

        foreach (var h in config.TempHorarios.OrderBy(x => x.Horario))
            t.Add(new Tarefa { Id = $"temp-{h.Horario:hh\\:mm}", Hora = h.Horario, Tipo = TipoRegistro.Temperatura, Nome = "Temperatura", Detalhe = "", Icone = "🌡️" });

        foreach (var r in config.Refeicoes.OrderBy(x => x.Ordem))
            t.Add(new Tarefa { Id = $"alim-{r.RefeicaoCodigo}", Hora = r.Hora, Tipo = TipoRegistro.Alimentacao, RefeicaoCodigo = r.RefeicaoCodigo, Nome = r.Nome, Detalhe = r.Obrigatoria ? "Obrigatória" : "", Icone = "🍽️" });

        t.Add(new Tarefa { Id = "bombinha-noite", Hora = config.HoraDeitar, Tipo = "evento", Nome = "Bombinha antes de dormir", Detalhe = "", Icone = "💨" });
        t.Add(new Tarefa { Id = "monitor-noite", Hora = config.HoraDeitar, Tipo = "sono", Nome = "Deitar + ligar monitor contínuo", Detalhe = "Monitor a noite toda", Icone = "🌙" });

        return t.OrderBy(x => x.Hora).ToList();
    }

    public static bool TarefaFeita(Tarefa tarefa, List<Registro> registrosHoje)
    {
        if (registrosHoje.Any(r => r.TaskId == tarefa.Id)) return true;

        var alvo = tarefa.Hora;
        return registrosHoje.Any(r =>
        {
            var diff = Math.Abs((r.Timestamp.TimeOfDay - alvo).TotalMinutes);
            if (diff > 90) return false;
            if (tarefa.Tipo == TipoRegistro.Vitais) return r.Tipo == TipoRegistro.Vitais;
            if (tarefa.Tipo == TipoRegistro.Temperatura) return (r.Tipo == TipoRegistro.Vitais && r.Temp != null) || r.Tipo == TipoRegistro.Temperatura;
            if (tarefa.Tipo == TipoRegistro.Alimentacao) return r.Tipo == TipoRegistro.Alimentacao && r.Refeicao == tarefa.RefeicaoCodigo;
            if (tarefa.Id == "bombinha-noite") return r.Tipo == TipoRegistro.Evento && r.Subtipo == "bombinha";
            if (tarefa.Id == "monitor-noite") return r.Tipo == TipoRegistro.Sono && r.Monitor == true;
            return false;
        });
    }
}
