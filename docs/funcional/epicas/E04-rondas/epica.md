# E04 — Rondas

| Campo | Valor |
|---|---|
| Estado | Completada |
| Prioridad | Alta |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-31 |

## Objetivo de negocio

Que el profesor planifique el estudio de su curso en rondas (normalmente semanales), indicando qué verbos hay que
saber en cada momento y cómo será la prueba.

## Perfiles implicados

- Profesor
- Alumno (ve las rondas de su curso)

## Alcance

### Incluido

- En cada curso, el profesor crea, edita y borra rondas. Para cada ronda decide:
  - las fechas entre las que está activa;
  - la lista completa de verbos del catálogo, que normalmente acumula los de las rondas anteriores pero no tiene por
    qué;
  - el número máximo de verbos de la prueba.
- Puede haber varias rondas activas a la vez.
- Un verbo es nuevo en una ronda si no aparecía en ninguna ronda anterior del mismo curso.
- Solo se pueden añadir a una ronda los verbos activos del catálogo. Hasta la épica E12 el catálogo es fijo y todos sus
  verbos están activos (E02). Con E12, si el administrador desactiva un verbo, sale de las rondas que todavía no han
  empezado; las que ya han empezado lo conservan sin cambios (E12-HU06). Si modifica un verbo, el cambio se ve en todas
  las rondas que lo incluyen (E12-HU05).

### Fuera de alcance

- Rondas compartidas entre cursos.

## Historias de usuario

| Historia | Título | Prioridad | Estado |
|---|---|---|---|
| [E04-HU01](E04-HU01-crear-una-ronda.md) | Crear una ronda | Alta | Implementada |
| [E04-HU02](E04-HU02-crear-una-ronda-a-partir-de-otra.md) | Crear una ronda a partir de otra | Media | Implementada |
| [E04-HU03](E04-HU03-consultar-las-rondas-de-mi-curso.md) | Consultar las rondas de mi curso | Alta | Implementada |
| [E04-HU04](E04-HU04-cambiar-nombre-fechas-y-maximo-de-una-ronda.md) | Cambiar el nombre, las fechas y el máximo de una ronda | Media | Implementada |
| [E04-HU05](E04-HU05-cambiar-los-verbos-de-una-ronda.md) | Cambiar los verbos de una ronda | Alta | Implementada |
| [E04-HU06](E04-HU06-borrar-una-ronda.md) | Borrar una ronda | Baja | Implementada |
| [E04-HU08](E04-HU08-consultar-las-rondas-como-alumno.md) | Consultar las rondas de mi curso como alumno | Alta | Implementada |
| [E04-HU09](E04-HU09-mis-cursos.md) | Entrar a mis cursos | Alta | Implementada |

Orden de implementación propuesto: E04-HU09, E04-HU01, E04-HU03 y E04-HU08 (el profesor crea y consulta rondas y el alumno las ve,
lo mínimo para el piloto), después E04-HU05 y E04-HU04 y, por último, E04-HU02 y E04-HU06. Lo relativo a la
práctica y a la prueba se valida del todo con E06 y E07, y las notas y prácticas con E08.

E04-HU07 (ronda que se queda sin verbos) se ha movido a [E12-HU09](../E12-mantenimiento-del-catalogo/E12-HU09-ronda-que-se-queda-sin-verbos.md),
porque solo ocurre al desactivar verbos del catálogo ([ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)); su identificador no se reutiliza.

## Decisiones relacionadas

- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)
- [ADR-N-0028: Rondas: edición, borrado con actividad, verbos desactivados y rondas sin verbos](../../adr-negocio.md#adr-n-0028-rondas-edición-borrado-con-actividad-verbos-desactivados-y-rondas-sin-verbos)

## Dudas abiertas

Las dudas pendientes están en cada historia, en su apartado «Dudas abiertas». Las que tenía la épica se han resuelto
así:

- Una ronda con prácticas o pruebas se puede editar: el nombre, las fechas y el máximo sin perder nada
  (E04-HU04), salvo que al retrasar el inicio se quiten verbos desactivados, con aviso, y la ronda se quede sin
  ninguno; si se cambian los verbos, se borran todas las pruebas de la ronda, con aviso y confirmación, y las
  prácticas se conservan (E04-HU05). Una ronda se puede borrar aunque tenga actividad: antes se advierte de cuántas prácticas y
  pruebas se borrarán y de que se puede bloquear cambiando sus fechas (E04-HU06).
- Una ronda no empezada que se queda sin verbos por una desactivación se conserva, marcada como sin verbos, y no admite
  práctica ni prueba hasta que se le añada alguno (E12-HU09, antes E04-HU07).
