namespace IrregularVerbsWeb.Components.Account;

/// <summary>
/// Regla de las direcciones de vuelta (<c>ReturnUrl</c>) de las páginas de cuenta: solo se va a una dirección del mismo
/// origen que la aplicación (esquema, host y puerto) y dentro de su dirección base (<c>PathBase</c>). Admite rutas con o sin
/// barra inicial (<c>/usuarios</c>, <c>Account/Manage</c>, <c>/connect/authorize?...</c>) y direcciones absolutas del propio
/// sitio. Cualquier otra (<c>//otro.com</c>, <c>https://otro.com</c>, <c>javascript:</c>, una dirección mal formada) se
/// sustituye por la dirección base, sin error. Las aplicaciones cliente no necesitan más: vuelven a la app a través de
/// <c>/connect/authorize</c> (local), y es OpenIddict quien redirige a su URI de redirección registrada.
/// </summary>
internal static class DireccionLocal
{
    /// <summary>
    /// <paramref name="uri"/> resuelta contra <paramref name="baseUri"/> si queda dentro de ella; si no, <paramref name="baseUri"/>.
    /// Se redirige siempre a la dirección absoluta resultante, así que trucos como <c>/\otro.com</c> no salen del sitio.
    /// </summary>
    public static Uri Resolver(string baseUri, string? uri)
    {
        var raiz = new Uri(baseUri);
        if (string.IsNullOrWhiteSpace(uri))
        {
            return raiz;
        }

        Uri destino;
        try
        {
            destino = new Uri(raiz, uri);
        }
        catch (UriFormatException)
        {
            return raiz;
        }

        bool mismoOrigen = Uri.Compare(raiz, destino, UriComponents.SchemeAndServer, UriFormat.SafeUnescaped, StringComparison.OrdinalIgnoreCase) == 0;
        bool dentroDeLaBase = destino.AbsolutePath.StartsWith(raiz.AbsolutePath, StringComparison.OrdinalIgnoreCase);

        return mismoOrigen && dentroDeLaBase ? destino : raiz;
    }
}
