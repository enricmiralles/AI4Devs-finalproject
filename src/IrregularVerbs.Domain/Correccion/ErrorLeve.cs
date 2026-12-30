namespace IrregularVerbs.Domain.Correccion
{
    /// <summary>
    /// Error leve de escritura: lo escrito se distingue de lo esperado en una sola cosa (una letra o grafía cambiada, una
    /// letra que falta o que sobra, o dos seguidas cambiadas de orden).
    /// </summary>
    public static class ErrorLeve
    {
        // Cambiar uno de estos signos por otro es un error leve; cambiarlo por una letra, no.
        private const string Signos = " -'.";

        /// <summary>
        /// Indica si lo escrito tiene un solo error leve respecto de lo esperado. Los dos textos llegan normalizados. No lo
        /// tiene si son iguales ni si se ha escrito una sola letra.
        /// </summary>
        public static bool Es(string escrita, string esperada)
        {
            string a = escrita.ToLowerInvariant();
            string b = esperada.ToLowerInvariant();

            if (a.Length <= 1 || a == b)
            {
                return false;
            }

            // Primera diferencia: a partir de ella, el resto tiene que coincidir tras una sola operación.
            int i = 0;
            while (i < a.Length && i < b.Length && a[i] == b[i])
            {
                i++;
            }

            bool quedanLasDos = i < a.Length && i < b.Length;

            bool cambiada = quedanLasDos && CambioAdmitido(a[i], b[i]) && RestoIgual(a, i + 1, b, i + 1);
            bool sobra = i < a.Length && RestoIgual(a, i + 1, b, i);
            bool falta = i < b.Length && RestoIgual(a, i, b, i + 1);
            bool desordenadas = i + 1 < a.Length && i + 1 < b.Length
                && a[i] == b[i + 1] && a[i + 1] == b[i] && RestoIgual(a, i + 2, b, i + 2);

            return cambiada || sobra || falta || desordenadas || GrafiaCambiada(a, b, i);
        }

        private static bool CambioAdmitido(char escrito, char esperado) =>
            TecladoQwerty.SonVecinas(escrito, esperado)
            || TecladoQwerty.SeConfundenPorForma(escrito, esperado)
            || TecladoQwerty.SoloCambiaElAcento(escrito, esperado)
            || (Signos.Contains(escrito) && Signos.Contains(esperado));

        // Grafías de distinta longitud incluidas: «ss» por «ç» o «ny» por «ñ» son un solo error.
        private static bool GrafiaCambiada(string a, string b, int i) =>
            TecladoQwerty.GrafiasPorSonido.Any(grupo => grupo.Any(escrita => grupo.Any(esperada =>
                escrita != esperada
                && a.AsSpan(i).StartsWith(escrita)
                && b.AsSpan(i).StartsWith(esperada)
                && RestoIgual(a, i + escrita.Length, b, i + esperada.Length))));

        private static bool RestoIgual(string a, int desdeA, string b, int desdeB) =>
            a.AsSpan(desdeA).SequenceEqual(b.AsSpan(desdeB));
    }
}
