namespace IrregularVerbsWeb.Controllers;

/// <summary>
/// Excluye una acción (o todo un controller) de <see cref="BaseAPIController"/> de la comprobación de la versión del
/// cliente (<see cref="FiltroVersionCliente"/>): se ejecuta aunque el cliente no esté admitido.
/// </summary>
/// <remarks>
/// Solo para las operaciones con las que un cliente obsoleto averigua que lo está (<c>GET /api/version</c>). A diferencia de
/// <see cref="SinContratoApiAttribute"/>, la acción sigue devolviendo el envoltorio de la API.
/// </remarks>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
public sealed class SinComprobarVersionAttribute : Attribute
{
}
