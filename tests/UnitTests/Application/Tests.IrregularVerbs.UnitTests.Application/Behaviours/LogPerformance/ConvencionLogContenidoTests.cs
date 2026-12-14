using System.Reflection;
using System.Text.RegularExpressions;
using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Behaviours.LogPerformance;
using MediatR;

namespace Tests.IrregularVerbs.UnitTests.Application.Behaviours.LogPerformance
{
    /// <summary>
    /// Protege la convención del log de errores: un request que recibe una contraseña o un código de acceso lleva
    /// <see cref="LogPerformanceExcludeContent"/>, para que el cuerpo de la petición y el propio request no acaben en claro en
    /// <c>LogPerformance</c> cuando falla (<c>LogPerformance:Errors:SaveContent</c>).
    /// </summary>
    public class ConvencionLogContenidoTests
    {
        // Nombre de un miembro que guarda una credencial: contraseñas (también «Password» dentro de otro nombre), códigos de
        // verificación en dos pasos y de recuperación, y secretos.
        private static readonly Regex NombreSecreto = new("Password|Contrasena|TwoFactorCode|RecoveryCode|Secret", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static List<Type> Requests() => typeof(AuthorizationBehaviour<,>).Assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && !t.IsGenericTypeDefinition && typeof(IBaseRequest).IsAssignableFrom(t))
            .ToList();

        /// <summary>Miembros del request y, un nivel más, de los DTO que recibe (<c>Datos.Password</c>).</summary>
        private static IEnumerable<string> MiembrosConCredencial(Type request)
        {
            foreach (PropertyInfo propiedad in request.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (NombreSecreto.IsMatch(propiedad.Name))
                {
                    yield return propiedad.Name;
                }

                Type tipo = propiedad.PropertyType;
                if (tipo.Namespace?.StartsWith("IrregularVerbs.DTO", StringComparison.Ordinal) == true)
                {
                    foreach (PropertyInfo interna in tipo.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(p => NombreSecreto.IsMatch(p.Name)))
                    {
                        yield return $"{propiedad.Name}.{interna.Name}";
                    }
                }
            }
        }

        [Fact]
        public void Todo_request_con_una_credencial_excluye_su_contenido_del_log()
        {
            List<string> sinExcluir = Requests()
                .Where(t => MiembrosConCredencial(t).Any() && t.GetCustomAttribute<LogPerformanceExcludeContent>() == null)
                .Select(t => $"{t.Name} ({string.Join(", ", MiembrosConCredencial(t))})")
                .ToList();

            Assert.True(sinExcluir.Count == 0,
                "Requests con una contraseña o un código de acceso sin [LogPerformanceExcludeContent]: " + string.Join("; ", sinExcluir));
        }

        [Fact]
        public void Se_detectan_los_requests_con_credenciales_conocidos()
        {
            // Evita que el test pase sin comprobar nada si cambia la forma de detectarlos.
            List<string> conocidos = Requests().Where(t => MiembrosConCredencial(t).Any()).Select(t => t.Name).ToList();

            Assert.Contains("LoginCommand", conocidos);
            Assert.Contains("CrearUsuarioCommand", conocidos);
            Assert.Contains("FijarPasswordUsuarioCommand", conocidos);
            Assert.Contains("LoginWith2faCommand", conocidos);
        }
    }
}
