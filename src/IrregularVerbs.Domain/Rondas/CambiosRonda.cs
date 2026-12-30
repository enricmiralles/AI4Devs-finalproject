namespace IrregularVerbs.Domain.Rondas
{
    /// <summary>Qué ha cambiado al editar una ronda.</summary>
    /// <param name="ListaCambiada">Quien edita ha pedido una lista de verbos distinta de la guardada.</param>
    /// <param name="VerbosRetirados">Ids de los verbos desactivados retirados automáticamente.</param>
    /// <param name="QuedaSinVerbos">La retirada ha dejado la ronda sin verbos.</param>
    public record CambiosRonda(bool ListaCambiada, IReadOnlyList<int> VerbosRetirados, bool QuedaSinVerbos);
}
