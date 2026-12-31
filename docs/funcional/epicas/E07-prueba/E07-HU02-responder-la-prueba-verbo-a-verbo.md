# E07-HU02 — Responder la prueba verbo a verbo

| Campo | Valor |
|---|---|
| Épica | [E07 — Prueba](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Alumno |
| Validada por | — |

## Historia

**Como** alumno, **quiero** responder la prueba verbo a verbo, en las mismas tarjetas que en la práctica y pudiendo ir
hacia delante y hacia atrás, **para** completar los verbos a mi ritmo y corregir una respuesta antes de enviar.

## Descripción

Una vez empezada la prueba (E07-HU01), el alumno ve un verbo cada vez, en la misma tarjeta que en la práctica
(E06-HU01): la forma que se le da como pista y los campos de las demás formas, que completa. Puede pasar al verbo
siguiente o volver al anterior; lo que ha escrito se conserva al moverse y lo puede cambiar hasta que envía la prueba.
A diferencia de la práctica, **no hay corrección intermedia**: no sabe si acierta hasta que envía toda la prueba (E07-HU03).

Mientras no la envíe, la prueba no existe como resultado: si la abandona, se descarta.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | La prueba se muestra de un verbo en uno, en la tarjeta de E06-HU01, con la pista del verbo y un campo para cada forma que hay que completar (las que no son la pista, incluida la traducción si no es la pista). |
| R2 | El alumno puede pasar al verbo siguiente y volver al anterior, tantas veces como quiera. |
| R3 | Lo que el alumno ha escrito en un verbo se conserva al ir a otro y volver, y puede cambiarlo tantas veces como quiera hasta enviar la prueba (E07-HU03). |
| R4 | El alumno ve en qué verbo está y cuántos tiene la prueba (p. ej. «3 de 10»), y cuáles ha respondido ya y cuáles no. |
| R5 | Puede dejar formas o verbos en blanco y seguir. |
| R6 | En ningún momento antes de enviar se indica si una respuesta es correcta, ni se muestra la respuesta correcta ni ninguna nota. |
| R7 | En la tarjeta solo se muestra la pista: las demás formas del verbo no se ven, y la imagen tampoco, aunque el verbo la tenga. |
| R8 | El alumno puede abandonar la prueba en cualquier momento. Al abandonarla, o al salir de la plataforma o cerrar la pestaña sin enviarla, la prueba se descarta: no se guarda ni se corrige. |
| R9 | Una prueba descartada no se puede retomar: al volver, el alumno empieza otra desde cero (E07-HU01). |
| R10 | La prueba se puede hacer en el móvil, la tableta y el ordenador. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Solo cuenta una prueba que el alumno envía (E07-HU03). Una prueba descartada no cambia ninguna nota máxima, ni número de pruebas, ni historial. |
| RN2 | Las respuestas escritas en una prueba sin enviar no se guardan en ningún sitio más allá de la propia prueba en curso. |
| RN3 | No hay límite de tiempo para responder. |
| RN4 | Si el profesor cambia los verbos de la ronda mientras el alumno responde, o la ronda deja de estar activa, la prueba en curso no se puede enviar (E07-HU03). |
| RN5 | Una prueba en curso se descarta también si el alumno es dado de baja del curso o el curso se finaliza (E13-HU05 y E13-HU08). |

## Criterios de aceptación

### CA1: Una tarjeta por verbo

- **Dado** una prueba empezada de 10 verbos
- **Cuando** veo el primer verbo
- **Entonces** veo su pista, un campo por cada forma que debo completar y que estoy en el verbo 1 de 10

### CA2: Avanzar y retroceder

- **Dado** que estoy en el segundo verbo de la prueba
- **Cuando** paso al tercero y luego vuelvo al segundo
- **Entonces** vuelvo a ver el segundo verbo

### CA3: Mis respuestas se conservan

- **Dado** que he escrito «went» en el pasado de *go* y he pasado al verbo siguiente
- **Cuando** vuelvo a *go*
- **Entonces** «went» sigue escrito

### CA4: Sin corrección intermedia

- **Dado** que he respondido varios verbos
- **Cuando** paso de un verbo a otro
- **Entonces** no veo si he acertado, ni la respuesta correcta, ni ninguna nota

### CA5: Verbos respondidos y pendientes

- **Dado** una prueba de 5 verbos en la que he respondido 3
- **Cuando** miro el avance de la prueba
- **Entonces** veo que he respondido 3 y que me faltan 2

### CA6: Dejar verbos en blanco

- **Dado** que no sé la respuesta de un verbo
- **Cuando** lo dejo en blanco y paso al siguiente
- **Entonces** puedo continuar sin escribir nada

### CA7: Abandonar la prueba

- **Dado** una prueba a medias
- **Cuando** salgo de la prueba sin enviarla
- **Entonces** la prueba se descarta y no aparece en ningún resultado

### CA8: Cerrar la pestaña

- **Dado** una prueba a medias
- **Cuando** cierro la pestaña y vuelvo después
- **Entonces** no puedo retomarla: tengo que empezar otra

### CA9: Sin límite de tiempo

- **Dado** una prueba empezada
- **Cuando** tardo mucho en responder, con la ronda todavía activa
- **Entonces** puedo seguir respondiendo sin que se acabe el tiempo

### CA10: Cambiar una respuesta

- **Dado** que he escrito «goed» en el pasado de *go* y he pasado a otros verbos
- **Cuando** vuelvo a *go* antes de enviar la prueba y lo cambio por «went»
- **Entonces** queda «went», y es lo que se corrige al enviarla

### CA11: Sin imagen

- **Dado** que el verbo *go* tiene imagen
- **Cuando** me toca en la prueba, sea cual sea su pista
- **Entonces** no veo la imagen

## Fuera de alcance

- Retomar una prueba abandonada.
- Corregir cada verbo al momento (eso es la práctica, E06).
- Enviar y corregir la prueba (E07-HU03).
- Empezar la prueba y elegir sus verbos (E07-HU01).

## Decisiones relacionadas

- [ADR-N-0022: La prueba se responde verbo a verbo, con detalle de errores al terminar, y se descarta si no se envía a tiempo](../../adr-negocio.md#adr-n-0022-la-prueba-se-responde-verbo-a-verbo-con-detalle-de-errores-al-terminar-y-se-descarta-si-no-se-envía-a-tiempo)
- [ADR-N-0033: Práctica seguida que siempre continúa donde se dejó](../../adr-negocio.md#adr-n-0033-práctica-seguida-que-siempre-continúa-donde-se-dejó)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué pasa con una prueba que el alumno deja a medias? | Responsable de producto | Se descarta: solo cuenta una prueba enviada (R8, RN1). |
| ¿Hay corrección mientras se responde? | Responsable de producto | No: solo al final, al enviar (R6). |
| ¿Se puede ir atrás? | Responsable de producto | Sí, en ambas direcciones, conservando lo escrito (R2, R3). |
| ¿Qué pasa con una prueba en curso si el alumno es dado de baja o se finaliza el curso? | Responsable de producto | Se descarta (RN5). |
| La imagen puede delatar la traducción: ¿se muestra en la prueba? | Responsable de producto | No, nunca (R7). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E13 (E13-HU05, E13-HU08) por [ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | La prueba usa la misma tarjeta que la práctica (R1) y las respuestas se pueden cambiar hasta enviarla (R3, CA10). Añadida la duda sobre la imagen | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | La imagen del verbo no se ve nunca en la prueba (R7, CA11): duda resuelta | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | Enlazadas las decisiones ADR-N-0022 y ADR-N-0033 | Enric Miralles (redacción asistida por IA) |
