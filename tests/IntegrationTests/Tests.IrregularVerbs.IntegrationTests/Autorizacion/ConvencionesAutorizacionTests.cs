using System.Reflection;
using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace Tests.IrregularVerbs.IntegrationTests.Autorizacion
{
    /// <summary>
    /// Convenciones de autorización comprobadas con la app real: toda política que nombra un <c>[AuthorizeActions]</c> está
    /// registrada, y ningún nombre de <c>Politicas</c> coincide con el de un rol (la política de un rol se llama como él).
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ConvencionesAutorizacionTests(IrregularVerbsWebFactory factory)
    {
        [Fact]
        public async Task Toda_politica_nombrada_en_un_AuthorizeActions_esta_registrada()
        {
            using var scope = factory.Services.CreateScope();
            var proveedor = scope.ServiceProvider.GetRequiredService<IAuthorizationPolicyProvider>();

            var politicas = typeof(AuthorizeActionsAttribute).Assembly.GetTypes()
                .SelectMany(t => t.GetCustomAttributes<AuthorizeActionsAttribute>().Select(a => (Tipo: t, a.Politica)))
                .ToList();

            Assert.NotEmpty(politicas);

            var sinRegistrar = new List<string>();

            foreach (var (tipo, politica) in politicas)
            {
                if (await proveedor.GetPolicyAsync(politica) is null)
                {
                    sinRegistrar.Add($"{tipo.FullName}: '{politica}'");
                }
            }

            Assert.True(sinRegistrar.Count == 0, "Políticas sin registrar en AddPoliticasPlataforma: " + string.Join(", ", sinRegistrar));
        }

        [Fact]
        public async Task Cada_rol_tiene_su_politica_registrada()
        {
            using var scope = factory.Services.CreateScope();
            var proveedor = scope.ServiceProvider.GetRequiredService<IAuthorizationPolicyProvider>();

            foreach (string rol in RolesPlataforma.Todos)
            {
                Assert.NotNull(await proveedor.GetPolicyAsync(rol));
            }
        }

        [Fact]
        public void Ningun_nombre_de_Politicas_coincide_con_un_rol()
        {
            var nombres = typeof(Politicas).GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
                .Where(f => f.IsLiteral && f.FieldType == typeof(string))
                .Select(f => (string)f.GetRawConstantValue()!)
                .ToList();

            Assert.Empty(nombres.Intersect(RolesPlataforma.Todos, StringComparer.OrdinalIgnoreCase));
        }
    }
}
