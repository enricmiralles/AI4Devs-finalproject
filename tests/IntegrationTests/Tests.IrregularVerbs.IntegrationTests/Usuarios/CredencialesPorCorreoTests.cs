using System.Net;
using System.Net.Http.Json;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Infrastructure.AuthMail;
using IrregularVerbs.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Tests.IrregularVerbs.IntegrationTests.Support;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Usuarios
{
    /// <summary>
    /// E1.50 / E1.51: contraseñas autogeneradas que el Administrador envía por correo (alta y restablecimiento) y cambio
    /// obligatorio en el siguiente inicio de sesión. <see cref="CorreoDePrueba"/> captura la contraseña enviada.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class CredencialesPorCorreoTests(IrregularVerbsWebFactory factory)
    {
        private async Task<HttpClient> NuevoAdministradorAsync(WebApplicationFactory<Program>? app = null)
        {
            string email = TestApp.EmailUnico("admincorreo");
            await factory.CrearCuentaAsync(email, roles: nameof(Rol.Administrador));
            var cliente = (app ?? factory).CrearCliente();

            Assert.True(await cliente.IntentarIniciarSesionAsync(email));

            return cliente;
        }

        [Fact]
        public async Task El_alta_con_envio_por_correo_genera_la_contrasena_y_obliga_a_cambiarla_al_entrar()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("altacorreo");

            var alta = await admin.PostAsJsonAsync("/api/usuarios", new CrearUsuarioRequest
            {
                Email = email,
                Nombre = "Laura",
                Apellidos = "Gil",
                EnviarCredencialesPorCorreo = true,
            });
            await alta.LeerAsync<CrearUsuarioResultadoDTO>();

            string password = factory.Correo.UltimaPasswordEnviada(email);
            Assert.True(password.Length >= 12);
            Assert.Contains(password, char.IsUpper);
            Assert.Contains(password, char.IsLower);
            Assert.Contains(password, char.IsDigit);
            Assert.Contains(password, c => !char.IsLetterOrDigit(c));

            // La instalación exige confirmar el correo: la cuenta nace sin confirmar y con el cambio pendiente, y la persona recibe
            // también el correo de confirmación (E01-HU06 R7).
            using (var scope = factory.Services.CreateScope())
            {
                var cuenta = (await scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>().FindByEmailAsync(email))!;
                Assert.False(cuenta.EmailConfirmed);
                Assert.True(cuenta.DebeCambiarPassword);
            }

            using var cliente = factory.CrearCliente();
            Assert.Equal(HttpStatusCode.OK, (await cliente.ConfirmarCorreoAsync(factory.Correo.UltimoEnlaceDeConfirmacion(email))).StatusCode);
            string pagina = await IrAlCambioObligatorioAsync(cliente, email, password);

            // Todavía no hay sesión: hasta cambiarla no se usa la plataforma (E01-HU03). Repetir la contraseña recibida se admite
            // (R3 de E01-HU03: solo se exigen 6 caracteres); aquí se elige otra.
            Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync("/api/mi-cuenta")).StatusCode);

            var cambio = await CambiarAsync(cliente, pagina, "MiClavePropia9");
            Assert.Equal(HttpStatusCode.Redirect, cambio.StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/mi-cuenta")).StatusCode);
        }

        [Fact]
        public async Task El_alta_con_envio_por_correo_no_admite_contrasena_escrita()
        {
            using var admin = await NuevoAdministradorAsync();

            var respuesta = await admin.PostAsJsonAsync("/api/usuarios", new CrearUsuarioRequest
            {
                Email = TestApp.EmailUnico("ambas"),
                Nombre = "Ana",
                Apellidos = "Gil",
                Password = TestApp.PasswordPorDefecto,
                EnviarCredencialesPorCorreo = true,
            });

            Assert.Equal("UsuarioPasswordConEnvioPorCorreo", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
        }

        [Fact]
        public async Task Restablecer_envia_una_contrasena_nueva_invalida_la_anterior_y_obliga_a_cambiarla()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("restablecer");
            int id = await factory.CrearCuentaAsync(email);

            await (await admin.PostAsync($"/api/usuarios/{id}/restablecimiento-password", null)).LeerSinDatosAsync();

            string nueva = factory.Correo.UltimaPasswordEnviada(email);
            using (var anterior = factory.CrearCliente())
            {
                Assert.False(await anterior.IntentarIniciarSesionAsync(email, TestApp.PasswordPorDefecto));
            }

            using var cliente = factory.CrearCliente();
            string pagina = await IrAlCambioObligatorioAsync(cliente, email, nueva);
            Assert.Equal(HttpStatusCode.Redirect, (await CambiarAsync(cliente, pagina, "OtraClave123")).StatusCode);

            using var otro = factory.CrearCliente();
            Assert.True(await otro.IntentarIniciarSesionAsync(email, "OtraClave123"));
        }

        [Fact]
        public async Task Restablecer_una_cuenta_sin_contrasena_le_anade_una()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("sinpassword");
            int id;
            using (var scope = factory.Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
                var cuenta = new UsuarioDominio(email, email, DateTime.UtcNow, "", null) { EmailConfirmed = true };
                Assert.True((await userManager.CreateAsync(cuenta)).Succeeded);
                id = cuenta.Id;
            }

            await (await admin.PostAsync($"/api/usuarios/{id}/restablecimiento-password", null)).LeerSinDatosAsync();

            using var cliente = factory.CrearCliente();
            await IrAlCambioObligatorioAsync(cliente, email, factory.Correo.UltimaPasswordEnviada(email));
        }

        [Fact]
        public async Task Sin_proveedor_de_correo_real_no_se_ofrece_ni_se_admite_el_envio_de_credenciales()
        {
            using var app = factory.WithWebHostBuilder(b => b.ConfigureTestServices(services =>
            {
                services.RemoveAll<ICorreoCredenciales>();
                services.AddScoped<ICorreoCredenciales, CorreoCredencialesNoDisponible>();
            }));
            using var admin = await NuevoAdministradorAsync(app);
            int id = await factory.CrearCuentaAsync(TestApp.EmailUnico("sinenvio"));

            var datos = await (await admin.GetAsync("/api/usuarios")).LeerAsync<AdministracionUsuariosDTO>();
            Assert.False(datos.EnvioCorreoDisponible);

            var alta = await admin.PostAsJsonAsync("/api/usuarios", new CrearUsuarioRequest
            {
                Email = TestApp.EmailUnico("sinenvioalta"),
                Nombre = "Ana",
                Apellidos = "Gil",
                EnviarCredencialesPorCorreo = true,
            });
            Assert.Equal("UsuarioEnvioCorreoNoDisponible", (await alta.LeerPeticionInvalidaAsync()).CodigoError);

            var restablecer = await admin.PostAsync($"/api/usuarios/{id}/restablecimiento-password", null);
            Assert.Equal("UsuarioEnvioCorreoNoDisponible", (await restablecer.LeerPeticionInvalidaAsync()).CodigoError);
        }

        private static async Task<string> IrAlCambioObligatorioAsync(HttpClient cliente, string email, string password)
        {
            var login = await cliente.EnviarFormularioAsync("/Account/Login", new Dictionary<string, string>
            {
                ["Input.Email"] = email,
                ["Input.Password"] = password,
                ["Input.RememberMe"] = "false",
            });

            Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
            string pagina = login.Headers.Location!.OriginalString;
            Assert.Contains("Account/CambioPasswordObligatorio", pagina);

            return pagina;
        }

        private static Task<HttpResponseMessage> CambiarAsync(HttpClient cliente, string pagina, string nueva)
        {
            return cliente.EnviarFormularioAsync(pagina, new Dictionary<string, string>
            {
                ["Input.NewPassword"] = nueva,
                ["Input.ConfirmPassword"] = nueva,
            });
        }
    }
}
