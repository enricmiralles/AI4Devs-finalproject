# E07 — Prueba

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Alta |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-10 |

## Objetivo de negocio

Que el alumno se autoevalúe en las mismas condiciones que la prueba del aula y sepa cómo va antes de hacerla, con una
nota orientativa sin valor académico.

## Perfiles implicados

- Alumno

## Alcance

### Incluido

- Solo se puede hacer en las rondas activas, sin límite de tiempo y tantas veces como se quiera.
- Verbos que entran:
  - si la ronda tiene tantos verbos como el máximo o menos, entran todos;
  - si tiene más, entran todos los verbos nuevos y el resto se completa con una selección aleatoria, distinta en
    cada prueba. Si los nuevos superan el máximo, se elige al azar entre ellos.
- De cada verbo se da una forma al azar como pista y el alumno completa las demás.
- Corrección con los criterios de E05. Al terminar, el alumno ve su nota en porcentaje (de 0 a 100).
- Se guarda el resultado de cada prueba, con las respuestas del alumno, aunque no se muestren (ver el detalle sigue
  fuera de alcance).
- Si el administrador modifica las formas o las traducciones de un verbo (E02-HU05), se vuelven a corregir las pruebas
  ya hechas con él, en cualquier ronda, y su nota se recalcula: puede subir o bajar.

### Fuera de alcance

- Pruebas en rondas que ya no están activas.
- Ver el detalle de las pruebas ya hechas, respuesta a respuesta.
- Cualquier uso de la nota con valor académico.

## Historias de usuario

Pendientes de redactar.

## Decisiones relacionadas

- [ADR-N-0004: Selección de los verbos de la prueba](../../adr-negocio.md#adr-n-0004-selección-de-los-verbos-de-la-prueba)
- [ADR-N-0002: Puntuación parcial de los errores leves de escritura](../../adr-negocio.md#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura)
- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)

## Dudas abiertas

- Qué pasa con una prueba que el alumno deja a medias (se descarta o cuenta como hecha).
- Qué pasa con una prueba que el alumno está haciendo mientras el administrador modifica uno de sus verbos.
