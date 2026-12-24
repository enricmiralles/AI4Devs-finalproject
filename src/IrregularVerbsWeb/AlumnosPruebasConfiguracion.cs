using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using IrregularVerbs.Shared;

namespace IrregularVerbsWeb
{
    /// <summary>Alumno de pruebas de la configuración. <c>Email</c> llega recortado y en minúsculas.</summary>
    public sealed record AlumnoPrueba(string Email, string Password, string Nombre, string? Apellidos);

    /// <summary>
    /// Lee y valida la lista de alumnos del curso de pruebas, un JSON en <see cref="Clave"/>. La usan la comprobación de
    /// arranque y <see cref="CursoPruebasSeed"/>. La lista es sensible: los errores indican la posición del alumno y el
    /// dato, nunca su contenido.
    /// </summary>
    public static class AlumnosPruebasConfiguracion
    {
        public const string Clave = "Autenticacion:AlumnosPruebas";

        private const int LongitudMaxima = 200;

        /// <summary>Los alumnos de la lista o, si hay algo que corregir, los errores y ningún alumno.</summary>
        public static (IReadOnlyList<AlumnoPrueba> Alumnos, IReadOnlyList<string> Errores) Leer(IConfiguration configuration)
        {
            string? json = configuration[Clave];

            if (string.IsNullOrWhiteSpace(json))
            {
                return ([], [$"falta la clave de configuración '{Clave}'"]);
            }

            List<Entrada?>? entradas;

            try
            {
                entradas = JsonSerializer.Deserialize<List<Entrada?>>(json, JsonSerializerOptions.Web);
            }
            catch (JsonException)
            {
                // Sin el detalle de la excepción: podría citar parte de la lista.
                return ([], [$"'{Clave}' no es una lista JSON válida de alumnos"]);
            }

            if (entradas is null || entradas.Count == 0)
            {
                return ([], [$"'{Clave}' no tiene ningún alumno"]);
            }

            var alumnos = new List<AlumnoPrueba>();
            var errores = new List<string>();
            var correos = new HashSet<string>(StringComparer.Ordinal);
            string administrador = Correo(configuration["Autenticacion:UsuarioAdmin"]);

            for (int i = 0; i < entradas.Count; i++)
            {
                Entrada entrada = entradas[i] ?? new Entrada(null, null, null, null);
                string alumno = $"'{Clave}', alumno {i + 1}";

                Comprobar(nameof(Entrada.Email), entrada.Email, obligatorio: true);
                Comprobar(nameof(Entrada.Password), entrada.Password, obligatorio: true);
                Comprobar(nameof(Entrada.Nombre), entrada.Nombre, obligatorio: true);
                Comprobar(nameof(Entrada.Apellidos), entrada.Apellidos, obligatorio: false);

                string correo = Correo(entrada.Email);

                if (correo.Length > 0)
                {
                    // Lo mismo que exige Identity al crear la cuenta, para fallar aquí y no a mitad del arranque.
                    if (!new EmailAddressAttribute().IsValid(correo) || !NombreUsuario.CaracteresValidos(correo))
                    {
                        errores.Add($"{alumno}: '{nameof(Entrada.Email)}' no es un correo válido (sin acentos ni símbolos distintos de - . _ @ +)");
                    }

                    if (!correos.Add(correo))
                    {
                        errores.Add($"{alumno}: el usuario está repetido y tienen que ser distintos");
                    }

                    if (correo == administrador)
                    {
                        errores.Add($"{alumno}: el usuario es el de la cuenta administradora y tienen que ser distintos");
                    }
                }

                alumnos.Add(new AlumnoPrueba(correo, entrada.Password ?? string.Empty, entrada.Nombre?.Trim() ?? string.Empty,
                    string.IsNullOrWhiteSpace(entrada.Apellidos) ? null : entrada.Apellidos.Trim()));

                void Comprobar(string dato, string? valor, bool obligatorio)
                {
                    if (obligatorio && string.IsNullOrWhiteSpace(valor))
                    {
                        errores.Add($"{alumno}: falta '{dato}'");
                    }
                    else if (valor?.Trim().Length > LongitudMaxima)
                    {
                        errores.Add($"{alumno}: '{dato}' pasa de {LongitudMaxima} caracteres");
                    }
                }
            }

            return errores.Count > 0 ? ([], errores) : (alumnos, errores);
        }

        private static string Correo(string? valor) => valor?.Trim().ToLowerInvariant() ?? string.Empty;

        private sealed record Entrada(string? Email, string? Password, string? Nombre, string? Apellidos);
    }
}
