# Proposal

> Historia de origen: [E01-HU06 — Crear una cuenta por invitación](../../../docs/funcional/epicas/E01-acceso-y-cuentas/E01-HU06-crear-cuenta-por-invitacion.md).
> La historia está `Validada` (2026-12-13). Parte del alta de cuentas que trae la base (`/usuarios`, `CrearUsuarioCommand`,
> contraseña aleatoria enviada por correo) y de lo implementado en E01-HU01 (correo sin confirmar al entrar) y E01-HU03
> (cambio obligatorio de contraseña).

## Why

La base ya crea cuentas con una contraseña aleatoria enviada por correo, pero no como pide la historia: el nombre y los
apellidos no son obligatorios ni tienen el límite de 200 caracteres (R1, R9), el correo no se guarda en minúsculas (RN7), la
cuenta se da por confirmada aunque la instalación exija confirmar el correo y no se envía el correo de confirmación (R7,
CA8), un fallo al enviar el correo sale como un error inesperado sin explicación (R10, CA9) y el enlace del correo se
construye con el host de la petición. Además, la invitación es una casilla y no una forma de alta que se elige (R1).

## What Changes

- Al crear una cuenta, el administrador elige la forma de alta; la invitación es la habitual y solo se ofrece con el envío
  de correo activado (R1, RN3, CA5).
- Correo, nombre y apellidos obligatorios, de 200 caracteres como máximo cada uno, con un mensaje junto al dato que falla
  (R1, R9, RN4, CA4). Vale para cualquier forma de alta (también E01-HU07 R5).
- El correo se compara y se guarda sin espacios y en minúsculas; un alias con «+» se admite (RN7, RN8, CA10). Vale para
  cualquier forma de alta (también E01-HU07 RN6).
- Si el correo ya tiene cuenta, también inactiva, se avisa y no cambia nada ni se envía ningún correo (RN1, CA3).
- Si la instalación exige confirmar el correo, la cuenta queda pendiente de confirmarlo y la persona recibe también el correo
  de confirmación (R7, CA8).
- Si un correo no se puede enviar, la cuenta no se crea y el administrador ve un mensaje de error que lo explica (R10, CA9).
- Los enlaces de los correos de alta se construyen con la dirección pública (`Server:BaseURL`), como fija ADR-T-0006.
- Se fijan con tests los comportamientos que la base ya cumple: contraseña aleatoria que no se muestra (R2), marca de cambio
  obligatorio y primer acceso (R3, CA2), correo en el idioma de la instalación (R5), la cuenta en el listado (R6) y sin
  ningún perfil (RN2), cualquier dominio (RN5).
- **BREAKING (API):** cambian las reglas de `CrearUsuarioRequest` (datos obligatorios y longitudes): versión del cliente.

## Capabilities

### New Capabilities
- `alta-de-cuentas`: cómo crea el administrador una cuenta, qué datos pide, cómo trata el correo y qué pasa si ya tiene
  cuenta, y la forma de alta por invitación. E01-HU07 añade a esta misma capacidad el alta con contraseña permanente.

### Modified Capabilities
<!-- Ninguna: el primer acceso con la marca es de cambio-obligatorio-de-contrasena y el acceso con el correo sin confirmar, de
     acceso-con-contrasena; aquí solo se comprueba que una cuenta invitada los sigue. -->

## Impact

- **Aplicación** (`AdministracionUsuarios`): `CrearUsuarioCommand` (datos obligatorios, correo en minúsculas, confirmación del
  correo, error de envío); `ICorreoCredenciales` con la dirección pública.
- **Infraestructura**: `CorreoCredenciales` (enlace con `IDireccionPublica`).
- **DTO y cliente**: `CrearUsuarioRequest` (obligatorios y longitudes); modal de alta de `Usuarios.razor` (elección de la
  forma de alta); `VersionCliente.Actual` y `Version`.
- **Idioma**: textos nuevos (forma de alta, error de envío, datos obligatorios) en `Textos`/`Errores` (es, ca).
- **Tests**: unit de Application e integración (`UsuariosApiTests`, `CredencialesPorCorreoTests`).
- **Docs**: `docs/dev-standards/backend.md` ("Administración de usuarios y roles") y `autenticacion.md`, con confirmación del
  usuario.

### Fuera de alcance

Los de la historia: la invitación de alumnos por el profesor desde su curso (E03) y reenviar la invitación (E01-HU15).
Además: el perfil de profesor al crear la cuenta y la excepción de RN1 cuando se elige (E01-HU08); el correo de invitación
para los dominios de Google (E10-HU04, R8, CA6, CA7 movidos); el alta con contraseña permanente (E01-HU07); qué ve la persona
al entrar con el correo sin confirmar y el reenvío de la confirmación (E01-HU17); el alta sin usuarios locales
(`Autenticacion:LocalUsers = false`).
