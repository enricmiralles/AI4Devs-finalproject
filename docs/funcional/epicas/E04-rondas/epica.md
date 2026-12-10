# E04 — Rondas

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Alta |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-10 |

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
- Solo se pueden añadir a una ronda los verbos activos del catálogo. Si el administrador desactiva un verbo, sale de
  las rondas que todavía no han empezado; las que ya han empezado lo conservan sin cambios (E02-HU06). Si modifica un
  verbo, el cambio se ve en todas las rondas que lo incluyen (E02-HU05).

### Fuera de alcance

- Rondas compartidas entre clases.

## Historias de usuario

| Historia | Título | Prioridad | Estado |
|---|---|---|---|
| [E04-HU01](E04-HU01-crear-una-ronda.md) | Crear una ronda | Alta | Pendiente de validar |
| [E04-HU02](E04-HU02-crear-una-ronda-a-partir-de-otra.md) | Crear una ronda a partir de otra | Media | Pendiente de validar |
| [E04-HU03](E04-HU03-consultar-las-rondas-de-mi-clase.md) | Consultar las rondas de mi clase | Alta | Pendiente de validar |
| [E04-HU04](E04-HU04-cambiar-nombre-fechas-y-maximo-de-una-ronda.md) | Cambiar el nombre, las fechas y el máximo de una ronda | Media | Pendiente de validar |
| [E04-HU05](E04-HU05-cambiar-los-verbos-de-una-ronda.md) | Cambiar los verbos de una ronda | Alta | Pendiente de validar |
| [E04-HU06](E04-HU06-borrar-una-ronda-sin-actividad.md) | Borrar una ronda sin actividad | Baja | Pendiente de validar |
| [E04-HU07](E04-HU07-ronda-que-se-queda-sin-verbos.md) | Ronda que se queda sin verbos | Media | Pendiente de validar |
| [E04-HU08](E04-HU08-consultar-las-rondas-como-alumno.md) | Consultar las rondas de mi clase como alumno | Alta | Pendiente de validar |

Orden de implementación propuesto: E04-HU01, E04-HU03 y E04-HU08 (el profesor crea y consulta rondas y el alumno las ve,
lo mínimo para el piloto), después E04-HU05 y E04-HU04 y, por último, E04-HU02, E04-HU07 y E04-HU06. Lo relativo a la
práctica y a la prueba se valida del todo con E06 y E07, y las notas y prácticas con E08.

## Decisiones relacionadas

- [ADR-N-0004: Selección de los verbos de la prueba](../../adr-negocio.md#adr-n-0004-selección-de-los-verbos-de-la-prueba)
- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)
- [ADR-N-0018: Rondas: edición, borrado y rondas sin verbos](../../adr-negocio.md#adr-n-0018-rondas-edición-borrado-y-rondas-sin-verbos)

## Dudas abiertas

Las dudas pendientes están en cada historia, en su apartado «Dudas abiertas». Las que tenía la épica se han resuelto
así:

- Una ronda con prácticas o pruebas se puede editar: el nombre, las fechas y el máximo sin aviso y sin perder nada
  (E04-HU04); si se cambian los verbos, se borran todas las pruebas de la ronda, con aviso y confirmación, y las
  prácticas se conservan (E04-HU05). Solo se borra una ronda sin prácticas ni pruebas (E04-HU06).
- Una ronda no empezada que se queda sin verbos por una desactivación se conserva, marcada como sin verbos, y no admite
  práctica ni prueba hasta que se le añada alguno (E04-HU07).
