# Proposal

> Historia de origen: [E01-HU18 — Dar y quitar el perfil de administrador](../../../docs/funcional/epicas/E01-acceso-y-cuentas/E01-HU18-dar-y-quitar-perfil-de-administrador.md).
> La historia se ha vuelto a validar (2026-12-14): RN7, CA9 y CA10.

## Why

La revisión del PR #19 mostró que «siempre queda un administrador» (RN2) solo se garantiza mientras quien actúa tenga su
sesión al día. `ActualizarRolesUsuarioCommand` únicamente impide que alguien se quite el perfil a sí mismo; la autorización sale
de los claims de la sesión, que siguen vivos hasta un minuto (cookie) o hasta que caduca el access token. Un administrador al
que acaban de quitar el perfil puede, con esa sesión, quitárselo al otro y dejar la plataforma sin ninguno. Dos administradores
que se lo quitan a la vez en peticiones concurrentes llegan al mismo resultado.

## What Changes

- **Quitar el perfil de administrador comprueba, con los datos de la BD, que queda al menos otra cuenta administradora
  activa** (RN7; CA9, CA10). Si no, se rechaza todo el cambio de perfiles y la cuenta conserva los suyos.
- **Concurrencia:** el cambio de perfiles se ejecuta en una transacción serializable, de modo que dos retiradas simultáneas no
  pueden dejar a la plataforma sin administrador: una de ellas falla con el error de conflicto que ya existe
  (`SQL_Error_Timeout`) y se puede repetir.
- Ya cumplido y sin cambios: no quitarse uno mismo el perfil ni desactivarse (RN1; `perfiles-de-cuenta` y `estado-de-cuentas`).

## Capabilities

### New Capabilities
- Ninguna.

### Modified Capabilities
- `perfiles-de-cuenta`: el requisito «Siempre queda un administrador» añade que al quitar el perfil a una cuenta tiene que quedar
  otra administradora activa, con sus dos escenarios.

## Impact

- **Aplicación:** `ActualizarRolesUsuarioCommand` (comprobación y nivel de aislamiento `Serializable`).
- **Host:** `FiltroErroresApi` trata el fallo de serialización de PostgreSQL como el conflicto con otra operación que ya
  traduce (`SQL_Error_Timeout`); sin él saldría como 500.
- **Idioma:** clave nueva `SinAdministradorActivo` en `Textos` (es, ca).
- **API y cliente:** sin cambios de contrato (un nuevo código de error 400 de `PUT /api/usuarios/{id}/roles`); no se sube
  `VersionCliente.Actual`.
- **Tests:** unit de Application e integración (`Usuarios/PerfilAdministradorApiTests`).

### Fuera de alcance

- Desactivar a un administrador (E01-HU13) no comprueba que quede otro activo; sería una regla de esa historia.
- Comprobar en cada petición que quien actúa sigue siendo administrador en la BD (autorización con datos del momento).
