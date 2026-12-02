using IrregularVerbs.DTO.SignalR;
using IrregularVerbs.Infrastructure.SignalR;
using IrregularVerbs.Infrastructure.SincronizacionCache;
using IrregularVerbs.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace Tests.IrregularVerbs.UnitTests.Application.SincronizacionCache
{
    public class NotificadorCambiosEntidadesTests
    {
        private readonly CanalCambiosEntidadesLocal canal = new(NullLogger<CanalCambiosEntidadesLocal>.Instance);
        private readonly IHttpContextAccessor accessor = Substitute.For<IHttpContextAccessor>();
        private readonly CambioEntidadDto cambio = new() { Entidad = EntidadSincronizada.Clientes, Id = 5, Tipo = TipoCambioEntidad.Modificacion };

        private NotificadorCambiosEntidades Crear(IHubContext<IrregularVerbsHub>? hub)
        {
            var servicios = new ServiceCollection();
            if (hub is not null)
            {
                servicios.AddSingleton(hub);
            }

            return new NotificadorCambiosEntidades(this.accessor, this.canal, servicios.BuildServiceProvider(), NullLogger<NotificadorCambiosEntidades>.Instance);
        }

        private void PeticionDesde(string? idConexion)
        {
            var contexto = new DefaultHttpContext();
            if (idConexion is not null)
            {
                contexto.Request.Headers[ContratoSincronizacionCache.CabeceraConexion] = idConexion;
            }

            this.accessor.HttpContext.Returns(contexto);
        }

        [Fact]
        public async Task Avisa_por_SignalR_a_todas_las_conexiones_salvo_la_de_la_peticion()
        {
            var hub = Substitute.For<IHubContext<IrregularVerbsHub>>();
            var resto = Substitute.For<IClientProxy>();
            hub.Clients.AllExcept(Arg.Is<IReadOnlyList<string>>(l => l.SequenceEqual(new[] { "origen" }))).Returns(resto);
            PeticionDesde("origen");

            await Crear(hub).NotificarAsync(this.cambio, CancellationToken.None);

            await resto.Received(1).SendCoreAsync(
                ContratoSincronizacionCache.MetodoEntidadCambiada,
                Arg.Is<object?[]>(a => a.Length == 1 && a[0] == this.cambio),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Sin_cabecera_avisa_a_todas_las_conexiones()
        {
            var hub = Substitute.For<IHubContext<IrregularVerbsHub>>();
            var todos = Substitute.For<IClientProxy>();
            hub.Clients.All.Returns(todos);
            PeticionDesde(null);

            await Crear(hub).NotificarAsync(this.cambio, CancellationToken.None);

            await todos.Received(1).SendCoreAsync(ContratoSincronizacionCache.MetodoEntidadCambiada, Arg.Any<object?[]>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Avisa_a_los_circuitos_de_Server_salvo_al_de_la_peticion_aunque_SignalR_este_desactivado()
        {
            var recibidos = new List<string>();
            using var origen = this.canal.Suscribir("circuito-origen", _ => recibidos.Add("origen"));
            using var otro = this.canal.Suscribir("circuito-otro", _ => recibidos.Add("otro"));
            PeticionDesde("circuito-origen");

            await Crear(hub: null).NotificarAsync(this.cambio, CancellationToken.None);

            Assert.Equal(["otro"], recibidos);
        }

        [Fact]
        public async Task Un_fallo_de_SignalR_no_se_propaga()
        {
            var hub = Substitute.For<IHubContext<IrregularVerbsHub>>();
            var todos = Substitute.For<IClientProxy>();
            todos.SendCoreAsync(default!, default!, default).ReturnsForAnyArgs(Task.FromException(new InvalidOperationException()));
            hub.Clients.All.Returns(todos);
            PeticionDesde(null);

            await Crear(hub).NotificarAsync(this.cambio, CancellationToken.None);
        }
    }
}
