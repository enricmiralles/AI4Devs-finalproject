using IrregularVerbs.Application.Configuration;

namespace IrregularVerbsWeb.Components.Account
{
    /// <summary>
    /// Filtra las páginas de cuenta según <see cref="AutenticacionSettings"/>, tanto si se abren por URL como si se envía su
    /// formulario:
    /// <list type="bullet">
    /// <item>Sin registro (<c>UserRegistration = false</c>): las páginas de registro responden 404 (página de error).</item>
    /// <item>Sin usuarios locales (<c>LocalUsers = false</c>): las páginas de acceso que solo sirven a usuarios locales
    /// redirigen al inicio de sesión, donde se elige el proveedor externo; las de gestión de la cuenta que solo sirven a
    /// usuarios locales (contraseña y verificación en dos pasos) responden 404.</item>
    /// <item>Sin proveedor de correo real (<c>EmailProvider:Provider = None</c>): las páginas de recuperación de la
    /// contraseña redirigen al inicio de sesión, porque el enlace no llegaría nunca.</item>
    /// </list>
    /// </summary>
    public static class DisponibilidadPaginasCuenta
    {
        private static readonly string[] PaginasRegistro =
        [
            "/Account/Register",
            "/Account/RegisterConfirmation",
        ];

        private static readonly string[] PaginasAccesoLocal =
        [
            "/Account/Register",
            "/Account/RegisterConfirmation",
            "/Account/ForgotPassword",
            "/Account/ForgotPasswordConfirmation",
            "/Account/ResetPassword",
            "/Account/ResetPasswordConfirmation",
            "/Account/InvalidPasswordReset",
            "/Account/LoginWith2fa",
            "/Account/LoginWithRecoveryCode",
            "/Account/CorreoSinConfirmar",
            "/Account/CambioPasswordObligatorio",
        ];

        private static readonly string[] PaginasRecuperacionPassword =
        [
            "/Account/ForgotPassword",
            "/Account/ForgotPasswordConfirmation",
            "/Account/ResetPassword",
            "/Account/ResetPasswordConfirmation",
            "/Account/InvalidPasswordReset",
        ];

        private static readonly string[] PaginasGestionLocal =
        [
            "/Account/Manage/ChangePassword",
            "/Account/Manage/SetPassword",
            "/Account/Manage/TwoFactorAuthentication",
            "/Account/Manage/EnableAuthenticator",
            "/Account/Manage/ResetAuthenticator",
            "/Account/Manage/GenerateRecoveryCodes",
            "/Account/Manage/Disable2fa",
        ];

        /// <summary>
        /// Añade el filtro al pipeline. Con usuarios locales, registro activo y proveedor de correo real no añade nada.
        /// </summary>
        public static IApplicationBuilder UseDisponibilidadPaginasCuenta(this IApplicationBuilder app, AutenticacionSettings settings, bool hayProveedorCorreo)
        {
            if (settings.LocalUsers && settings.UserRegistration && hayProveedorCorreo)
            {
                return app;
            }

            return app.Use(async (context, next) =>
            {
                PathString ruta = context.Request.Path;

                if ((!settings.UserRegistration && Coincide(ruta, PaginasRegistro))
                    || (!settings.LocalUsers && Coincide(ruta, PaginasGestionLocal)))
                {
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    return;
                }

                if ((!settings.LocalUsers && Coincide(ruta, PaginasAccesoLocal))
                    || (!hayProveedorCorreo && Coincide(ruta, PaginasRecuperacionPassword)))
                {
                    context.Response.Redirect("/Account/Login");
                    return;
                }

                await next();
            });
        }

        private static bool Coincide(PathString ruta, string[] paginas)
        {
            return paginas.Any(p => ruta.Equals(p, StringComparison.OrdinalIgnoreCase));
        }
    }
}
