namespace IrregularVerbs.Shared
{
    /// <summary>Estado de una respuesta corregida. Se guarda como número: los valores no cambian.</summary>
    public enum ResultadoRespuesta : short
    {
        Correcta = 1,

        /// <summary>Parcialmente correcta: puntúa una parte.</summary>
        Parcial = 2,

        Incorrecta = 3,

        SinResponder = 4,
    }
}
