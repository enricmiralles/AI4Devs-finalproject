using IrregularVerbs.Application.Verbos.Queries;
using IrregularVerbs.DTO.Verbos;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Support;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Verbos
{
    /// <summary>La lista de verbos elegibles es solo para profesores. No tiene endpoint: se envía a MediatR con la sesión.</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class AutorizacionVerbosTests(IrregularVerbsWebFactory factory)
    {
        private async Task<List<VerboDTO>> ListarComoAsync(params string[] roles)
        {
            string email = TestApp.EmailUnico("verbos");
            int id = await factory.CrearCuentaAsync(email, roles: roles);

            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
            var principalFactory = scope.ServiceProvider.GetRequiredService<IUserClaimsPrincipalFactory<UsuarioDominio>>();
            var accessor = scope.ServiceProvider.GetRequiredService<IHttpContextAccessor>();

            accessor.HttpContext = new DefaultHttpContext
            {
                RequestServices = scope.ServiceProvider,
                User = await principalFactory.CreateAsync((await userManager.FindByIdAsync(id.ToString()))!),
            };

            try
            {
                return await scope.ServiceProvider.GetRequiredService<IMediator>().Send(new ListarVerbosActivosQuery());
            }
            finally
            {
                accessor.HttpContext = null;
            }
        }

        [Fact]
        public async Task Un_profesor_obtiene_los_verbos_activos()
        {
            string infinitivo = VerbosDePrueba.Palabra();
            await factory.GuardarAsync(VerbosDePrueba.Nuevo(infinitivo));

            List<VerboDTO> verbos = await ListarComoAsync(nameof(Rol.Profesor));

            Assert.Contains(verbos, v => v.Infinitivo.Palabra1 == infinitivo);
        }

        [Theory]
        [InlineData]
        [InlineData(nameof(Rol.Administrador))]
        public async Task Sin_el_perfil_de_profesor_se_deniega(params string[] roles)
        {
            var error = await Assert.ThrowsAnyAsync<Exception>(() => ListarComoAsync(roles));

            Assert.IsType<ForbidenException>(error.GetBaseException());
        }
    }
}
