# Design

Reglas de código: [backend.md](../../../docs/dev-standards/backend.md),
[autenticacion.md](../../../docs/dev-standards/autenticacion.md) (revocación de sesiones, configuración `Autenticacion`),
[tests.md](../../../docs/dev-standards/tests.md).

## Context

- Identity se configura con `Lockout.AllowedForNewUsers`, `MaxFailedAccessAttempts` y `DefaultLockoutTimeSpan` desde
  `Autenticacion:Bloqueo` (`IntentosMaximos` 5, `MinutosBloqueo` 15). Identity activa el bloqueo, deja `LockoutEnd` y
  reinicia el contador al bloquear y al entrar bien.
- `LoginHandler` (base actual) usa `PasswordSignInAsync(lockoutOnFailure: true)`; el intento que activa el bloqueo devuelve
  `IsLockedOut` y la página redirige a `/Account/Lockout` (mensaje `LockedOutMessage`, ya traducido).
  **`e01-hu01-iniciar-y-cerrar-sesion` reescribe esa lógica** (design, decisión 3): con contraseña incorrecta, siempre acceso
  no válido (el intento se cuenta salvo cuenta ya bloqueada); con la correcta y bloqueada, `IsLockedOut`.
- `DesbloquearUsuarioCommand` (administrador) ya fija `LockoutEnd = null` y reinicia el contador.
- `ResetPasswordCommand` (enlace de recuperación) y `RestablecerPasswordUsuarioCommand` (administrador) **no** tocan el
  bloqueo: una cuenta bloqueada sigue bloqueada tras cambiarle la contraseña (incumple R8, CA7, CA8).
- `BloqueoCuentaTests` existe con dos casos y asume el comportamiento previo (redirección a `Lockout` en el intento que
  activa el bloqueo).
- Identity compara `LockoutEnd` con la hora del sistema, no con `TimeProvider`: `RelojDePrueba` no sirve para el fin del bloqueo.

## Goals / Non-Goals

**Goals:** cumplir R1–R6, R8 (en lo que existe), RN2–RN4 y CA1–CA5, CA7, CA8.
**Non-Goals:** reactivar cuentas (E01-HU13), la pantalla de recuperación y de fijar contraseña (E01-HU04, E01-HU15), el
bloqueo manual `BloquearUsuarioCommand`, entrar con Google, avisos de bloqueo.

## Decisions

1. **Levantar el bloqueo en un único sitio reutilizable.** Un pequeño ayudante de Application (p. ej.
   `LevantarBloqueo.AplicarAsync(userManager, cuenta)`: `SetLockoutEndDateAsync(null)` + `ResetAccessFailedCountAsync`) que
   usan `DesbloquearUsuarioCommand`, `ResetPasswordCommand` y `RestablecerPasswordUsuarioCommand`, y que reutilizarán
   E01-HU04/HU13/HU15. Alternativa: repetir las dos llamadas en cada command — descartada por la duplicación y porque R8 lista
   cuatro orígenes. Se invoca tras el cambio de contraseña correcto, dentro de la transacción del command
   (`TransactionPipeline`), de modo que si la contraseña no cumple las reglas el bloqueo se mantiene.
2. **La activación del bloqueo no se reimplementa aquí.** El intento que activa el bloqueo (CA1) y los mensajes (CA2, CA2b)
   dependen de `LoginHandler` de E01-HU01; este cambio los fija con tests. Si se aplicara antes que HU01, CA1 y CA2b
   fallarían: el orden de aplicación es HU01 → HU02.
3. **No se tocan los ajustes** `Autenticacion:Bloqueo` (R2): el valor por defecto de `appsettings.json` ya es 5/15. Se
   verifica con un test que sobrescribe los valores con `WithWebHostBuilder`.
4. **Fin del bloqueo (R4, CA3):** el test pone `LockoutEnd` en el pasado con `UserManager` (Identity usa la hora del
   sistema, no `TimeProvider`) en lugar de esperar 15 minutos.
5. **RN2 (solo cuentan los intentos con contraseña).** Hoy también cuentan los fallos del código de verificación en dos
   pasos (`TwoFactorAuthenticatorSignInAsync`). El 2FA queda fuera de las historias de E01 (cuenta mínima, solo cambiar
   contraseña desde «Mi cuenta»), por lo que **no se toca**; se deja como pregunta abierta.
6. Sin cambios en `/api/*`: no se sube `VersionCliente.Actual` ni `Version`.

## Risks / Trade-offs

- [Dependencia de HU01] → si HU01 cambia su `LoginHandler`, revisar CA1/CA2b; las tareas lo comprueban con tests.
- [Levantar el bloqueo al restablecer por el administrador] → es lo que pide R8; un tercero que conozca el correo puede
  bloquear la cuenta (riesgo aceptado, RN5) y el administrador lo levanta restableciendo o desbloqueando.
- [`BloqueoCuentaTests` cambia de expectativa] → el cambio de comportamiento es deliberado (ADR-N-0024).

## Open Questions

- RN2 frente al 2FA existente: decidir, cuando se defina el alcance de «Mi cuenta», si se retira el 2FA de la base o se
  excluyen sus fallos del recuento. No cambia las specs ni las tareas actuales.
