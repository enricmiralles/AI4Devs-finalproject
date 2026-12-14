# Proposal

> Historia de origen: [E01-HU17 — Cuenta pendiente de confirmar el correo](../../../docs/funcional/epicas/E01-acceso-y-cuentas/E01-HU17-cuenta-pendiente-de-confirmar-el-correo.md).
> La historia está `Validada` (2026-12-14).

## Why

La página «Confirma tu correo electrónico» y el reenvío ya existen, pero no cumplen la historia en cuatro puntos: abrir el
enlace confirma el correo sin pulsar nada (R5, CA7), el reenvío se ofrece siempre aunque el enlace anterior siga vigente (R2,
R3, CA4), un reenvío no invalida el enlace anterior ni un enlace ya usado deja de valer (R4, CA8) y un fallo del envío no se
comunica a la persona (R7, CA10). Tampoco hay una spec viva de la confirmación del correo contra la que contrastar el PR.

## What Changes

- **Confirmar con un botón** (R5, CA5, CA7): el enlace abre una página con un botón y solo pulsarlo confirma el correo. Abrir el
  enlace no confirma nada.
- **Un solo enlace vigente** (R2, R3, R4; CA3, CA4, CA8, CA9): el enlace caduca pasado un tiempo, sirve una sola vez y deja de
  valer si se envía otro más reciente o se cambia el correo. La página de cuenta pendiente ofrece el reenvío solo si no hay un
  enlace vigente; si lo hay, indica que el correo ya se ha enviado y que podrá pedirse otro cuando caduque.
- **Textos de la página** (R1; duda de la historia resuelta): dos textos según haya o no un enlace vigente, ya fijados en la
  historia, que dicen que la cuenta está pendiente de activación.
- **Fallo al enviar** (R7, CA10): el reenvío muestra un mensaje de error y no registra un enlace que nadie ha recibido.
- **Recogido en la spec y cubierto con tests** (ya se cumple): la página solo se alcanza con la contraseña correcta (RN2), nunca
  si la instalación no exige confirmar (RN1) ni con una cuenta inactiva, que ve el mensaje de cuenta inactiva (RN3), el
  administrador inicial nace confirmado (RN5, CA11), confirmar no reactiva una cuenta inactiva (RN7) y el correo sale en el
  idioma de la instalación (R6).
- **Duración configurable del enlace** (decidido por el usuario; ver `design.md`, decisión 1): la historia dice «caduca pasado
  un tiempo» y «en unos minutos podré reenviarlo», pero hoy los enlaces de confirmación duran 1 día (valor por defecto de
  Identity). Pasa a ser un ajuste, `Autenticacion:ConfirmarEmail:MinutosEnlace` (30 por defecto), con el mismo formato que
  `Autenticacion:RecuperacionPassword:MinutosEnlace`.
- **Ajustes de la confirmación en su propia sección** (decidido por el usuario): `Autenticacion:RequiereConfirmarEmail` se
  renombra a `Autenticacion:ConfirmarEmail:RequiereConfirmarEmail`, junto a `MinutosEnlace`. Es un renombrado de un ajuste
  existente, sin cambio de comportamiento.

## Capabilities

### New Capabilities
- `confirmacion-de-correo`: qué ve y puede hacer quien intenta entrar con una cuenta pendiente de confirmar el correo, cómo se
  pide y se usa el enlace de confirmación (vigencia, un solo uso, un solo enlace vigente, botón) y qué cuentas no pasan por ahí.

### Modified Capabilities
- Ninguna. El envío del correo de confirmación en el alta (`alta-de-cuentas`), al cambiar el correo y al reenviarlo el
  administrador (`datos-de-cuentas`) no cambia; solo cambia la duración del enlace que ya enviaban, que ninguna de esas specs fija.

## Impact

- **Aplicación** (`Usuario/Auth/Registration`): `ConfirmEmailCommand` pasa a confirmar solo desde el botón y a renovar el sello;
  `ReenviarConfirmacionCorreoCommand` respeta el enlace vigente, renueva el sello, registra el envío y comunica el fallo;
  `ObtenerCorreoSinConfirmarQuery` informa si hay un enlace vigente; registro del último enlace (como
  `EnlaceRecuperacionVigente`).
- **Configuración y host**: sección `Autenticacion:ConfirmarEmail` (`RequiereConfirmarEmail` renombrado y `MinutosEnlace` nuevo)
  en `AutenticacionSettings`, `appsettings.json`, `Program.cs` y `.env*`; proveedor de token de confirmación con duración
  propia (`Tokens.EmailConfirmationTokenProvider`) y su validación al arrancar.
- **Páginas de cuenta**: `ConfirmEmail.razor` (botón) y `CorreoSinConfirmar.razor` (los dos textos).
- **Idioma**: claves nuevas en `Textos` (es, ca).
- **API y cliente**: sin cambios (son páginas estáticas de Identity); no se sube `VersionCliente.Actual`.
- **Tests**: unit de Application e integración (`Cuentas/CorreoSinConfirmarTests` y nuevos).
- **Docs**: `autenticacion.md` ("Cuentas de usuario": enlace de confirmación y su ajuste), con confirmación del usuario.

### Fuera de alcance

- Cambiar el correo desde la página de cuenta pendiente (historia: «Fuera de alcance»; lo hace el administrador, E01-HU14).
- Lo que pasa al entrar con Google (R1, RN6, CA2, CA6: movido a E10-HU01).
- Que el administrador reenvíe la confirmación (E01-HU14), salvo que comparte el enlace y su duración.
