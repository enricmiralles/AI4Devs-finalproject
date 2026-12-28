using System.Net;
using IrregularVerbs.DTO.Cursos;
using IrregularVerbs.Shared;
using Tests.IrregularVerbs.IntegrationTests.Support;

namespace Tests.IrregularVerbs.IntegrationTests.Cursos
{
    /// <summary>E04-HU09: <c>/api/cursos</c> y el destino tras iniciar sesión.</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class CursosApiTests(IrregularVerbsWebFactory factory)
    {
        private async Task<(int Id, string Email)> CrearAsync(params string[] roles)
        {
            string email = TestApp.EmailUnico("miscursos");

            return (await factory.CrearCuentaAsync(email, roles: roles), email);
        }

        private static async Task<MisCursosDTO> MisCursosAsync(HttpClient cliente)
            => await (await cliente.GetAsync("/api/cursos/mios")).LeerAsync<MisCursosDTO>();

        [Fact]
        public async Task Sin_sesion_responde_401()
        {
            using var cliente = factory.CrearCliente();

            Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync("/api/cursos/mios")).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync("/api/cursos/1")).StatusCode);
        }

        [Fact]
        public async Task El_profesor_ve_su_curso_y_el_alumno_salta_a_el()
        {
            var profesor = await CrearAsync(nameof(Rol.Profesor));
            var alumno = await CrearAsync();
            int idCurso = await factory.GuardarCursoAsync(profesor.Id, null, alumno.Id);

            var comoProfesor = await MisCursosAsync(await factory.IniciarSesionAsync(profesor.Email));
            var clienteAlumno = await factory.IniciarSesionAsync(alumno.Email);
            var comoAlumno = await MisCursosAsync(clienteAlumno);

            Assert.Equal(1, Assert.Single(comoProfesor.Cursos).NumeroAlumnos);
            Assert.Null(comoProfesor.EntrarEnCursoId);
            Assert.Equal(idCurso, comoAlumno.EntrarEnCursoId);
            var detalle = await (await clienteAlumno.GetAsync($"/api/cursos/{idCurso}")).LeerAsync<CursoDetalleDTO>();
            Assert.False(detalle.EsProfesor);
        }

        [Fact]
        public async Task Nadie_entra_en_un_curso_ajeno_tampoco_el_administrador()
        {
            int idCurso = await factory.GuardarCursoAsync((await CrearAsync(nameof(Rol.Profesor))).Id);
            var admin = await CrearAsync(nameof(Rol.Administrador));

            var respuesta = await (await factory.IniciarSesionAsync(admin.Email)).GetAsync($"/api/cursos/{idCurso}");

            Assert.Equal("CursoNoEncontrado", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
        }

        [Fact]
        public async Task La_cuenta_administradora_inicial_ve_el_curso_de_pruebas_una_vez_como_profesora()
        {
            var cliente = await factory.IniciarSesionAsync(
                IrregularVerbsWebFactory.EmailAdministradorInicial, IrregularVerbsWebFactory.PasswordAdministradorInicial);

            var resultado = await MisCursosAsync(cliente);

            Assert.True(Assert.Single(resultado.Cursos).EsProfesor);
            Assert.Null(resultado.EntrarEnCursoId);
        }

        [Theory]
        [InlineData("/Account/Login", "/mis-cursos")]
        [InlineData("/Account/Login?ReturnUrl=%2F", "/mis-cursos")]
        [InlineData("/Account/Login?ReturnUrl=usuarios", "/usuarios")]
        public async Task Al_iniciar_sesion_se_va_a_mis_cursos_si_no_se_pidio_una_pagina(string formulario, string destino)
        {
            var cuenta = await CrearAsync();
            using var cliente = factory.CrearCliente();

            var respuesta = await cliente.EnviarFormularioAsync(formulario, new Dictionary<string, string>
            {
                ["Input.Email"] = cuenta.Email,
                ["Input.Password"] = TestApp.PasswordPorDefecto,
                ["Input.RememberMe"] = "false",
            });

            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
            Assert.EndsWith(destino, respuesta.Headers.Location!.OriginalString);
        }
    }
}
