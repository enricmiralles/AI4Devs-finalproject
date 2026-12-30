namespace IrregularVerbs.Domain.Correccion
{
    /// <summary>
    /// Qué letras se pueden cambiar por otras sin que sea más que un despiste: las de teclas vecinas en el teclado QWERTY
    /// de castellano y catalán, las que se confunden por su forma o por su sonido y las que solo difieren en el acento. Las letras van en minúsculas.
    /// </summary>
    public static class TecladoQwerty
    {
        // Filas de letras con su desplazamiento horizontal, en anchos de tecla. La «ç» no toca ninguna letra.
        private static readonly (string Teclas, double Desplazamiento)[] Filas =
            [("qwertyuiop", 0), ("asdfghjklñ", 0.25), ("zxcvbnm", 0.75)];

        private static readonly Dictionary<char, (int Fila, double Columna)> Posiciones = Filas
            .SelectMany((fila, numero) => fila.Teclas.Select((tecla, indice) =>
                (Tecla: tecla, Posicion: (Fila: numero, Columna: indice + fila.Desplazamiento))))
            .ToDictionary(t => t.Tecla, t => t.Posicion);

        private static readonly string[] ParesPorForma = ["bd", "pq", "bp", "nu"];

        // Vocales que solo difieren en el acento o la diéresis. La «ñ» y la «ç» no son acentos: van por el sonido.
        private static readonly string[] Acentuadas = ["aáàäâ", "eéèëê", "iíìïî", "oóòöô", "uúùüû", "yýÿ"];

        /// <summary>Grafías que suenan igual o casi: cambiar una por otra de su grupo es un solo error.</summary>
        public static IReadOnlyList<IReadOnlyList<string>> GrafiasPorSonido { get; } =
            [["c", "ç", "s", "ss"], ["ñ", "ny", "n"]];

        /// <summary>
        /// Son vecinas las teclas seguidas de una misma fila y las de filas contiguas que se tocan (sus columnas distan
        /// menos de una tecla).
        /// </summary>
        public static bool SonVecinas(char una, char otra)
        {
            if (!Posiciones.TryGetValue(una, out (int Fila, double Columna) a)
                || !Posiciones.TryGetValue(otra, out (int Fila, double Columna) b))
            {
                return false;
            }

            double distancia = Math.Abs(a.Columna - b.Columna);

            return Math.Abs(a.Fila - b.Fila) switch
            {
                0 => distancia == 1,
                1 => distancia < 1,
                _ => false,
            };
        }

        public static bool SoloCambiaElAcento(char una, char otra) =>
            Acentuadas.Any(grupo => una != otra && grupo.Contains(una) && grupo.Contains(otra));

        public static bool SeConfundenPorForma(char una, char otra) =>
            ParesPorForma.Any(par => una != otra && par.Contains(una) && par.Contains(otra));
    }
}
