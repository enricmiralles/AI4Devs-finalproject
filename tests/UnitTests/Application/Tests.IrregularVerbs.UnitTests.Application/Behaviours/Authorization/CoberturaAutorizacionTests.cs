using System.Reflection;
using IrregularVerbs.Application.Behaviours.Authorization;
using MediatR;

namespace Tests.IrregularVerbs.UnitTests.Application.Behaviours.Authorization
{
    /// <summary>
    /// Protege la convención de autorización: todo request de <c>IrregularVerbs.Application</c> declara las reglas que exige
    /// (<see cref="AuthorizeActionsAttribute"/>) o, de forma explícita, que no exige ninguna
    /// (<see cref="RequiereSesionAttribute"/>, <see cref="RequiereUsuarioAttribute"/> o <see cref="SinReglasAccesoAttribute"/>).
    /// </summary>
    public class CoberturaAutorizacionTests
    {
        private static List<Type> Requests() => typeof(AuthorizationBehaviour<,>).Assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && !t.IsGenericTypeDefinition && typeof(IBaseRequest).IsAssignableFrom(t))
            .ToList();

        [Fact]
        public void Todo_request_declara_su_autorizacion()
        {
            List<Type> sinDeclarar = Requests()
                .Where(t => !t.GetCustomAttributes<AuthorizeActionsAttribute>().Any()
                    && t.GetCustomAttribute<RequiereSesionAttribute>() == null
                    && t.GetCustomAttribute<RequiereUsuarioAttribute>() == null
                    && t.GetCustomAttribute<SinReglasAccesoAttribute>() == null)
                .ToList();

            Assert.True(sinDeclarar.Count == 0,
                "Requests sin [AuthorizeActions], [RequiereSesion], [RequiereUsuario] ni [SinReglasAcceso]: " + string.Join(", ", sinDeclarar.Select(t => t.FullName)));
        }

        [Fact]
        public void SinReglasAcceso_no_se_combina_con_otras_marcas()
        {
            List<Type> mezclados = Requests()
                .Where(t => t.GetCustomAttribute<SinReglasAccesoAttribute>() != null
                    && (t.GetCustomAttributes<AuthorizeActionsAttribute>().Any() || t.GetCustomAttribute<RequiereSesionAttribute>() != null
                        || t.GetCustomAttribute<RequiereUsuarioAttribute>() != null))
                .ToList();

            Assert.True(mezclados.Count == 0,
                "Requests con [SinReglasAcceso] junto con otra marca: " + string.Join(", ", mezclados.Select(t => t.FullName)));
        }

        [Fact]
        public void Se_encuentran_requests()
        {
            // Evita que el test pase sin comprobar nada si cambia la forma de detectar los requests.
            Assert.True(Requests().Count > 40);
        }
    }
}
