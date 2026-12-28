namespace IrregularVerbs.Application.Interfaces
{
    /// <summary>El calendario de la plataforma, para las fechas que son días completos.</summary>
    public interface IFechaPlataforma
    {
        /// <summary>El día de hoy en la zona horaria de la plataforma, que puede no ser la del servidor.</summary>
        DateOnly Hoy();
    }
}
