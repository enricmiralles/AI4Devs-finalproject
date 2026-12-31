# E06-HU02 — Practicar los verbos de una ronda

| Campo | Valor |
|---|---|
| Épica | [E06 — Práctica](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Alumno |
| Validada por | — |

## Historia

**Como** alumno, **quiero** practicar seguidos los verbos de una ronda, eligiendo qué forma se me da como pista, y que
se me corrija cada verbo al momento **para** saber cuáles me sé y aprender los que no, sin que cuente como prueba.

## Descripción

El alumno empieza a practicar desde una ronda (E06-HU01) y elige qué forma se le da como pista: el infinitivo, el pasado
simple, el participio, la traducción o «al azar». La plataforma le va proponiendo los verbos de la ronda uno tras otro,
en orden alfabético; de cada uno ve la tarjeta del verbo (E06-HU01), con la pista a la vista y un campo en el
lugar de cada una de las demás formas, que completa. Al responder, se le corrige al momento, en la propia tarjeta, con
los mismos criterios que la prueba (E05), y ve de cada forma su estado y la respuesta correcta. Solo entonces puede pasar
al verbo siguiente, y así hasta que decide parar
([ADR-N-0033](../../adr-negocio.md#adr-n-0033-práctica-seguida-que-siempre-continúa-donde-se-dejó)).

La práctica no tiene nota: sirve para estudiar. Se puede practicar en las rondas activas y en las pasadas, sin límite.
Cuántas prácticas se cuentan lo recoge E06-HU03, y continuar donde se dejó la última vez, E06-HU04.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Desde una ronda que puede abrir, el alumno puede empezar a practicar. |
| R2 | Al empezar, el alumno elige la forma que se le da como pista: infinitivo, pasado simple, participio, traducción o «al azar». |
| R3 | La pista elegida vale para toda la práctica. Para cambiarla, el alumno para y vuelve a empezar. |
| R4 | Con «al azar», la pista de cada verbo es una de las cuatro (infinitivo, pasado simple, participio o traducción) elegida al azar, distinta de un verbo a otro. |
| R5 | La plataforma propone los verbos de la ronda de uno en uno, en orden alfabético del infinitivo, empezando por el primero. Al llegar al último, vuelve a empezar por el primero. |
| R6 | De cada verbo se muestra la pista y el alumno completa las otras tres formas (las que no son la pista, incluida la traducción si no es la pista). |
| R7 | Cuando la pista es la traducción, se muestra la traducción principal del catálogo. |
| R8 | El alumno envía sus respuestas y se le corrigen al momento, con los criterios de E05. Puede dejar formas en blanco. |
| R9 | Tras la corrección, el alumno ve de cada forma si es correcta, parcialmente correcta, incorrecta o sin responder y la respuesta correcta. No se explica el motivo ni se muestra ninguna nota. |
| R10 | Cada verbo se corrige antes de cambiar de verbo: el alumno solo pasa al siguiente después de ver la corrección, y no puede volver al anterior. Si no sabe un verbo, lo envía en blanco. |
| R11 | El alumno puede parar en cualquier momento y vuelve a la ronda. No se muestra ningún resumen. |
| R12 | Si para con un verbo a la vista sin haberlo enviado, ese verbo no se corrige. |
| R13 | La práctica se puede hacer en el móvil, la tableta y el ordenador. |
| R14 | Cada verbo se presenta con la tarjeta de E06-HU01: la pista se muestra y las otras tres formas son campos que completar. La corrección se ve en esa misma tarjeta. |
| R15 | Una vez corregido un verbo, sus respuestas ya no se pueden cambiar. |
| R16 | Si el verbo tiene imagen, se ve siempre, sea cual sea la pista, antes y después de corregirlo. Si no la tiene, la tarjeta se muestra sin ella (E06-HU01, R4). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Se puede practicar en las rondas ya empezadas, activas o pasadas, del curso activo (E04-HU08). No se puede practicar en las rondas de los cursos pasados del alumno, finalizadas o de baja: son de solo consulta (E13-HU15). No se puede practicar en una ronda sin verbos (E12-HU09). |
| RN2 | El alumno no elige los verbos: los propone la plataforma ([ADR-N-0033](../../adr-negocio.md#adr-n-0033-práctica-seguida-que-siempre-continúa-donde-se-dejó)). |
| RN3 | Se practica con todos los verbos de la ronda, aunque la prueba use solo una parte por el máximo fijado por el profesor. |
| RN4 | Los criterios de corrección son los mismos que en la prueba (E05). Se corrige con el catálogo tal como está en ese momento. |
| RN5 | La práctica no tiene nota y no cuenta como prueba: no cambia la nota máxima de la ronda. |
| RN6 | Se puede practicar tantas veces como se quiera y sin límite de tiempo. |
| RN7 | Los verbos se toman de la lista de la ronda en el momento de proponerlos: si el profesor cambia los verbos de la ronda mientras el alumno practica (E04-HU05), los siguientes verbos ya son los de la lista nueva. |
| RN8 | Los verbos desactivados que conserva una ronda ya empezada también se practican (E12-HU06). |
| RN9 | Si el profesor borra la ronda mientras el alumno practica, el verbo que tiene a la vista no se corrige ni cuenta como práctica (E04-HU06, RN6). |

## Criterios de aceptación

### CA1: Empezar a practicar

- **Dado** una ronda activa de mi curso con los verbos *go*, *be* y *take*
- **Cuando** empiezo a practicar con el infinitivo como pista
- **Entonces** se me propone *be* y tengo que completar el pasado, el participio y la traducción

### CA2: Corrección inmediata

- **Dado** que se me propone *be*, que tiene entre sus traducciones «ser», con el infinitivo como pista
- **Cuando** respondo «was / were», «been» y «ser»
- **Entonces** veo al momento que las tres formas son correctas y sus respuestas correctas

### CA3: Respuesta con error

- **Dado** que se me propone *sing* con el infinitivo como pista
- **Cuando** respondo «sang» en el participio
- **Entonces** veo que es incorrecta y que la respuesta correcta es «sung»

### CA4: Sin nota

- **Dado** que he practicado varios verbos
- **Cuando** veo la corrección de cada uno
- **Entonces** no veo ninguna nota ni porcentaje

### CA5: Verbo siguiente

- **Dado** que he visto la corrección de *be*
- **Cuando** paso al verbo siguiente
- **Entonces** se me propone *go*

### CA6: Vuelta a empezar

- **Dado** que he practicado *take*, el último verbo de la ronda
- **Cuando** paso al verbo siguiente
- **Entonces** se me propone *be*, el primero

### CA7: Pista de la traducción

- **Dado** que el verbo *go* tiene las traducciones «ir» y «anar»
- **Cuando** practico con la traducción como pista y se me propone *go*
- **Entonces** veo «ir» como pista y tengo que completar el infinitivo, el pasado y el participio

### CA8: Pista al azar

- **Dado** que empiezo a practicar con la pista «al azar»
- **Cuando** se me proponen varios verbos
- **Entonces** la pista de cada uno es el infinitivo, el pasado, el participio o la traducción, elegida al azar

### CA9: La pista no se cambia a mitad

- **Dado** que estoy practicando con el infinitivo como pista
- **Cuando** quiero practicar con la traducción como pista
- **Entonces** tengo que parar y volver a empezar eligiendo la traducción

### CA10: Parar

- **Dado** que estoy practicando y se me propone un verbo
- **Cuando** decido parar sin enviarlo
- **Entonces** vuelvo a la ronda, sin resumen, y ese verbo no se corrige

### CA11: Ronda pasada

- **Dado** una ronda de mi curso que terminó la semana pasada
- **Cuando** empiezo a practicar en ella
- **Entonces** puedo practicar sus verbos igual que en una ronda activa

### CA12: Todos los verbos de la ronda

- **Dado** una ronda de veinte verbos con un máximo de diez en la prueba
- **Cuando** practico seguido
- **Entonces** se me proponen los veinte verbos antes de volver a empezar

### CA13: Mismos criterios que la prueba

- **Dado** que respondo «goed» al pasado de *go* en la práctica
- **Cuando** se corrige
- **Entonces** vale 0 y veo «went» como respuesta correcta, igual que en una prueba

### CA14: No se avanza sin corregir

- **Dado** que se me propone *go* y todavía no lo he enviado
- **Cuando** quiero pasar al verbo siguiente
- **Entonces** no puedo hasta que lo envío, aunque sea en blanco, y veo su corrección

### CA15: Respuestas corregidas

- **Dado** que acabo de ver la corrección de *go*
- **Cuando** intento cambiar lo que he respondido
- **Entonces** no puedo: solo puedo pasar al verbo siguiente o parar

### CA16: Imagen en la práctica

- **Dado** que el verbo *go* tiene imagen
- **Cuando** se me propone con el infinitivo como pista
- **Entonces** veo su imagen, aunque tenga que escribir la traducción

## Fuera de alcance

- Elegir qué verbos se practican o practicar un verbo suelto.
- Cambiar la pista sin parar la práctica.
- Un resumen o una nota al parar.
- Priorizar los verbos que más falla el alumno (repetición espaciada).
- Contar las prácticas (E06-HU03) y continuar donde se dejó (E06-HU04).
- Abrir las rondas de los cursos pasados, que son de solo consulta (E13-HU15).
- Los criterios de corrección (E05).

## Decisiones relacionadas

- [ADR-N-0002: Puntuación parcial de los errores leves de escritura](../../adr-negocio.md#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura)
- [ADR-N-0030: Criterios de corrección sin mensajes que expliquen el resultado](../../adr-negocio.md#adr-n-0030-criterios-de-corrección-sin-mensajes-que-expliquen-el-resultado)
- [ADR-N-0033: Práctica seguida que siempre continúa donde se dejó](../../adr-negocio.md#adr-n-0033-práctica-seguida-que-siempre-continúa-donde-se-dejó)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿El alumno elige el verbo que practica? | Responsable de producto | No: la plataforma le propone los verbos de la ronda en orden alfabético hasta que decide parar (R5, RN2). El alumno solo elige la pista. |
| ¿Cuándo se elige la pista? | Responsable de producto | Solo al empezar; con «al azar», cada verbo tiene una pista distinta (R2 a R4). |
| ¿Qué ve el alumno al parar? | Responsable de producto | Nada: vuelve a la ronda (R11). |
| ¿Se puede practicar en las rondas de los cursos anteriores? | Responsable de producto | No: los cursos pasados son de solo consulta (RN1, E13-HU15). |
| La imagen puede delatar la traducción: ¿se muestra también cuando el alumno tiene que escribirla? | Responsable de producto | Sí: en la práctica se ve siempre (R16). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E12 (E12-HU06, E12-HU09) por [ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E13 (E13-HU15) por [ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-24 | Las traducciones no tienen orden: una es la principal, la que se muestra como pista (R7) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | La corrección ya no devuelve mensajes que expliquen el resultado (E05): se ajustan la descripción, R9 y CA3 | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | La práctica usa la tarjeta de E06-HU01 (R14); no se cambia de verbo sin corregirlo (R10, CA14) y lo corregido ya no se modifica (R15, CA15). Añadida la duda sobre la imagen | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | La imagen del verbo se ve siempre en la práctica (R16, CA16): duda resuelta. Enlace actualizado a ADR-N-0033, que sustituye a ADR-N-0020 | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | Recogido qué pasa si se borra la ronda mientras se practica, ya decidido en E04-HU06 (RN9) | Enric Miralles (redacción asistida por IA) |
