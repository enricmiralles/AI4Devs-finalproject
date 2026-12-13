# Design

Reglas de código aplicables: [backend.md](../../../docs/dev-standards/backend.md) ("Administración de usuarios y roles"),
[autenticacion.md](../../../docs/dev-standards/autenticacion.md) ("Revocación de sesiones"),
[frontend.md](../../../docs/dev-standards/frontend.md), [localizacion.md](../../../docs/dev-standards/localizacion.md) y
[tests.md](../../../docs/dev-standards/tests.md). Motivación y alcance: `proposal.md`; requisitos: `specs/perfiles-de-cuenta`.
Parte de `e01-hu08-elegir-perfiles-al-crear-cuenta` (`Rol.Profesor`), que se implementa antes.

## Context

- **Ventana «Roles».** `RolesUsuarioModal` (botón «Roles» de cada fila de `Usuarios.razor`) muestra un switch por rol de
  `RolesDisponibles` y envía el conjunto final con `PUT /api/usuarios/{id}/roles` (`ActualizarRolesUsuarioCommand`). Es la
  única acción de roles del listado: R1 ya se cumple. En la cuenta propia el switch de Administrador sale desactivado y el
  command rechaza retirárselo (`RolAdministradorPropio`).
- **Sin cierre de sesiones.** El command calcula `aAsignar`/`aRetirar` y llama a `AddToRolesAsync`/`RemoveFromRolesAsync`,
  pero no renueva el sello de seguridad. El aviso del modal (`RolesModalAviso`) dice que el cambio se aplica al siguiente
  inicio de sesión.
- **Cierre de sesiones existente.** Bloquear, restablecer la contraseña o exigir su cambio renuevan el sello con
  `UpdateSecurityStampAsync`: refresh tokens rechazados al instante, cookie y circuito de Server en ≤ 1 minuto
  (revalidación), access tokens hasta que caducan ("Revocación de sesiones" de autenticacion.md).
- `CuentaAdministrada.ObtenerAsync` no mira si la cuenta está activa ni confirmada: los roles de una cuenta inactiva o
  pendiente ya se pueden cambiar (RN5); el login sigue rechazándola.

## Goals / Non-Goals

**Goals:** cerrar las sesiones cuando cambian los roles, solo entonces; textos de la ventana coherentes con ello y con el
vocabulario de las historias («perfiles»).

**Non-Goals:** reglas de cursos activos (E03-HU13); cambiar las reglas del perfil de administrador más allá del cierre de
sesiones (E01-HU18); avisar a la persona.

## Decisions

1. **Renovar el sello solo si hay cambios.** Si `aAsignar` o `aRetirar` no están vacíos, tras aplicarlos
   `ActualizarRolesUsuarioCommand` llama a `UpdateSecurityStampAsync` en la misma transacción. Sin cambios no escribe nada
   (CA7). Es el mismo mecanismo que el resto de acciones que cierran sesiones, así que el plazo es el ya documentado («como
   mucho en el minuto siguiente»).
   - Alternativa descartada: no cerrar sesiones y dejar que la revalidación de la cookie refresque los roles — la historia
     pide cerrar la sesión, y los refresh tokens conservarían los roles anteriores hasta renovarse.
2. **También la cuenta propia.** Si el administrador cambia sus propios roles (solo el de profesor), su sesión se cierra como
   la de cualquiera (RN4, aceptado al validar la historia). No se usa `RefreshSignInAsync`: el command no tiene `HttpContext`
   y la historia acepta volver a iniciar sesión.
3. **Vale para cualquier rol.** El cierre se aplica a todo cambio de roles, también al de administrador; E01-HU18 lo recoge
   en su historia.
4. **Textos «Perfiles».** `UsuariosRoles` → «Perfiles», `RolesModalTitulo` → «Perfiles de {0}», `UsuariosRolesGuardados` →
   «Perfiles actualizados.» y `RolesModalAviso` → «Si cambias algún perfil, sus sesiones abiertas se cerrarán como mucho en
   un minuto y tendrá que volver a iniciar sesión.» (es y ca). Las claves no cambian de nombre.

No se propone ningún ADR: es la aplicación del mecanismo de revocación de sesiones que ya existe.

## Risks / Trade-offs

- [Los access tokens ya emitidos conservan los roles anteriores hasta que caducan] → mismo comportamiento que el resto de
  acciones de revocación, ya documentado; el cliente Blazor usa la cookie.
- [El administrador que se cambia el perfil de profesor pierde su sesión] → aceptado en la historia (RN4, CA3, CA6).
