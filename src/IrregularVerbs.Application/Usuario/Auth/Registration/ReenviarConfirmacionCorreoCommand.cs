using IrregularVerbs.Application.Behaviours.Authorization;
using System.Text.Encodings.Web;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace IrregularVerbs.Application.Usuario.Auth.Registration
{
    /// <summary>
    /// Reenvía el enlace de confirmación a la cuenta que identifica el token de la página «Cuenta pendiente de activación»
    /// (E01-HU17). Si ya hay un enlace vigente no envía nada (R3); si no, renueva el sello de seguridad (el enlace anterior deja
    /// de valer, R4), envía el correo y registra el envío. Un fallo del envío se informa en el resultado (R7).
    /// </summary>
    [SinReglasAcceso("Flujo de cuenta anterior a la sesión: lo llaman las páginas de Identity antes de que exista la sesión.")]
    public sealed record ReenviarConfirmacionCorreoCommand(string? Token) : ICommand<ReenvioConfirmacionResultado>;

    /// <summary>Qué ha pasado al pedir que se reenvíe el correo de confirmación.</summary>
    public enum ReenvioConfirmacionResultado
    {
        /// <summary>Se ha enviado un correo nuevo con un enlace nuevo.</summary>
        Enviado,

        /// <summary>Ya hay un enlace vigente: no se envía nada hasta que caduque.</summary>
        YaVigente,

        /// <summary>La cuenta ya ha confirmado su correo: puede iniciar sesión.</summary>
        YaConfirmado,

        /// <summary>El correo no se ha podido enviar y no queda ningún enlace vigente.</summary>
        FalloEnvio,

        /// <summary>El token de la página no es válido o ha caducado, o la cuenta ya no existe.</summary>
        TokenNoValido,
    }

    public sealed class ReenviarConfirmacionCorreoHandler(
        UserManager<IrregularVerbs.Domain.Usuario.Usuario> userManager,
        IEmailSender<IrregularVerbs.Domain.Usuario.Usuario> emailSender,
        IDireccionPublica direccionPublica,
        TokenCorreoSinConfirmar tokenCorreoSinConfirmar,
        IOptions<AutenticacionSettings> autenticacionSettings,
        TimeProvider timeProvider,
        ILogger<ReenviarConfirmacionCorreoHandler> logger)
        : IRequestHandler<ReenviarConfirmacionCorreoCommand, ReenvioConfirmacionResultado>
    {
        public async Task<ReenvioConfirmacionResultado> Handle(ReenviarConfirmacionCorreoCommand request, CancellationToken cancellationToken)
        {
            string? userId = tokenCorreoSinConfirmar.Leer(request.Token);
            var user = userId is null ? null : await userManager.FindByIdAsync(userId);

            if (user is null)
            {
                return ReenvioConfirmacionResultado.TokenNoValido;
            }

            string? email = await userManager.GetEmailAsync(user);

            if (email is null || await userManager.IsEmailConfirmedAsync(user))
            {
                return ReenvioConfirmacionResultado.YaConfirmado;
            }

            var duracion = TimeSpan.FromMinutes(autenticacionSettings.Value.ConfirmarEmail.MinutosEnlace);
            var ahora = timeProvider.GetUtcNow();
            if (await EnlaceConfirmacionVigente.EstaVigenteAsync(userManager, user, ahora, duracion))
            {
                return ReenvioConfirmacionResultado.YaVigente;
            }

            // El sello nuevo invalida el enlace anterior (R4). El enlace se construye con la dirección pública, no con el host de
            // la petición (ADR-T-0006); «Continuar» lleva a la página de inicio.
            await userManager.UpdateSecurityStampAsync(user);
            string enlace = await EnlaceConfirmacionCorreo.ConstruirAsync(userManager, direccionPublica, user);

            try
            {
                await emailSender.SendConfirmationLinkAsync(user, email, HtmlEncoder.Default.Encode(enlace));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "No se pudo reenviar el correo de confirmación de la cuenta {Email}", email);

                return ReenvioConfirmacionResultado.FalloEnvio;
            }

            // Después de enviar: si el envío falla no queda como vigente un enlace que nadie ha recibido (R7).
            await EnlaceConfirmacionVigente.RegistrarAsync(userManager, user, ahora);

            return ReenvioConfirmacionResultado.Enviado;
        }
    }
}
