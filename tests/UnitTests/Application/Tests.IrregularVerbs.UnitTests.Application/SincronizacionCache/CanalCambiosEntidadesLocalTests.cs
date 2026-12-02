using IrregularVerbs.DTO.SignalR;
using IrregularVerbs.Infrastructure.SincronizacionCache;
using IrregularVerbs.Shared;
using Microsoft.Extensions.Logging.Abstractions;

namespace Tests.IrregularVerbs.UnitTests.Application.SincronizacionCache
{
    public class CanalCambiosEntidadesLocalTests
    {
        private readonly CanalCambiosEntidadesLocal canal = new(NullLogger<CanalCambiosEntidadesLocal>.Instance);
        private readonly CambioEntidadDto cambio = new() { Entidad = EntidadSincronizada.Clientes, Id = 1, Tipo = TipoCambioEntidad.Alta };

        [Fact]
        public void Avisa_a_todos_los_suscriptores_salvo_al_origen()
        {
            var recibidos = new List<string>();
            using var a = this.canal.Suscribir("a", _ => recibidos.Add("a"));
            using var b = this.canal.Suscribir("b", _ => recibidos.Add("b"));
            using var c = this.canal.Suscribir("c", _ => recibidos.Add("c"));

            this.canal.Publicar(this.cambio, "b");

            Assert.Equal(["a", "c"], recibidos.Order());
        }

        [Fact]
        public void Sin_origen_avisa_a_todos()
        {
            int recibidos = 0;
            using var a = this.canal.Suscribir("a", _ => recibidos++);
            using var b = this.canal.Suscribir("b", _ => recibidos++);

            this.canal.Publicar(this.cambio, null);

            Assert.Equal(2, recibidos);
        }

        [Fact]
        public void Al_liberar_la_suscripcion_deja_de_recibir()
        {
            int recibidos = 0;
            var suscripcion = this.canal.Suscribir("a", _ => recibidos++);

            suscripcion.Dispose();
            this.canal.Publicar(this.cambio, null);

            Assert.Equal(0, recibidos);
        }

        [Fact]
        public void Un_suscriptor_que_falla_no_impide_avisar_a_los_demas()
        {
            int recibidos = 0;
            using var a = this.canal.Suscribir("a", _ => throw new InvalidOperationException());
            using var b = this.canal.Suscribir("b", _ => recibidos++);

            this.canal.Publicar(this.cambio, null);

            Assert.Equal(1, recibidos);
        }
    }
}
