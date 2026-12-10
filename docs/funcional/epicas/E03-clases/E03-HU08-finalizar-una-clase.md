# E03-HU08 — Finalizar una clase

| Campo | Valor |
|---|---|
| Épica | [E03 — Clases](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** dar una clase por finalizada al terminar el curso **para** cerrar su trabajo y dejar a
sus alumnos libres para la clase del curso siguiente, sin perder lo que han hecho.

## Descripción

Al acabar el curso, la clase deja de usarse, pero sus alumnos y sus resultados se conservan: el alumno la ve en su
historial y el profesor la sigue consultando. Como un alumno solo puede estar en una clase activa a la vez, finalizar
la clase permite añadirlo a la del curso siguiente. Si la clase tiene rondas activas o que todavía no han empezado, se
avisa al profesor antes de finalizarla, porque dejan de admitir pruebas.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El profesor da por finalizada una clase activa suya, tras confirmarlo. |
| R2 | Si la clase tiene rondas activas o que todavía no han empezado, antes de confirmar se le muestran al profesor, con el aviso de que dejarán de admitir pruebas. |
| R3 | Desde que se finaliza la clase, ninguna de sus rondas admite pruebas. Las rondas activas pasan a ser pasadas y se pueden seguir practicando; las que todavía no habían empezado no llegan a abrirse: no se pueden practicar ni hacer pruebas en ellas. |
| R4 | Los alumnos siguen en la clase finalizada, que ven en su historial como una clase pasada, y quedan libres para estar en otra clase activa (E03-HU03). |
| R5 | El profesor sigue viendo la clase en su lista, como finalizada (E03-HU01), con sus alumnos (E03-HU04) y sus resultados (E08), en solo lectura. Solo puede cambiarle el nombre o reabrirla (E03-HU09). |
| R6 | No se avisa a los alumnos. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | En una clase finalizada no se pueden añadir ni dar de baja alumnos, ni gestionar sus cuentas, ni crear o modificar rondas. |
| RN2 | Finalizar una clase no cambia ninguna cuenta: los alumnos pueden seguir entrando. |
| RN3 | No se cambian las fechas de las rondas al finalizar la clase: dejan de admitir pruebas por estar la clase finalizada. |

## Criterios de aceptación

### CA1: Finalizar una clase

- **Dado** una clase activa mía sin rondas activas ni pendientes de empezar
- **Cuando** la doy por finalizada y confirmo
- **Entonces** la clase aparece como finalizada en mi lista, con sus alumnos

### CA2: Aviso de rondas abiertas

- **Dado** una clase con una ronda activa y otra que todavía no ha empezado
- **Cuando** pido finalizarla
- **Entonces** veo las dos rondas y el aviso de que dejarán de admitir pruebas, y se me pide confirmación

### CA3: Cancelar

- **Dado** que estoy viendo el aviso antes de finalizar una clase
- **Cuando** cancelo
- **Entonces** la clase sigue activa y sus rondas no cambian

### CA4: Ronda activa al finalizar

- **Dado** que la clase de un alumno tenía una ronda activa y se ha finalizado
- **Cuando** el alumno consulta esa ronda
- **Entonces** puede practicar con sus verbos, pero no hacer pruebas

### CA5: Ronda no empezada al finalizar

- **Dado** que la clase tenía una ronda que todavía no había empezado y se ha finalizado
- **Cuando** llega la fecha de inicio de esa ronda
- **Entonces** la ronda no se abre: el alumno no puede practicar ni hacer pruebas en ella

### CA6: Alumnos libres para el curso siguiente

- **Dado** un alumno de una clase que he finalizado
- **Cuando** lo añado a mi clase del curso siguiente
- **Entonces** queda como alumno de la clase nueva y conserva la finalizada en su historial

### CA7: Clase finalizada en solo lectura

- **Dado** una clase mía finalizada
- **Cuando** la abro
- **Entonces** veo sus alumnos y sus rondas, pero no puedo añadir ni dar de baja alumnos, ni crear ni modificar rondas

## Fuera de alcance

- Reabrir una clase finalizada (E03-HU09).
- Finalizar varias clases a la vez o de forma automática en una fecha.
- Cómo ve el alumno sus clases pasadas (E08).

## Decisiones relacionadas

- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Se puede finalizar una clase con rondas activas o que todavía no han empezado? | Responsable de producto | Sí, con un aviso: ninguna ronda admite pruebas desde entonces; las activas se pueden seguir practicando y las no empezadas no se abren (R2, R3). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
