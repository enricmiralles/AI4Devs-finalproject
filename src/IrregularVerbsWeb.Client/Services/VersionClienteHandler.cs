namespace IrregularVerbsWeb.Client.Services;

/// <summary>
/// Añade la versión del cliente (<see cref="VersionCliente.Actual"/>) en la cabecera <see cref="VersionCliente.Cabecera"/> de
/// cada llamada del <c>"ApiClient"</c> del navegador. Solo se encadena en el cliente WebAssembly: el código que se ejecuta
/// en el servidor es siempre el desplegado y no debe rechazarse por versión.
/// </summary>
public sealed class VersionClienteHandler : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.Remove(VersionCliente.Cabecera);
        request.Headers.Add(VersionCliente.Cabecera, VersionCliente.Actual);

        return base.SendAsync(request, cancellationToken);
    }
}
