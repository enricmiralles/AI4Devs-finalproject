using IrregularVerbs.Application.AdministracionUsuarios.Commands;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using Microsoft.AspNetCore.Identity;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.UnitTests.Application.AdministracionUsuarios.Commands
{
    public class ActualizarRolesUsuarioCommandTests
    {
        private const int IdPropio = 1;
        private const int IdOtro = 2;
        private const int IdOtroAdministrador = 3;

        private readonly UserManager<UsuarioDominio> userManager = Substitute.For<UserManager<UsuarioDominio>>(
            Substitute.For<IUserStore<UsuarioDominio>>(), null, null, null, null, null, null, null, null);

        private readonly ICurrentUser currentUser = Substitute.For<ICurrentUser>();

        public ActualizarRolesUsuarioCommandTests()
        {
            this.currentUser.GetUserId(Arg.Any<CancellationToken>()).Returns(IdPropio);
            this.userManager.AddToRolesAsync(Arg.Any<UsuarioDominio>(), Arg.Any<IEnumerable<string>>()).Returns(IdentityResult.Success);
            this.userManager.RemoveFromRolesAsync(Arg.Any<UsuarioDominio>(), Arg.Any<IEnumerable<string>>()).Returns(IdentityResult.Success);
            this.userManager.UpdateSecurityStampAsync(Arg.Any<UsuarioDominio>()).Returns(IdentityResult.Success);

            // Por defecto hay otro administrador activo (E01-HU18 RN7).
            this.Administradores(new UsuarioDominio { Id = IdOtroAdministrador });
        }

        private void Administradores(params UsuarioDominio[] administradores)
            => this.userManager.GetUsersInRoleAsync(nameof(Rol.Administrador)).Returns(administradores.ToList());

        private UsuarioDominio Cuenta(int id, params string[] roles)
        {
            var cuenta = new UsuarioDominio { Id = id, Email = $"cuenta{id}@ejemplo.es" };

            this.userManager.FindByIdAsync(id.ToString()).Returns(cuenta);
            this.userManager.GetRolesAsync(cuenta).Returns(roles.ToList());

            return cuenta;
        }

        private Task<RolesUsuarioDTO> Ejecutar(int id, params string[] roles)
        {
            var handler = new ActualizarRolesUsuarioCommandHandler(this.userManager, this.currentUser);

            return handler.Handle(new ActualizarRolesUsuarioCommand(id, roles), CancellationToken.None);
        }

        private static void AssertClave(string clave, ValidationException ex)
        {
            Assert.Equal(clave, ex.Codigo);
            Assert.Equal(string.Empty, ex.Mensaje);
            Assert.Null(ex.InnerException);
        }

        private async Task AssertSinEscrituras()
        {
            await this.userManager.DidNotReceive().AddToRolesAsync(Arg.Any<UsuarioDominio>(), Arg.Any<IEnumerable<string>>());
            await this.userManager.DidNotReceive().RemoveFromRolesAsync(Arg.Any<UsuarioDominio>(), Arg.Any<IEnumerable<string>>());
        }

        // ---- Gestión de los roles de una cuenta ----

        [Fact]
        public async Task AsignarElRolAdministrador_ACuentaSinRoles_LoAsigna()
        {
            UsuarioDominio cuenta = Cuenta(IdOtro);

            RolesUsuarioDTO resultado = await this.Ejecutar(IdOtro, nameof(Rol.Administrador));

            Assert.Equal([nameof(Rol.Administrador)], resultado.Roles);
            await this.userManager.Received(1).AddToRolesAsync(cuenta, Arg.Is<IEnumerable<string>>(r => r.SequenceEqual(new[] { nameof(Rol.Administrador) })));
            await this.userManager.DidNotReceive().RemoveFromRolesAsync(Arg.Any<UsuarioDominio>(), Arg.Any<IEnumerable<string>>());
        }

        [Fact]
        public async Task SinCambios_NoEscribeNadaNiFalla()
        {
            Cuenta(IdOtro, nameof(Rol.Administrador));

            RolesUsuarioDTO resultado = await this.Ejecutar(IdOtro, nameof(Rol.Administrador));

            Assert.Equal([nameof(Rol.Administrador)], resultado.Roles);
            await this.AssertSinEscrituras();
            await this.userManager.DidNotReceive().UpdateSecurityStampAsync(Arg.Any<UsuarioDominio>());
        }

        [Fact]
        public async Task ConjuntoVacio_RetiraTodosLosRoles()
        {
            Cuenta(IdOtro, nameof(Rol.Administrador));

            RolesUsuarioDTO resultado = await this.Ejecutar(IdOtro);

            Assert.Empty(resultado.Roles);
            await this.userManager.Received(1).RemoveFromRolesAsync(Arg.Any<UsuarioDominio>(), Arg.Any<IEnumerable<string>>());
        }

        [Fact]
        public async Task RolesRepetidosOEnOtraCapitalizacion_SeTratanComoUnoSolo()
        {
            Cuenta(IdOtro);

            RolesUsuarioDTO resultado = await this.Ejecutar(IdOtro, "administrador", nameof(Rol.Administrador));

            Assert.Equal([nameof(Rol.Administrador)], resultado.Roles);
            await this.userManager.Received(1).AddToRolesAsync(Arg.Any<UsuarioDominio>(), Arg.Is<IEnumerable<string>>(r => r.SequenceEqual(new[] { nameof(Rol.Administrador) })));
        }

        [Fact]
        public async Task CuentaInexistente_RechazaConUsuarioNoEncontrado()
        {
            this.userManager.FindByIdAsync("99").Returns((UsuarioDominio?)null);

            var ex = await Assert.ThrowsAsync<ValidationException>(() => this.Ejecutar(99, nameof(Rol.Administrador)));

            AssertClave("UsuarioNoEncontrado", ex);
            await this.AssertSinEscrituras();
        }

        [Fact]
        public async Task RolDesconocido_RechazaTodoSinEscribir()
        {
            Cuenta(IdOtro);

            var ex = await Assert.ThrowsAsync<ValidationException>(() => this.Ejecutar(IdOtro, nameof(Rol.Administrador), "Director"));

            AssertClave("RolDesconocido", ex);
            await this.AssertSinEscrituras();
        }

        [Fact]
        public async Task FalloDeIdentity_SeTraduceAUsuarioNoActualizado()
        {
            Cuenta(IdOtro);
            this.userManager.AddToRolesAsync(Arg.Any<UsuarioDominio>(), Arg.Any<IEnumerable<string>>())
                .Returns(IdentityResult.Failed(new IdentityError { Code = "X", Description = "No se pudo" }));

            var ex = await Assert.ThrowsAsync<ValidationException>(() => this.Ejecutar(IdOtro, nameof(Rol.Administrador)));

            Assert.Equal("UsuarioNoActualizado", ex.Codigo);
        }

        // ---- Nadie puede retirarse el rol Administrador a sí mismo ----

        [Fact]
        public async Task AdministradorSeRetiraSuPropioRol_RechazaSinEscribir()
        {
            Cuenta(IdPropio, nameof(Rol.Administrador));

            var ex = await Assert.ThrowsAsync<ValidationException>(() => this.Ejecutar(IdPropio));

            AssertClave("RolAdministradorPropio", ex);
            await this.AssertSinEscrituras();
        }

        [Fact]
        public async Task AdministradorRetiraElRolAdministradorAOtraCuenta_LoRetira()
        {
            UsuarioDominio cuenta = Cuenta(IdOtro, nameof(Rol.Administrador));

            RolesUsuarioDTO resultado = await this.Ejecutar(IdOtro);

            Assert.Empty(resultado.Roles);
            await this.userManager.Received(1).RemoveFromRolesAsync(cuenta, Arg.Is<IEnumerable<string>>(r => r.SequenceEqual(new[] { nameof(Rol.Administrador) })));
        }

        // E01-HU18 CA1, CA2, RN4: dar Administrador a un profesor conserva Profesor y renueva el sello
        [Fact]
        public async Task DarElPerfilAdministrador_AUnProfesor_ConservaProfesorYRenuevaElSello()
        {
            UsuarioDominio cuenta = Cuenta(IdOtro, nameof(Rol.Profesor));

            RolesUsuarioDTO resultado = await this.Ejecutar(IdOtro, nameof(Rol.Administrador), nameof(Rol.Profesor));

            Assert.Equal([nameof(Rol.Administrador), nameof(Rol.Profesor)], resultado.Roles);
            await this.userManager.Received(1).AddToRolesAsync(cuenta, Arg.Is<IEnumerable<string>>(r => r.SequenceEqual(new[] { nameof(Rol.Administrador) })));
            await this.userManager.DidNotReceive().RemoveFromRolesAsync(Arg.Any<UsuarioDominio>(), Arg.Any<IEnumerable<string>>());
            await this.userManager.Received(1).UpdateSecurityStampAsync(cuenta);
        }

        // E01-HU18 CA3, R5, RN4: quitar Administrador a otro administrador conserva Profesor y renueva el sello
        [Fact]
        public async Task QuitarElPerfilAdministrador_AOtroConProfesor_ConservaProfesorYRenuevaElSello()
        {
            UsuarioDominio cuenta = Cuenta(IdOtro, nameof(Rol.Administrador), nameof(Rol.Profesor));

            RolesUsuarioDTO resultado = await this.Ejecutar(IdOtro, nameof(Rol.Profesor));

            Assert.Equal([nameof(Rol.Profesor)], resultado.Roles);
            await this.userManager.Received(1).RemoveFromRolesAsync(cuenta, Arg.Is<IEnumerable<string>>(r => r.SequenceEqual(new[] { nameof(Rol.Administrador) })));
            await this.userManager.DidNotReceive().AddToRolesAsync(Arg.Any<UsuarioDominio>(), Arg.Any<IEnumerable<string>>());
            await this.userManager.Received(1).UpdateSecurityStampAsync(cuenta);
        }

        // E01-HU18 RN1: quitarse Administrador conservando Profesor sigue rechazado
        [Fact]
        public async Task AdministradorSeQuitaAdministradorConservandoProfesor_RechazaSinEscribir()
        {
            Cuenta(IdPropio, nameof(Rol.Administrador), nameof(Rol.Profesor));

            var ex = await Assert.ThrowsAsync<ValidationException>(() => this.Ejecutar(IdPropio, nameof(Rol.Profesor)));

            AssertClave("RolAdministradorPropio", ex);
            await this.AssertSinEscrituras();
            await this.userManager.DidNotReceive().UpdateSecurityStampAsync(Arg.Any<UsuarioDominio>());
        }

        // ---- Siempre queda un administrador activo (E01-HU18 RN7) ----

        // CA9: no hay ningún otro administrador
        [Fact]
        public async Task QuitarAdministrador_SiNoHayOtroAdministrador_RechazaSinEscribir()
        {
            Cuenta(IdOtro, nameof(Rol.Administrador));
            this.Administradores(new UsuarioDominio { Id = IdOtro });

            var ex = await Assert.ThrowsAsync<ValidationException>(() => this.Ejecutar(IdOtro));

            AssertClave("SinAdministradorActivo", ex);
            await this.AssertSinEscrituras();
            await this.userManager.DidNotReceive().UpdateSecurityStampAsync(Arg.Any<UsuarioDominio>());
        }

        // CA9: el otro administrador está inactivo
        [Fact]
        public async Task QuitarAdministrador_SiElOtroEstaInactivo_RechazaSinEscribir()
        {
            Cuenta(IdOtro, nameof(Rol.Administrador));
            var inactivo = new UsuarioDominio { Id = IdOtroAdministrador };
            inactivo.Desactivar();
            this.Administradores(new UsuarioDominio { Id = IdOtro }, inactivo);

            var ex = await Assert.ThrowsAsync<ValidationException>(() => this.Ejecutar(IdOtro));

            AssertClave("SinAdministradorActivo", ex);
            await this.AssertSinEscrituras();
        }

        // CA3: con otro administrador activo se puede
        [Fact]
        public async Task QuitarAdministrador_ConOtroActivo_LoRetira()
        {
            UsuarioDominio cuenta = Cuenta(IdOtro, nameof(Rol.Administrador));
            this.Administradores(new UsuarioDominio { Id = IdOtro }, new UsuarioDominio { Id = IdOtroAdministrador });

            RolesUsuarioDTO resultado = await this.Ejecutar(IdOtro);

            Assert.Empty(resultado.Roles);
            await this.userManager.Received(1).RemoveFromRolesAsync(cuenta, Arg.Is<IEnumerable<string>>(r => r.SequenceEqual(new[] { nameof(Rol.Administrador) })));
        }

        // CA10: quien actúa conserva la sesión pero ya no es administrador en la BD: no queda otro, se rechaza
        [Fact]
        public async Task QuitarAdministrador_SiQuienActuaYaNoEsAdministradorEnLaBD_Rechaza()
        {
            Cuenta(IdOtro, nameof(Rol.Administrador));
            this.Administradores(new UsuarioDominio { Id = IdOtro });

            var ex = await Assert.ThrowsAsync<ValidationException>(() => this.Ejecutar(IdOtro));

            AssertClave("SinAdministradorActivo", ex);
        }

        // Solo se comprueba al retirar Administrador
        [Fact]
        public async Task SoloSeConsultanLosAdministradoresAlRetirarElPerfilAdministrador()
        {
            Cuenta(IdOtro, nameof(Rol.Profesor));

            await this.Ejecutar(IdOtro, nameof(Rol.Administrador));
            await this.Ejecutar(IdOtro);

            await this.userManager.DidNotReceive().GetUsersInRoleAsync(Arg.Any<string>());
        }

        // RN1 sigue por delante: la cuenta propia da su propio error
        [Fact]
        public async Task QuitarseElPerfilAUnoMismo_SigueDandoRolAdministradorPropio()
        {
            Cuenta(IdPropio, nameof(Rol.Administrador));
            this.Administradores(new UsuarioDominio { Id = IdPropio });

            var ex = await Assert.ThrowsAsync<ValidationException>(() => this.Ejecutar(IdPropio));

            AssertClave("RolAdministradorPropio", ex);
        }

        // E01-HU09 CA5, CA6
        [Fact]
        public async Task DarElPerfilProfesor_RenuevaElSello()
        {
            UsuarioDominio cuenta = Cuenta(IdOtro);

            await this.Ejecutar(IdOtro, nameof(Rol.Profesor));

            await this.userManager.Received(1).UpdateSecurityStampAsync(cuenta);
        }

        // E01-HU09 CA1, CA3
        [Fact]
        public async Task QuitarElPerfilProfesor_RenuevaElSello()
        {
            UsuarioDominio cuenta = Cuenta(IdOtro, nameof(Rol.Profesor));

            await this.Ejecutar(IdOtro);

            await this.userManager.Received(1).UpdateSecurityStampAsync(cuenta);
        }

        // E01-HU09 CA3, RN4: el administrador se quita el perfil de profesor y conserva el de administrador
        [Fact]
        public async Task ElAdministradorSeQuitaProfesor_RenuevaSuSelloYConservaAdministrador()
        {
            UsuarioDominio cuenta = Cuenta(IdPropio, nameof(Rol.Administrador), nameof(Rol.Profesor));

            RolesUsuarioDTO resultado = await this.Ejecutar(IdPropio, nameof(Rol.Administrador));

            Assert.Equal([nameof(Rol.Administrador)], resultado.Roles);
            await this.userManager.Received(1).UpdateSecurityStampAsync(cuenta);
        }

        // E01-HU09: quitarse Administrador sigue rechazado sin escribir nada
        [Fact]
        public async Task QuitarseAdministrador_SigueRechazadoSinTocarElSello()
        {
            Cuenta(IdPropio, nameof(Rol.Administrador));

            var ex = await Assert.ThrowsAsync<ValidationException>(() => this.Ejecutar(IdPropio));

            AssertClave("RolAdministradorPropio", ex);
            await this.AssertSinEscrituras();
            await this.userManager.DidNotReceive().UpdateSecurityStampAsync(Arg.Any<UsuarioDominio>());
        }
    }
}
