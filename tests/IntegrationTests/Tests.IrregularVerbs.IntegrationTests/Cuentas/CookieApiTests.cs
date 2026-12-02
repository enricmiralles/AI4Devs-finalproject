using System.Net;
using Tests.IrregularVerbs.IntegrationTests.Support;

namespace Tests.IrregularVerbs.IntegrationTests.Cuentas
{
    /// <summary>La cookie de Identity no redirige las peticiones a /api/*, pero sí las del resto de rutas.</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class CookieApiTests(IrregularVerbsWebFactory factory)
    {
        [Theory]
        [InlineData("/api/mi-cuenta")]
        [InlineData("/api/usuarios")]
        public async Task Una_peticion_a_la_API_sin_sesion_responde_401_sin_cabecera_Location(string ruta)
        {
            using var cliente = factory.CrearCliente();

            var respuesta = await cliente.GetAsync(ruta);

            Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
            Assert.Null(respuesta.Headers.Location);
        }

        [Fact]
        public async Task Una_peticion_a_la_API_sin_permiso_responde_403_sin_cabecera_Location()
        {
            string email = TestApp.EmailUnico("sinrol");
            await factory.CrearCuentaAsync(email);
            using var cliente = await factory.IniciarSesionAsync(email);

            var respuesta = await cliente.GetAsync("/api/usuarios");

            Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
            Assert.Null(respuesta.Headers.Location);
        }

        [Fact]
        public async Task Las_paginas_de_cuenta_sin_sesion_siguen_redirigiendo_al_login()
        {
            using var cliente = factory.CrearCliente();

            var respuesta = await cliente.GetAsync("/Account/Manage");

            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
            Assert.Contains("/Account/Login", respuesta.Headers.Location?.OriginalString);
        }
    }
}
