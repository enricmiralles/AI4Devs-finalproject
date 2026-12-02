namespace IrregularVerbs.Shared
{
    /// <summary>Tipo de cambio de una entidad, en los eventos de dominio de cambio y en el aviso a los clientes.</summary>
    public enum TipoCambioEntidad
    {
        Alta = 1,
        Modificacion = 2,
        Baja = 3,
    }
}
