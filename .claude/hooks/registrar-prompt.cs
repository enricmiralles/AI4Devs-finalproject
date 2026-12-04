// Hook UserPromptSubmit de Claude Code: registra cada prompt del usuario en docs/registro-prompts.
// Un fichero .md por sesión, nombrado yyyyMMdd-<session_id> (fecha UTC de inicio de la sesión),
// con la lista de peticiones, su fecha y hora UTC, el modelo, el effort y el modo de permisos. Multiplataforma (.NET 10, file-based app).
// Modelo y effort: de los ajustes de Claude Code y, si no se resuelven, del transcript (ver LeerAjustes).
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
    // Primero los ajustes (reflejan la elección actual de /model); si no se resuelven, el transcript (última petición).
    var (modeloAjustes, effortAjustes) = LeerAjustes(raiz);
    var (modeloTranscript, effortTranscript) = LeerTranscript(transcript);
    var modelo = modeloAjustes ?? modeloTranscript;
    var effort = effortAjustes ?? effortTranscript;
    sb.Append($"_Modelo: {modelo ?? "desconocido"} · Effort: {effort ?? "desconocido"} · Modo: {modo ?? "desconocido"}_\n\n");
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

// El JSON de UserPromptSubmit no trae ni el modelo ni el effort: se toman del transcript (solo se lee su final).
// - modelo: `message.model` del último mensaje `assistant`.
// - effort: `params.output_config.effort` de la última línea `api-request` del hilo principal.
// Ambos son los de la última petición a la API, así que en el primer prompt de la sesión salen null y, tras un
// cambio con /model o /effort, el primer prompt aún muestra el valor anterior.
static (string? Modelo, string? Effort) LeerTranscript(string? transcript)
{
    string? modelo = null, effort = null;
    try
    {
        if (string.IsNullOrEmpty(transcript) || !File.Exists(transcript)) return (null, null);
        using var fs = new FileStream(transcript, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        const int cola = 512 * 1024;
        fs.Seek(Math.Max(0, fs.Length - cola), SeekOrigin.Begin);
        using var lector = new StreamReader(fs, Encoding.UTF8);
        string? linea;
        while ((linea = lector.ReadLine()) != null)
        {
            try
            {
                var e = JsonDocument.Parse(linea).RootElement;
                var tipo = e.TryGetProperty("type", out var t) && t.ValueKind == JsonValueKind.String ? t.GetString() : null;
                if (tipo == "assistant"
                    && e.TryGetProperty("message", out var msg) && msg.TryGetProperty("model", out var mod)
                    && mod.ValueKind == JsonValueKind.String && mod.GetString() is { Length: > 0 } valor && valor != "<synthetic>")
                    modelo = valor;
                else if (tipo == "api-request"
                    && (!e.TryGetProperty("querySource", out var origen) || origen.GetString() == "repl_main_thread")
                    && e.TryGetProperty("params", out var par) && par.TryGetProperty("output_config", out var cfg)
                    && cfg.TryGetProperty("effort", out var ef)
                    && ef.ValueKind == JsonValueKind.String && ef.GetString() is { Length: > 0 } nivel)
                    effort = nivel;
            }
            catch { /* primera línea cortada o línea no JSON */ }
        }
    }
    catch { /* se devuelve lo que se haya leído */ }
    return (modelo, effort);
}

// Modelo y effort actuales según los ajustes de Claude Code, que /model guarda en settings.json. No es una API
// documentada: ante cualquier formato inesperado devuelve null y se usa el transcript.
// - modelo: ANTHROPIC_MODEL o la clave "model" del primer fichero que la tenga (local del proyecto, proyecto, usuario).
//   Un alias ("opus", "sonnet[1m]") se traduce al ID completo buscando la única clave de "modelSettings" que lo contiene.
// - effort: "modelSettings.<id>.effortLevel" o, si no existe, "effortLevel" de primer nivel.
// No refleja un modelo forzado con `claude --model` ni un cambio que no se haya guardado en los ajustes.
static (string? Modelo, string? Effort) LeerAjustes(string raiz)
{
    try
    {
        var dirUsuario = Environment.GetEnvironmentVariable("CLAUDE_CONFIG_DIR");
        if (string.IsNullOrEmpty(dirUsuario))
            dirUsuario = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".claude");
        var ficheros = new[]
        {
            Path.Combine(raiz, ".claude", "settings.local.json"),
            Path.Combine(raiz, ".claude", "settings.json"),
            Path.Combine(dirUsuario, "settings.json"),
        };
        var ajustes = new List<JsonElement>();
        foreach (var f in ficheros)
        {
            try
            {
                if (!File.Exists(f)) continue;
                var opciones = new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };
                var raizJson = JsonDocument.Parse(File.ReadAllText(f), opciones).RootElement;
                if (raizJson.ValueKind == JsonValueKind.Object) ajustes.Add(raizJson);
            }
            catch { /* fichero ilegible: se ignora */ }
        }

        static string? Texto(JsonElement e, string nombre) =>
            e.TryGetProperty(nombre, out var v) && v.ValueKind == JsonValueKind.String && v.GetString() is { Length: > 0 } s ? s : null;

        var alias = Environment.GetEnvironmentVariable("ANTHROPIC_MODEL");
        if (string.IsNullOrWhiteSpace(alias)) alias = ajustes.Select(a => Texto(a, "model")).FirstOrDefault(v => v != null);
        if (string.IsNullOrWhiteSpace(alias)) return (null, null);
        alias = Regex.Replace(alias.Trim(), @"\[.*\]$", "");   // "sonnet[1m]" -> "sonnet"

        // Claves de modelSettings de todos los ficheros, para resolver el alias y leer el effort.
        var modelos = new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);
        foreach (var a in ajustes)
            if (a.TryGetProperty("modelSettings", out var ms) && ms.ValueKind == JsonValueKind.Object)
                foreach (var p in ms.EnumerateObject())
                    if (p.Value.ValueKind == JsonValueKind.Object) modelos.TryAdd(p.Name, p.Value);

        string? id;
        if (alias.StartsWith("claude-", StringComparison.OrdinalIgnoreCase)) id = alias;
        else
        {
            var candidatos = modelos.Keys.Where(k => k.Contains($"-{alias}-", StringComparison.OrdinalIgnoreCase)).ToList();
            id = candidatos.Count == 1 ? candidatos[0] : null;   // alias desconocido o ambiguo: no se adivina
        }
        if (id == null) return (null, null);

        var effort = modelos.TryGetValue(id, out var cfg) ? Texto(cfg, "effortLevel") : null;
        effort ??= ajustes.Select(a => Texto(a, "effortLevel")).FirstOrDefault(v => v != null);
        return (id, effort);
    }
    catch { return (null, null); }
}
