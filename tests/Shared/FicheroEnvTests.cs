namespace Tests.IrregularVerbs
{
    /// <summary>
    /// Carga el fichero <c>.env.tests</c> de la raíz del repositorio (la carpeta de <c>IrregularVerbs.slnx</c>) en las
    /// variables de entorno del proceso de test. Lo comparten los tests de integración y los E2E (fichero enlazado desde
    /// ambos <c>.csproj</c>), y es el mismo fichero que recibe la app de <c>docker-compose.tests.yml</c>.
    /// <list type="bullet">
    /// <item>Formato de <c>docker compose</c>: <c>CLAVE=valor</c> por línea, sin comillas; las líneas vacías y las que empiezan
    /// por <c>#</c> se ignoran. Admite fin de línea CRLF (Windows) y LF.</item>
    /// <item>Una variable que ya existe en el entorno (CI, terminal, Visual Studio) tiene prioridad: no se sobrescribe.</item>
    /// <item>Si el fichero no existe no hace nada: los tests usan sus valores por defecto o las variables ya definidas.</item>
    /// </list>
    /// Se carga una sola vez por proceso.
    /// </summary>
    internal static class FicheroEnvTests
    {
        public const string NombreFichero = ".env.tests";

        private const string FicheroSolucion = "IrregularVerbs.slnx";

        private static readonly Lazy<string?> RutaCargada = new(CargarFichero, LazyThreadSafetyMode.ExecutionAndPublication);

        /// <summary>Carga el fichero si no se ha cargado ya. Devuelve su ruta, o <c>null</c> si no existe.</summary>
        public static string? Cargar() => RutaCargada.Value;

        private static string? CargarFichero()
        {
            var ruta = BuscarFichero();
            if (ruta is null)
                return null;

            foreach (var linea in File.ReadAllLines(ruta))
            {
                var texto = linea.Trim();
                if (texto.Length == 0 || texto.StartsWith('#'))
                    continue;

                var separador = texto.IndexOf('=');
                if (separador <= 0)
                    continue;

                var clave = texto[..separador].Trim();
                var valor = texto[(separador + 1)..].Trim();

                if (Environment.GetEnvironmentVariable(clave) is null)
                    Environment.SetEnvironmentVariable(clave, valor);
            }

            return ruta;
        }

        /// <summary>Sube desde la carpeta de salida del test (<c>bin/...</c>) hasta la raíz del repositorio.</summary>
        private static string? BuscarFichero()
        {
            for (var carpeta = new DirectoryInfo(AppContext.BaseDirectory); carpeta is not null; carpeta = carpeta.Parent)
            {
                if (File.Exists(Path.Combine(carpeta.FullName, FicheroSolucion)))
                {
                    var ruta = Path.Combine(carpeta.FullName, NombreFichero);
                    return File.Exists(ruta) ? ruta : null;
                }
            }

            return null;
        }
    }
}
