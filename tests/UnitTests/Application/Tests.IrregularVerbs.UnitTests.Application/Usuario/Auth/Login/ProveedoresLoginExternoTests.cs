using System.Security.Claims;
using IrregularVerbs.Application.Usuario.Auth.Login;
using Microsoft.Extensions.Configuration;

namespace Tests.IrregularVerbs.UnitTests.Application.Usuario.Auth.Login
{
    public class ProveedoresLoginExternoTests
    {
        private static IConfiguration Configuracion(params (string Clave, string? Valor)[] valores) => new ConfigurationBuilder()
            .AddInMemoryCollection(valores.Select(v => new KeyValuePair<string, string?>(v.Clave, v.Valor)))
            .Build();

        [Fact]
        public void Sin_ninguna_clave_informada_no_hay_proveedores()
        {
            Assert.Empty(ProveedoresLoginExterno.Configurados(Configuracion(
                ("Microsoft:Authentication:ClientId", ""),
                ("Google:Authentication:ClientId", null))));
        }

        [Fact]
        public void Cada_proveedor_aparece_solo_con_su_ClientId_informado()
        {
            Assert.Equal(["Microsoft"], ProveedoresLoginExterno.Configurados(Configuracion(("Microsoft:Authentication:ClientId", "id"))));
            Assert.Equal(["Google"], ProveedoresLoginExterno.Configurados(Configuracion(("Google:Authentication:ClientId", "id"))));
            Assert.Equal(["Microsoft", "Google"], ProveedoresLoginExterno.Configurados(Configuracion(
                ("Microsoft:Authentication:ClientId", "id"),
                ("Google:Authentication:ClientId", "id"))));
        }

        [Fact]
        public void Google_no_depende_de_la_configuracion_de_Google_Workspace()
        {
            Assert.Empty(ProveedoresLoginExterno.Configurados(Configuracion(("Google:ProjectId", "proyecto"))));
        }

        private static ClaimsPrincipal Identidad(params (string Tipo, string Valor)[] claims)
            => new(new ClaimsIdentity(claims.Select(c => new Claim(c.Tipo, c.Valor)), "ExternalLogin"));

        [Theory]
        [InlineData("Google", "email_verified", "true", true)]
        [InlineData("Google", "email_verified", "false", false)]
        [InlineData("Microsoft", "xms_edov", "true", true)]
        [InlineData("Microsoft", "xms_edov", "1", true)]
        [InlineData("Microsoft", "xms_edov", "false", false)]
        // Cada proveedor solo cuenta con su propio claim: Microsoft no se fía de email_verified (hallazgo 10).
        [InlineData("Microsoft", "email_verified", "true", false)]
        [InlineData("Google", "xms_edov", "true", false)]
        public void El_correo_es_verificado_solo_con_el_claim_propio_del_proveedor(string proveedor, string claim, string valor, bool verificado)
        {
            Assert.Equal(verificado, ProveedoresLoginExterno.CorreoVerificado(proveedor, Identidad((claim, valor))));
        }

        [Fact]
        public void Sin_claim_de_verificacion_el_correo_no_es_verificado()
        {
            Assert.False(ProveedoresLoginExterno.CorreoVerificado("Google", Identidad((ClaimTypes.Email, "persona@ejemplo.es"))));
            Assert.False(ProveedoresLoginExterno.CorreoVerificado("Desconocido", Identidad(("email_verified", "true"))));
        }
    }
}
