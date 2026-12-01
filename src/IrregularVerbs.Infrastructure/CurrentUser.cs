using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Usuario.IRepositories;
using IrregularVerbs.Domain.Usuario;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace IrregularVerbs.Infrastructure
{
    public class CurrentUser : ICurrentUser
    {
        private readonly ILogger<CurrentUser> _log;
        private readonly IHttpRequestInfo _info;
        private readonly IRepositoryUsuario _repositoryUsuario;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IAuthorizationService _authorizationService;

        public CurrentUser(
            IHttpRequestInfo info,
            IRepositoryUsuario repositoryUsuario,
            IHttpContextAccessor httpContextAccessor,
            IAuthorizationService authorizationService,
            ILogger<CurrentUser> log)
        {
            _info = info;
            _repositoryUsuario = repositoryUsuario;
            _httpContextAccessor = httpContextAccessor;
            _authorizationService = authorizationService;
            _log = log;
        }

        public async Task<int> GetUserId(CancellationToken cancellationToken)
        {
            // La sesión de una aplicación no tiene cuenta: sin esta comprobación se buscaría una cuenta con el nombre de la
            // aplicación (su DisplayName) y, si coincidiera, la aplicación actuaría como esa persona.
            if (!EsUsuario)
            {
                throw EstaAutenticado ? new IrregularVerbs.Shared.Exceptions.ForbidenException() : new UnauthorizedAccessException();
            }

            string username = GetUserName();          // ①

            _log.LogDebug("[CurrentUser] Name en HttpContext = '{Username}'", username ?? "NULL");

            if (string.IsNullOrWhiteSpace(username))
            {
                _log.LogError("[CurrentUser] HttpContext.User.Identity.Name vino NULL o vacío");
                throw new InvalidOperationException("Usuario no autenticado (Name es null).");
            }

            Usuario usuario = await _repositoryUsuario.Get(username, cancellationToken); // ②

            _log.LogDebug("[CurrentUser] Usuario en BD = '{Usuario}'", usuario?.UserName ?? "NULL");

            if (usuario == null)
            {
                _log.LogError("[CurrentUser] El usuario '{Username}' no existe en la base de datos.", username);
                throw new InvalidOperationException($"El usuario '{username}' no existe en la base de datos.");
            }

            return usuario.Id;                       // ③
        }

        public string GetUserName()
        {
            return _info.GetUserName();              // ④
        }


        public bool EstaAutenticado => this.Principal?.Identity?.IsAuthenticated == true;

        // La cookie de Identity lleva el id de la cuenta en NameIdentifier y un token con persona, en sub. Un token de
        // client_credentials lleva en sub el client_id de la aplicación (AuthorizationController.Exchange), igual que su
        // claim client_id: es la sesión de una aplicación, no de una persona.
        public bool EsUsuario
        {
            get
            {
                if (!EstaAutenticado)
                {
                    return false;
                }

                string? idCuenta = this.Principal!.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                    ?? this.Principal.FindFirst("sub")?.Value;

                return !string.IsNullOrEmpty(idCuenta) && idCuenta != this.Principal.FindFirst("client_id")?.Value;
            }
        }

        public async Task<bool> CumplePoliticaAsync(string politica)
        {
            // Sin HttpContext (procesos en segundo plano) no hay persona: no se cumple ninguna política.
            if (this.Principal == null)
            {
                return false;
            }

            AuthorizationResult resultado = await _authorizationService.AuthorizeAsync(this.Principal, politica);

            return resultado.Succeeded;
        }

        public string? ObtenerClaim(string tipo)
        {
            return this.Principal?.FindFirst(tipo)?.Value;
        }

        public IReadOnlyList<string> ObtenerClaims(string tipo)
        {
            return this.Principal?.FindAll(tipo).Select(c => c.Value).ToList() ?? [];
        }

        private System.Security.Claims.ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;
    }
}
