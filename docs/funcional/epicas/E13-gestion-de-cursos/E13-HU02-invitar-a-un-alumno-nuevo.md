# E13-HU02 — Invitar a un alumno nuevo a mi curso

| Campo | Valor |
|---|---|
| Épica | [E13 — Gestión de cursos](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Alta |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** dar de alta a un alumno nuevo desde mi curso con su correo **para** que reciba su acceso
y empiece a trabajar en mi curso sin depender del administrador.

## Descripción

Es la forma habitual de incorporar alumnos. El profesor escribe el correo del alumno desde el curso y, si ese correo no
tiene cuenta, la plataforma la crea por invitación, igual que cuando la crea el administrador (E01-HU06): una
contraseña temporal enviada por correo que hay que cambiar en el primer acceso. La cuenta no tiene ningún perfil: es
alumno porque está en el curso ([ADR-N-0007](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)). Si el correo
ya tiene cuenta, se sigue E13-HU03.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Desde un curso activo suyo, el profesor indica el correo, el nombre y los apellidos del alumno. |
| R2 | Si el correo no tiene cuenta, se crea por invitación con las mismas reglas que E01-HU06: contraseña temporal al azar que nadie ve, enviada por correo en el idioma de la instalación, con la marca de cambio obligatorio y, si la instalación lo exige, con el correo de confirmación. |
| R3 | La cuenta nueva queda como alumno del curso y aparece en su lista de alumnos (E13-HU04). |
| R4 | La cuenta nueva no tiene ningún perfil. |
| R5 | Si el correo de invitación no se puede enviar, no se crea la cuenta ni se añade al curso, y el profesor ve un mensaje de error. |
| R6 | Si la plataforma no tiene el envío de correo activado, no se ofrece invitar a alumnos nuevos: el profesor solo puede añadir a quien ya tiene cuenta (E13-HU03). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | El correo, el nombre y los apellidos siguen las reglas de E01-HU06: obligatorios, de 200 caracteres como máximo, correo con formato válido y sin acentos, de cualquier dominio, comparado sin espacios ni mayúsculas. |
| RN2 | Solo se pueden añadir alumnos a un curso activo. |
| RN3 | No se avisa a nadie más que al alumno, que recibe el correo de invitación. |
| RN4 | El profesor no puede crear cuentas con contraseña permanente, ni dar perfiles a las cuentas que crea: lo hace el administrador (E01). |

## Criterios de aceptación

### CA1: Alta de un alumno nuevo

- **Dado** un curso activo mío y un correo que no tiene cuenta
- **Cuando** añado al curso ese correo, con un nombre y unos apellidos
- **Entonces** el alumno aparece en la lista del curso y recibe un correo con una contraseña temporal

### CA2: Primer acceso del alumno

- **Dado** que he recibido el correo de invitación de mi profesor
- **Cuando** inicio sesión con la contraseña temporal
- **Entonces** se me pide una contraseña nueva y, después, entro como alumno del curso

### CA3: Cuenta sin perfiles

- **Dado** que he dado de alta a un alumno nuevo
- **Cuando** el administrador consulta su cuenta
- **Entonces** la cuenta no tiene ni el perfil de profesor ni el de administrador

### CA4: Datos incompletos o no válidos

- **Dado** que estoy dando de alta a un alumno nuevo
- **Cuando** dejo el correo, el nombre o los apellidos sin rellenar, escribo un correo no válido o un dato de más de 200 caracteres
- **Entonces** veo un mensaje junto al dato que falla y no se crea la cuenta

### CA5: Fallo al enviar el correo

- **Dado** que el correo de invitación no se puede enviar
- **Cuando** doy de alta a un alumno nuevo
- **Entonces** veo un mensaje de error, la cuenta no se crea y el curso no cambia

### CA6: Sin envío de correo

- **Dado** que la plataforma no tiene el envío de correo activado
- **Cuando** voy a añadir un alumno a mi curso
- **Entonces** no se me ofrece dar de alta a un alumno nuevo, solo añadir a quien ya tiene cuenta

### CA7: Curso finalizado

- **Dado** un curso mío finalizado
- **Cuando** lo abro
- **Entonces** no tengo la opción de añadir alumnos

## Fuera de alcance

- Añadir al curso a alguien que ya tiene cuenta (E13-HU03).
- Dar de alta a varios alumnos a la vez o importarlos desde un fichero o desde el centro.
- Que el alumno se una a un curso por su cuenta (con un código o un enlace).
- Reenviar la invitación: si no llega, el administrador restablece la contraseña (E01-HU15).

## Decisiones relacionadas

- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Ninguna. | | |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E03-HU02 a E13-HU02: la gestión de cursos se aplaza a después de E12 ([ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |
