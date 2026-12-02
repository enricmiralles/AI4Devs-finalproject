using IrregularVerbs.Application.Interfaces;
using MediatR;
using IrregularVerbs.Application.Behaviours.Authorization;

namespace IrregularVerbs.Application.Usuario.Auth.Consentimiento
{
    /// <summary>Datos de la página de consentimiento de OAuth a partir de su token, o null si no es válido o ha caducado.</summary>
    [SinReglasAcceso("Página de consentimiento de OAuth: el token cifrado que emite AuthorizationController es la prueba; la decisión la vuelve a validar /connect/authorize con la sesión.")]
    public sealed record ObtenerConsentimientoOAuthQuery(string? Token) : IQuery<DatosConsentimientoOAuth?>;

    public sealed class ObtenerConsentimientoOAuthHandler(TokenConsentimientoOAuth tokenConsentimiento)
        : IRequestHandler<ObtenerConsentimientoOAuthQuery, DatosConsentimientoOAuth?>
    {
        public Task<DatosConsentimientoOAuth?> Handle(ObtenerConsentimientoOAuthQuery request, CancellationToken cancellationToken)
            => Task.FromResult(tokenConsentimiento.Leer(request.Token));
    }
}
