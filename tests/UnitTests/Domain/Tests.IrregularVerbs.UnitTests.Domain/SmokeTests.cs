using IrregularVerbs.Domain.Usuario;

namespace Tests.IrregularVerbs.UnitTests.Domain
{
    /// <summary>
    /// IrregularVerbs mínima: comprueba que el proyecto compila contra IrregularVerbs.Domain.
    /// Sustituir por tests reales de entidades y reglas de dominio (un fichero de test por clase).
    /// </summary>
    public class SmokeTests
    {
        [Theory]
        [InlineData("persona@ejemplo.es", true)]
        [InlineData("  persona@ejemplo.es  ", true)]
        [InlineData("no-es-un-email", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        public void ValidadorEmail_Acepta_solo_emails_con_formato_valido(string? email, bool esperado)
        {
            Assert.Equal(esperado, ValidadorEmail.EsValido(email));
        }
    }
}
