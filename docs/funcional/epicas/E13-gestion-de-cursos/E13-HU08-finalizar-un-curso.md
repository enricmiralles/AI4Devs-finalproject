# E13-HU08 — Finalizar un curso

| Campo | Valor |
|---|---|
| Épica | [E13 — Gestión de cursos](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Alta |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** dar un curso por finalizado al terminar el año escolar **para** cerrar su trabajo y dejar a
sus alumnos libres para el curso del año siguiente, sin perder lo que han hecho.

## Descripción

Al terminar el año escolar, el curso deja de usarse, pero sus alumnos y sus resultados se conservan: el alumno lo ve en su
historial y el profesor lo sigue consultando. Como un alumno solo puede estar en un curso activo a la vez, finalizar
el curso permite añadirlo al del año siguiente. Si el curso tiene rondas activas o que todavía no han empezado, se
avisa al profesor antes de finalizarla, porque dejan de admitir pruebas.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El profesor da por finalizado un curso activo suyo, tras confirmarlo. |
| R2 | Si el curso tiene rondas activas o que todavía no han empezado, antes de confirmar se le muestran al profesor, con el aviso de que dejarán de admitir pruebas. |
| R3 | Desde que se finaliza el curso, ninguna de sus rondas admite pruebas. Las rondas activas pasan a ser pasadas y los alumnos las consultan desde su historial, sin practicar (E13-HU15); las que todavía no habían empezado no llegan a abrirse. |
| R4 | Los alumnos siguen en el curso finalizado, que ven en su historial como un curso pasado, y quedan libres para estar en otro curso activo (E13-HU03). |
| R5 | El profesor sigue viendo el curso en su lista, como finalizado (E13-HU01), con sus alumnos (E13-HU04) y sus resultados (E08), en solo lectura. Solo puede cambiarle el nombre o reabrirlo (E13-HU09). |
| R6 | No se avisa a los alumnos. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | En un curso finalizado no se pueden añadir ni dar de baja alumnos, ni gestionar sus cuentas, ni crear o modificar rondas. |
| RN2 | Finalizar un curso no cambia ninguna cuenta: los alumnos pueden seguir entrando. |
| RN3 | No se cambian las fechas de las rondas al finalizar el curso: dejan de admitir pruebas por estar el curso finalizado. |

## Criterios de aceptación

### CA1: Finalizar un curso

- **Dado** un curso activo mío sin rondas activas ni pendientes de empezar
- **Cuando** lo doy por finalizado y confirmo
- **Entonces** el curso aparece como finalizado en mi lista, con sus alumnos

### CA2: Aviso de rondas abiertas

- **Dado** un curso con una ronda activa y otra que todavía no ha empezado
- **Cuando** pido finalizarla
- **Entonces** veo las dos rondas y el aviso de que dejarán de admitir pruebas, y se me pide confirmación

### CA3: Cancelar

- **Dado** que estoy viendo el aviso antes de finalizar un curso
- **Cuando** cancelo
- **Entonces** el curso sigue activo y sus rondas no cambian

### CA4: Ronda activa al finalizar

- **Dado** que el curso de un alumno tenía una ronda activa y se ha finalizado
- **Cuando** el alumno consulta esa ronda
- **Entonces** ve sus verbos y sus resultados desde su historial, pero no puede practicar ni hacer pruebas

### CA5: Ronda no empezada al finalizar

- **Dado** que el curso tenía una ronda que todavía no había empezado y se ha finalizado
- **Cuando** llega la fecha de inicio de esa ronda
- **Entonces** la ronda no se abre: el alumno no puede practicar ni hacer pruebas en ella

### CA6: Alumnos libres para el año siguiente

- **Dado** un alumno de un curso que he finalizado
- **Cuando** lo añado a mi curso del año siguiente
- **Entonces** queda como alumno del curso nuevo y conserva el finalizado en su historial

### CA7: Curso finalizado en solo lectura

- **Dado** un curso mío finalizado
- **Cuando** lo abro
- **Entonces** veo sus alumnos y sus rondas, pero no puedo añadir ni dar de baja alumnos, ni crear ni modificar rondas

## Fuera de alcance

- Reabrir un curso finalizado (E13-HU09).
- Finalizar varios cursos a la vez o de forma automática en una fecha.
- Cómo ve el alumno sus cursos pasados (E13-HU14 y E13-HU15).

## Decisiones relacionadas

- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Se puede finalizar un curso con rondas activas o que todavía no han empezado? | Responsable de producto | Sí, con un aviso: ninguna ronda admite pruebas desde entonces; las activas se pueden seguir practicando y las no empezadas no se abren (R2, R3). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E03-HU08 a E13-HU08: la gestión de cursos se aplaza a después de E12 ([ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | CA4 corregido: en un curso finalizado tampoco se practica, como ya decían R3 y E13-HU15. Referencias a los cursos pasados actualizadas a E13 | Enric Miralles (redacción asistida por IA) |
