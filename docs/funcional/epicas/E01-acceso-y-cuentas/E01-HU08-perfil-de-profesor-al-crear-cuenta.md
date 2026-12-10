# E01-HU08 — Dar el perfil de profesor al crear una cuenta

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** indicar al crear una cuenta que es de un profesor, también si la persona ya tiene
cuenta, **para** que pueda gestionar sus clases sin tener dos cuentas.

## Descripción

El perfil de profesor es nuevo. El administrador lo da al crear la cuenta, sea por invitación (E01-HU06) o con
contraseña permanente (E01-HU07). Si la persona ya tiene cuenta (por ejemplo, un alumno, o el propio administrador en
el piloto), no se crea otra: se le añade el perfil a la que ya tiene.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Al crear una cuenta, el administrador puede indicar que es de un profesor. |
| R2 | Con un correo sin cuenta, se crea la cuenta con el perfil de profesor, por invitación o con contraseña permanente. |
| R3 | Con un correo que ya tiene cuenta sin perfil de profesor, se añade el perfil a esa cuenta. No cambian su nombre, sus apellidos, su contraseña ni su marca de cambio obligatorio, y no se envía ningún correo. |
| R4 | En el caso de R3, el administrador ve un mensaje que indica que se ha añadido el perfil a una cuenta existente. |
| R5 | Si la cuenta ya tenía el perfil de profesor, se muestra una advertencia y no cambia nada. |
| R6 | El listado de usuarios muestra qué cuentas tienen el perfil de profesor. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | No se avisa a la persona de que se le ha añadido el perfil ([ADR-N-0009](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)). |
| RN2 | Un profesor puede ser también alumno: el perfil no cambia sus clases como alumno ([ADR-N-0007](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)). |
| RN3 | El nuevo perfil se aplica la próxima vez que la persona inicia sesión; volver a abrir la plataforma con «recordarme» también es una sesión nueva (E01-HU01 R10). No se cierran las sesiones abiertas. |
| RN4 | Solo el administrador da el perfil de profesor. |
| RN5 | El administrador puede darse a sí mismo el perfil de profesor, porque en el piloto es la misma persona: es la excepción a que no pueda gestionar su propia cuenta (E01-HU14 RN6). |

## Criterios de aceptación

### CA1: Cuenta nueva de profesor

- **Dado** un correo que no tiene cuenta
- **Cuando** creo una cuenta con ese correo indicando que es de un profesor
- **Entonces** se crea la cuenta con el perfil de profesor y el listado lo muestra

### CA2: Cuenta existente que pasa a ser de profesor

- **Dado** un correo que ya tiene cuenta sin perfil de profesor
- **Cuando** creo una cuenta con ese correo indicando que es de un profesor, con otro nombre y otra contraseña
- **Entonces** veo que se ha añadido el perfil a la cuenta existente, la cuenta conserva su nombre y su contraseña, y no se envía ningún correo

### CA3: Ya era profesor

- **Dado** un correo cuya cuenta ya tiene el perfil de profesor
- **Cuando** creo una cuenta con ese correo indicando que es de un profesor
- **Entonces** veo una advertencia de que ya es profesor y no cambia nada

### CA4: El perfil se aplica en el siguiente acceso

- **Dado** que a mi cuenta se le acaba de añadir el perfil de profesor
- **Cuando** vuelvo a iniciar sesión
- **Entonces** tengo las opciones de profesor y conservo mis clases como alumno

### CA5: El administrador se da el perfil de profesor

- **Dado** que soy administrador y no tengo el perfil de profesor
- **Cuando** creo una cuenta con mi propio correo indicando que es de un profesor
- **Entonces** veo que se ha añadido el perfil a mi cuenta y la próxima vez que inicie sesión tengo las opciones de profesor

## Fuera de alcance

- Quitar el perfil de profesor (E01-HU09).
- Lo que puede hacer un profesor (E03, E04, E08).

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Ninguna. | | |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Enlace a la decisión vigente (ADR-N-0009 sustituye a ADR-N-0006) | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Revisión de casos límite: el administrador puede darse a sí mismo el perfil de profesor (RN5, CA5) y «recordarme» es una sesión nueva (RN3) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Enlace a ADR-N-0012, que afecta a esta historia | Enric Miralles (redacción asistida por IA) |
