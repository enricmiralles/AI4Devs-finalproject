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

Hoy algunos alumnos se hacen tarjetas a mano para estudiar. Al abrir una ronda (E04-HU08), el alumno entra directamente
en las tarjetas de sus verbos, de una en una, y pasa de una a otra a su ritmo. Es una vista para estudiar: para comprobar
si se sabe los verbos, el alumno practica (E06-HU02). El profesor, en cambio, ve los verbos de la ronda en una lista
(E04-HU03): son dos accesos distintos.

**La tarjeta del verbo.** La plataforma presenta los verbos al alumno siempre con la misma tarjeta: la imagen, el
infinitivo, el pasado simple, el participio y la traducción, en el mismo sitio y con el mismo aspecto. Lo que cambia es
si cada dato se muestra o es un campo que el alumno completa, y que en la prueba no se ve la imagen:

| Uso | Qué se muestra | Qué completa el alumno | Cambio de verbo | Corrección |
|---|---|---|---|---|
| Ver las tarjetas (esta historia) | Todos los datos | Nada | Libre, adelante y atrás | No hay |
| Práctica (E06-HU02) | La imagen y la pista | Las otras tres formas | Solo después de corregir el verbo | Al momento, en la propia tarjeta |
| Prueba (E07-HU02) | La pista, sin la imagen | Las otras tres formas | Libre, adelante y atrás; puede cambiar sus respuestas | Al enviar toda la prueba (E07-HU03) |

Las tarjetas se ven en las rondas activas y en las pasadas. Las rondas de los cursos pasados del alumno (finalizados o de
los que se le ha dado de baja) se abren desde su historial (E13-HU15), y sus tarjetas son las mismas
([ADR-N-0033](../../adr-negocio.md#adr-n-0033-práctica-seguida-que-siempre-continúa-donde-se-dejó)).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Al abrir una ronda, el alumno entra directamente en las tarjetas de sus verbos, una por verbo, y ve la primera. |
| R2 | Cada tarjeta muestra, a la vista, la imagen del verbo, su infinitivo, su pasado simple, su participio y su traducción. |
| R3 | Las tarjetas se muestran en orden alfabético del infinitivo. |
| R4 | Si el verbo no tiene imagen, la tarjeta se muestra sin ella y con el resto de los datos, sin ningún hueco vacío ni aviso. |
| R5 | Una forma con dos palabras obligatorias se muestra con las dos (p. ej. *was / were*) y una forma con dos alternativas indica que vale cualquiera de las dos (p. ej. *learnt / learned*), tal como está en el catálogo (E12-HU03). |
| R6 | Como traducción se muestra la traducción principal del catálogo. |
| R7 | Las tarjetas se leen bien en el móvil, la tableta y el ordenador. |
| R8 | Desde las tarjetas, el alumno puede empezar a practicar (E06-HU02) y, si la ronda está activa, empezar una prueba (E07-HU01). |
| R9 | Las tarjetas se ven de una en una, no en cuadrícula. El alumno pasa a la siguiente y vuelve a la anterior tantas veces como quiera. En la primera no hay anterior y en la última no hay siguiente. |
| R10 | El alumno ve en qué verbo está y cuántos tiene la ronda (p. ej. «3 de 10»). |
| R11 | La tarjeta tiene la misma estructura y un aspecto similar al verla, en la práctica (E06-HU02) y en la prueba (E07-HU02): cambia si cada dato se muestra o se completa. La imagen se ve al verla y en la práctica, nunca en la prueba. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Las tarjetas muestran los verbos que tiene la ronda en ese momento, con las formas, las traducciones y la imagen actuales del catálogo (E12-HU04 y E12-HU05). |
| RN2 | Los verbos desactivados que conserva una ronda ya empezada se siguen viendo como tarjetas (E12-HU06). |
| RN3 | El alumno solo ve las tarjetas de las rondas que puede abrir: las ya empezadas de su curso activo (E04-HU08) y, desde su historial, las de sus cursos pasados (E13-HU15), en las que no se practica ni se hacen pruebas. Las rondas sin verbos no se abren (E12-HU09). |
| RN4 | El alumno ve las tarjetas de todos los verbos de la ronda, aunque la prueba use solo una parte por el máximo fijado por el profesor. |
| RN5 | Ver las tarjetas no cuenta como práctica (E06-HU03) ni como prueba (E07-HU03). |
| RN6 | El profesor ve los verbos de la ronda en una lista (E04-HU03), no como tarjetas. |

## Criterios de aceptación

### CA1: Tarjetas de una ronda

- **Dado** una ronda activa de mi curso con los verbos *go*, *be* y *take*
- **Cuando** la abro
- **Entonces** veo la tarjeta de *be*, la primera de tres, y al avanzar veo la de *go* y después la de *take*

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
- **Entonces** veo las tarjetas de sus verbos y puedo practicar, pero no empezar una prueba

### CA6: Cambio en el catálogo

- **Dado** que el administrador ha añadido una imagen al verbo *go*
- **Cuando** abro una ronda que lo incluye
- **Entonces** su tarjeta muestra la imagen nueva

### CA7: Verbo desactivado en una ronda empezada

- **Dado** una ronda activa que conserva un verbo que el administrador ha desactivado
- **Cuando** la abro
- **Entonces** al recorrer las tarjetas veo también la de ese verbo

### CA8: Ronda con máximo en la prueba

- **Dado** una ronda de veinte verbos con un máximo de diez en la prueba
- **Cuando** la abro
- **Entonces** puedo recorrer las veinte tarjetas

### CA9: En el móvil

- **Dado** que uso la plataforma en el móvil
- **Cuando** abro una ronda
- **Entonces** veo la tarjeta completa y legible, sin tener que desplazarme de lado

### CA10: Volver a la tarjeta anterior

- **Dado** que estoy en la segunda tarjeta de una ronda
- **Cuando** vuelvo a la anterior
- **Entonces** veo la primera tarjeta, y no se me ofrece ir a una anterior

### CA11: Última tarjeta

- **Dado** una ronda de tres verbos
- **Cuando** llego a la tercera tarjeta
- **Entonces** veo que estoy en la 3 de 3 y no se me ofrece ir a una siguiente

### CA12: Misma tarjeta en la práctica

- **Dado** que estoy viendo la tarjeta de *go*
- **Cuando** practico *go* con el infinitivo como pista
- **Entonces** veo la misma tarjeta, con «go» a la vista y campos para completar en el lugar del pasado, el participio y la traducción

### CA13: El profesor ve la lista

- **Dado** un profesor que abre una ronda de su curso
- **Cuando** ve sus verbos
- **Entonces** los ve en una lista, no como tarjetas

## Fuera de alcance

- Tarjetas que ocultan las formas y se giran para descubrirlas.
- Ver las tarjetas en cuadrícula, o en lista para el alumno.
- Las tarjetas para el profesor.
- Completar la tarjeta y corregirla (E06-HU02 y E07-HU02).
- Ver todas las traducciones del verbo en la tarjeta.
- Abrir las rondas de los cursos pasados (E13-HU15).
- Gestionar las imágenes (E12-HU04).

## Decisiones relacionadas

- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)
- [ADR-N-0033: Práctica seguida que siempre continúa donde se dejó](../../adr-negocio.md#adr-n-0033-práctica-seguida-que-siempre-continúa-donde-se-dejó)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Las tarjetas muestran todo a la vista o se giran para descubrir las formas? | Responsable de producto | Todo a la vista (R2). Para comprobar si se los sabe, el alumno practica (E06-HU02). |
| ¿En qué orden se muestran los verbos de la ronda? | Responsable de producto | En orden alfabético del infinitivo (R3), el mismo de la práctica (E06-HU02). |
| ¿La tarjeta muestra solo la traducción principal o todas las del catálogo? | Responsable de producto | Solo la principal (R6), la misma que se muestra como pista y como respuesta correcta. |
| ¿Cómo se llega a las tarjetas si no es practicando o haciendo una prueba? | Responsable de producto | El alumno, al abrir la ronda (R1). El profesor sigue viendo la lista (RN6). |
| ¿Las tarjetas se ven de una en una o en cuadrícula? | Responsable de producto | De una en una (R9). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Confirmado que la tarjeta muestra solo la primera traducción | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E12 (E12-HU03, E12-HU04, E12-HU05, E12-HU06, E12-HU09) por [ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-24 | Las traducciones no tienen orden: una es la principal, la que se muestra (R6) | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | Definida la tarjeta común a la vista, la práctica y la prueba (R11, CA12); las tarjetas se ven de una en una (R9, R10, CA1, CA10, CA11), el alumno entra directamente en ellas (R1) y el profesor conserva la lista (RN6, CA13); desde ellas también se empieza una prueba (R8, CA5). Los cursos pasados se abren desde E13 | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | La imagen se ve en las tarjetas y en la práctica, nunca en la prueba (R11). Enlace actualizado a ADR-N-0033, que sustituye a ADR-N-0020 | Enric Miralles (redacción asistida por IA) |
