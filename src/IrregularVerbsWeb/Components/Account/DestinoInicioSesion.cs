namespace IrregularVerbsWeb.Components.Account;

/// <summary>
/// A dónde se va tras iniciar sesión: a la dirección pedida o, si no se pidió ninguna página concreta, a «Mis cursos».
/// Que la dirección sea del propio sitio lo comprueba después <see cref="DireccionLocal"/>.
/// </summary>
internal static class DestinoInicioSesion
{
    public const string PorDefecto = "mis-cursos";

    public static string Resolver(string? returnUrl)
        => string.IsNullOrWhiteSpace(returnUrl) || returnUrl == "/" ? PorDefecto : returnUrl;
}
