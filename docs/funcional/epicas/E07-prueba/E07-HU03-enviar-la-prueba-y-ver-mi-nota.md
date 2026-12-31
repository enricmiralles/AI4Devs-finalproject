# E07-HU03 — Enviar la prueba y ver mi nota

| Campo | Valor |
|---|---|
| Épica | [E07 — Prueba](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Alumno |
| Validada por | — |

## Historia

**Como** alumno, **quiero** enviar mi prueba cuando termino y ver al momento mi nota, **para** saber cómo voy antes de
la prueba del aula.

## Descripción

Cuando el alumno ha respondido los verbos que sabe (E07-HU02), envía la prueba. Es entonces cuando la plataforma la
corrige, con los mismos criterios que la práctica (E05), calcula la nota en porcentaje (E05-HU04) y la guarda junto con
las respuestas del alumno. El alumno ve su nota y, a continuación, el detalle de sus errores (E07-HU04).

La prueba se corrige con el catálogo tal como está en el momento de enviarla. La nota es orientativa y no tiene valor
académico. Solo se puede enviar una prueba si su ronda sigue activa y no han cambiado sus verbos: si no, se descarta.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El alumno puede enviar la prueba en cualquier momento, aunque tenga verbos sin responder. |
| R2 | Antes de enviarla, si tiene verbos o formas sin responder, se le avisa de cuántos son y se le pide confirmar. Puede volver a la prueba o enviarla igualmente. |
| R3 | Al enviar, se corrige cada forma que había que completar con los criterios de E05. Las que están en blanco valen 0. |
| R4 | El alumno ve su nota en porcentaje, de 0 a 100, redondeada (E05-HU04). |
| R5 | Se guarda el resultado de la prueba: el alumno, la ronda, la fecha y la hora, los verbos con la pista de cada uno, las respuestas del alumno y la nota exacta sin redondear. |
| R6 | La nota es la de este envío: no se mezcla con la de otras pruebas. Cada prueba enviada es un resultado distinto. |
| R7 | Si al enviar la ronda ya no está activa, o el profesor ha cambiado sus verbos o la ha borrado (E04-HU06, RN6), la prueba no se corrige ni se guarda: se descarta y se informa al alumno del motivo. |
| R8 | Una vez enviada, la prueba no se puede modificar ni volver a enviar. |
| R9 | Tras enviarla, el alumno puede empezar otra prueba en la ronda, si sigue activa, o volver a la ronda. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Cuenta como prueba hecha la que se envía con la ronda activa, tenga las respuestas que tenga, incluso todas en blanco (nota 0). |
| RN2 | Se corrige con el catálogo tal como está en el momento de enviar la prueba, no como estaba al empezarla: si el administrador modifica un verbo mientras el alumno responde (E12-HU05), vale lo vigente al enviar. |
| RN3 | Una ronda está activa al enviar si lo está en ese momento, aunque lo estuviera al empezar la prueba. El alumno no recibe ningún aviso previo: lo sabe al intentar enviarla (el aviso en tiempo real queda para E11). |
| RN4 | Se guardan las respuestas de la prueba para poder volver a corregirlas si el administrador modifica un verbo (E12-HU10). A diferencia de la práctica (E06-HU03), aquí sí se guardan, porque la prueba tiene nota. |
| RN5 | La nota es orientativa y no tiene valor académico. |
| RN6 | La nota máxima de la ronda y el número de pruebas se consultan en el seguimiento y el historial (E08). |
| RN7 | Si el alumno ha sido dado de baja del curso o este se ha finalizado, la prueba no se puede enviar (E13-HU05 y E13-HU08). |

## Criterios de aceptación

### CA1: Enviar y ver la nota

- **Dado** una prueba de 3 verbos (9 puntos posibles) con la ronda activa
- **Cuando** respondo todo bien y la envío
- **Entonces** veo la nota 100

### CA2: Nota con respuestas en blanco

- **Dado** una prueba de 2 verbos (6 puntos posibles)
- **Cuando** acierto tres formas, dejo las otras tres en blanco y envío
- **Entonces** veo la nota 50

### CA3: Aviso de respuestas sin responder

- **Dado** una prueba con 2 verbos sin responder
- **Cuando** intento enviarla
- **Entonces** se me avisa de que me faltan 2 verbos y puedo volver a la prueba o enviarla igualmente

### CA4: Enviar todo en blanco

- **Dado** una prueba que no he respondido
- **Cuando** la envío confirmando el aviso
- **Entonces** veo la nota 0 y la prueba queda guardada como una prueba hecha

### CA5: Mismos criterios que la práctica

- **Dado** que en la prueba respondo «goed» al pasado de *go*
- **Cuando** envío la prueba
- **Entonces** esa forma vale 0, igual que en la práctica

### CA6: Resultado guardado

- **Dado** que he enviado una prueba
- **Cuando** se corrige
- **Entonces** queda guardado quién la hizo, en qué ronda, cuándo, con qué verbos y pistas, qué respondí y la nota exacta

### CA7: Varias pruebas

- **Dado** que ya he enviado una prueba en la ronda
- **Cuando** empiezo y envío otra
- **Entonces** quedan guardadas las dos, cada una con su nota

### CA8: Correcciones con el catálogo vigente

- **Dado** que respondo la prueba y, mientras tanto, el administrador añade la traducción «obtener» a *get*
- **Cuando** envío «obtener» como traducción
- **Entonces** se acepta como correcta

### CA9: La ronda ha dejado de estar activa

- **Dado** una prueba en curso cuya ronda termina antes de que la envíe
- **Cuando** intento enviarla
- **Entonces** no se corrige ni se guarda, y se me informa de que la ronda ya no está activa

### CA10: El profesor cambia los verbos

- **Dado** una prueba en curso en una ronda cuyos verbos cambia el profesor
- **Cuando** intento enviarla
- **Entonces** no se corrige ni se guarda, y se me informa de que la ronda ha cambiado

### CA11: Una prueba enviada no se repite

- **Dado** que acabo de enviar una prueba
- **Cuando** vuelvo atrás en el navegador e intento enviarla otra vez
- **Entonces** no se guarda una segunda vez

## Fuera de alcance

- El detalle de los errores (E07-HU04).
- Volver a corregir al modificar el catálogo (E12-HU10).
- Avisar en tiempo real de que la ronda ha dejado de estar activa (E11).
- La nota máxima, el número de pruebas y el historial (E08).
- Los criterios de corrección (E05) y la corrección con IA (E09).
- Cualquier uso de la nota con valor académico.

## Decisiones relacionadas

- [ADR-N-0002: Puntuación parcial de los errores leves de escritura](../../adr-negocio.md#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura)
- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Con qué catálogo se corrige una prueba cuyo verbo se modifica mientras se hace? | Responsable de producto | Con el vigente al enviar (RN2). |
| ¿Qué pasa si la ronda deja de estar activa antes de enviar? | Responsable de producto | La prueba se descarta (R7, RN3). |
| ¿Se puede enviar con verbos en blanco? | Responsable de producto | Sí, con aviso y confirmación; lo no respondido vale 0 (R1, R2). |
| ¿Qué pasa si el profesor cambia los verbos de la ronda mientras el alumno hace la prueba? | Responsable de producto | La prueba en curso se descarta, igual que se borran las ya hechas (E04-HU05) (R7). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E12 (E12-HU05, E12-HU10) por [ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E13 (E13-HU05, E13-HU08) por [ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | La prueba también se descarta si se ha borrado la ronda, ya decidido en E04-HU06 (R7) | Enric Miralles (redacción asistida por IA) |
