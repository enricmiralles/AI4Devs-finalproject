namespace IrregularVerbsWeb.Controllers;

/// <summary>
/// Excluye una acción (o todo un controller) de <see cref="BaseAPIController"/> del contrato común de la API
/// (<c>RespuestaApi</c> y tratamiento centralizado de errores).
/// </summary>
/// <remarks>
/// Solo para operaciones cuyo consumidor no puede interpretar el envoltorio: un fichero que se muestra en un
/// <c>&lt;img&gt;</c> o un enlace de descarga, o el webhook de un sistema externo con su propio formato (p. ej. la
/// validación de suscripciones de Microsoft Graph). La acción excluida MUST tratar sus propios errores, porque
/// <see cref="FiltroErroresApi"/> no actúa sobre ella, y cada uso MUST documentarse en AGENTS.md.
/// </remarks>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
public sealed class SinContratoApiAttribute : Attribute
{
}
