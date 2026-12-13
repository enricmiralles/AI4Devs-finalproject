# Proposal

> Historia de origen: [E01-HU01 — Iniciar y cerrar sesión con correo y contraseña](../../../docs/funcional/epicas/E01-acceso-y-cuentas/E01-HU01-iniciar-y-cerrar-sesion.md).
> La historia está `Validada` (2026-12-13). Esa revisión cambió el orden de mensajes: las situaciones que impiden entrar
> solo se muestran con la contraseña correcta; con una incorrecta, siempre el acceso no válido (R3, R5, R8, RN5, RN6, CA13, CA14).

## Why

La plataforma ya permite entrar con correo y contraseña (base brownfield de Identity), pero esa base se comporta como
una plantilla genérica: ofrece registro, no conoce las cuentas inactivas, no recorta el correo y no garantiza que tras
cerrar sesión el botón Atrás no muestre pantallas protegidas. E01-HU01 fija el comportamiento funcional que debe tener
el acceso y es la base de todo E01.

## What Changes

- La página de inicio de sesión no ofrece registro en la configuración por defecto: el enlace se mantiene, pero solo aparece si el ajuste de autorregistro de la instalación (`UserRegistration`) está activado, y por defecto está desactivado (R4, CA4). Decisión del usuario; ver aviso en `design.md`.
- El correo se compara sin espacios al principio ni al final y sin distinguir mayúsculas (R9, CA9).
- Una cuenta inactiva no entra y, con la contraseña correcta, ve un mensaje propio; con una incorrecta ve el acceso no válido (R5, CA5, CA13). Esto exige que exista el estado
  «inactiva» en la cuenta (hoy no existe; ver `design.md`, decisión 2).
- Con contraseña incorrecta, el mensaje es siempre el de acceso no válido, sin detallar inactiva, pendiente ni bloqueo
  (RN6, CA13, CA14). Con la correcta y varias situaciones a la vez: inactiva > pendiente de confirmar > bloqueo temporal (CA11, CA12).
- Tras cerrar sesión, las pantallas protegidas no se pueden volver a ver con el botón Atrás ni desde otra pestaña (R7, CA7).
- «Recordarme» se trata como sesión nueva: se revalida la cuenta y se releen sus perfiles al volver (R10, CA10).
- Se verifican con tests los comportamientos que la base ya cumple (R1–R3, R8, CA1–CA3, CA6, CA8).

Sin cambios incompatibles en la API (`/api/*`): el acceso usa páginas de Identity, no endpoints de la API.

## Capabilities

### New Capabilities
- `acceso-con-contrasena`: inicio y cierre de sesión con correo y contraseña de cuentas locales, mensajes de rechazo,
  orden de prioridad entre ellos y sesión «recordarme».

### Modified Capabilities
<!-- Ninguna: openspec/specs/ está vacío. -->

## Impact

- **Dominio** (`IrregularVerbs.Domain`): estado «activa/inactiva» en `Usuario` y migración de `DbContext`.
- **Aplicación** (`IrregularVerbs.Application/Usuario/Auth/Login`): `LoginCommand`/`LoginHandler` (recorte del correo, cuenta
  inactiva, orden RN6); el estado debe impedir también entrar vía refresh token y revalidación de cookie.
- **Host** (`IrregularVerbsWeb`): `Login.razor`, nueva página de cuenta inactiva (o mensaje en el propio login), cabeceras
  de no-caché en respuestas autenticadas, validación de la cuenta en la cookie.
- **Idioma** (`IrregularVerbs.Idioma`): claves nuevas en `Textos`/`Auth` (`.resx`, `.ca.resx`, `Designer.cs`).
- **Tests**: unit de Application, integración y E2E.
- **Docs**: `docs/dev-standards/autenticacion.md` (estado inactiva, orden de mensajes, no-caché).

### Fuera de alcance

Los de la historia: registro por cuenta propia, recuperar contraseña (E01-HU04), acceso con Google (E10) y la pantalla
posterior al acceso (E03, E08). Además: **gestionar** el estado inactivo (desactivar/reactivar, E01-HU13), el bloqueo
temporal en sí (E01-HU02), el cambio obligatorio de contraseña (E01-HU03) y la página de cuenta pendiente (E01-HU17):
aquí solo se respeta su prioridad en el orden de mensajes.
