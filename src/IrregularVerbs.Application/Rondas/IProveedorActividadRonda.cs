namespace IrregularVerbs.Application.Rondas
{
    /// <summary>Lo que los alumnos han hecho en una ronda.</summary>
    public record ActividadRonda(int Practicas, int Pruebas, int AlumnosConPruebas);

    /// <summary>
    /// Recuento de la actividad de una ronda. Puede haber varias implementaciones (o ninguna) y sus recuentos se suman.
    /// Quien guarda esa actividad la borra atendiendo <c>VerbosRondaCambiadosEvent</c>, <c>RondaSinVerbosEvent</c> y
    /// <c>RondaBorradaEvent</c>.
    /// </summary>
    public interface IProveedorActividadRonda
    {
        Task<ActividadRonda> ContarAsync(int idRonda, CancellationToken cancellationToken);
    }

    public static class ActividadRondaExtensions
    {
        public static async Task<ActividadRonda> SumarAsync(
            this IEnumerable<IProveedorActividadRonda> proveedores, int idRonda, CancellationToken cancellationToken)
        {
            var total = new ActividadRonda(0, 0, 0);

            // Uno tras otro: comparten el mismo DbContext.
            foreach (IProveedorActividadRonda proveedor in proveedores)
            {
                ActividadRonda actividad = await proveedor.ContarAsync(idRonda, cancellationToken);
                total = new ActividadRonda(
                    total.Practicas + actividad.Practicas,
                    total.Pruebas + actividad.Pruebas,
                    total.AlumnosConPruebas + actividad.AlumnosConPruebas);
            }

            return total;
        }
    }
}
