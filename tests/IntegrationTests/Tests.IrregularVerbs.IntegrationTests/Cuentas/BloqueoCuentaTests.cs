using System.Net;
using Tests.IrregularVerbs.IntegrationTests.Support;

namespace Tests.IrregularVerbs.IntegrationTests.Cuentas
{
    /// <summary>E1.40: los intentos fallidos seguidos bloquean temporalmente la cuenta (Autenticacion:Bloqueo, 5 por defecto).</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class BloqueoCuentaTests(IrregularVerbsWebFactory factory)
    {
        private const int IntentosMaximos = 5;

        [Fact]
        public async Task Al_superar_los_intentos_fallidos_lleva_a_cuenta_bloqueada_y_ni_la_contrasena_correcta_entra()
        {
            string email = TestApp.EmailUnico("bloqueo");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();

            for (int intento = 1; intento < IntentosMaximos; intento++)
            {
                var fallido = await IniciarSesionAsync(cliente, email, "incorrecta");
                Assert.Equal(HttpStatusCode.OK, fallido.StatusCode);
            }

            // RN6 de E01-HU01: con la contraseña incorrecta siempre el acceso no válido, también en el intento que activa el
            // bloqueo; el bloqueo solo se muestra con la contraseña correcta.
            var ultimo = await IniciarSesionAsync(cliente, email, "incorrecta");
            Assert.Equal(HttpStatusCode.OK, ultimo.StatusCode);

            var correcta = await IniciarSesionAsync(cliente, email, TestApp.PasswordPorDefecto);
            Assert.Contains("Account/Lockout", correcta.Headers.Location?.OriginalString);
        }

        [Fact]
        public async Task Un_inicio_de_sesion_correcto_reinicia_el_recuento_de_intentos()
        {
            string email = TestApp.EmailUnico("recuento");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();

            for (int intento = 1; intento < IntentosMaximos; intento++)
            {
                await IniciarSesionAsync(cliente, email, "incorrecta");
            }

            Assert.True(await cliente.IntentarIniciarSesionAsync(email));

            using var otroCliente = factory.CrearCliente();
            var fallido = await IniciarSesionAsync(otroCliente, email, "incorrecta");
            Assert.Equal(HttpStatusCode.OK, fallido.StatusCode);
        }

        private static Task<HttpResponseMessage> IniciarSesionAsync(HttpClient cliente, string email, string password)
        {
            return cliente.EnviarFormularioAsync("/Account/Login", new Dictionary<string, string>
            {
                ["Input.Email"] = email,
                ["Input.Password"] = password,
                ["Input.RememberMe"] = "false",
            });
        }
    }
}
