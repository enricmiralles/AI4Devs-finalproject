// Hook UserPromptSubmit de Claude Code: registra cada prompt del usuario en docs/registro-prompts.
// Un fichero .md por sesión, nombrado yyyyMMdd-<session_id> (fecha UTC de inicio de la sesión),
// con la lista de peticiones, su fecha y hora UTC, el modelo, el effort y el modo de permisos. Multiplataforma (.NET 10, file-based app).
// Nunca falla: cualquier error termina con código 0 y sin salida, para no bloquear ni ensuciar el prompt.
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

try
{
    var entrada = JsonDocument.Parse(Console.In.ReadToEnd()).RootElement;
    var prompt = entrada.TryGetProperty("prompt", out var p) ? p.GetString() : null;
    var sesion = entrada.TryGetProperty("session_id", out var s) ? s.GetString() : null;
    if (string.IsNullOrWhiteSpace(prompt) || string.IsNullOrWhiteSpace(sesion)) return;

    sesion = Regex.Replace(sesion, @"[^A-Za-z0-9_-]", "_");
    var raiz = Environment.GetEnvironmentVariable("CLAUDE_PROJECT_DIR");
    if (string.IsNullOrEmpty(raiz) && entrada.TryGetProperty("cwd", out var c)) raiz = c.GetString();
    if (string.IsNullOrEmpty(raiz)) raiz = Directory.GetCurrentDirectory();

    var carpeta = Path.Combine(raiz, "docs", "registro-prompts");
    Directory.CreateDirectory(carpeta);

    var ahora = DateTime.UtcNow;
    // Si la sesión ya tiene fichero (de cualquier día), se sigue usando: el nombre es el de su inicio.
    var fichero = Directory.GetFiles(carpeta, $"*-{sesion}.md").FirstOrDefault()
                  ?? Path.Combine(carpeta, $"{ahora:yyyyMMdd}-{sesion}.md");

    var sb = new StringBuilder();
    if (!File.Exists(fichero))
        sb.Append($"# Prompts de la sesión {sesion}\n\n");
    sb.Append($"## {ahora:yyyy-MM-dd HH:mm:ss} UTC\n\n");
    var modo = entrada.TryGetProperty("permission_mode", out var m) ? m.GetString() : null;
    var transcript = entrada.TryGetProperty("transcript_path", out var t) ? t.GetString() : null;
    // El effort se toma de la entrada si la trae (cadena u objeto con "level") y, si no, de la variable CLAUDE_EFFORT.
    string? effort = null;
    if (entrada.TryGetProperty("effort", out var ef))
        effort = ef.ValueKind == JsonValueKind.Object && ef.TryGetProperty("level", out var nivel) ? nivel.GetString() : ef.GetString();
    effort ??= Environment.GetEnvironmentVariable("CLAUDE_EFFORT");
    if (string.IsNullOrWhiteSpace(effort)) effort = null;
    sb.Append($"_Modelo: {ObtenerModelo(transcript) ?? "desconocido"} · Effort: {effort ?? "desconocido"} · Modo: {modo ?? "desconocido"}_\n\n");
    // Cita en bloque para conservar saltos de línea sin romper el Markdown.
    foreach (var linea in prompt.Replace("\r\n", "\n").Replace('\r', '\n').TrimEnd().Split('\n'))
        sb.Append(linea.Length == 0 ? ">\n" : $"> {linea}\n");
    sb.Append('\n');

    File.AppendAllText(fichero, sb.ToString(), new UTF8Encoding(false));
}
catch
{
    // Silencioso a propósito.
}

// El JSON de UserPromptSubmit no trae el modelo: se toma del último mensaje del asistente del transcript
// (solo se lee el final del fichero). Sin respuestas previas (primer prompt) o ante cualquier error, devuelve null.
// Tras un cambio con /model, el primer prompt aún muestra el modelo anterior.
static string? ObtenerModelo(string? transcript)
{
    try
    {
        if (string.IsNullOrEmpty(transcript) || !File.Exists(transcript)) return null;
        using var fs = new FileStream(transcript, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        const int cola = 512 * 1024;
        fs.Seek(Math.Max(0, fs.Length - cola), SeekOrigin.Begin);
        using var lector = new StreamReader(fs, Encoding.UTF8);
        string? modelo = null;
        string? linea;
        while ((linea = lector.ReadLine()) != null)
        {
            try
            {
                var e = JsonDocument.Parse(linea).RootElement;
                if (e.TryGetProperty("type", out var tipo) && tipo.GetString() == "assistant"
                    && e.TryGetProperty("message", out var msg) && msg.TryGetProperty("model", out var mod)
                    && mod.GetString() is { Length: > 0 } valor && valor != "<synthetic>")
                    modelo = valor;
            }
            catch { /* primera línea cortada o línea no JSON */ }
        }
        return modelo;
    }
    catch { return null; }
}
