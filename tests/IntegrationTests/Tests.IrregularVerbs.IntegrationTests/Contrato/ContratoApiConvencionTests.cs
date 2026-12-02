using System.Reflection;
using IrregularVerbs.DTO.Respuestas;
using IrregularVerbsWeb.Controllers;

namespace Tests.IrregularVerbs.IntegrationTests.Contrato
{
    /// <summary>
    /// Convención del contrato de la API (specs/contrato-api): toda acción de un <see cref="BaseAPIController"/> declara
    /// <c>Task&lt;RespuestaApi&gt;</c> o <c>Task&lt;RespuestaApi&lt;T&gt;&gt;</c>, salvo las marcadas con <see cref="SinContratoApiAttribute"/>.
    /// No lleva el trait <c>Integration</c> ni usa la factoría: no necesita Docker y corre con los unit tests.
    /// </summary>
    public class ContratoApiConvencionTests
    {
        [Fact]
        public void TodaAccionDeLaApiDevuelveElEnvoltorioOEstaExcluida()
        {
            var incumplen = typeof(BaseAPIController).Assembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(BaseAPIController)))
                .Where(t => t.GetCustomAttribute<SinContratoApiAttribute>() is null)
                .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                    .Where(m => m.GetCustomAttributes().Any(a => a is Microsoft.AspNetCore.Mvc.Routing.HttpMethodAttribute))
                    .Where(m => m.GetCustomAttribute<SinContratoApiAttribute>() is null)
                    .Where(m => !EsEnvoltorio(m.ReturnType))
                    .Select(m => $"{t.Name}.{m.Name} devuelve {m.ReturnType}"))
                .ToList();

            Assert.True(
                incumplen.Count == 0,
                "Toda acción de un BaseAPIController debe devolver Task<RespuestaApi> o Task<RespuestaApi<T>> (o marcarse con [SinContratoApi]): "
                + string.Join("; ", incumplen));
        }

        private static bool EsEnvoltorio(Type tipo)
        {
            if (!tipo.IsGenericType || tipo.GetGenericTypeDefinition() != typeof(Task<>))
            {
                return false;
            }

            var resultado = tipo.GetGenericArguments()[0];

            return resultado == typeof(RespuestaApi)
                || (resultado.IsGenericType && resultado.GetGenericTypeDefinition() == typeof(RespuestaApi<>));
        }
    }
}
