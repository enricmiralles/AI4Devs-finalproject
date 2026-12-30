# E08-HU01 — Entrar directamente en mi curso activo

| Campo | Valor |
|---|---|
| Épica | [E08 — Seguimiento e historial](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Alta |
| Perfil | Alumno |
| Validada por | — |

## Historia

**Como** alumno, **quiero** que al entrar en la plataforma me lleve directamente a mi curso activo **para** empezar a
practicar sin buscar nada.

## Descripción

El alumno es, sobre todo, un adolescente con el móvil que quiere practicar un rato. Por eso, nada más entrar, ve las
rondas de su curso activo (E04-HU08), sin pasos intermedios. Si no tiene ningún curso activo (porque nunca lo ha tenido,
su curso se ha finalizado o le han dado de baja), ve un mensaje que se lo explica y, debajo, sus cursos pasados
(E13-HU14), para que pueda seguir repasando.

Ser alumno no es un perfil, sino tener un curso (ADR-N-0007): una misma persona puede ser profesor y alumno. En ella manda
el perfil: el profesor y el administrador no saltan a ningún curso, sino que pasan por «Mis cursos» (E04-HU09).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Al entrar, una persona que tiene un curso activo como alumno ve directamente las rondas de ese curso (E04-HU08). |
| R2 | Si no tiene ningún curso activo, ve un mensaje que se lo indica, con la indicación de que hable con su profesor si cree que debería tenerlo, y debajo la lista de sus cursos pasados (E13-HU14). |
| R3 | Si no ha tenido nunca ningún curso, ve solo el mensaje. |
| R4 | Una persona con el perfil de profesor o de administrador no entra directamente en ningún curso, aunque sea alumna de uno: pasa por «Mis cursos» (E04-HU09). |
| R5 | Un profesor que no es alumno de ningún curso no ve esta pantalla: entra en sus cursos. |
| R6 | La pantalla se ve bien en el móvil, la tableta y el ordenador, y en castellano y en catalán. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | El curso activo del alumno es el único curso activo en el que está (E13-HU03): nunca hay dos. |
| RN2 | Esta pantalla solo cambia dónde se llega al entrar; se puede volver a ella en cualquier momento desde el menú. |
| RN3 | No se avisa a nadie de que un alumno no tiene curso activo. |

## Criterios de aceptación

### CA1: Entrar con curso activo

- **Dado** un alumno con un curso activo que tiene rondas
- **Cuando** inicia sesión
- **Entonces** ve directamente las rondas de su curso, sin pasar por ninguna otra pantalla

### CA2: Sin curso activo pero con cursos pasados

- **Dado** un alumno cuyo curso se ha finalizado y que no está en otro curso activo
- **Cuando** inicia sesión
- **Entonces** ve un mensaje que le indica que no tiene curso activo y la lista de sus cursos pasados

### CA3: Dado de baja

- **Dado** un alumno al que han dado de baja de su curso
- **Cuando** inicia sesión
- **Entonces** ve el mensaje de que no tiene curso activo y ese curso en su lista de cursos pasados

### CA4: Nunca ha tenido curso

- **Dado** una cuenta que nunca ha estado en un curso y que no es profesor
- **Cuando** inicia sesión
- **Entonces** ve solo el mensaje de que no tiene curso activo

### CA5: Profesor y alumno a la vez

- **Dado** una persona con el perfil de profesor que además es alumno de un curso activo
- **Cuando** inicia sesión
- **Entonces** ve «Mis cursos» y entra desde allí en el curso que quiera

### CA6: Profesor que no es alumno

- **Dado** un profesor que no es alumno de ningún curso
- **Cuando** inicia sesión
- **Entonces** va a sus cursos, no a esta pantalla

### CA7: Volver al curso desde el menú

- **Dado** un alumno que está viendo otra pantalla
- **Cuando** elige su curso en el menú
- **Entonces** vuelve a las rondas de su curso activo

### CA8: Ronda que estaba activa en un curso finalizado

Procede de [E04-HU08](../E04-rondas/E04-HU08-consultar-las-rondas-como-alumno.md), CA8.

- **Dado** un alumno cuyo curso ha sido finalizado
- **Cuando** abre una ronda que estaba activa
- **Entonces** la ve como pasada y no puede hacer pruebas en ella

## Fuera de alcance

- Las rondas del curso y su contenido (E04-HU08).
- La lista de los cursos pasados y sus rondas (E13-HU14 y E13-HU15).
- Qué ve un profesor o un administrador que no es alumno al entrar (E03).
- Iniciar sesión (E01-HU01).

## Decisiones relacionadas

- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué ve el alumno que no tiene ningún curso activo? | Responsable de producto | Un mensaje y la lista de sus cursos pasados (R2). |
| ¿A dónde va al entrar quien es profesor y alumno a la vez? | Responsable de producto | A «Mis cursos»: manda el perfil de profesor (R4). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E13 (E13-HU03, E13-HU14, E13-HU15) por [ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-28 | El profesor y el administrador pasan por «Mis cursos» aunque sean alumnos (R4, CA5), por E04-HU09 | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Recibe CA8 de E04-HU08. Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |
