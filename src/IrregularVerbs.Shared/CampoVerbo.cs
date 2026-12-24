namespace IrregularVerbs.Shared
{
    /// <summary>
    /// Campo de un verbo: sus tres formas y la traducción. Las formas del catálogo son los tres primeros; la pista y la
    /// respuesta pueden ser cualquiera de los cuatro. Se guarda como número: los valores no cambian.
    /// </summary>
    public enum CampoVerbo : short
    {
        Infinitivo = 1,
        PasadoSimple = 2,
        Participio = 3,
        Traduccion = 4,
    }
}
