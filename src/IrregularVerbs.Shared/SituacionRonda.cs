namespace IrregularVerbs.Shared
{
    /// <summary>Situación de una ronda en un día dado. No se guarda: se calcula.</summary>
    public enum SituacionRonda
    {
        NoEmpezada = 1,
        Activa = 2,
        Pasada = 3,

        /// <summary>Su curso se finalizó antes de que empezara.</summary>
        NoAbierta = 4,
        SinVerbos = 5,
    }
}
