# Proposal

> Historia de origen: [E01-HU07 — Crear una cuenta con contraseña permanente](../../../docs/funcional/epicas/E01-acceso-y-cuentas/E01-HU07-crear-cuenta-con-contrasena-permanente.md).
> La historia está `Validada` (2026-12-13). Parte del alta de cuentas que trae la base (contraseña escrita por el
> administrador) y del cambio de E01-HU06 (`e01-hu06-crear-cuenta-por-invitacion`), que fija los datos obligatorios, el
> tratamiento del correo y la elección de la forma de alta, y del que depende.

## Why

La base ya permite crear una cuenta escribiendo la contraseña, pero no como pide la historia: ofrece además «exigir que la
cambie al entrar», con lo que la contraseña deja de ser permanente (R3), y no envía el correo de confirmación cuando la
instalación exige confirmar el correo (R2, CA6), así que la persona no puede activar la cuenta.

## What Changes

- El administrador elige «Con contraseña permanente», la escribe dos veces y la cuenta se crea sin la marca de cambio
  obligatorio: la persona entra con ella sin que se le pida cambiarla (R1, R3, CA1, CA2).
- **BREAKING (funcional y API):** se quita del alta la opción «exigir que la cambie al entrar». Decisión del usuario: solo hay
  dos formas de alta, invitación (E01-HU06) y contraseña permanente; exigir el cambio a una cuenta existente sigue siendo
  posible desde el listado (E01-HU15). `ExigirCambioPassword` desaparece de `CrearUsuarioRequest`: versión del cliente.
- No se envía ningún correo con la contraseña (R2, RN1). Si la instalación exige confirmar el correo, se envía el de
  confirmación y la persona no entra hasta confirmarlo; si no se puede enviar, la cuenta no se crea y el administrador ve un
  error (R2, CA6).
- Esta forma de alta no depende del envío de correo (RN5).
- Se fijan con tests los comportamientos que la base ya cumple: mínimo de 6 caracteres y las dos contraseñas iguales (RN2,
  CA3), correo existente sin cambiar la cuenta ni su contraseña (RN3, CA4), sin ningún perfil (RN4) y la cuenta en el
  listado (R4).
- Los datos obligatorios y el tratamiento del correo (R5, RN6) son los requisitos comunes que añade E01-HU06 a
  `alta-de-cuentas`; aquí solo se comprueba que también se aplican a esta forma de alta.

## Capabilities

### New Capabilities
<!-- Ninguna nueva: se añaden requisitos a `alta-de-cuentas`, que crea el cambio de E01-HU06. -->

### Modified Capabilities
- `alta-de-cuentas`: se añade la forma de alta con contraseña permanente. La capacidad la crea el cambio de E01-HU06; este
  cambio se archiva después (sus requisitos se añaden con `ADDED`).

## Impact

- **Aplicación** (`AdministracionUsuarios`): `CrearUsuarioCommand` (sin `ExigirCambioPassword`; correo de confirmación con la
  contraseña permanente, con el error de envío de E01-HU06).
- **DTO y cliente**: `CrearUsuarioRequest` sin `ExigirCambioPassword`; modal de alta de `Usuarios.razor` sin la casilla;
  `VersionCliente.Actual` y `Version` (una sola subida en la rama).
- **Idioma**: se quita `UsuariosExigirCambioEtiqueta` (es, ca); mensaje de éxito del alta con contraseña permanente si hace
  falta.
- **Tests**: unit de Application e integración (`UsuariosApiTests` usa `ExigirCambioPassword` al crear).
- **Docs**: `docs/dev-standards/backend.md` ("Administración de usuarios y roles"), con confirmación del usuario.

### Fuera de alcance

El de la historia: que el profesor cree cuentas con contraseña permanente. Además: el perfil de profesor al crear la cuenta y
la excepción de RN3 cuando se elige (E01-HU08); lo relativo a los dominios de Google (E10-HU04, CA5 movido); la página de
cuenta pendiente y el reenvío de la confirmación (E01-HU17); la regla de que solo se puede exigir confirmar el correo con el
envío activado (E01-HU17, RN5), que la app ya comprueba al arrancar; el alta sin usuarios locales.
