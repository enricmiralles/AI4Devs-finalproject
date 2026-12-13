# Proposal

> Historia de origen: [E01-HU13 — Desactivar, reactivar y desbloquear cuentas](../../../docs/funcional/epicas/E01-acceso-y-cuentas/E01-HU13-desactivar-reactivar-y-desbloquear-cuentas.md).
> La historia está `Validada` (2026-12-13).

## Why

La cuenta inactiva ya existe y el inicio de sesión la respeta, pero nadie puede desactivar ni reactivar una cuenta: el listado
solo ofrece «Bloquear» (un bloqueo indefinido que se confunde con el bloqueo temporal por intentos fallidos) y «Eliminar», que
la historia prohíbe. Esta historia separa las dos situaciones y hace de la desactivación la única forma de dar de baja a alguien.

## What Changes

- El administrador puede **desactivar** una cuenta (R1, R6): deja de poder entrar, conserva todos sus datos y sus sesiones
  abiertas se cierran como mucho en el minuto siguiente (R2). No se puede desactivar la propia cuenta, sí la de otro
  administrador (RN1). No se avisa a la persona (RN3).
- El administrador puede **reactivar** una cuenta inactiva (R3): vuelve a entrar con su contraseña, conserva sus datos y se
  levanta el bloqueo temporal que tuviera.
- El administrador sigue pudiendo **desbloquear** una cuenta bloqueada temporalmente (R4), ahora como acción distinta de
  reactivar (RN2).
- **BREAKING**: desaparece el bloqueo indefinido del administrador («Bloquear»); su papel lo cumple «Desactivar». Las cuentas
  que hoy estén bloqueadas así pasan a inactivas (ADR-T-0007).
- **BREAKING**: desaparece la opción de **eliminar** cuentas (R9, CA11), en la pantalla y en la API.
- El listado muestra la **situación** de cada cuenta (activa, inactiva, bloqueada temporalmente o pendiente de confirmar el
  correo), con «inactiva» por encima de las demás (R5, R7); se filtra por situación y por defecto muestra todas (CA6, CA7).

## Capabilities

### New Capabilities
- `estado-de-cuentas`: situaciones de una cuenta para la administración (activa, inactiva, bloqueada temporalmente, pendiente
  de confirmar el correo), desactivar, reactivar y desbloquear, cómo las muestra y filtra el listado y que las cuentas no se
  eliminan.

### Modified Capabilities
- `bloqueo-temporal-de-acceso`: el requisito «Levantamiento del bloqueo antes de tiempo» deja de marcar la reactivación como
  fuera de alcance; reactivar levanta el bloqueo (R3, CA9).

## Impact

- **Dominio**: `Usuario.Desactivar`/`Reactivar` (ya existen) pasan a usarse.
- **Aplicación** (`AdministracionUsuarios`): commands nuevos de desactivar y reactivar; desaparecen `BloquearUsuarioCommand` y
  `EliminarUsuarioCommand`; `ListarUsuariosAdministracionQuery` y `UsuarioParaAdministracion` devuelven si la cuenta está activa.
- **Infraestructura**: `RepositoryUsuario.ListarParaAdministracion`; migración de datos de `DbContext` que convierte el bloqueo
  indefinido en cuenta inactiva.
- **API**: `UsuariosController` cambia endpoints (nuevos de activación; se retiran `POST/DELETE .../bloqueo` de bloqueo
  indefinido y `DELETE /api/usuarios/{id}`); `UsuarioAdministracionDTO` cambia. Exige subir `VersionCliente.Actual` y `Version`.
- **Cliente**: `Usuarios.razor` (estado, filtro, acciones) y `IUsuariosService`.
- **Idioma**: claves nuevas y retiradas en `Textos` (es, ca).
- **Tests**: unit de Application, integración (`Usuarios/*`, `Cuentas/BloqueoCuentaTests`, `Cuentas/RevocacionSesionTests`).
- **Docs**: `backend.md` ("Administración de usuarios y roles") y `autenticacion.md` ("Revocación de sesiones", "Cuenta
  inactiva"), con confirmación del usuario.

### Fuera de alcance

- Que el profesor desactive, reactive y desbloquee a sus alumnos (E03-HU07), y por tanto la parte de RN4 que le toca.
- Desactivar elimina la vinculación con Google (movido a E10-HU04).
- Cambios en el mensaje de cuenta inactiva al entrar: ya cubierto por `acceso-con-contrasena` (E01-HU01).
