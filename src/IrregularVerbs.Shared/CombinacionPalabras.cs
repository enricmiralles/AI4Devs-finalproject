namespace IrregularVerbs.Shared
{
    /// <summary>Cómo se combinan las palabras de una forma verbal. Se guarda como número: los valores no cambian.</summary>
    public enum CombinacionPalabras : short
    {
        /// <summary>Una sola palabra.</summary>
        Una = 1,

        /// <summary>Dos palabras obligatorias (<c>was / were</c>).</summary>
        Ambas = 2,

        /// <summary>Dos palabras de las que vale cualquiera (<c>learnt / learned</c>).</summary>
        Alternativas = 3,
    }
}
