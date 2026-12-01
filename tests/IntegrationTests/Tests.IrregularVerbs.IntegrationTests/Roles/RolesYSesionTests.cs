using System.Net;
using IrregularVerbs.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Tests.IrregularVerbs.IntegrationTests.Support;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Roles
{
    /// <summary>specs/roles-usuario: roles de la plataforma, administrador inicial y cómo viajan los roles en la sesión y los tokens.</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class RolesYSesionTests(IrregularVerbsWebFactory factory)
    {
        [Fact]
        public async Task Los_roles_de_la_plataforma_existen()
        {
            using var scope = factory.Services.CreateScope();
            var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();

            Assert.True(await roles.RoleExistsAsync(nameof(Rol.Administrador)));
        }

        [Fact]
        public async Task El_administrador_inicial_existe_con_el_email_confirmado_y_el_rol_Administrador()
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();

            var admin = await userManager.FindByNameAsync(IrregularVerbsWebFactory.EmailAdministradorInicial);

            Assert.NotNull(admin);
            Assert.True(admin!.EmailConfirmed);
            Assert.True(await userManager.IsInRoleAsync(admin, nameof(Rol.Administrador)));
            Assert.True(await userManager.CheckPasswordAsync(admin, IrregularVerbsWebFactory.PasswordAdministradorInicial));
        }

        [Fact]
        public async Task Un_segundo_arranque_no_modifica_la_cuenta_administradora()
        {
            UsuarioDominio antes = await LeerAdministradorAsync();

            var worker = factory.Services.GetServices<IHostedService>().Single(s => s.GetType().Name == "OpenIddctWorker");
            await worker.StartAsync(CancellationToken.None);

            UsuarioDominio despues = await LeerAdministradorAsync();

            Assert.Equal(antes.ConcurrencyStamp, despues.ConcurrencyStamp);
            Assert.Equal(antes.SecurityStamp, despues.SecurityStamp);
            Assert.Equal(antes.PasswordHash, despues.PasswordHash);
        }

        [Fact]
        public async Task Sesion_del_administrador_incluye_el_rol_y_permite_las_acciones_de_administrador()
        {
            using var cliente = await factory.IniciarSesionAsync(IrregularVerbsWebFactory.EmailAdministradorInicial, IrregularVerbsWebFactory.PasswordAdministradorInicial);

            Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/usuarios")).StatusCode);
        }

        [Fact]
        public async Task Sesion_de_una_cuenta_sin_rol_no_permite_las_acciones_de_administrador()
        {
            string email = TestApp.EmailUnico("sinrol");
            await factory.CrearCuentaAsync(email);
            using var cliente = await factory.IniciarSesionAsync(email);

            Assert.Equal(HttpStatusCode.Forbidden, (await cliente.GetAsync("/api/usuarios")).StatusCode);
        }

        [Fact]
        public async Task Token_de_acceso_del_administrador_lleva_role_y_no_IsAdmin_tanto_al_emitirlo_como_al_renovarlo()
        {
            using var cliente = await factory.IniciarSesionAsync(IrregularVerbsWebFactory.EmailAdministradorInicial, IrregularVerbsWebFactory.PasswordAdministradorInicial);

            TokensOidc tokens = await cliente.ObtenerTokensAsync(factory);

            Assert.Contains(nameof(Rol.Administrador), tokens.Roles);
            Assert.False(tokens.TieneClaim("IsAdmin"));

            TokensOidc renovados = await factory.RenovarTokensAsync(tokens.RefreshToken!);

            Assert.Contains(nameof(Rol.Administrador), renovados.Roles);
            Assert.False(renovados.TieneClaim("IsAdmin"));
        }

        private async Task<UsuarioDominio> LeerAdministradorAsync()
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();

            return (await userManager.FindByNameAsync(IrregularVerbsWebFactory.EmailAdministradorInicial))!;
        }
    }
}
