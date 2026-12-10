# E08 — Seguimiento e historial

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Alta |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-10 |

## Objetivo de negocio

Que el alumno vea su progreso y que el profesor sepa cuánto se practica, para decidir si vale la pena mantener la
herramienta.

## Perfiles implicados

- Alumno
- Profesor

## Alcance

### Incluido

- Al entrar, el alumno va directamente a su clase activa.
- El alumno consulta las rondas activas y pasadas y las clases finalizadas. De cada ronda ve los verbos (tarjetas de
  E06), el número de prácticas y de pruebas y su nota máxima.
- El profesor ve, para cada alumno y ronda de su clase, el número de prácticas, el número de pruebas y la nota máxima.

### Fuera de alcance

- El detalle de las pruebas y las gráficas de evolución.
- El tiempo dedicado y los verbos más fallados.
- Exportación de notas.
- Pantallas de métricas del piloto: se consultan directamente en los resultados guardados.

## Historias de usuario

| Historia | Título | Prioridad | Estado |
|---|---|---|---|
| [E08-HU01](E08-HU01-entrar-directamente-en-mi-clase-activa.md) | Entrar directamente en mi clase activa | Alta | Pendiente de validar |
| [E08-HU02](E08-HU02-ver-mis-practicas-pruebas-y-nota-maxima.md) | Ver mis prácticas, mis pruebas y mi nota máxima en cada ronda | Alta | Pendiente de validar |
| [E08-HU03](E08-HU03-consultar-mis-clases-pasadas.md) | Consultar mis clases pasadas | Media | Pendiente de validar |
| [E08-HU04](E08-HU04-repasar-las-rondas-de-una-clase-pasada.md) | Repasar las rondas de una clase pasada | Media | Pendiente de validar |
| [E08-HU05](E08-HU05-ver-los-resultados-de-los-alumnos-en-una-ronda.md) | Ver los resultados de los alumnos en una ronda | Alta | Pendiente de validar |
| [E08-HU06](E08-HU06-ver-los-resultados-de-un-alumno-en-todas-las-rondas.md) | Ver los resultados de un alumno en todas las rondas | Media | Pendiente de validar |

Orden de implementación propuesto: E08-HU02 y E08-HU05 (los datos de uso, que necesita la métrica del piloto), E08-HU01,
E08-HU03 y E08-HU04 (el historial del alumno, que completa la práctica en las rondas de clases anteriores, E06) y, por
último, E08-HU06.

## Decisiones relacionadas

- [ADR-N-0023: Seguimiento e historial: vistas del alumno y del profesor](../../adr-negocio.md#adr-n-0023-seguimiento-e-historial-vistas-del-alumno-y-del-profesor)

## Dudas abiertas

Al redactar las historias se ha decidido:

- Un alumno sin clase activa ve un mensaje y sus clases pasadas (E08-HU01).
- Quien es profesor y alumno a la vez entra en su clase activa como alumno (E08-HU01).
- El profesor ve los resultados por ronda y por alumno, en historias separadas (E08-HU05 y E08-HU06).
- Los alumnos dados de baja se ocultan por defecto en la vista del profesor y se pueden mostrar (E08-HU05).
- La nota máxima se ve como número entero y, sin pruebas, se indica «sin pruebas» (E08-HU02).

- Un alumno dado de baja ve las rondas empezadas en el momento de consultar (E08-HU04).
- Se muestran los totales y el resumen «X de Y han practicado» (E08-HU05 y E08-HU06).
