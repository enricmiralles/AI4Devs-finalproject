# E03 — Clases

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Alta |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-04 |

## Objetivo de negocio

Que el profesor organice a sus alumnos en clases, de modo que cada alumno trabaje con las rondas de su clase y el
profesor solo vea los datos de sus alumnos.

## Perfiles implicados

- Profesor
- Alumno

## Alcance

### Incluido

- El profesor crea sus clases.
- El profesor añade alumnos a una clase: da de alta uno nuevo (con el alta de E01) o añade a alguien que ya tiene
  cuenta.
- Un alumno solo está en una clase activa a la vez, pero conserva las clases de cursos anteriores.
- Al terminar el curso, el profesor da la clase por finalizada.

### Fuera de alcance

- Varios centros.
- Que el alumno se una a una clase por su cuenta.

## Historias de usuario

Pendientes de redactar.

## Decisiones relacionadas

- [ADR-N-0003: Alta de cuentas sin autorregistro](../../adr-negocio.md#adr-n-0003-alta-de-cuentas-sin-autorregistro)

## Dudas abiertas

- Qué pasa si el profesor añade a su clase a un alumno que ya está en otra clase activa.
- Si el profesor puede quitar a un alumno de una clase antes de finalizarla.
