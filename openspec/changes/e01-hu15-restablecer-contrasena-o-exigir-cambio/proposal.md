# Proposal

> Historia de origen: [E01-HU15 — Restablecer o fijar la contraseña, o exigir su cambio](../../../docs/funcional/epicas/E01-acceso-y-cuentas/E01-HU15-restablecer-contrasena-o-exigir-cambio.md).
> La historia está `Validada` (2026-12-14).

## Why

El administrador ya puede restablecer la contraseña de una cuenta y exigir su cambio, pero no puede fijarle una contraseña
nueva a mano (para quien no puede recibir correos), y las tres acciones se ofrecen también sobre su propia cuenta, al
contrario de lo que pide la historia. Además, nada de lo que hoy hacen está recogido en una spec viva: la contrastación del PR
no tendría contra qué comparar.

## What Changes

- **Fijar una contraseña nueva** (R7, RN4, RN5; CA6, CA7): el administrador la escribe dos veces (mínimo 6 caracteres) y elige si
  la persona tiene que cambiarla en su siguiente acceso con contraseña. No se envía correo y no depende del proveedor de correo.
  Levanta el bloqueo temporal (R8) y cierra las sesiones (R3).
- **Cuenta propia** (RN6, CA8): restablecer, fijar y exigir el cambio se rechazan sobre la propia cuenta, en el servidor y en la
  pantalla (hoy se ofrecen).
- **Exigir el cambio no levanta el bloqueo temporal** (R8, duda resuelta; CA9): se recoge como escenario, porque es
  comportamiento que hoy se cumple sin que nada lo fije.
- Ya implementado, que se recoge en la spec y se completa con los tests que falten: restablecer con contraseña temporal por
  correo, atómico con el envío (R1, R9, RN1, RN2; CA1, CA4, CA10), exigir el cambio (R2; CA2), cierre de sesiones (R3; CA3),
  enlaces de recuperación anteriores invalidados (R10), la situación de la cuenta no cambia, salvo la confirmación del correo al restablecer (RN3, RN8) y el idioma del correo (R4).
- **Restablecer confirma el correo** (RN8, CA11; decidido por el usuario y recogido en la historia): hoy ya lo hace el código y
  se recoge en la spec con su escenario. Fijar la contraseña y exigir el cambio no lo confirman.

## Capabilities

### New Capabilities
- `contrasena-de-cuentas-por-administrador`: restablecer, fijar o exigir el cambio de la contraseña de una cuenta por el
  administrador, con su efecto sobre las sesiones, el bloqueo temporal y los enlaces de recuperación, y qué no puede hacer sobre
  su propia cuenta.

### Modified Capabilities
- Ninguna. El efecto sobre el bloqueo temporal ya lo prevé `bloqueo-temporal-de-acceso` («Levantamiento del bloqueo antes de
  tiempo»); la marca de cambio obligatorio y lo que se pide a la persona al entrar siguen en `cambio-obligatorio-de-contrasena`.

## Impact

- **Aplicación** (`AdministracionUsuarios`): `FijarPasswordUsuarioCommand` nuevo; `RestablecerPasswordUsuarioCommand` y
  `ExigirCambioPasswordCommand` rechazan la cuenta propia.
- **DTO**: `FijarPasswordUsuarioRequest` (contraseña, repetición con `[JsonIgnore]` y «cambiarla en el siguiente acceso»).
- **API**: endpoint nuevo en `UsuariosController`. Exige subir `VersionCliente.Actual` y `Version`.
- **Cliente**: `Usuarios.razor` (modal «Fijar contraseña», acciones ocultas en la cuenta propia) e `IUsuariosService`.
- **Idioma**: claves nuevas en `Textos` (es, ca).
- **Tests**: unit de Application e integración (`Usuarios/*`).
- **Docs**: `backend.md` ("Administración de usuarios y roles"), con confirmación del usuario.

### Fuera de alcance

- Que el profesor restablezca la contraseña de sus alumnos (historia: «Fuera de alcance»).
- Lo relativo a las cuentas con Google (R5, R6, CA5: movidos a E10-HU04).
- Que cada persona cambie su propia contraseña (E01-HU05) y lo que se le pide al entrar con la marca (E01-HU03).
