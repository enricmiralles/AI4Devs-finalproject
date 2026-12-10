# E04-HU08 — Consultar las rondas de mi clase como alumno

| Campo | Valor |
|---|---|
| Épica | [E04 — Rondas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Alumno |
| Validada por | — |

## Historia

**Como** alumno, **quiero** ver las rondas de mi clase, con sus fechas y sus verbos, **para** saber qué tengo que
estudiar ahora y qué puedo repasar de semanas anteriores.

## Descripción

El alumno ve las rondas de su clase activa que ya han empezado: las activas (en las que puede practicar y hacer
pruebas) y las pasadas (en las que solo puede practicar). Las que todavía no han empezado no las ve, porque el profesor
aún puede cambiarlas. De cada ronda ve su nombre, sus fechas, su situación y sus verbos. El número de prácticas y de
pruebas, la nota máxima y las clases de cursos anteriores se consultan en el historial (E08), y desde aquí se elige con
qué ronda practicar (E06) o hacer la prueba (E07).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El alumno ve la lista de las rondas ya empezadas de su clase activa, de la más reciente a la más antigua, separando las activas de las pasadas. |
| R2 | De cada ronda ve el nombre, la fecha de inicio y la de fin, y si está activa o pasada. |
| R3 | Al abrir una ronda ve sus verbos, en orden alfabético del infinitivo, con su infinitivo, su pasado simple, su participio y su traducción. |
| R4 | No ve las rondas que todavía no han empezado ni las que están sin verbos (E04-HU07). |
| R5 | No ve los verbos que el profesor quita de una ronda ni las pruebas borradas por un cambio de verbos (E04-HU05). |
| R6 | Si no hay ninguna ronda empezada, se le indica que todavía no tiene rondas. |
| R7 | Si el alumno no tiene ninguna clase activa, no ve rondas; sigue viendo sus clases pasadas en el historial (E08). |
| R8 | De cada ronda se muestran ya los campos del número de prácticas, el número de pruebas y la nota máxima, sin valor (vacíos) hasta que E08 los rellene. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Situación de una ronda: igual que en E04-HU03, RN1. |
| RN2 | Los verbos de una ronda son los que tiene en este momento, con las formas y traducciones actuales del catálogo (E02-HU05). Los verbos desactivados que una ronda ya empezada conserva se siguen viendo (E02-HU06). |
| RN3 | Las rondas de una clase finalizada se ven como pasadas y no admiten pruebas (E03-HU08). Si no habían empezado, no se ven. |
| RN4 | El alumno solo ve las rondas de su propia clase, nunca las de otras clases. |
| RN5 | El alumno ve la lista de verbos de la ronda completa, aunque la prueba use solo una parte por el máximo fijado por el profesor. |

## Criterios de aceptación

### CA1: Lista de rondas

- **Dado** un alumno de una clase con una ronda activa, una pasada y una que empieza la semana próxima
- **Cuando** consulta las rondas de su clase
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
- **Cuando** el alumno consulta las rondas de su clase
- **Entonces** no aparece en su lista

### CA6: Cambio de verbos por el profesor

- **Dado** que el profesor ha quitado un verbo de una ronda activa
- **Cuando** el alumno la consulta
- **Entonces** ya no ve ese verbo

### CA7: Sin rondas

- **Dado** un alumno cuya clase todavía no tiene rondas empezadas
- **Cuando** consulta sus rondas
- **Entonces** se le indica que todavía no tiene rondas

### CA8: Clase finalizada

- **Dado** un alumno cuya clase ha sido finalizada
- **Cuando** abre una ronda que estaba activa
- **Entonces** la ve como pasada y no puede hacer pruebas en ella

### CA9: Rondas de otra clase

- **Dado** un alumno de una clase
- **Cuando** consulta rondas
- **Entonces** solo ve las de su clase

### CA10: Campos de resultados vacíos

- **Dado** una ronda de mi clase
- **Cuando** la consulto
- **Entonces** veo los campos de prácticas, pruebas y nota máxima, todavía sin valor

## Fuera de alcance

- Rellenar las prácticas, las pruebas y la nota máxima de cada ronda, y las rondas de clases anteriores (E08).
- Practicar o hacer la prueba (E06, E07).

## Decisiones relacionadas

- [ADR-N-0004: Selección de los verbos de la prueba](../../adr-negocio.md#adr-n-0004-selección-de-los-verbos-de-la-prueba)
- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0020: Práctica seguida: la plataforma propone los verbos y el alumno elige la pista](../../adr-negocio.md#adr-n-0020-práctica-seguida-la-plataforma-propone-los-verbos-y-el-alumno-elige-la-pista)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿El alumno ve las rondas que todavía no han empezado? | Responsable de producto | No, porque el profesor aún puede cambiarlas (R4). |
| ¿Cómo se reparte la consulta de rondas entre esta historia y el historial de E08? | Responsable de producto | Aquí, nombre, fechas y verbos de la clase activa; en E08, el contenido de las prácticas, las pruebas, la nota máxima y las clases anteriores. Esta historia ya muestra esos campos, vacíos (R8). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Los verbos de la ronda se muestran en orden alfabético del infinitivo (R3, CA2), según ADR-N-0020 | Enric Miralles (redacción asistida por IA) |
