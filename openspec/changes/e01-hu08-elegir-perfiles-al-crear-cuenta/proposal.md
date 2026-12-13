# Proposal

> Historia de origen: [E01-HU08 — Elegir los perfiles al crear una cuenta](../../../docs/funcional/epicas/E01-acceso-y-cuentas/E01-HU08-perfil-de-profesor-al-crear-cuenta.md).
> La historia está `Validada` (2026-12-13). Parte del alta de cuentas de E01-HU06 y E01-HU07 (capacidad
> `alta-de-cuentas`, ya archivada) y deja para E01-HU09 el cambio de perfiles de una cuenta que ya existe.

## Why

La plataforma solo conoce el perfil de administrador y no permite darlo al crear una cuenta: para tener un profesor hay que
crear la cuenta y después asignarle el perfil aparte, y el perfil de profesor ni siquiera existe. E01-HU08 pide elegir los
perfiles de profesor y de administrador en el propio alta, para que la persona tenga desde su primer acceso las opciones que
le corresponden.

## What Changes

- Nuevo perfil **profesor**, junto al de administrador. El listado de usuarios lo muestra y permite filtrar por él (R6, CA9),
  como ya hace con el de administrador.
- Al crear una cuenta, por invitación o con contraseña permanente, el administrador puede elegir el perfil de profesor, el de
  administrador, los dos o ninguno; la cuenta se crea con los perfiles elegidos (R1, R2, CA1, CA6, CA7). La persona tiene
  sus opciones desde el primer acceso (CA4).
- Si el correo ya tiene cuenta, se elijan o no perfiles, se mantiene la advertencia actual sin cambiar nada ni enviar
  ningún correo (R7, CA2). Se quita de la spec la excepción «salvo que se elija el perfil de profesor», que ya no existe.
- La forma de alta no cambia por los perfiles: la invitación sigue exigiendo el envío de correo (RN6), y una cuenta
  pendiente de confirmar el correo no entra hasta confirmarlo, tenga los perfiles que tenga (RN7, CA8).
- Solo el administrador elige los perfiles al crear una cuenta (RN4), como ya exige el alta. No se avisa a la persona (RN1).
- La API admite la lista de perfiles en el alta. Es compatible con los clientes anteriores: sin la lista, la cuenta se crea
  sin perfiles, como ahora.

## Capabilities

### New Capabilities
- `perfiles-de-cuenta`: catálogo de perfiles de una cuenta (profesor y administrador; ser alumno no es un perfil) y cómo
  los muestra y filtra el listado de usuarios. E01-HU09 y E01-HU18 le añadirán el cambio de perfiles de una cuenta existente.

### Modified Capabilities
- `alta-de-cuentas`: el alta admite elegir perfiles; las dos formas de alta crean la cuenta con los perfiles elegidos (antes,
  «sin ningún perfil») y el correo que ya tiene cuenta da la advertencia aunque se elijan perfiles (se quita la excepción del
  perfil de profesor).

## Impact

- **Shared**: valor `Rol.Profesor` en el catálogo de roles; el seed, la política de autorización, el filtro del listado y el
  modal «Roles» lo recogen solos del enum.
- **Idioma**: clave `RolProfesor` (es, ca y `Textos.Designer.cs`) y textos de la elección de perfiles en el alta.
- **DTO**: `CrearUsuarioRequest` con la lista de perfiles elegidos.
- **Aplicación** (`AdministracionUsuarios`): `CrearUsuarioCommand` valida los perfiles (perfil desconocido → rechazo) y los
  asigna en la misma transacción del alta.
- **Cliente**: modal de alta de `Usuarios.razor` con la elección de perfiles.
- **Tests**: unit de Application, integración (`UsuariosApiTests`) y E2E del alta si procede.
- **Docs**: `docs/dev-standards/backend.md` ("Administración de usuarios y roles": catálogo de roles y alta de cuentas), con
  confirmación del usuario.

### Fuera de alcance

- Cambiar los perfiles de una cuenta que ya existe, el cierre de sesiones al cambiarlos y que el administrador se dé a sí
  mismo el perfil de profesor (E01-HU09 y E01-HU18). Al añadir `Rol.Profesor`, el modal «Roles» actual lo mostrará sin más
  cambios; ajustarlo a esas historias es de E01-HU09.
- Lo que puede hacer un profesor (E03, E04, E08) y no poder quitar el perfil a quien tiene cursos activos (E03-HU13).
- El resto de la historia que no cambia: los datos del alta, el tratamiento del correo y las formas de alta (E01-HU06,
  E01-HU07).
