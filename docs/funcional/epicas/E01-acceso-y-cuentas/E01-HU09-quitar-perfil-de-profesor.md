# E01-HU09 — Quitar el perfil de profesor

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Media |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** quitar el perfil de profesor a una cuenta **para** que esa persona deje de
gestionar clases sin perder su cuenta.

## Descripción

Cuando alguien deja de ser profesor (cambia de centro, deja la asignatura...), el administrador le quita el perfil. La
cuenta se conserva y la persona puede seguir siendo alumno.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Desde la gestión de usuarios, el administrador puede quitar el perfil de profesor a una cuenta. |
| R2 | La cuenta se conserva con sus datos, su contraseña y sus clases como alumno. |
| R3 | La persona deja de tener las opciones de profesor a partir de su siguiente inicio de sesión. |
| R4 | No se avisa a la persona. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | En esta épica el perfil se puede quitar siempre. E03 añadirá la comprobación de que el profesor no tenga clases activas. |
| RN2 | Qué pasa con las clases de las que era profesor lo decide E03. |
| RN3 | Quitar el perfil de profesor no afecta al perfil de administrador. |

## Criterios de aceptación

### CA1: Quitar el perfil

- **Dado** una cuenta con el perfil de profesor
- **Cuando** le quito el perfil
- **Entonces** el listado ya no la muestra como profesor y la cuenta sigue existiendo

### CA2: Efecto en la persona

- **Dado** que a mi cuenta le han quitado el perfil de profesor
- **Cuando** vuelvo a iniciar sesión
- **Entonces** entro con mi contraseña, ya no tengo las opciones de profesor y conservo mis clases como alumno

### CA3: Administrador que también es profesor

- **Dado** que soy administrador y tengo el perfil de profesor
- **Cuando** me quito el perfil de profesor
- **Entonces** sigo siendo administrador

## Fuera de alcance

- Impedir que se quite el perfil a un profesor con clases activas (E03).

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Ninguna en esta épica; la de las clases activas queda en E03. | | |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Enlace a la decisión vigente (ADR-N-0009 sustituye a ADR-N-0006) | Enric Miralles (redacción asistida por IA) |
