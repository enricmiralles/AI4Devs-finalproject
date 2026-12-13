# Proposal

> Historia de origen: [E01-HU04 — Recuperar la contraseña olvidada](../../../docs/funcional/epicas/E01-acceso-y-cuentas/E01-HU04-recuperar-contrasena-olvidada.md).
> La historia está `Validada` (2026-12-13). Parte del flujo de recuperación que ya trae la base (`ForgotPassword`,
> `ResetPassword`) y de lo implementado en E01-HU01 (orden de los mensajes de acceso), E01-HU02 (levantar el bloqueo al
> recuperar la contraseña) y E01-HU03 (marca de cambio obligatorio).

## Why

La base ya envía un enlace para restablecer la contraseña, pero no cumple la historia: el enlace dura un día (R5), se puede
pedir uno tras otro sin límite (R9), restablecer no quita la marca de cambio obligatorio (RN3), un enlace usado o caducado
muestra un error técnico de Identity en vez de «enlace no válido» (CA5, CA9) y el mensaje tras pedirlo no dice que solo
llega si el correo tiene cuenta (R4, CA2). Además, el enlace del correo se construye con el host de la petición, que un
tercero puede falsear para recibir el token de otra cuenta.

## What Changes

- El enlace de recuperación caduca a los **30 minutos**, ajustables por instalación (R5). Decisión del usuario (ver
  `design.md`).
- Mientras el último enlace enviado a una cuenta siga vigente, no se envía otro y se muestra que ya se ha enviado y que en
  unos minutos se podrá pedir de nuevo (R9, RN6, CA7). Un enlace deja de estar vigente al usarse, al caducar o al cambiar la
  contraseña o el correo por otra vía (R10).
- Un enlace usado, caducado o anterior a otro cambio de contraseña muestra «el enlace no es válido» y no cambia nada (R5,
  R10, CA5, CA9).
- Fijar la contraseña nueva quita la marca de cambio obligatorio (RN3); sigue levantando el bloqueo temporal (R11, ya hecho
  en E01-HU02) y sin reactivar una cuenta inactiva (RN4).
- El mensaje tras pedir el enlace indica que, si el correo tiene cuenta, se recibirán las instrucciones (R4, CA2, CA3, CA8).
- El enlace del correo se construye con la dirección pública configurada (`Server:BaseURL`), no con el host de la
  petición. Corrección de seguridad acordada con el usuario; solo en este flujo.
- Se fijan con tests los comportamientos que la base ya cumple: enlace en el inicio de sesión solo con correo activado (R1,
  RN1, CA1), sin correo para cuentas inexistentes o pendientes de confirmar (R3, RN5, CA3, CA8), entrar con la nueva y no
  con la anterior (R6, CA4), correo en el idioma de la instalación (R7), mínimo de 6 caracteres (RN2) y cierre de las demás
  sesiones (R11, CA10).
- Interpretación ya acordada en E01-HU03 y aplicada igual aquí: en CA10 «al momento» es como mucho la revalidación de 1
  minuto de la sesión del otro dispositivo; las renovaciones de token caen al instante.
- Sin cambios en la API (`/api/*`).

## Capabilities

### New Capabilities
- `recuperacion-de-contrasena`: cómo pide una persona sin sesión un enlace para fijar una contraseña nueva, cuándo se envía,
  cuánto vale el enlace y qué ocurre al usarlo.

### Modified Capabilities
<!-- Ninguna: bloqueo-temporal-de-acceso ya recoge que recuperar la contraseña levanta el bloqueo (CA7) y
     cambio-obligatorio-de-contrasena solo trata el cambio al entrar con la marca; quitar la marca al recuperar (RN3) es un
     requisito de esta capacidad. -->

## Impact

- **Aplicación** (`IrregularVerbs.Application/Usuario/Auth/PasswordRecovery`): `ForgotPasswordCommand` (enlace vigente,
  dirección pública) y `ResetPasswordCommand` (enlace no válido, quitar la marca); `AutenticacionSettings` (duración del
  enlace); una interfaz nueva para la dirección pública.
- **Host** (`IrregularVerbsWeb`): `Program.cs` (proveedor de tokens de recuperación con su duración), páginas
  `ForgotPassword`, `ResetPassword` e `InvalidPasswordReset`; implementación de la dirección pública con `UrlsServidor`.
- **Idioma**: textos nuevos o cambiados en `Auth` (es, ca y `Designer.cs`).
- **Configuración**: `Autenticacion:RecuperacionPassword:MinutosEnlace` en `appsettings.json` (sin valores sensibles).
- **Tests**: unit de Application e integración.
- **Docs**: `docs/dev-standards/autenticacion.md` y `backend.md` (tabla de configuración), con confirmación del usuario.

### Fuera de alcance

Los de la historia: que el profesor restablezca la contraseña de sus alumnos y recuperar el acceso sin correo (E01-HU15).
Además: el aviso en las cuentas de Google (E10-HU04, R8 movido); cambiar la contraseña desde «Mi cuenta» (E01-HU05), el
restablecimiento por el administrador (E01-HU15) y el cambio de correo (E01-HU14), de los que aquí solo se comprueba que
invalidan el enlace; la dirección pública en los demás correos con enlace (confirmación y cambio de correo).
