using IrregularVerbs.Application.Interfaces;
using IrregularVerbsWeb.Client;

namespace IrregularVerbsWeb.InfrastructureWeb;

/// <summary>
/// Versiones del cliente que admite el servidor, según la entrada <c>Version</c> de la configuración. Se lee en cada
/// consulta, de modo que un cambio de <c>appsettings.json</c> (<c>reloadOnChange</c>) se aplica sin reiniciar. La versión
/// que sirve el despliegue es la del cliente que referencia el host (<see cref="VersionCliente.Actual"/>).
/// </summary>
public sealed class VersionesCliente : IVersionesCliente
{
    private readonly IConfiguration configuracion;

    public VersionesCliente(IConfiguration configuracion)
    {
        this.configuracion = configuracion;
    }

    public string VersionActual => VersionCliente.Actual;

    public bool EstaAdmitida(string? version)
        => !string.IsNullOrEmpty(version) && Admitidas(this.configuracion).Contains(version, StringComparer.Ordinal);

    /// <summary>Lista de versiones admitidas de la configuración (vacía si no hay entrada <c>Version</c>).</summary>
    public static string[] Admitidas(IConfiguration configuracion)
        => configuracion.GetSection("Version").Get<string[]>() ?? [];
}
