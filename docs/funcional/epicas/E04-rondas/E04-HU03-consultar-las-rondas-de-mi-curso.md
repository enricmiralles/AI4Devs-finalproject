# E04-HU03 — Consultar las rondas de mi curso

| Campo | Valor |
|---|---|
| Épica | [E04 — Rondas](epica.md) |
| Estado | Implementada |
| Prioridad | Alta |
| Perfil | Profesor |
| Validada por | Enric Miralles (2026-12-28) |

## Historia

**Como** profesor, **quiero** ver las rondas de mi curso, con su situación y sus verbos, y cuáles son los verbos nuevos
de cada una **para** saber qué tienen que estudiar mis alumnos en cada momento y preparar la ronda siguiente.

## Descripción

Desde cada uno de sus cursos, el profesor ve la lista de sus rondas, de la más reciente a la más antigua. De cada una
ve su nombre, sus fechas, su situación (no empezada, activa o pasada), el máximo de verbos de la prueba y cuántos verbos
tiene. Al abrir una ronda ve la lista completa de verbos, con los que son nuevos señalados: un verbo es nuevo en una
ronda si no aparece en ninguna ronda anterior del mismo curso, y es lo que más importa en la prueba (E07). El número
de prácticas, de pruebas y las notas de cada alumno se consultan en el seguimiento (E08).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El profesor ve las rondas de cada curso suyo, activo o finalizado, ordenadas por fecha de inicio, de la más reciente a la más antigua. |
| R2 | De cada ronda se muestra el nombre, la fecha de inicio y la de fin, la situación, el número de verbos y el máximo de verbos de la prueba (o «todos» si no tiene). |
| R3 | Al abrir una ronda, el profesor ve todos sus verbos, con su infinitivo, su pasado simple, su participio y su traducción. |
| R4 | En la lista de verbos, los nuevos de esa ronda aparecen señalados. |
| R5 | Si el curso todavía no tiene rondas, se le indica y se le ofrece crear la primera (E04-HU01). |
| R6 | En un curso finalizado, las rondas se ven en solo lectura (E13-HU08). |
| R7 | Las rondas con la misma fecha de inicio aparecen con la creada más tarde primero. |
| R8 | Los verbos de una ronda se muestran en orden alfabético del infinitivo. |
| R9 | De cada verbo se muestra solo su traducción principal. |
| R10 | En las formas de dos palabras se distingue si son las dos obligatorias («was / were») o si vale cualquiera («learnt o learned»). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Situación de una ronda: **no empezada** si hoy es anterior a su fecha de inicio, **activa** si está entre sus fechas (ambas incluidas) y **pasada** si hoy es posterior a su fecha de fin. |
| RN2 | Una ronda de un curso finalizado se muestra siempre como pasada, o como no abierta si no había empezado (E13-HU08). Si no tiene verbos, se muestra como sin verbos (E12-HU09). |
| RN3 | Una ronda es «anterior» a otra del mismo curso si su fecha de inicio es anterior. Un verbo es nuevo en una ronda si no está en ninguna ronda anterior del curso. |
| RN4 | Si hay varias rondas con la misma fecha de inicio, ninguna es anterior a las otras. |
| RN5 | Los verbos nuevos se calculan en el momento de consultar: si el profesor cambia los verbos o las fechas de una ronda, cambia lo que es nuevo en las demás. |
| RN6 | El profesor solo ve las rondas de sus propios cursos. |

## Criterios de aceptación

### CA1: Lista de rondas

- **Dado** un curso mío con tres rondas
- **Cuando** abro el curso
- **Entonces** veo las tres, de la más reciente a la más antigua, con su nombre, fechas, situación, número de verbos y máximo de la prueba

### CA2: Situación de cada ronda

- **Dado** una ronda que empieza mañana, otra que termina hoy y otra que terminó ayer
- **Cuando** consulto la lista
- **Entonces** la primera aparece como no empezada, la segunda como activa y la tercera como pasada

### CA3: Verbos nuevos

- **Dado** una ronda «Semana 1» con *go* y *see*, y una ronda «Semana 2» posterior con *go*, *see* y *eat*
- **Cuando** abro «Semana 2»
- **Entonces** solo *eat* aparece señalado como nuevo

### CA4: Primera ronda

- **Dado** la ronda más antigua del curso
- **Cuando** abro su lista de verbos
- **Entonces** todos sus verbos aparecen señalados como nuevos

### CA5: Verbo que reaparece

- **Dado** un verbo que estaba en la «Semana 1», no en la «Semana 2» y sí en la «Semana 3»
- **Cuando** abro «Semana 3»
- **Entonces** el verbo no aparece como nuevo, porque ya salía en una ronda anterior

### CA6: Cambia lo que es nuevo

- **Dado** una ronda «Semana 2» en la que *eat* es nuevo
- **Cuando** añado *eat* a «Semana 1»
- **Entonces** en «Semana 2» *eat* deja de aparecer como nuevo

### CA7: Curso sin rondas

- **Dado** un curso mío sin rondas
- **Cuando** la abro
- **Entonces** se me indica que no tiene rondas y se me ofrece crear la primera

### CA8: Máximo sin indicar

- **Dado** una ronda sin máximo de verbos de la prueba
- **Cuando** consulto la lista
- **Entonces** el máximo aparece como «todos»

### CA9: Curso finalizado

- **Dado** un curso mío finalizado con rondas
- **Cuando** la abro
- **Entonces** veo sus rondas y sus verbos, sin opción de crearlas ni modificarlas

### CA10: Misma fecha de inicio

- **Dado** dos rondas de mi curso con la misma fecha de inicio
- **Cuando** consulto la lista
- **Entonces** aparece primero la que creé más tarde

### CA11: Cómo se ven los verbos

- **Dado** una ronda con *learn*, *be* y *go*
- **Cuando** la abro
- **Entonces** veo *be*, *go* y *learn*, en ese orden, cada uno con su traducción principal; el pasado de *be* se ve como «was / were» y el de *learn* como «learnt o learned»

### CA12: Rondas de otro profesor

- **Dado** un curso de otro profesor, con rondas
- **Cuando** intento consultar como profesor sus rondas o una de ellas, también conociendo su dirección
- **Entonces** no veo sus datos ni sus verbos y se me responde igual que si no existieran

## Fuera de alcance

- Las prácticas, las pruebas y las notas de cada alumno (E08).
- Que el administrador consulte las rondas de los cursos de otros profesores.

## Decisiones relacionadas


## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué es una ronda «anterior» para decidir qué verbos son nuevos? | Responsable de producto | La que tiene una fecha de inicio anterior; con la misma fecha, ninguna es anterior (RN3, RN4). |
| ¿Se recalculan los verbos nuevos cuando cambia otra ronda? | Responsable de producto | Sí, siempre se calculan al consultar (RN5). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E12 (E12-HU09) por [ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E13 (E13-HU08) por [ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-28 | Orden de rondas y verbos, traducción principal y formas de dos palabras (R7 a R10, CA10, CA11), tras revisar los casos límite con el responsable de producto | Enric Miralles (redacción asistida por IA) |
| 2026-12-28 | Validada por el responsable de producto | Enric Miralles (redacción asistida por IA) |
| 2026-12-28 | Implementada. La comprobación por el responsable de producto queda por terminar | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Añadido el control de acceso a rondas ajenas (CA12), a petición del responsable de producto, sin cambiar lo implementado | Enric Miralles (redacción asistida por IA) |
