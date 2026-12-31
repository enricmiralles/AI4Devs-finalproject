# E08-HU02 — Ver mis prácticas, mis pruebas y mi nota máxima en cada ronda

| Campo | Valor |
|---|---|
| Épica | [E08 — Seguimiento e historial](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Alumno |
| Validada por | — |

## Historia

**Como** alumno, **quiero** ver en cada ronda cuántas veces he practicado, cuántas pruebas he hecho y cuál es mi mejor
nota **para** saber cómo voy y en qué rondas me falta estudiar.

## Descripción

En la lista de rondas de su curso activo (E04-HU08), el alumno ve junto a cada ronda tres datos suyos: el número de
prácticas, el número de pruebas y su nota máxima. Rellena los campos que E04-HU08 ya muestra vacíos. Son datos del propio
alumno: no ve los de sus compañeros. La nota es orientativa y no tiene valor académico.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | De cada ronda de su curso activo que ve el alumno (E04-HU08), se muestra el número de prácticas suyas en ella (E06-HU03). |
| R2 | De cada ronda se muestra el número de pruebas suyas que ha enviado en ella (E07-HU03). |
| R3 | De cada ronda se muestra su nota máxima: la mejor nota de sus pruebas en esa ronda, de 0 a 100, redondeada a un número entero (E05-HU04). |
| R4 | Si no ha hecho ninguna prueba en la ronda, en la nota máxima se indica «sin pruebas», no 0. |
| R5 | Una ronda sin prácticas ni pruebas muestra 0 prácticas, 0 pruebas y «sin pruebas». |
| R6 | Los datos se muestran igual en las rondas activas y en las pasadas. |
| R7 | Los datos de una ronda se actualizan al volver a ella tras practicar o hacer una prueba, sin recargar la página a mano. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Se cuenta como práctica y como prueba lo que define E06-HU03 y E07-HU03: no cuenta una prueba descartada ni una abandonada. |
| RN2 | La nota máxima se calcula con las notas exactas de las pruebas y se redondea al mostrarla: la mayor nota exacta, redondeada (E05-HU04). |
| RN3 | Si el administrador modifica un verbo y se vuelven a corregir las pruebas (E12-HU10), la nota máxima refleja las notas recalculadas. |
| RN4 | Si el profesor cambia los verbos de una ronda, las pruebas se borran (E04-HU05): la ronda muestra 0 pruebas y «sin pruebas». Las prácticas se conservan. |
| RN5 | El alumno solo ve sus propios datos. |
| RN6 | La nota es orientativa y no tiene valor académico. |

## Criterios de aceptación

### CA1: Contadores de una ronda

- **Dado** una ronda en la que he practicado 12 verbos y he enviado 2 pruebas
- **Cuando** consulto las rondas de mi curso
- **Entonces** esa ronda muestra 12 prácticas y 2 pruebas

### CA2: Nota máxima

- **Dado** una ronda con dos pruebas mías, de 60 y de 85
- **Cuando** la consulto
- **Entonces** su nota máxima es 85

### CA3: Nota máxima redondeada

- **Dado** una ronda en la que mi mejor prueba tiene la nota exacta 83,33
- **Cuando** la consulto
- **Entonces** su nota máxima es 83

### CA4: Sin pruebas

- **Dado** una ronda en la que he practicado pero no he hecho ninguna prueba
- **Cuando** la consulto
- **Entonces** muestra mis prácticas, 0 pruebas y «sin pruebas» en la nota máxima

### CA5: Una prueba con nota 0

- **Dado** una ronda en la que envié una prueba en blanco
- **Cuando** la consulto
- **Entonces** muestra 1 prueba y la nota máxima 0

### CA6: Ronda sin actividad

- **Dado** una ronda en la que no he hecho nada
- **Cuando** la consulto
- **Entonces** muestra 0 prácticas, 0 pruebas y «sin pruebas»

### CA7: Datos actualizados

- **Dado** que acabo de enviar una prueba en una ronda
- **Cuando** vuelvo a la lista de rondas
- **Entonces** veo una prueba más y mi nota máxima actualizada

### CA8: Pruebas borradas por un cambio de verbos

- **Dado** una ronda con 3 pruebas mías en la que el profesor cambia los verbos
- **Cuando** la consulto
- **Entonces** muestra 0 pruebas y «sin pruebas», y mis prácticas se mantienen

### CA9: Nota recalculada

- **Dado** una prueba mía con nota 70 cuyo verbo modifica el administrador de modo que la nota pasa a 80
- **Cuando** consulto la ronda
- **Entonces** mi nota máxima refleja el 80

### CA10: Solo mis datos

- **Dado** una ronda en la que mis compañeros también han practicado
- **Cuando** la consulto
- **Entonces** veo solo mis prácticas, mis pruebas y mi nota

## Fuera de alcance

- El detalle de cada prueba y las gráficas de evolución (fuera del MVP).
- Los verbos que más falla el alumno y el tiempo dedicado.
- Comparar al alumno con sus compañeros o con el curso.
- Las rondas de los cursos pasados (E13-HU15).

## Decisiones relacionadas

- [ADR-N-0002: Puntuación parcial de los errores leves de escritura](../../adr-negocio.md#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura)
- [ADR-N-0033: Práctica seguida que siempre continúa donde se dejó](../../adr-negocio.md#adr-n-0033-práctica-seguida-que-siempre-continúa-donde-se-dejó)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿La nota máxima se muestra con decimales? | Responsable de producto | No: entera, como la nota de la prueba (R3). |
| ¿Cómo se distingue «ninguna prueba» de «una prueba con nota 0»? | Responsable de producto | Con «sin pruebas» (R4). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E12 (E12-HU10) por [ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E13 (E13-HU15) por [ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | Enlace actualizado a ADR-N-0033, que sustituye a ADR-N-0020, sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
