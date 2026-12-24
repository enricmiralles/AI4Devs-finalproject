# E06-HU01 — Tarjetas de los verbos de una ronda

| Campo | Valor |
|---|---|
| Épica | [E06 — Práctica](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Alumno |
| Validada por | — |

## Historia

**Como** alumno, **quiero** ver cada verbo de una ronda como una tarjeta con su imagen, sus tres formas y su traducción
**para** estudiarlos de un vistazo, como haría con mis propias tarjetas de papel.

## Descripción

Hoy algunos alumnos se hacen tarjetas a mano para estudiar. Al abrir una ronda (E04-HU08), el alumno ve sus verbos como
tarjetas: cada una muestra la imagen del verbo, si la tiene, su infinitivo, su pasado simple, su participio y su
traducción, todo a la vista. Es una vista para estudiar: para comprobar si se sabe los verbos, el alumno practica
(E06-HU02).

Las tarjetas se ven en las rondas activas y en las pasadas. Las rondas de los cursos anteriores del alumno (finalizados
o de los que se le ha dado de baja) se abren desde el historial (E08), y sus tarjetas son las mismas
([ADR-N-0020](../../adr-negocio.md#adr-n-0020-práctica-seguida-la-plataforma-propone-los-verbos-y-el-alumno-elige-la-pista)).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Al abrir una ronda, el alumno ve una tarjeta por cada verbo de la ronda. |
| R2 | Cada tarjeta muestra, a la vista, la imagen del verbo, su infinitivo, su pasado simple, su participio y su traducción. |
| R3 | Las tarjetas se muestran en orden alfabético del infinitivo. |
| R4 | Si el verbo no tiene imagen, la tarjeta se muestra sin ella y con el resto de los datos, sin ningún hueco vacío ni aviso. |
| R5 | Una forma con dos palabras obligatorias se muestra con las dos (p. ej. *was / were*) y una forma con dos alternativas indica que vale cualquiera de las dos (p. ej. *learnt / learned*), tal como está en el catálogo (E12-HU03). |
| R6 | Como traducción se muestra la traducción principal del catálogo. |
| R7 | Las tarjetas se leen bien en el móvil, la tableta y el ordenador. |
| R8 | Desde la ronda, el alumno puede empezar a practicar (E06-HU02). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Las tarjetas muestran los verbos que tiene la ronda en ese momento, con las formas, las traducciones y la imagen actuales del catálogo (E12-HU04 y E12-HU05). |
| RN2 | Los verbos desactivados que conserva una ronda ya empezada se siguen viendo como tarjetas (E12-HU06). |
| RN3 | El alumno solo ve las tarjetas de las rondas que puede abrir: las ya empezadas de su curso activo (E04-HU08) y, con el historial (E08), las de sus cursos anteriores. Las rondas sin verbos no se abren (E12-HU09). |
| RN4 | El alumno ve las tarjetas de todos los verbos de la ronda, aunque la prueba use solo una parte por el máximo fijado por el profesor. |
| RN5 | Ver las tarjetas no cuenta como práctica (E06-HU03). |

## Criterios de aceptación

### CA1: Tarjetas de una ronda

- **Dado** una ronda activa de mi curso con los verbos *go*, *be* y *take*
- **Cuando** la abro
- **Entonces** veo tres tarjetas, en este orden: *be*, *go* y *take*

### CA2: Contenido de la tarjeta

- **Dado** que el verbo *go* tiene imagen y las traducciones «ir» y «anar»
- **Cuando** veo su tarjeta
- **Entonces** veo la imagen, «go», «went», «gone» e «ir»

### CA3: Verbo sin imagen

- **Dado** un verbo que todavía no tiene imagen
- **Cuando** veo su tarjeta
- **Entonces** veo sus tres formas y su traducción, sin hueco vacío ni aviso

### CA4: Formas con dos palabras y con alternativas

- **Dado** una ronda con los verbos *be* y *learn*
- **Cuando** veo sus tarjetas
- **Entonces** veo «was / were» como pasado de *be* y, en *learn*, que vale «learnt» o «learned»

### CA5: Ronda pasada

- **Dado** una ronda de mi curso que terminó la semana pasada
- **Cuando** la abro
- **Entonces** veo las tarjetas de sus verbos

### CA6: Cambio en el catálogo

- **Dado** que el administrador ha añadido una imagen al verbo *go*
- **Cuando** abro una ronda que lo incluye
- **Entonces** su tarjeta muestra la imagen nueva

### CA7: Verbo desactivado en una ronda empezada

- **Dado** una ronda activa que conserva un verbo que el administrador ha desactivado
- **Cuando** la abro
- **Entonces** veo también la tarjeta de ese verbo

### CA8: Ronda con máximo en la prueba

- **Dado** una ronda de veinte verbos con un máximo de diez en la prueba
- **Cuando** la abro
- **Entonces** veo las veinte tarjetas

### CA9: En el móvil

- **Dado** que uso la plataforma en el móvil
- **Cuando** abro una ronda
- **Entonces** veo las tarjetas completas y legibles, sin tener que desplazarme de lado

## Fuera de alcance

- Tarjetas que ocultan las formas y se giran para descubrirlas.
- Ver todas las traducciones del verbo en la tarjeta.
- Abrir las rondas de los cursos anteriores (E08).
- Gestionar las imágenes (E12-HU04).

## Decisiones relacionadas

- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)
- [ADR-N-0020: Práctica seguida: la plataforma propone los verbos y el alumno elige la pista](../../adr-negocio.md#adr-n-0020-práctica-seguida-la-plataforma-propone-los-verbos-y-el-alumno-elige-la-pista)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Las tarjetas muestran todo a la vista o se giran para descubrir las formas? | Responsable de producto | Todo a la vista (R2). Para comprobar si se los sabe, el alumno practica (E06-HU02). |
| ¿En qué orden se muestran los verbos de la ronda? | Responsable de producto | En orden alfabético del infinitivo (R3), el mismo de la práctica (E06-HU02). |
| ¿La tarjeta muestra solo la traducción principal o todas las del catálogo? | Responsable de producto | Solo la principal (R6), la misma que se muestra como pista y como respuesta correcta. |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Confirmado que la tarjeta muestra solo la primera traducción | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E12 (E12-HU03, E12-HU04, E12-HU05, E12-HU06, E12-HU09) por [ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-24 | Las traducciones no tienen orden: una es la principal, la que se muestra (R6) | Enric Miralles (redacción asistida por IA) |
