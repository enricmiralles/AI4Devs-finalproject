# Proposal

> Historia de origen: [E01-HU09 — Dar y quitar el perfil de profesor](../../../docs/funcional/epicas/E01-acceso-y-cuentas/E01-HU09-quitar-perfil-de-profesor.md).
> La historia está `Validada` (2026-12-13). Depende de `e01-hu08-elegir-perfiles-al-crear-cuenta`, que añade el perfil de
> profesor y crea la capacidad `perfiles-de-cuenta`; se implementa y se archiva después de él.

## Why

Con E01-HU08 el perfil de profesor existe y se elige al crear la cuenta, pero una cuenta que ya existe tiene que poder pasar a
ser de profesor o dejar de serlo. La ventana «Roles» del listado ya cambia los roles, pero no cierra las sesiones de la
cuenta: el cambio solo se nota cuando la persona vuelve a iniciar sesión o renueva su sesión, y la historia pide que
cualquier cambio de perfiles cierre sus sesiones.

## What Changes

- La ventana de perfiles del listado es la única forma de cambiar los perfiles de una cuenta existente; desde ella se da o se
  quita el perfil de profesor (R1). No hay otras acciones de perfil en el listado.
- Si al guardar cambia algún perfil, se cierran las sesiones de la cuenta como mucho en el minuto siguiente y, al volver a
  entrar, la persona tiene los perfiles nuevos (R3, CA3 a CA6). Guardar sin cambios no cierra nada (CA7).
- La cuenta conserva sus datos, su contraseña, su marca de cambio obligatorio y sus cursos como alumno (R2); no se avisa a la
  persona (R4) y el listado muestra los perfiles nuevos al momento (R5).
- El administrador puede darse y quitarse el perfil de profesor; como cualquier cambio de perfiles, cierra su propia sesión
  (RN4, CA3, CA6). Sigue sin poder quitarse el de administrador.
- Dar o quitar el de profesor no afecta al de administrador (RN3). Se pueden cambiar los perfiles de una cuenta inactiva o
  pendiente de confirmar el correo, que seguirá sin poder entrar hasta reactivarse o confirmarlo (RN5, CA8).
- Los textos de la ventana dejan de decir que el cambio se aplica «la próxima vez que inicie sesión» y avisan de que se
  cerrarán sus sesiones; la ventana y el botón pasan a llamarse «Perfiles», como en las historias.

## Capabilities

### New Capabilities
<!-- Ninguna nueva. -->

### Modified Capabilities
- `perfiles-de-cuenta`: se añade el cambio de perfiles de una cuenta existente desde la ventana de perfiles y el cierre de
  sesiones al cambiarlos. La capacidad la crea `e01-hu08-elegir-perfiles-al-crear-cuenta`; este cambio se archiva después
  (sus requisitos se añaden con `ADDED`).

## Impact

- **Aplicación** (`AdministracionUsuarios`): `ActualizarRolesUsuarioCommand` renueva el sello de seguridad de la cuenta
  cuando cambia algún rol.
- **Cliente**: `RolesUsuarioModal` y el botón del listado de `Usuarios.razor` (textos).
- **Idioma**: `RolesModalAviso`, `RolesModalTitulo`, `UsuariosRoles`, `UsuariosRolesGuardados` (es, ca).
- **Tests**: unit de Application e integración (roles y revocación de sesiones).
- **Docs**: `docs/dev-standards/backend.md` ("Roles": los cambios ya no esperan al siguiente inicio de sesión) y
  `autenticacion.md` ("Revocación de sesiones": cambiar los roles cierra las sesiones), con confirmación del usuario.

### Fuera de alcance

- No poder quitar el perfil a quien tiene cursos activos y qué pasa con sus cursos (E03-HU13, E03-HU12).
- Las reglas propias del perfil de administrador (E01-HU18), salvo que el cierre de sesiones se aplica a cualquier cambio de
  perfiles, también de ese.
- Dar el perfil al crear la cuenta (E01-HU08).
