using System.Globalization;
using System.Net;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Idioma.Recursos;
using IrregularVerbs.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Support;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Usuarios
{
    /// <summary>
    /// E01-HU13: el Administrador desactiva, reactiva y desbloquea cuentas (<c>/api/usuarios/{id}/desactivacion</c> y
    /// <c>/bloqueo</c>) y el listado informa de la situación de cada una. La revocación de sesiones al desactivar (CA2) está
    /// en <c>RevocacionSesionTests</c>.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class EstadoCuentasApiTests(IrregularVerbsWebFactory factory)
    {
        private async Task<HttpClient> NuevoAdministradorAsync()
        {
            string email = TestApp.EmailUnico("admin-estado");
            await factory.CrearCuentaAsync(email, roles: nameof(Rol.Administrador));

            return await factory.IniciarSesionAsync(email);
        }

        private static async Task<UsuarioAdministracionDTO> BuscarAsync(HttpClient admin, string email)
        {
            var datos = await (await admin.GetAsync("/api/usuarios")).LeerAsync<AdministracionUsuariosDTO>();

            return datos.Usuarios.Single(u => u.Email == email);
        }

        private static Task<HttpResponseMessage> IniciarSesionAsync(HttpClient cliente, string email, string password)
            => cliente.EnviarFormularioAsync("/Account/Login", new Dictionary<string, string>
            {
                ["Input.Email"] = email,
                ["Input.Password"] = password,
                ["Input.RememberMe"] = "false",
            });

        private async Task<T> ConCuentaAsync<T>(string email, Func<UserManager<UsuarioDominio>, UsuarioDominio, Task<T>> accion)
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();

            return await accion(userManager, (await userManager.FindByEmailAsync(email))!);
        }

        private async Task BloquearTemporalmenteAsync(string email)
            => await ConCuentaAsync(email, (um, c) => um.SetLockoutEndDateAsync(c, DateTimeOffset.UtcNow.AddMinutes(15)));

        // CA1
        [Fact]
        public async Task Desactivar_impide_entrar_y_con_la_contrasena_correcta_da_el_mensaje_de_inactiva()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("desactivar");
            int id = await factory.CrearCuentaAsync(email);

            await (await admin.PostAsync($"/api/usuarios/{id}/desactivacion", null)).LeerSinDatosAsync();

            Assert.Equal(SituacionCuenta.Inactiva, (await BuscarAsync(admin, email)).Situacion);
            using var cliente = factory.CrearCliente();
            string inactiva = Textos.ResourceManager.GetString(nameof(Textos.LoginCuentaInactiva), new CultureInfo("es"))!;
            string html = WebUtility.HtmlDecode(await (await IniciarSesionAsync(cliente, email, TestApp.PasswordPorDefecto)).Content.ReadAsStringAsync());
            string htmlIncorrecta = WebUtility.HtmlDecode(await (await IniciarSesionAsync(cliente, email, "incorrecta")).Content.ReadAsStringAsync());
            Assert.Contains(inactiva, html);
            Assert.DoesNotContain(inactiva, htmlIncorrecta);
            Assert.False(await cliente.IntentarIniciarSesionAsync(email));
        }

        // CA3, R6
        [Fact]
        public async Task Reactivar_devuelve_el_acceso_y_conserva_los_datos()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("reactivar");
            int id = await factory.CrearCuentaAsync(email, nombre: "Ana");
            await (await admin.PostAsync($"/api/usuarios/{id}/desactivacion", null)).LeerSinDatosAsync();

            await (await admin.DeleteAsync($"/api/usuarios/{id}/desactivacion")).LeerSinDatosAsync();

            var cuenta = await BuscarAsync(admin, email);
            Assert.Equal(SituacionCuenta.Activa, cuenta.Situacion);
            Assert.Equal("Ana", cuenta.Nombre);
            using var cliente = factory.CrearCliente();
            Assert.True(await cliente.IntentarIniciarSesionAsync(email));
        }

        // CA9
        [Fact]
        public async Task Reactivar_una_cuenta_inactiva_y_bloqueada_temporalmente_permite_entrar_enseguida()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("reactivarbloqueada");
            int id = await factory.CrearCuentaAsync(email);
            await BloquearTemporalmenteAsync(email);
            await (await admin.PostAsync($"/api/usuarios/{id}/desactivacion", null)).LeerSinDatosAsync();

            await (await admin.DeleteAsync($"/api/usuarios/{id}/desactivacion")).LeerSinDatosAsync();

            using var cliente = factory.CrearCliente();
            Assert.True(await cliente.IntentarIniciarSesionAsync(email));
        }

        // RN1, CA5
        [Fact]
        public async Task El_administrador_no_puede_desactivarse_a_si_mismo_pero_si_a_otro_administrador()
        {
            using var admin = await NuevoAdministradorAsync();
            var propia = (await (await admin.GetAsync("/api/usuarios")).LeerAsync<AdministracionUsuariosDTO>()).Usuarios.Single(u => u.EsCuentaPropia);

            var respuesta = await admin.PostAsync($"/api/usuarios/{propia.IdUsuario}/desactivacion", null);
            Assert.Equal("UsuarioNoPuedeDesactivarseASiMismo", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);

            string otro = TestApp.EmailUnico("otroadmin");
            int idOtro = await factory.CrearCuentaAsync(otro, roles: nameof(Rol.Administrador));
            await (await admin.PostAsync($"/api/usuarios/{idOtro}/desactivacion", null)).LeerSinDatosAsync();
            Assert.Equal(SituacionCuenta.Inactiva, (await BuscarAsync(admin, otro)).Situacion);
        }

        // CA4
        [Fact]
        public async Task Desbloquear_una_cuenta_bloqueada_temporalmente_permite_entrar_enseguida()
        {
            factory.Reloj.SetUtcNow(DateTimeOffset.UtcNow);
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("desbloquear");
            int id = await factory.CrearCuentaAsync(email);
            await BloquearTemporalmenteAsync(email);
            Assert.Equal(SituacionCuenta.BloqueadaTemporalmente, (await BuscarAsync(admin, email)).Situacion);

            await (await admin.DeleteAsync($"/api/usuarios/{id}/bloqueo")).LeerSinDatosAsync();

            Assert.Equal(SituacionCuenta.Activa, (await BuscarAsync(admin, email)).Situacion);
            using var cliente = factory.CrearCliente();
            Assert.True(await cliente.IntentarIniciarSesionAsync(email));
        }

        // CA8, R5, R7
        [Fact]
        public async Task El_listado_da_una_sola_situacion_y_inactiva_prevalece()
        {
            factory.Reloj.SetUtcNow(DateTimeOffset.UtcNow);
            using var admin = await NuevoAdministradorAsync();
            string activa = TestApp.EmailUnico("sit-activa");
            string bloqueada = TestApp.EmailUnico("sit-bloqueada");
            string inactivaBloqueada = TestApp.EmailUnico("sit-inactiva");
            await factory.CrearCuentaAsync(activa);
            await factory.CrearCuentaAsync(bloqueada);
            int idInactiva = await factory.CrearCuentaAsync(inactivaBloqueada);
            await BloquearTemporalmenteAsync(bloqueada);
            await BloquearTemporalmenteAsync(inactivaBloqueada);
            await (await admin.PostAsync($"/api/usuarios/{idInactiva}/desactivacion", null)).LeerSinDatosAsync();

            Assert.Equal(SituacionCuenta.Activa, (await BuscarAsync(admin, activa)).Situacion);
            Assert.Equal(SituacionCuenta.BloqueadaTemporalmente, (await BuscarAsync(admin, bloqueada)).Situacion);
            Assert.Equal(SituacionCuenta.Inactiva, (await BuscarAsync(admin, inactivaBloqueada)).Situacion);
        }

        // CA11
        [Fact]
        public async Task El_bloqueo_indefinido_del_administrador_ya_no_existe_en_la_api()
        {
            using var admin = await NuevoAdministradorAsync();
            int id = await factory.CrearCuentaAsync(TestApp.EmailUnico("sinbloqueo"));

            var respuesta = await admin.PostAsync($"/api/usuarios/{id}/bloqueo", null);

            Assert.True(respuesta.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.MethodNotAllowed);
        }

        [Fact]
        public async Task Solo_el_administrador_puede_desactivar_y_reactivar()
        {
            string email = TestApp.EmailUnico("sin-rol-estado");
            await factory.CrearCuentaAsync(email);
            using var persona = await factory.IniciarSesionAsync(email);
            int otra = await factory.CrearCuentaAsync(TestApp.EmailUnico("otra-estado"));

            Assert.Equal(HttpStatusCode.Forbidden, (await persona.PostAsync($"/api/usuarios/{otra}/desactivacion", null)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await persona.DeleteAsync($"/api/usuarios/{otra}/desactivacion")).StatusCode);
        }
    }
}
