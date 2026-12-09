using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Usuario;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Identity;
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
        private const int LongitudMinimaPassword = 6;
        private const int LongitudMaximaPassword = 100;

        private readonly UserManager<UsuarioDominio> userManager;
        private readonly AutenticacionSettings autenticacionSettings;
        private readonly GeneradorPassword generadorPassword;
        private readonly ICorreoCredenciales correoCredenciales;
        private readonly TimeProvider timeProvider;

        public CrearUsuarioCommandHandler(
            UserManager<UsuarioDominio> userManager,
            IOptions<AutenticacionSettings> autenticacionSettings,
            GeneradorPassword generadorPassword,
            ICorreoCredenciales correoCredenciales,
            TimeProvider timeProvider)
        {
            this.userManager = userManager;
            this.autenticacionSettings = autenticacionSettings.Value;
            this.generadorPassword = generadorPassword;
            this.correoCredenciales = correoCredenciales;
            this.timeProvider = timeProvider;
        }

        public async Task<CrearUsuarioResultadoDTO> Handle(CrearUsuarioCommand request, CancellationToken cancellationToken)
        {
            CrearUsuarioRequest datos = request.Datos;
            string email = (datos.Email ?? string.Empty).Trim();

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

            if (await this.userManager.FindByEmailAsync(email) != null || await this.userManager.FindByNameAsync(email) != null)
            {
                throw new ValidationException("UsuarioEmailEnUso", string.Empty, null);
            }

            var usuario = new UsuarioDominio(email, email, this.timeProvider.GetLocalNow().DateTime, (datos.Nombre ?? string.Empty).Trim(),
                string.IsNullOrWhiteSpace(datos.Apellidos) ? null : datos.Apellidos.Trim(), string.Empty);

            // Contraseña enviada por correo: aleatoria, con el cambio obligatorio en el primer inicio de sesión. El email se
            // da por confirmado, porque la contraseña solo llega a ese buzón: quien entra con ella demuestra que es suyo.
            string? password = datos.Password;
            if (datos.EnviarCredencialesPorCorreo)
            {
                password = this.generadorPassword.Generar();
                usuario.EmailConfirmed = true;
            }

            if (datos.ExigirCambioPassword || datos.EnviarCredencialesPorCorreo)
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

            // Se envía dentro de la transacción: si el correo falla, la cuenta no llega a crearse.
            if (datos.EnviarCredencialesPorCorreo)
            {
                await this.correoCredenciales.EnviarCuentaCreadaAsync(
                    email, NombrePersona.Mostrar(usuario.Nombre, usuario.Apellidos, email), password!, cancellationToken);
            }

            return new CrearUsuarioResultadoDTO { IdUsuario = usuario.Id };
        }

        private void ValidarPassword(CrearUsuarioRequest datos)
        {
            if (!this.autenticacionSettings.LocalUsers)
            {
                // Sin usuarios locales la cuenta no tiene contraseña: entra con un proveedor externo.
                if (!string.IsNullOrEmpty(datos.Password) || datos.ExigirCambioPassword || datos.EnviarCredencialesPorCorreo)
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
