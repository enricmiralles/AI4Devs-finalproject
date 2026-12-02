namespace Tests.IrregularVerbs.E2E
{
    /// <summary>
    /// Cuenta administradora inicial de la app en marcha, sin valores por defecto. Sale de <c>E2E_ADMIN_EMAIL</c>/
    /// <c>E2E_ADMIN_PASSWORD</c> o, si no están, de <c>Autenticacion__UsuarioAdmin</c>/<c>Autenticacion__PasswordUsuarioAdmin</c>:
    /// las mismas variables de <c>.env.tests</c> con las que <c>docker-compose.tests.yml</c> crea esa cuenta.
    /// </summary>
    internal static class CuentaAdministradora
    {
        public static string Email => Leer("E2E_ADMIN_EMAIL", "Autenticacion__UsuarioAdmin");

        public static string Password => Leer("E2E_ADMIN_PASSWORD", "Autenticacion__PasswordUsuarioAdmin");

        private static string Leer(string variable, string variableApp)
        {
            FicheroEnvTests.Cargar();

            foreach (var nombre in new[] { variable, variableApp })
            {
                var valor = Environment.GetEnvironmentVariable(nombre);
                if (!string.IsNullOrWhiteSpace(valor))
                    return valor;
            }

            throw new InvalidOperationException(
                $"Falta la variable {variable} (o {variableApp}) en el entorno o en {FicheroEnvTests.NombreFichero}: debe coincidir " +
                "con la cuenta administradora inicial de la app (ver \"Tests E2E\" en docs/dev-standards/tests.md).");
        }
    }
}
