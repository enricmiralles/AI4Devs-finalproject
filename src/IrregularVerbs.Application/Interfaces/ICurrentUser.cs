namespace IrregularVerbs.Application.Interfaces
{
    public interface ICurrentUser
    {
        public Task<int> GetUserId(CancellationToken cancellationToken);

        public string GetUserName();

        /// <summary>
        /// Hay una sesión (cookie o token de acceso) asociada a la llamada, sea de una persona o de una aplicación (token de
        /// <c>client_credentials</c>).
        /// </summary>
        public bool EstaAutenticado { get; }

        /// <summary>
        /// La sesión identifica a una persona con cuenta (cookie o token de un flujo con persona), no a una aplicación. Solo
        /// entonces tienen sentido <see cref="GetUserId"/> y los datos de la cuenta.
        /// </summary>
        public bool EsUsuario { get; }

        /// <summary>Evalúa una política de autorización (<c>Politicas</c> o la de un <c>Rol</c>) con la persona actual.</summary>
        public Task<bool> CumplePoliticaAsync(string politica);

        /// <summary>Primer valor del claim de ese tipo de la persona actual, o <c>null</c> si no lo tiene.</summary>
        public string? ObtenerClaim(string tipo);

        /// <summary>Todos los valores del claim de ese tipo de la persona actual.</summary>
        public IReadOnlyList<string> ObtenerClaims(string tipo);
    }
}
