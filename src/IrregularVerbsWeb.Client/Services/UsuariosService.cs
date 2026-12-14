using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.Usuarios;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using IrregularVerbsWeb.Client.Services.Sincronizacion;
using RecursosApp = IrregularVerbs.Idioma.Textos;

namespace IrregularVerbsWeb.Client.Services;

public sealed class UsuariosService : ApiServiceBase, IUsuariosService
{
    public UsuariosService(IHttpClientFactory httpClientFactory, IStringLocalizer<RecursosApp> localizer, NavigationManager navigation, ConexionSincronizacion conexionSincronizacion)
        : base(httpClientFactory, localizer, navigation, conexionSincronizacion)
    {
    }

    public Task<RespuestaApi<AdministracionUsuariosDTO>> ListarAsync() => this.GetAsync<AdministracionUsuariosDTO>("usuarios");

    public Task<RespuestaApi<CrearUsuarioResultadoDTO>> CrearAsync(CrearUsuarioRequest datos)
        => this.PostAsync<CrearUsuarioResultadoDTO>("usuarios", datos);

    public Task<RespuestaApi> EditarAsync(int idUsuario, EditarUsuarioRequest datos) => this.PutAsync($"usuarios/{idUsuario}", datos);

    public Task<RespuestaApi> ReenviarConfirmacionCorreoAsync(int idUsuario) => this.PostAsync($"usuarios/{idUsuario}/confirmacion-correo");

    public Task<RespuestaApi> DesactivarAsync(int idUsuario) => this.PostAsync($"usuarios/{idUsuario}/desactivacion");

    public Task<RespuestaApi> ReactivarAsync(int idUsuario) => this.DeleteAsync($"usuarios/{idUsuario}/desactivacion");

    public Task<RespuestaApi> DesbloquearAsync(int idUsuario) => this.DeleteAsync($"usuarios/{idUsuario}/bloqueo");

    public Task<RespuestaApi> ExigirCambioPasswordAsync(int idUsuario) => this.PostAsync($"usuarios/{idUsuario}/cambio-password");

    public Task<RespuestaApi> RestablecerPasswordAsync(int idUsuario) => this.PostAsync($"usuarios/{idUsuario}/restablecimiento-password");

    public Task<RespuestaApi> FijarPasswordAsync(int idUsuario, FijarPasswordUsuarioRequest datos) => this.PostAsync($"usuarios/{idUsuario}/password", datos);

    public Task<RespuestaApi<RolesUsuarioDTO>> ActualizarRolesAsync(int idUsuario, IReadOnlyCollection<string> roles)
        => this.PutAsync<RolesUsuarioDTO>($"usuarios/{idUsuario}/roles", new ActualizarRolesUsuarioRequest { Roles = roles.ToList() });
}
