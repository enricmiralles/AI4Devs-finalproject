using IrregularVerbs.Application.Verbos.IRepositories;
using IrregularVerbs.Application.Verbos.Queries;
using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.Shared;

namespace Tests.IrregularVerbs.UnitTests.Application.Verbos.Queries
{
    public class ListarVerbosActivosQueryTests
    {
        [Fact]
        public async Task Devuelve_los_activos_del_repositorio_como_dto()
        {
            var verbo = new Verbo(
                new FormaVerbo(CampoVerbo.Infinitivo, "swim"),
                new FormaVerbo(CampoVerbo.PasadoSimple, "swam"),
                new FormaVerbo(CampoVerbo.Participio, "swum"),
                ["nadar"],
                DateTime.UtcNow);
            var repositorio = Substitute.For<IRepositoryVerbo>();
            repositorio.ListarActivosAsync(Arg.Any<CancellationToken>()).Returns([verbo]);

            var verbos = await new ListarVerbosActivosQueryHandler(repositorio)
                .Handle(new ListarVerbosActivosQuery(), CancellationToken.None);

            Assert.Equal("swim", Assert.Single(verbos).Infinitivo.Palabra1);
        }
    }
}
