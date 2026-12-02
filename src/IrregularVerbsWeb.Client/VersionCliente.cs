namespace IrregularVerbsWeb.Client;

/// <summary>
/// Versión del cliente WebAssembly. Es una constante compilada en el ensamblado que descarga el navegador, así que no
/// cambia hasta que la persona carga de nuevo la aplicación. Se sube a mano (formato <c>yyyyMMdd</c>) en cada versión que
/// lo justifique y MUST figurar en la entrada <c>Version</c> de <c>appsettings.json</c> del servidor: si no, la aplicación
/// no arranca.
/// </summary>
public static class VersionCliente
{
    /// <summary>Versión de este cliente; la envía en la cabecera <c>X-Version-Cliente</c> en cada llamada a <c>/api/*</c>.</summary>
    public const string Actual = "20261202";

    /// <summary>Cabecera HTTP con la que el cliente WebAssembly informa de su versión.</summary>
    public const string Cabecera = "X-Version-Cliente";
}
