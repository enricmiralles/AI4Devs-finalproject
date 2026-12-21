# E01-HU09 — Dar y quitar el perfil de profesor

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Implementada |
| Prioridad | Media |
| Perfil | Administrador |
| Validada por | Enric Miralles (2026-12-14) |

## Historia

**Como** administrador, **quiero** dar o quitar el perfil de profesor a una cuenta que ya existe **para** que esa
persona empiece o deje de gestionar cursos sin tener otra cuenta ni perder la suya.

## Descripción

Cuando alguien que ya tiene cuenta (por ejemplo, un alumno, o el propio administrador en el piloto) pasa a ser profesor,
o deja de serlo (cambia de centro, deja la asignatura...), el administrador cambia sus perfiles desde el listado de
usuarios. Desde el listado se abre la edición de la cuenta y en ella están los perfiles de la cuenta (profesor y
administrador): es la única forma de cambiar los perfiles de una cuenta que ya existe. El de administrador sigue las reglas de E01-HU18. La
cuenta se conserva y la persona puede seguir siendo alumno.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Desde el listado de usuarios, el administrador abre la edición de una cuenta y, en ella, le da o le quita el perfil de profesor. Los perfiles se guardan junto con los datos de la cuenta, en una sola acción (E01-HU14 R13). El listado no ofrece otra forma de cambiar los perfiles. |
| R2 | La cuenta se conserva con sus datos, su contraseña, su marca de cambio obligatorio y sus cursos como alumno. |
| R3 | Si al guardar los perfiles de la cuenta cambia alguno, se cierran las sesiones que la cuenta tuviera abiertas como mucho en el minuto siguiente; al volver a iniciar sesión, la persona tiene los perfiles nuevos. Si se guarda sin ningún cambio, no se cierra ninguna sesión. |
| R4 | No se avisa a la persona. |
| R5 | El listado muestra al momento los perfiles nuevos de la cuenta. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | En esta épica el perfil se puede quitar siempre. E03 añadirá la comprobación de que el profesor no tenga cursos activos. *Resuelto en [E13-HU13](../E13-gestion-de-cursos/E13-HU13-perfil-de-profesor-con-cursos-activos.md) (R1): no se puede quitar a quien tiene cursos activos.* |
| RN2 | Qué pasa con los cursos de los que era profesor lo decide E03. *Resuelto en [E13-HU13](../E13-gestion-de-cursos/E13-HU13-perfil-de-profesor-con-cursos-activos.md) (R2 a R4): sus cursos finalizados se conservan y el administrador puede pasarlos a otro profesor ([E13-HU12](../E13-gestion-de-cursos/E13-HU12-pasar-un-curso-a-otro-profesor.md)).* |
| RN3 | Dar o quitar el perfil de profesor no afecta al perfil de administrador. |
| RN4 | El administrador puede darse y quitarse a sí mismo el perfil de profesor desde la edición de su propia cuenta, donde también corrige su nombre y sus apellidos (E01-HU14 RN6), porque en el piloto es la misma persona: es la excepción a que no pueda gestionar su propia cuenta. Como cualquier cambio de perfiles, cierra su propia sesión (R3). *Dárselo procede de E01-HU08 (RN5).* |
| RN5 | Se pueden cambiar los perfiles de una cuenta inactiva o pendiente de confirmar el correo, como los de cualquier otra: no podrá entrar hasta que se reactive (E01-HU13) o confirme el correo (E01-HU17). |
| RN6 | Un profesor puede ser también alumno: el perfil no cambia sus cursos como alumno ([ADR-N-0007](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)). |

## Criterios de aceptación

### CA1: Quitar el perfil

- **Dado** una cuenta con el perfil de profesor
- **Cuando** le quito el perfil
- **Entonces** el listado ya no la muestra como profesor y la cuenta sigue existiendo

### CA2: Efecto en la persona

- **Dado** que a mi cuenta le han quitado el perfil de profesor
- **Cuando** vuelvo a iniciar sesión
- **Entonces** entro con mi contraseña, ya no tengo las opciones de profesor y conservo mis cursos como alumno

### CA3: Administrador que también es profesor

- **Dado** que soy administrador y tengo el perfil de profesor
- **Cuando** me quito el perfil de profesor desde la edición de mi cuenta
- **Entonces** sigo siendo administrador, aunque mi sesión se cierra como mucho en el minuto siguiente y tengo que volver a iniciarla

### CA4: Sesión abierta

- **Dado** que tengo la sesión abierta con el perfil de profesor
- **Cuando** el administrador me quita el perfil
- **Entonces** mi sesión se cierra como mucho en el minuto siguiente y, al volver a entrar, ya no tengo las opciones de profesor

### CA5: Dar el perfil a una cuenta existente

- **Dado** una cuenta sin el perfil de profesor que tiene la sesión abierta
- **Cuando** le doy el perfil de profesor
- **Entonces** el listado la muestra como profesor, su sesión se cierra como mucho en el minuto siguiente y, al volver a entrar, tiene las opciones de profesor y conserva su nombre, su contraseña y sus cursos como alumno

### CA6: El administrador se da el perfil de profesor

*Procede de E01-HU08 (CA5).*

- **Dado** que soy administrador y no tengo el perfil de profesor
- **Cuando** me doy el perfil de profesor desde la edición de mi cuenta
- **Entonces** mi sesión se cierra como mucho en el minuto siguiente y, al volver a entrar, tengo las opciones de profesor

### CA7: Guardar sin cambios

- **Dado** una cuenta con la sesión abierta
- **Cuando** abro su edición y guardo sin cambiar ninguno de sus perfiles
- **Entonces** no cambia nada y su sesión sigue abierta

### CA8: Cuenta inactiva

- **Dado** una cuenta inactiva sin el perfil de profesor
- **Cuando** le doy el perfil de profesor
- **Entonces** el listado la muestra como profesor, pero la persona no puede entrar hasta que se reactive la cuenta

## Fuera de alcance

- Dar el perfil de profesor al crear la cuenta (E01-HU08).
- Impedir que se quite el perfil a un profesor con cursos activos (E13-HU13).

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Ninguna en esta épica; la de los cursos activos queda en E03. | Responsable de producto | Resuelta en E13-HU13 (ADR-N-0017). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Enlace a la decisión vigente (ADR-N-0009 sustituye a ADR-N-0006) | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Revisión de casos límite: al quitar el perfil se cierran las sesiones abiertas (R3, CA4) y el administrador puede quitárselo a sí mismo (RN4) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Enlace a ADR-N-0012, que afecta a esta historia | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Notas en RN1 y RN2 con su resolución en E03-HU13 (ADR-N-0017) | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | Pasa a «Dar y quitar el perfil de profesor»: los perfiles de una cuenta existente se cambian solo desde la ventana de perfiles del listado (R1, R5, CA5, CA7); cualquier cambio de perfiles cierra las sesiones como mucho en el minuto siguiente (R3, CA3, CA4); el administrador se da el perfil de profesor desde aquí (RN4 y CA6, procedentes de E01-HU08); cuentas inactivas o pendientes (RN5, CA8); RN6 | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | Pasa a Validada | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | Pasa a Implementada | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | Ajuste de redacción: los perfiles se cambian desde la edición de la cuenta, no desde una ventana propia (descripción, R1, CA7); el comportamiento no cambia | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | Ajuste: la edición de la cuenta incluye los perfiles y se guardan juntos (R1); RN4 se reformula: el administrador se da o se quita el perfil de profesor desde la edición de su propia cuenta, donde también corrige su nombre y apellidos | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | Vuelve a Validada tras la nueva validación de la edición unificada de la cuenta (datos y perfiles en una sola acción, edición de la cuenta propia) | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | Pasa a Implementada | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E13 (E13-HU12, E13-HU13) por [ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
