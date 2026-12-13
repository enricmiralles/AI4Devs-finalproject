using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Usuario;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;
using ValidadorEmail = IrregularVerbs.Domain.Usuario.ValidadorEmail;

namespace IrregularVerbs.Application.AdministracionUsuarios.Commands
{
    /// <summary>
    /// Alta de una cuenta por el Administrador, con el email como nombre de usuario y el email sin confirmar.
    /// <list type="bullet">
    /// <item>Con usuarios locales (Autenticacion:LocalUsers): con una contraseña inicial escrita por el Administrador
    /// (opcionalmente exigiendo que la persona la cambie en su primer inicio de sesión) o, si hay proveedor de correo real,
    /// con una contraseña aleatoria que se envía por correo y que la persona tendrá que cambiar al entrar.</item>
    /// <item>Sin usuarios locales: sin contraseña. La persona entra con un proveedor externo con el mismo email, que se
    /// vincula a la cuenta automáticamente.</item>
    /// </list>
    /// Es independiente de Autenticacion:UserRegistration: el Administrador siempre puede dar de alta cuentas.
    /// </summary>
    [AuthorizeActions(Rol.Administrador)]
    public class CrearUsuarioCommand : IRequest<CrearUsuarioResultadoDTO>
    {
        public CrearUsuarioCommand(CrearUsuarioRequest datos)
        {
            this.Datos = datos;
        }

        public CrearUsuarioRequest Datos { get; private set; }
    }

    public class CrearUsuarioCommandHandler : IRequestHandler<CrearUsuarioCommand, CrearUsuarioResultadoDTO>
    {
        private const int LongitudMaximaDatos = 200;
        private const int LongitudMinimaPassword = 6;
        private const int LongitudMaximaPassword = 100;

        private readonly UserManager<UsuarioDominio> userManager;
        private readonly AutenticacionSettings autenticacionSettings;
        private readonly GeneradorPassword generadorPassword;
        private readonly ICorreoCredenciales correoCredenciales;
        private readonly TimeProvider timeProvider;
        private readonly IEmailSender<UsuarioDominio> emailSender;
        private readonly IDireccionPublica direccionPublica;
        private readonly ILogger<CrearUsuarioCommandHandler> logger;

        public CrearUsuarioCommandHandler(
            UserManager<UsuarioDominio> userManager,
            IOptions<AutenticacionSettings> autenticacionSettings,
            GeneradorPassword generadorPassword,
            ICorreoCredenciales correoCredenciales,
            TimeProvider timeProvider,
            IEmailSender<UsuarioDominio> emailSender,
            IDireccionPublica direccionPublica,
            ILogger<CrearUsuarioCommandHandler> logger)
        {
            this.userManager = userManager;
            this.autenticacionSettings = autenticacionSettings.Value;
            this.generadorPassword = generadorPassword;
            this.correoCredenciales = correoCredenciales;
            this.timeProvider = timeProvider;
            this.emailSender = emailSender;
            this.direccionPublica = direccionPublica;
            this.logger = logger;
        }

        public async Task<CrearUsuarioResultadoDTO> Handle(CrearUsuarioCommand request, CancellationToken cancellationToken)
        {
            CrearUsuarioRequest datos = request.Datos;
            // E01-HU06 RN7: el correo se compara y se guarda sin espacios y en minúsculas.
            string email = (datos.Email ?? string.Empty).Trim().ToLowerInvariant();
            string nombre = (datos.Nombre ?? string.Empty).Trim();
            string apellidos = (datos.Apellidos ?? string.Empty).Trim();

            // Las mismas reglas que los atributos del DTO: la API se puede llamar sin el formulario.
            if (nombre.Length == 0)
            {
                throw new ValidationException("UsuarioNombreObligatorio", string.Empty, null);
            }

            if (apellidos.Length == 0)
            {
                throw new ValidationException("UsuarioApellidosObligatorios", string.Empty, null);
            }

            if (email.Length > LongitudMaximaDatos || nombre.Length > LongitudMaximaDatos || apellidos.Length > LongitudMaximaDatos)
            {
                throw new ValidationException("UsuarioDatoDemasiadoLargo", string.Empty, null);
            }

            if (!ValidadorEmail.EsValido(email))
            {
                throw new ValidationException("UsuarioEmailInvalido", string.Empty, null);
            }

            // El correo es el nombre de usuario, que no admite acentos ni otros caracteres especiales.
            if (!IrregularVerbs.Shared.NombreUsuario.CaracteresValidos(email))
            {
                throw new ValidationException("UsuarioEmailConAcentos", string.Empty, null);
            }

            this.ValidarPassword(datos);

            // E01-HU08: un perfil desconocido rechaza el alta antes de crear nada.
            List<string> roles = RolesSolicitados.Normalizar(datos.Roles);

            if (await this.userManager.FindByEmailAsync(email) != null || await this.userManager.FindByNameAsync(email) != null)
            {
                throw new ValidationException("UsuarioEmailEnUso", string.Empty, null);
            }

            var usuario = new UsuarioDominio(email, email, this.timeProvider.GetLocalNow().DateTime, nombre, apellidos);

            // Invitación: contraseña aleatoria, con el cambio obligatorio en el primer inicio de sesión. Si la instalación no
            // exige confirmar el correo se da por confirmado, porque la contraseña solo llega a ese buzón; si lo exige, la
            // cuenta queda sin confirmar y la persona recibe también el correo de confirmación (E01-HU06 R7).
            string? password = datos.Password;
            if (datos.EnviarCredencialesPorCorreo)
            {
                password = this.generadorPassword.Generar();
                usuario.EmailConfirmed = !this.autenticacionSettings.ExigeConfirmarEmail;
            }

            // Solo la invitación obliga a cambiar la contraseña. La contraseña permanente escrita por el Administrador no lleva la
            // marca (E01-HU07 R3).
            if (datos.EnviarCredencialesPorCorreo)
            {
                usuario.ExigirCambioPassword();
            }

            IdentityResult resultado = this.autenticacionSettings.LocalUsers
                ? await this.userManager.CreateAsync(usuario, password!)
                : await this.userManager.CreateAsync(usuario);

            if (!resultado.Succeeded)
            {
                // Las reglas de contraseña de Identity: la clave da el contexto y el detalle va como texto alternativo.
                throw new ValidationException("UsuarioNoCreado", string.Join(Environment.NewLine, resultado.Errors.Select(e => e.Description)), null);
            }

            // Los perfiles elegidos se asignan en la misma transacción: si falla algo, no queda la cuenta (E01-HU08 R1).
            if (roles.Count > 0)
            {
                CuentaAdministrada.Comprobar(await this.userManager.AddToRolesAsync(usuario, roles));
            }

            // Los correos se envían dentro de la transacción: si alguno falla, la cuenta no llega a crearse (R10).
            if (datos.EnviarCredencialesPorCorreo)
            {
                await this.EnviarAsync(email, () => this.correoCredenciales.EnviarCuentaCreadaAsync(
                    email, NombrePersona.Mostrar(usuario.Nombre, usuario.Apellidos, email), password!, cancellationToken));
            }

            // Si la instalación exige confirmar el correo y la cuenta nace sin confirmar (invitación o contraseña permanente),
            // la persona recibe el correo de confirmación, sin la contraseña (E01-HU06 R7, E01-HU07 R2).
            if (this.autenticacionSettings.ExigeConfirmarEmail && !usuario.EmailConfirmed)
            {
                string enlace = await EnlaceConfirmacionCorreo.ConstruirAsync(this.userManager, this.direccionPublica, usuario);
                await this.EnviarAsync(email, () => this.emailSender.SendConfirmationLinkAsync(
                    usuario, email, System.Text.Encodings.Web.HtmlEncoder.Default.Encode(enlace)));
            }

            return new CrearUsuarioResultadoDTO { IdUsuario = usuario.Id };
        }

        /// <summary>Un fallo al enviar un correo se registra y llega a la persona como un error entendible; sin detalle técnico.</summary>
        private async Task EnviarAsync(string email, Func<Task> envio)
        {
            try
            {
                await envio();
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "No se pudo enviar el correo de alta de la cuenta {Email}", email);
                throw new ValidationException("UsuarioCorreoNoEnviado", string.Empty, null);
            }
        }

        private void ValidarPassword(CrearUsuarioRequest datos)
        {
            if (!this.autenticacionSettings.LocalUsers)
            {
                // Sin usuarios locales la cuenta no tiene contraseña: entra con un proveedor externo.
                if (!string.IsNullOrEmpty(datos.Password) || datos.EnviarCredencialesPorCorreo)
                {
                    throw new ValidationException("UsuarioPasswordNoAdmitida", string.Empty, null);
                }

                return;
            }

            if (datos.EnviarCredencialesPorCorreo)
            {
                // La contraseña la genera el sistema: el Administrador no la escribe.
                if (!string.IsNullOrEmpty(datos.Password))
                {
                    throw new ValidationException("UsuarioPasswordConEnvioPorCorreo", string.Empty, null);
                }

                if (!this.correoCredenciales.Disponible)
                {
                    throw new ValidationException("UsuarioEnvioCorreoNoDisponible", string.Empty, null);
                }

                return;
            }

            if (string.IsNullOrEmpty(datos.Password))
            {
                throw new ValidationException("UsuarioPasswordObligatoria", string.Empty, null);
            }

            if (datos.Password.Length < LongitudMinimaPassword || datos.Password.Length > LongitudMaximaPassword)
            {
                throw new ValidationException("UsuarioPasswordLongitud", string.Empty, null);
            }
        }
    }
}
