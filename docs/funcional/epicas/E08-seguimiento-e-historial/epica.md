# E08 — Seguimiento e historial

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Alta |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-31 |

## Objetivo de negocio

Que el alumno vea su progreso y que el profesor sepa cuánto se practica, para decidir si vale la pena mantener la
herramienta.

## Perfiles implicados

- Alumno
- Profesor

## Alcance

### Incluido

- El alumno consulta las rondas activas y pasadas de su curso. De cada ronda ve los verbos (tarjetas de E06), el número
  de prácticas y de pruebas y su nota máxima.
- El profesor ve, para cada alumno y ronda de su curso, el número de prácticas, el número de pruebas y la nota máxima.

### Fuera de alcance

- El detalle de las pruebas y las gráficas de evolución.
- El tiempo dedicado y los verbos más fallados.
- Exportación de notas.
- Pantallas de métricas del piloto: se consultan directamente en los resultados guardados.
- Los cursos pasados del alumno (finalizados o de los que lo han dado de baja) y sus rondas: épica
  [E13](../E13-gestion-de-cursos/epica.md) (E13-HU14 y E13-HU15), y lo que ve al entrar quien no tiene curso activo (E13-HU16).
- Entrar directamente en el curso activo: ya está en E04-HU09.

## Historias de usuario

| Historia | Título | Prioridad | Estado |
|---|---|---|---|
| [E08-HU02](E08-HU02-ver-mis-practicas-pruebas-y-nota-maxima.md) | Ver mis prácticas, mis pruebas y mi nota máxima en cada ronda | Alta | Pendiente de validar |
| [E08-HU05](E08-HU05-ver-los-resultados-de-los-alumnos-en-una-ronda.md) | Ver los resultados de los alumnos en una ronda | Alta | Pendiente de validar |
| [E08-HU06](E08-HU06-ver-los-resultados-de-un-alumno-en-todas-las-rondas.md) | Ver los resultados de un alumno en todas las rondas | Media | Pendiente de validar |

Orden de implementación propuesto: E08-HU02 y E08-HU05 (los datos de uso, que necesita la métrica del piloto) y, por
último, E08-HU06.

E08-HU01 (entrar directamente en mi curso activo) se ha movido a
[E13-HU16](../E13-gestion-de-cursos/E13-HU16-entrar-sin-curso-activo.md): entrar en el curso activo ya lo cumple E04-HU09 y
lo que quedaba depende de los cursos pasados. Su identificador no se reutiliza.

E08-HU03 (consultar mis cursos pasados) y E08-HU04 (repasar las rondas de un curso pasado) se han movido a
[E13-HU14](../E13-gestion-de-cursos/E13-HU14-consultar-mis-cursos-pasados.md) y
[E13-HU15](../E13-gestion-de-cursos/E13-HU15-repasar-las-rondas-de-un-curso-pasado.md), porque solo hay cursos pasados
cuando se finaliza un curso o se da de baja a un alumno ([ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)); sus identificadores no se reutilizan.

## Decisiones relacionadas

- [ADR-N-0023: Seguimiento e historial: vistas del alumno y del profesor](../../adr-negocio.md#adr-n-0023-seguimiento-e-historial-vistas-del-alumno-y-del-profesor)

## Dudas abiertas

Al redactar las historias se ha decidido:

- Un alumno sin curso activo ve un mensaje y sus cursos pasados (E13-HU16, antes E08-HU01).
- El profesor y el administrador, aunque sean alumnos, pasan por «Mis cursos» (E04-HU09).
- El profesor ve los resultados por ronda y por alumno, en historias separadas (E08-HU05 y E08-HU06).
- Los alumnos dados de baja se ocultan por defecto en la vista del profesor y se pueden mostrar (E08-HU05).
- La nota máxima se ve como número entero y, sin pruebas, se indica «sin pruebas» (E08-HU02).

- Un alumno dado de baja ve las rondas empezadas en el momento de consultar (E13-HU15, antes E08-HU04).
- Se muestran los totales y el resumen «X de Y han practicado» (E08-HU05 y E08-HU06).
