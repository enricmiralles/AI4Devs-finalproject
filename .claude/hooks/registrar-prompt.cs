// Hook UserPromptSubmit de Claude Code: registra cada prompt del usuario en docs/registro-prompts.
// Un fichero .md por sesión, nombrado yyyyMMdd-<session_id> (fecha UTC de inicio de la sesión),
// con la lista de peticiones, su fecha y hora UTC, el modelo, el effort y el modo de permisos. Multiplataforma (.NET 10, file-based app).
// Modelo y effort: del transcript de la sesión (ver LeerTranscript).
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
    var modo = entrada.TryGetProperty("permission_mode", out var m) && m.ValueKind == JsonValueKind.String ? m.GetString() : null;
    var transcript = entrada.TryGetProperty("transcript_path", out var t) && t.ValueKind == JsonValueKind.String ? t.GetString() : null;
    // Modelo y effort son los últimos conocidos; la fuente indica de dónde salen (ver LeerTranscript).
    var (modelo, effort, fuente) = LeerTranscript(transcript);
    sb.Append($"_Modelo: {modelo ?? "desconocido"} · Effort: {effort ?? "desconocido"} · Fuente: {fuente} · Modo: {modo ?? "desconocido"}_\n\n");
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

// El JSON de UserPromptSubmit no trae ni el modelo ni el effort: se toman del transcript de la sesión (solo se lee
// su final), recorriéndolo en orden y quedándose con el último de estos eventos:
// - petición a la API (`api-request` del hilo principal): `params.model` y `params.output_config.effort`;
// - salida de /model (línea `user` con `rowSource = local`): "Set model to `Opus 5.5` ... with `high` effort".
//   Se escribe al ejecutar /model, antes del prompt siguiente, así que refleja el cambio sin esperar a otra petición.
//   El nombre visible se pasa a ID ("Opus 5.5" -> "claude-opus-5-5"); si no tiene esa forma, se registra tal cual.
// El texto de /model no es una API documentada: si cambia de formato deja de casar y se usa la última petición
// (con un prompt de retraso). Al ser por sesión, un /model en otra sesión no afecta. En el primer prompt de la
// sesión todavía no hay eventos y ambos salen null.
// La fuente se registra junto a los valores, porque son los últimos conocidos y no siempre los del prompt actual:
// - "/model": salen de la salida de /model, así que reflejan la selección actual;
// - "petición anterior": salen de la última petición a la API; un cambio hecho sin /model (p. ej. /effort o un
//   atajo) solo se verá a partir del prompt siguiente;
// - "sin datos": aún no hay ningún evento (primer prompt de la sesión o tras /clear); modelo y effort, "desconocido".
static (string? Modelo, string? Effort, string Fuente) LeerTranscript(string? transcript)
{
    string? modelo = null, effort = null;
    var fuente = "sin datos";
    try
    {
        if (string.IsNullOrEmpty(transcript) || !File.Exists(transcript)) return (null, null, fuente);
        using var fs = new FileStream(transcript, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        const int cola = 512 * 1024;
        fs.Seek(Math.Max(0, fs.Length - cola), SeekOrigin.Begin);
        using var lector = new StreamReader(fs, Encoding.UTF8);
        var patronModel = new Regex(@"^<local-command-stdout>Set model to `(?<modelo>[^`]+)`(?:.*?with `(?<effort>[^`]+)` effort)?");
        string? linea;
        while ((linea = lector.ReadLine()) != null)
        {
            try
            {
                using var doc = JsonDocument.Parse(linea);
                var e = doc.RootElement;
                var tipo = Texto(e, "type");
                if (tipo == "api-request")
                {
                    var origen = Texto(e, "querySource");
                    if (origen != "repl_main_thread" || !e.TryGetProperty("params", out var par)) continue;
                    modelo = Texto(par, "model");
                    fuente = "petición anterior";
                    effort = par.TryGetProperty("output_config", out var cfg) ? Texto(cfg, "effort") : null;
                }
                else if (tipo == "user" && Texto(e, "rowSource") == "local"
                         && e.TryGetProperty("message", out var msg) && Texto(msg, "content") is { } contenido
                         && patronModel.Match(contenido) is { Success: true } coincidencia)
                {
                    modelo = IdModelo(coincidencia.Groups["modelo"].Value);
                    fuente = "/model";
                    effort = coincidencia.Groups["effort"].Success ? coincidencia.Groups["effort"].Value : null;
                }
            }
            catch { /* primera línea cortada o línea no JSON */ }
        }
    }
    catch { /* se devuelve lo que se haya leído */ }
    return (Limpiar(modelo), Limpiar(effort), fuente);
}

// "Opus 5.5" -> "claude-opus-5-5"; cualquier otra forma se devuelve tal cual.
static string IdModelo(string nombre)
{
    var m = Regex.Match(nombre.Trim(), @"^(?<familia>[A-Za-z]+) (?<version>\d+(?:\.\d+)*)$");
    return m.Success ? $"claude-{m.Groups["familia"].Value.ToLowerInvariant()}-{m.Groups["version"].Value.Replace('.', '-')}" : nombre;
}

static string? Texto(JsonElement e, string nombre) =>
    e.ValueKind == JsonValueKind.Object && e.TryGetProperty(nombre, out var v) && v.ValueKind == JsonValueKind.String
    && v.GetString() is { Length: > 0 } s ? s : null;

// Solo caracteres seguros para la línea del registro (evita inyectar Markdown o saltos de línea).
static string? Limpiar(string? valor)
{
    if (string.IsNullOrWhiteSpace(valor)) return null;
    var limpio = Regex.Replace(valor, @"[^A-Za-z0-9._:\- \[\]]", "").Trim();
    return limpio.Length == 0 ? null : limpio;
}
