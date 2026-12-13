# Proposal

> Historia de origen: [E01-HU02 — Bloqueo temporal por intentos fallidos](../../../docs/funcional/epicas/E01-acceso-y-cuentas/E01-HU02-bloqueo-temporal-por-intentos-fallidos.md).
> La historia está `Validada` (2026-12-13).
> **Dependencia:** este cambio se aplica **después** de `e01-hu01-iniciar-y-cerrar-sesion`, que reescribe `LoginHandler`
> (mensajes solo con contraseña correcta, ADR-N-0024). Aquí no se duplica esa lógica: se fija con tests y se completa lo que falta.

## Why

La plataforma ya bloquea la cuenta tras varios intentos fallidos (base de Identity, 5 intentos y 15 minutos), pero no
cumple del todo la historia: restablecer la contraseña (por el administrador o con el enlace de recuperación) no levanta
el bloqueo, el intento que activa el bloqueo enseña hoy el mensaje de bloqueo (la historia pide acceso no válido) y nada
de esto está cubierto por tests salvo dos casos.

## What Changes

- Restablecer la contraseña desde el enlace de recuperación y que el administrador restablezca o fije la contraseña
  levantan el bloqueo temporal y reinician el recuento de intentos (R8, CA7, CA8).
- El intento fallido que activa el bloqueo muestra el acceso no válido; el bloqueo se ve en el siguiente intento con la
  contraseña correcta (R3, CA1, CA2b). La lógica la implementa E01-HU01; aquí se fija con tests y se actualiza el test existente
  `BloqueoCuentaTests`, que hoy espera la redirección a `/Account/Lockout` en el intento que activa el bloqueo.
- Se fijan con tests los comportamientos que la base ya cumple: límite e intervalo configurables (R1, R2), mensaje de
  bloqueo con la contraseña correcta (R3, CA2), fin del bloqueo por el paso del tiempo (R4, CA3), recuento a cero tras un
  acceso correcto (R5, CA4) y desbloqueo por el administrador (R6, CA5).
- Sin cambios en la API (`/api/*`).

## Capabilities

### New Capabilities
- `bloqueo-temporal-de-acceso`: bloqueo temporal del acceso con contraseña por intentos fallidos, su duración, su
  levantamiento y qué ve la persona.

### Modified Capabilities
<!-- Ninguna: openspec/specs/ está vacío (la capacidad acceso-con-contrasena aún no está archivada). -->

## Impact

- **Aplicación** (`IrregularVerbs.Application`): `ResetPasswordCommand` (recuperación) y `RestablecerPasswordUsuarioCommand`
  (administrador) levantan el bloqueo.
- **Tests**: unit de Application, integración (`Cuentas/BloqueoCuentaTests` actualizado y ampliado).
- **Docs**: `docs/dev-standards/autenticacion.md`, solo si cambia una regla documentada (bloqueo y revocación de sesiones).
- Sin cambios de dominio, migraciones, host, textos ni API (el mensaje `LockedOutMessage` ya existe en español y catalán).

### Fuera de alcance

Los de la historia: avisar de un bloqueo a la persona o al administrador; entrar con Google durante el bloqueo (movido a
E10-HU01). Además: reactivar una cuenta como acción que levanta el bloqueo (R8, E01-HU13: la reactivación aún no existe),
la pantalla del enlace de recuperación en sí (E01-HU04) y fijar la contraseña desde la gestión de cuentas (E01-HU15) más allá
de levantar el bloqueo, y el bloqueo manual de `BloquearUsuarioCommand` (E01-HU13).
