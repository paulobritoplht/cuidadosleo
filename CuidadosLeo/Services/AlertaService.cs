using CuidadosLeo.Models;

namespace CuidadosLeo.Services;

// Regras clínicas de alerta ao salvar um registro de vitais.
// Espelha avaliarVitais() do app original (cuidados-leo-v2.tsx linhas 428-439).
public static class AlertaService
{
    public static List<string> AvaliarVitais(Registro r, Configuracao config)
    {
        var msgs = new List<string>();

        if (r.Estado == "parado" && r.Fc >= config.FcOxigenio)
            msgs.Add($"⚠️ FC {r.Fc} parado — colocar no oxigênio. Batimentos ≥ {config.FcOxigenio} com o Leléo parado: colocar no oxigênio para reduzir o esforço e medir de novo em alguns minutos.");
        else if (r.Estado == "parado" && r.Fc >= config.FcBombinha)
            msgs.Add($"⚠️ FC {r.Fc} parado — fazer a bombinha. Batimentos ≥ {config.FcBombinha} com o Leléo parado: fazer a bombinha e reavaliar.");

        if (r.Spo2 != null && r.Spo2 < config.Spo2Alvo)
            msgs.Add($"⚠️ SpO₂ {r.Spo2}% abaixo do alvo ({config.Spo2Alvo}%). Seguir a orientação da equipe médica para saturação baixa e reavaliar em seguida.");

        if (r.Temp != null && r.Temp >= 37.8m)
            msgs.Add($"⚠️ Temperatura {r.Temp}°C — possível febre. Avisar os responsáveis e seguir a orientação médica.");

        return msgs;
    }
}
