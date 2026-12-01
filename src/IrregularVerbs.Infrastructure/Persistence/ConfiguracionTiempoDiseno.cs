namespace IrregularVerbs.Infrastructure.Persistence
{
    using System.IO;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Configuración que usan en tiempo de diseño las fábricas de <c>dotnet ef</c> (ejecutar desde <c>src/</c>): la misma
    /// que la app en desarrollo, es decir, <c>appsettings.json</c> más los User Secrets del proyecto web (donde están
    /// las cadenas de conexión) y las variables de entorno.
    /// </summary>
    internal static class ConfiguracionTiempoDiseno
    {
        /// <summary>Mismo valor que <c>UserSecretsId</c> de <c>IrregularVerbsWeb.csproj</c>.</summary>
        private const string UserSecretsId = "aspnet-IrregularVerbsWeb-e4cce4af-0552-4709-bcee-81380fe57054";

        public static IConfiguration Cargar()
        {
            return new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../IrregularVerbsWeb"))
                .AddJsonFile("appsettings.json")
                .AddUserSecrets(UserSecretsId)
                .AddEnvironmentVariables()
                .Build();
        }
    }
}
