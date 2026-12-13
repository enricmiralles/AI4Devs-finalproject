# E01-HU08 — Elegir los perfiles al crear una cuenta

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** indicar al crear una cuenta si es de un profesor, de un administrador o de los dos
**para** que la persona tenga desde el principio las opciones que le corresponden.

## Descripción

Los perfiles de profesor y de administrador se pueden elegir al crear la cuenta, sea por invitación (E01-HU06) o con
contraseña permanente (E01-HU07). Si no se elige ninguno, la cuenta se crea sin perfiles, como hasta ahora. Esta
historia solo crea cuentas nuevas: si el correo ya tiene cuenta, se avisa y no se cambia nada. Los perfiles de una
cuenta que ya existe se cambian desde el listado de usuarios (E01-HU09 para el de profesor, E01-HU18 para el de
administrador).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Al crear una cuenta, el administrador puede elegir el perfil de profesor, el de administrador, los dos o ninguno. |
| R2 | Con un correo sin cuenta, se crea la cuenta con los perfiles elegidos, por invitación o con contraseña permanente. |
| R3 | *Eliminado (2026-12-13): ya no se añade el perfil a una cuenta existente desde el alta; se aplica R7.* |
| R4 | *Eliminado (2026-12-13): consecuencia de eliminar R3.* |
| R5 | *Eliminado (2026-12-13): se aplica R7, tenga o no la cuenta los perfiles elegidos.* |
| R6 | El listado de usuarios muestra qué cuentas tienen el perfil de profesor y se puede filtrar por él (E01-HU14). |
| R7 | Si el correo ya tiene cuenta, se elija o no algún perfil, se muestra una advertencia, no se crea otra cuenta, la existente no cambia y no se envía ningún correo (E01-HU06 RN1, E01-HU07 RN3). Para cambiar sus perfiles se usa el listado (E01-HU09, E01-HU18). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | No se avisa a la persona de que se le ha añadido el perfil ([ADR-N-0009](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)). |
| RN2 | Un profesor puede ser también alumno: el perfil no cambia sus cursos como alumno ([ADR-N-0007](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)). |
| RN3 | *Eliminado (2026-12-13): una cuenta nueva no tiene sesiones abiertas. Al cambiar los perfiles de una cuenta existente se cierran sus sesiones (E01-HU09 R3, E01-HU18 R4).* |
| RN4 | Solo el administrador elige los perfiles al crear una cuenta. |
| RN5 | *Movida a [E01-HU09](E01-HU09-quitar-perfil-de-profesor.md) (RN4): el administrador se da a sí mismo el perfil de profesor desde el listado, no desde el alta.* |
| RN6 | La forma de alta no cambia por los perfiles elegidos: la invitación solo está disponible si la plataforma tiene el envío de correo activado (E01-HU06 RN3). |
| RN7 | Los perfiles no cambian cuándo puede entrar la persona: una cuenta pendiente de confirmar el correo no entra hasta confirmarlo, tenga los perfiles que tenga (E01-HU17). |

## Criterios de aceptación

### CA1: Cuenta nueva de profesor

- **Dado** un correo que no tiene cuenta
- **Cuando** creo una cuenta con ese correo eligiendo el perfil de profesor
- **Entonces** se crea la cuenta con el perfil de profesor y el listado lo muestra

### CA2: Correo que ya tiene cuenta

- **Dado** un correo que ya tiene cuenta
- **Cuando** creo una cuenta con ese correo eligiendo el perfil de profesor, el de administrador o los dos
- **Entonces** veo una advertencia de que ya existe una cuenta con ese correo, no se crea otra, la existente conserva sus datos, su contraseña y sus perfiles, y no se envía ningún correo

### CA3: Ya era profesor

*Eliminado (2026-12-13): queda cubierto por CA2.*

### CA4: El perfil se aplica en el primer acceso

- **Dado** una cuenta creada con el perfil de profesor
- **Cuando** la persona entra por primera vez
- **Entonces** tiene las opciones de profesor

### CA5: El administrador se da el perfil de profesor

*Movido a [E01-HU09](E01-HU09-quitar-perfil-de-profesor.md) (CA6).*

### CA6: Cuenta nueva de administrador

- **Dado** un correo que no tiene cuenta
- **Cuando** creo una cuenta con ese correo eligiendo el perfil de administrador
- **Entonces** se crea la cuenta con el perfil de administrador y el listado lo muestra

### CA7: Cuenta nueva sin perfiles

- **Dado** un correo que no tiene cuenta
- **Cuando** creo una cuenta con ese correo sin elegir ningún perfil
- **Entonces** se crea la cuenta sin perfiles, como indican E01-HU06 y E01-HU07

### CA8: Cuenta de profesor pendiente de confirmar el correo

- **Dado** que la instalación exige confirmar el correo
- **Cuando** creo una cuenta eligiendo el perfil de profesor y la persona intenta entrar sin haber confirmado el correo
- **Entonces** no puede entrar hasta confirmarlo, como cualquier otra cuenta

### CA9: Filtrar por profesores

- **Dado** que hay cuentas con y sin el perfil de profesor
- **Cuando** filtro el listado por el perfil de profesor
- **Entonces** solo veo las cuentas que lo tienen

## Fuera de alcance

- Cambiar los perfiles de una cuenta que ya existe: el de profesor (E01-HU09) y el de administrador (E01-HU18).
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
| 2026-12-13 | Los perfiles de profesor y de administrador se eligen al crear la cuenta (R1, CA6, CA7); un correo con cuenta siempre da advertencia y no cambia nada (R7, CA2; se eliminan R3, R4, R5 y CA3); el administrador se da el perfil de profesor desde el listado (RN5 y CA5 movidos a E01-HU09); se elimina RN3; la invitación sigue exigiendo el envío de correo (RN6); los perfiles no cambian cuándo se puede entrar (RN7, CA8); filtro por profesores (R6, CA9) | Enric Miralles (redacción asistida por IA) |
