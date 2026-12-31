# E04-HU08 — Consultar las rondas de mi curso como alumno

| Campo | Valor |
|---|---|
| Épica | [E04 — Rondas](epica.md) |
| Estado | Implementada |
| Prioridad | Alta |
| Perfil | Alumno |
| Validada por | Enric Miralles |

## Historia

**Como** alumno, **quiero** ver las rondas de mi curso, con sus fechas y sus verbos, **para** saber qué tengo que
estudiar ahora y qué puedo repasar de semanas anteriores.

## Descripción

El alumno ve las rondas de su curso activo que ya han empezado: las activas (en las que puede practicar y hacer
pruebas) y las pasadas (en las que solo puede practicar). Las que todavía no han empezado no las ve, porque el profesor
aún puede cambiarlas. De cada ronda ve su nombre, sus fechas, su situación y sus verbos. El número de prácticas y de
pruebas, la nota máxima y los cursos de años anteriores se consultan en el historial (E08), y desde aquí se elige con
qué ronda practicar (E06) o hacer la prueba (E07).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El alumno ve la lista de las rondas ya empezadas de su curso activo, de la más reciente a la más antigua, separando las activas de las pasadas. |
| R2 | De cada ronda ve el nombre, la fecha de inicio y la de fin, y si está activa o pasada. |
| R3 | Al abrir una ronda ve sus verbos, en orden alfabético del infinitivo, con su infinitivo, su pasado simple, su participio y su traducción. |
| R4 | No ve las rondas que todavía no han empezado ni las que están sin verbos (E12-HU09). |
| R5 | No ve los verbos que el profesor quita de una ronda ni las pruebas borradas por un cambio de verbos (E04-HU05). |
| R6 | Si no hay ninguna ronda empezada, se le indica que todavía no tiene rondas. |
| R7 | Si el alumno no tiene ningún curso activo, no ve rondas; sigue viendo sus cursos pasados en el historial (E08). |
| R8 | De cada ronda se muestran ya los campos del número de prácticas, el número de pruebas y la nota máxima, sin valor (vacíos) hasta que E08 los rellene. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Situación de una ronda: igual que en E04-HU03, RN1. |
| RN2 | Los verbos de una ronda son los que tiene en este momento, con las formas y traducciones actuales del catálogo (E12-HU05). Los verbos desactivados que una ronda ya empezada conserva se siguen viendo (E12-HU06). |
| RN3 | Las rondas de un curso finalizado se ven como pasadas y no admiten pruebas (E13-HU08). Si no habían empezado, no se ven. |
| RN4 | El alumno solo ve las rondas de su propio curso, nunca las de otros cursos. |
| RN5 | El alumno ve la lista de verbos de la ronda completa, aunque la prueba use solo una parte por el máximo fijado por el profesor. |

## Criterios de aceptación

### CA1: Lista de rondas

- **Dado** un alumno de un curso con una ronda activa, una pasada y una que empieza la semana próxima
- **Cuando** consulta las rondas de su curso
- **Entonces** ve la activa y la pasada, con su nombre y sus fechas, y no ve la próxima

### CA2: Verbos de una ronda

- **Dado** una ronda activa con los verbos *go*, *be* y *take*
- **Cuando** el alumno la abre
- **Entonces** ve los tres verbos, en este orden: *be*, *go* y *take*, con su infinitivo, pasado simple, participio y
  traducción

### CA3: Ronda pasada

- **Dado** una ronda que terminó la semana pasada
- **Cuando** el alumno la consulta
- **Entonces** la ve como pasada, con sus verbos, para repasarlos

### CA4: Máximo de la prueba

- **Dado** una ronda de veinte verbos con un máximo de diez en la prueba
- **Cuando** el alumno abre la ronda
- **Entonces** ve los veinte verbos

### CA5: Ronda sin verbos

- **Dado** una ronda que ha empezado pero se ha quedado sin verbos
- **Cuando** el alumno consulta las rondas de su curso
- **Entonces** no aparece en su lista

### CA6: Cambio de verbos por el profesor

- **Dado** que el profesor ha quitado un verbo de una ronda activa
- **Cuando** el alumno la consulta
- **Entonces** ya no ve ese verbo

### CA7: Sin rondas

- **Dado** un alumno cuyo curso todavía no tiene rondas empezadas
- **Cuando** consulta sus rondas
- **Entonces** se le indica que todavía no tiene rondas

### CA8: Curso finalizado

Movido a [E13-HU16](../E13-gestion-de-cursos/E13-HU16-entrar-sin-curso-activo.md) (antes E08-HU01), CA8: sin curso
activo no se ven rondas desde esta consulta (R7).

### CA9: Rondas de otro curso

- **Dado** un alumno de un curso
- **Cuando** consulta rondas
- **Entonces** solo ve las de su curso

### CA10: Campos de resultados vacíos

- **Dado** una ronda de mi curso
- **Cuando** la consulto
- **Entonces** veo los campos de prácticas, pruebas y nota máxima, todavía sin valor

### CA11: Abrir una ronda ajena

- **Dado** una persona que no es el profesor del curso de una ronda ni alumno en activo de ese curso
- **Cuando** intenta abrirla, también conociendo su dirección
- **Entonces** no ve sus datos ni sus verbos y se le responde igual que si la ronda no existiera

### CA12: Abrir una ronda que todavía no puede ver

- **Dado** un alumno de un curso con una ronda que no ha empezado o que está sin verbos
- **Cuando** intenta abrirla conociendo su dirección
- **Entonces** no ve sus datos ni sus verbos y se le responde igual que si la ronda no existiera

## Fuera de alcance

- Rellenar las prácticas, las pruebas y la nota máxima de cada ronda, y las rondas de cursos anteriores (E08).
- Practicar o hacer la prueba (E06, E07).

## Decisiones relacionadas

- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0033: Práctica seguida que siempre continúa donde se dejó](../../adr-negocio.md#adr-n-0033-práctica-seguida-que-siempre-continúa-donde-se-dejó)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿El alumno ve las rondas que todavía no han empezado? | Responsable de producto | No, porque el profesor aún puede cambiarlas (R4). |
| ¿Cómo se reparte la consulta de rondas entre esta historia y el historial de E08? | Responsable de producto | Aquí, nombre, fechas y verbos del curso activo; en E08, el contenido de las prácticas, las pruebas, la nota máxima y los cursos anteriores. Esta historia ya muestra esos campos, vacíos (R8). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Los verbos de la ronda se muestran en orden alfabético del infinitivo (R3, CA2), según ADR-N-0020 | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E12 (E12-HU05, E12-HU06, E12-HU09) por [ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E13 (E13-HU08) por [ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Validada por negocio | Enric Miralles |
| 2026-12-30 | CA8 movido a E08-HU01 (CA8), porque choca con R7; el identificador CA8 no se reutiliza | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Añadido el control de acceso directo a una ronda (CA11, CA12), a petición del responsable de producto | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Implementada | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | Enlace actualizado a ADR-N-0033, que sustituye a ADR-N-0020, sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | Enlace de CA8 actualizado: E08-HU01 es ahora E13-HU16, sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
