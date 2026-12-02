using IrregularVerbs.Application.Interfaces;

namespace Tests.IrregularVerbs.UnitTests.Application
{
    /// <summary>
    /// IrregularVerbs mínima: comprueba que el proyecto compila contra IrregularVerbs.Application y que NSubstitute funciona.
    /// Sustituir por tests reales de handlers / behaviours (un fichero de test por handler).
    /// </summary>
    public class SmokeTests
    {
        [Fact]
        public async Task ICurrentUser_se_puede_simular_con_NSubstitute()
        {
            var currentUser = Substitute.For<ICurrentUser>();
            currentUser.GetUserName().Returns("usuario.test");
            currentUser.CumplePoliticaAsync(Arg.Any<string>()).Returns(true);

            Assert.Equal("usuario.test", currentUser.GetUserName());
            Assert.True(await currentUser.CumplePoliticaAsync("Politica"));
        }
    }
}
