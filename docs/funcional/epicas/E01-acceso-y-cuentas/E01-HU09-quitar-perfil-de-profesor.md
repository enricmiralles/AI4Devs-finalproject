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
| R3 | Al quitarle el perfil se cierran al momento las sesiones que la cuenta tuviera abiertas, así que la persona deja de tener las opciones de profesor en cuanto vuelve a iniciar sesión. |
| R4 | No se avisa a la persona. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | En esta épica el perfil se puede quitar siempre. E03 añadirá la comprobación de que el profesor no tenga clases activas. *Resuelto en [E03-HU13](../E03-clases/E03-HU13-perfil-de-profesor-con-clases-activas.md) (R1): no se puede quitar a quien tiene clases activas.* |
| RN2 | Qué pasa con las clases de las que era profesor lo decide E03. *Resuelto en [E03-HU13](../E03-clases/E03-HU13-perfil-de-profesor-con-clases-activas.md) (R2 a R4): sus clases finalizadas se conservan y el administrador puede pasarlas a otro profesor ([E03-HU12](../E03-clases/E03-HU12-pasar-una-clase-a-otro-profesor.md)).* |
| RN3 | Quitar el perfil de profesor no afecta al perfil de administrador. |
| RN4 | El administrador puede quitarse a sí mismo el perfil de profesor: es la excepción a que no pueda gestionar su propia cuenta (E01-HU14 RN6). |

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
- **Entonces** sigo siendo administrador, aunque mi sesión se cierra y tengo que volver a iniciarla

### CA4: Sesión abierta

- **Dado** que tengo la sesión abierta con el perfil de profesor
- **Cuando** el administrador me quita el perfil
- **Entonces** mi sesión se cierra al momento y, al volver a entrar, ya no tengo las opciones de profesor

## Fuera de alcance

- Impedir que se quite el perfil a un profesor con clases activas (E03-HU13).

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Ninguna en esta épica; la de las clases activas queda en E03. | Responsable de producto | Resuelta en E03-HU13 (ADR-N-0017). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Enlace a la decisión vigente (ADR-N-0009 sustituye a ADR-N-0006) | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Revisión de casos límite: al quitar el perfil se cierran las sesiones abiertas (R3, CA4) y el administrador puede quitárselo a sí mismo (RN4) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Enlace a ADR-N-0012, que afecta a esta historia | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Notas en RN1 y RN2 con su resolución en E03-HU13 (ADR-N-0017) | Enric Miralles (redacción asistida por IA) |
