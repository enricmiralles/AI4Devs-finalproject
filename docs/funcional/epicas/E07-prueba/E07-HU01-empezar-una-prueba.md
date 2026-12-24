# E07-HU01 — Empezar una prueba en una ronda activa

| Campo | Valor |
|---|---|
| Épica | [E07 — Prueba](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Alumno |
| Validada por | — |

## Historia

**Como** alumno, **quiero** empezar una prueba en una ronda activa de mi curso, con los verbos que la plataforma elige
y sin saber cuáles son hasta que empiezo, **para** autoevaluarme en las mismas condiciones que la prueba del aula.

## Descripción

Desde una ronda activa de su curso (E04-HU08), el alumno empieza una prueba. La plataforma prepara la prueba: elige los
verbos que entran según el máximo que fijó el profesor, decide al azar qué forma se da como pista de cada verbo y los
ordena al azar. No hay límite de tiempo y se puede hacer tantas veces como se quiera; cada prueba es distinta si la
ronda tiene más verbos que el máximo.

Esta historia solo prepara la prueba y la abre en su primer verbo. Cómo se responde está en E07-HU02, cómo se envía y
se corrige en E07-HU03.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Desde una ronda activa de su curso, el alumno puede empezar una prueba. |
| R2 | Si la ronda no tiene máximo de verbos, o tiene tantos verbos como el máximo o menos, entran todos sus verbos. |
| R3 | Si la ronda tiene más verbos que el máximo, entran todos los verbos nuevos de la ronda y el resto se completa con una selección aleatoria de los demás, hasta llegar al máximo. |
| R4 | Si los verbos nuevos superan el máximo, entran solo tantos como el máximo, elegidos al azar entre ellos. |
| R5 | De cada verbo de la prueba se da como pista una forma elegida al azar (infinitivo, pasado simple, participio o traducción), distinta de un verbo a otro. |
| R6 | Cuando la pista es la traducción, se muestra la traducción principal del catálogo. |
| R7 | Los verbos de la prueba se presentan en orden aleatorio. |
| R8 | La prueba se abre en el primer verbo. Al empezar, el alumno ve cuántos verbos tiene la prueba. |
| R9 | Si el alumno ya tenía una prueba empezada sin enviar y empieza otra, la anterior se descarta (E07-HU02). |
| R10 | La prueba se puede hacer en el móvil, la tableta y el ordenador. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Solo se puede empezar una prueba en una ronda activa (entre su fecha de inicio y la de fin, ambas incluidas) del curso activo del alumno. |
| RN2 | No se puede hacer una prueba en las rondas pasadas, en las que no han empezado, en las que no tienen verbos (E12-HU09) ni en las de un curso finalizado (E13-HU08). En las pasadas se sigue pudiendo practicar (E06). |
| RN3 | Un verbo es nuevo en una ronda si no aparecía en ninguna ronda anterior del mismo curso (E04-HU03). |
| RN4 | La selección de los verbos es distinta en cada prueba cuando hay parte aleatoria: no se fija por ronda ni por alumno. |
| RN5 | El alumno no elige los verbos ni la pista. |
| RN6 | Los verbos desactivados que conserva una ronda ya empezada también pueden entrar en la prueba (E12-HU06). |
| RN7 | Se puede hacer tantas pruebas como se quiera y sin límite de tiempo. |
| RN8 | Empezar una prueba no cuenta como práctica (E06-HU03) y no genera ninguna nota hasta que se envía (E07-HU03). |

## Criterios de aceptación

### CA1: Entran todos los verbos

- **Dado** una ronda activa de 8 verbos con un máximo de 10
- **Cuando** empiezo una prueba
- **Entonces** la prueba tiene los 8 verbos de la ronda

### CA2: Ronda sin máximo

- **Dado** una ronda activa de 25 verbos sin máximo
- **Cuando** empiezo una prueba
- **Entonces** la prueba tiene los 25 verbos

### CA3: Verbos nuevos más al azar

- **Dado** una ronda activa de 20 verbos con un máximo de 10, de los cuales 4 son nuevos
- **Cuando** empiezo una prueba
- **Entonces** la prueba tiene los 4 verbos nuevos y 6 más elegidos al azar entre los otros 16

### CA4: Más verbos nuevos que el máximo

- **Dado** una ronda activa de 20 verbos nuevos con un máximo de 10
- **Cuando** empiezo una prueba
- **Entonces** la prueba tiene 10 de esos verbos, elegidos al azar

### CA5: Cada prueba es distinta

- **Dado** una ronda activa de 20 verbos con un máximo de 10
- **Cuando** empiezo dos pruebas seguidas
- **Entonces** los verbos que no son nuevos pueden ser distintos en cada una

### CA6: Pista al azar

- **Dado** una prueba de varios verbos
- **Cuando** voy viendo cada verbo
- **Entonces** de cada uno se me da como pista el infinitivo, el pasado, el participio o la traducción, y no es la misma para todos

### CA7: Pista de la traducción

- **Dado** que el verbo *go* tiene las traducciones «ir» y «anar» y su pista es la traducción
- **Cuando** lo veo en la prueba
- **Entonces** la pista es «ir»

### CA8: Orden al azar

- **Dado** una ronda activa cuyos verbos empiezan por A, B y C
- **Cuando** empiezo una prueba
- **Entonces** los verbos no tienen por qué aparecer en orden alfabético

### CA9: Ronda pasada

- **Dado** una ronda de mi curso que terminó la semana pasada
- **Cuando** busco la forma de empezar una prueba en ella
- **Entonces** no puedo, y sí puedo practicar con sus verbos

### CA10: Curso finalizado

- **Dado** una ronda de un curso que el profesor ha finalizado
- **Cuando** intento empezar una prueba
- **Entonces** no puedo

### CA11: Empezar otra prueba

- **Dado** una prueba que tengo empezada sin enviar
- **Cuando** empiezo otra en la misma ronda
- **Entonces** la nueva empieza desde el primer verbo y la anterior se descarta

## Fuera de alcance

- Elegir los verbos, la pista o el número de verbos de la prueba.
- Un límite de tiempo o de intentos.
- Responder la prueba y navegar entre sus verbos (E07-HU02).
- Enviar y corregir la prueba (E07-HU03).
- Hacer pruebas en rondas que ya no están activas.

## Decisiones relacionadas

- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué verbos entran cuando la ronda tiene más verbos que el máximo? | Responsable de producto | Todos los nuevos y el resto al azar; si los nuevos superan el máximo, entre ellos al azar (R3, R4). |
| ¿La pista puede ser la traducción? | Responsable de producto | Sí, la pista puede ser la traducción; se muestra la principal del catálogo (R5, R6). |
| ¿En qué orden salen los verbos? | Responsable de producto | Al azar (R7). |
| ¿Qué pasa con una prueba anterior sin enviar? | Responsable de producto | Se descarta (R9). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E12 (E12-HU06, E12-HU09) por [ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E13 (E13-HU08) por [ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-24 | Las traducciones no tienen orden: una es la principal, la que se muestra como pista (R6) | Enric Miralles (redacción asistida por IA) |
