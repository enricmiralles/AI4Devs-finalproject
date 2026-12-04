# E04 — Rondas

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Alta |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-04 |

## Objetivo de negocio

Que el profesor planifique el estudio de su clase en rondas (normalmente semanales), indicando qué verbos hay que
saber en cada momento y cómo será la prueba.

## Perfiles implicados

- Profesor
- Alumno (ve las rondas de su clase)

## Alcance

### Incluido

- En cada clase, el profesor crea y edita rondas. Para cada ronda decide:
  - las fechas entre las que está activa;
  - la lista completa de verbos del catálogo, que normalmente acumula los de las rondas anteriores pero no tiene por
    qué;
  - el número máximo de verbos de la prueba.
- Puede haber varias rondas activas a la vez.
- Un verbo es nuevo en una ronda si no aparecía en ninguna ronda anterior de la misma clase.

### Fuera de alcance

- Rondas compartidas entre clases.

## Historias de usuario

Pendientes de redactar.

## Decisiones relacionadas

- [ADR-N-0004: Selección de los verbos de la prueba](../../adr-negocio.md#adr-n-0004-selección-de-los-verbos-de-la-prueba)

## Dudas abiertas

- Si se puede editar o borrar una ronda que ya tiene prácticas o pruebas hechas.
