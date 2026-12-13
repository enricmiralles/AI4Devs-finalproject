using Microsoft.AspNetCore.Identity;
using IrregularVerbs.Application.Usuario;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.UnitTests.Application.Usuario
{
    /// <summary>E01-HU02 (R6, R8): el ayudante común que levanta el bloqueo temporal y reinicia el recuento de intentos.</summary>
    public class LevantarBloqueoTests
    {
        private readonly UserManager<UsuarioDominio> userManager = Substitute.For<UserManager<UsuarioDominio>>(
            Substitute.For<IUserStore<UsuarioDominio>>(), null, null, null, null, null, null, null, null);

        private readonly UsuarioDominio cuenta = new() { Id = 7 };

        [Fact]
        public async Task Quita_el_fin_del_bloqueo_y_pone_a_cero_el_recuento()
        {
            this.userManager.SetLockoutEndDateAsync(this.cuenta, null).Returns(IdentityResult.Success);
            this.userManager.ResetAccessFailedCountAsync(this.cuenta).Returns(IdentityResult.Success);

            var resultado = await LevantarBloqueo.AplicarAsync(this.userManager, this.cuenta);

            Assert.True(resultado.Succeeded);
            await this.userManager.Received(1).SetLockoutEndDateAsync(this.cuenta, null);
            await this.userManager.Received(1).ResetAccessFailedCountAsync(this.cuenta);
        }

        [Fact]
        public async Task Si_no_puede_levantar_el_bloqueo_devuelve_el_fallo_sin_tocar_el_recuento()
        {
            this.userManager.SetLockoutEndDateAsync(this.cuenta, null).Returns(IdentityResult.Failed(new IdentityError { Description = "fallo" }));

            var resultado = await LevantarBloqueo.AplicarAsync(this.userManager, this.cuenta);

            Assert.False(resultado.Succeeded);
            await this.userManager.DidNotReceive().ResetAccessFailedCountAsync(this.cuenta);
        }
    }
}
