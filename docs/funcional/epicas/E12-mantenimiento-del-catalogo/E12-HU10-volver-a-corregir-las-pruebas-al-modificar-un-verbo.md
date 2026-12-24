# E12-HU10 — Volver a corregir las pruebas al modificar un verbo

| Campo | Valor |
|---|---|
| Épica | [E12 — Mantenimiento del catálogo](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Media |
| Perfil | Alumno |
| Validada por | — |

## Historia

**Como** alumno, **quiero** que mis pruebas ya hechas se vuelvan a corregir si el administrador corrige un verbo **para**
que mi nota no dependa de un error o de una traducción que le faltaba al catálogo.

## Descripción

Cuando el administrador modifica las formas o las traducciones de un verbo (E12-HU05), las pruebas ya hechas que
incluían ese verbo, en cualquier ronda, se vuelven a corregir con las respuestas que el alumno dio y los datos nuevos
del verbo. La nota de cada prueba se recalcula y puede subir (el alumno había puesto una traducción válida que faltaba)
o bajar (se había dado por buena una forma que era errónea).

Solo cambia la nota: el alumno no recibe ningún aviso ni se le muestra de nuevo el detalle de la prueba. Las notas
recalculadas se consultan en el seguimiento y el historial (E08).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Cuando el administrador guarda un cambio en las formas o las traducciones de un verbo, se vuelven a corregir todas las pruebas hechas que incluían ese verbo, en cualquier ronda y curso. |
| R2 | Se corrigen las respuestas que el alumno dio en ese verbo, con las mismas reglas de E05, y se mantienen las de los demás verbos. |
| R3 | La nota de cada prueba afectada se vuelve a calcular con la regla de E05-HU04, con las respuestas y las pistas de aquella prueba. |
| R4 | La nota puede subir o bajar. |
| R5 | El recálculo se ve reflejado en la nota de la prueba en el seguimiento y el historial (E08). |
| R6 | Un cambio que no afecta a la corrección (cuál es la traducción principal, la imagen) no recalcula ninguna nota. |
| R7 | Las pruebas que no incluían el verbo, las descartadas y las que están en curso no se tocan. |
| R8 | El recálculo no avisa a los alumnos. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Se mantienen las mismas formas que había que completar en cada prueba: la pista de cada verbo es la que se dio en su día. |
| RN2 | Los puntos de cada respuesta se calculan siempre con la corrección y el catálogo vigentes; no se conservan los resultados de la corrección anterior. |
| RN3 | La corrección con IA, cuando esté disponible, también se consulta al volver a corregir (E09-HU01, R7). |
| RN4 | Si un recálculo cambia la nota exacta, la nota que se muestra se redondea con la misma regla de E05-HU04. |
| RN5 | Las pruebas de rondas de cursos finalizados también se recalculan. |
| RN6 | El administrador ya recibe un aviso con confirmación antes de guardar un cambio que va a recalcular notas (E12-HU05, R8). |
| RN7 | Si el verbo se desactiva, no cambia ninguna nota. Solo cambian las formas o las traducciones. |

## Criterios de aceptación

### CA1: Una traducción que faltaba

- **Dado** una prueba hecha en la que respondí «obtener» como traducción de *get*, que el catálogo no tenía, y la forma valió 0
- **Cuando** el administrador añade «obtener» a las traducciones de *get*
- **Entonces** esa forma pasa a valer 1 y la nota de mi prueba sube

### CA2: Una forma que se corrige

- **Dado** una prueba hecha en la que respondí «learned» y el catálogo lo tenía como único pasado de *learn*
- **Cuando** el administrador cambia el pasado de *learn* a «learnt»
- **Entonces** mi forma pasa a valer 0 y la nota de mi prueba baja

### CA3: Todas las rondas

- **Dado** que *go* está en dos rondas de dos cursos distintos y cuatro alumnos han hecho pruebas con él
- **Cuando** el administrador cambia una de sus formas
- **Entonces** se recalculan las pruebas de los cuatro alumnos en las dos rondas

### CA4: Pruebas sin el verbo

- **Dado** una prueba en la que no salió *go*, aunque *go* está en su ronda
- **Cuando** el administrador modifica *go*
- **Entonces** la nota de esa prueba no cambia

### CA5: Solo cambian los verbos modificados

- **Dado** una prueba de 10 verbos en la que he fallado *sing*
- **Cuando** el administrador modifica *go*
- **Entonces** mis respuestas de *sing* se mantienen igual y solo puede cambiar lo de *go*

### CA6: Solo la traducción principal

- **Dado** pruebas hechas con *go*
- **Cuando** el administrador solo cambia cuál es su traducción principal
- **Entonces** ninguna nota cambia

### CA7: Pista de la prueba

- **Dado** una prueba en la que la pista de *go* fue el infinitivo
- **Cuando** el administrador modifica sus formas y se vuelve a corregir
- **Entonces** se corrigen otra vez el pasado, el participio y la traducción que yo respondí

### CA8: Pruebas descartadas y en curso

- **Dado** una prueba que un alumno está haciendo con *go* y otra que descartó
- **Cuando** el administrador modifica *go*
- **Entonces** ninguna de las dos se recalcula (la que está en curso se corrige al enviarla con el catálogo vigente, E07-HU03)

### CA9: Curso finalizado

- **Dado** una prueba hecha en una ronda de un curso finalizado
- **Cuando** el administrador modifica uno de sus verbos
- **Entonces** su nota también se recalcula

## Fuera de alcance

- Avisar al alumno o al profesor de que una nota ha cambiado.
- Conservar el historial de las notas anteriores a un recálculo.
- Mostrar de nuevo el detalle de la prueba recalculada.
- Recalcular las prácticas (no tienen nota ni se guardan sus respuestas, E06-HU03).
- Modificar el verbo (E12-HU05) y los criterios de corrección (E05).

## Decisiones relacionadas

- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)
- [ADR-N-0002: Puntuación parcial de los errores leves de escritura](../../adr-negocio.md#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué pasa con una prueba que se está haciendo mientras se modifica uno de sus verbos? | Responsable de producto | Se corrige al enviar con el catálogo vigente, así que no hay nada que recalcular (CA8 y E07-HU03, RN2). |
| ¿Se avisa a los alumnos de que su nota ha cambiado? | Responsable de producto | No (R8). |
| ¿Se conserva la nota anterior? | Responsable de producto | No, solo la vigente (Fuera de alcance). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E07-HU06 a E12-HU10: la consulta y la edición del catálogo se aplazan a después de E09 ([ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |
| 2026-12-24 | Las traducciones no tienen orden: una es la principal, la que se muestra (R6, CA6) | Enric Miralles (redacción asistida por IA) |
