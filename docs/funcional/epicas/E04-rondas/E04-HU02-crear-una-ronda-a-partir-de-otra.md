# E04-HU02 — Crear una ronda a partir de otra

| Campo | Valor |
|---|---|
| Épica | [E04 — Rondas](epica.md) |
| Estado | Implementada |
| Prioridad | Media |
| Perfil | Profesor |
| Validada por | Enric Miralles (2026-12-28) |

## Historia

**Como** profesor, **quiero** crear una ronda partiendo de la lista de verbos de otra ronda de mi curso **para** no
tener que volver a elegir los verbos ya vistos cuando la lista acumula los de semanas anteriores.

## Descripción

Lo habitual es que cada semana la lista crezca con los verbos de las semanas anteriores más algunos nuevos. En lugar de
marcar de nuevo todos los verbos, el profesor elige una ronda del curso como punto de partida: sus verbos se cargan
en la ronda nueva, junto con el máximo de verbos de la prueba, y el profesor añade o quita los que quiera y cambia el
máximo si le conviene antes de guardarla. La ronda nueva es independiente de la
original: cambiar una no cambia la otra.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Al crear una ronda (E04-HU01), el profesor puede elegir una ronda del mismo curso como punto de partida. |
| R2 | Los verbos y el máximo de verbos de la prueba de la ronda elegida se cargan en la ronda nueva, y el profesor puede añadir o quitar verbos y cambiar el máximo antes de guardarla. |
| R3 | Solo se cargan los verbos que siguen activos en el catálogo. Si la ronda de origen tiene verbos desactivados, se avisa de cuántos no se han copiado. |
| R4 | El nombre y las fechas los indica el profesor, como en E04-HU01. No se copian de la ronda de origen. |
| R5 | Las reglas de E04-HU01 (al menos un verbo, nombre único, fechas...) se aplican igual. |
| R6 | La copia sustituye los verbos y el máximo que hubiera en la ronda nueva (si la de origen no tiene máximo, queda sin él). Si ya había verbos marcados, antes se avisa y se pide confirmación. El nombre y las fechas ya escritos no cambian. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Solo se puede partir de una ronda del mismo curso, sea activa, pasada o no empezada. |
| RN2 | La ronda nueva no queda enlazada con la de origen: modificar una no afecta a la otra. |
| RN3 | Partir de otra ronda no copia ninguna práctica ni prueba. |

## Criterios de aceptación

### CA1: Partir de la ronda anterior

- **Dado** una ronda «Semana 2» con ocho verbos en mi curso
- **Cuando** creo la ronda «Semana 3» partiendo de ella
- **Entonces** la lista de «Semana 3» ya contiene esos ocho verbos y puedo añadir los nuevos

### CA2: Quitar verbos antes de guardar

- **Dado** que he cargado los verbos de otra ronda
- **Cuando** quito dos y guardo
- **Entonces** la ronda nueva se crea con los verbos restantes

### CA3: Se copia el máximo

- **Dado** una ronda de origen con un máximo de 10 verbos en la prueba
- **Cuando** parto de ella
- **Entonces** la ronda nueva ya tiene un máximo de 10, que puedo cambiar o quitar antes de guardar

### CA4: Verbos desactivados

- **Dado** una ronda de origen con un verbo que el administrador ha desactivado
- **Cuando** parto de ella
- **Entonces** el verbo no se carga y se me avisa de que no se ha copiado

### CA5: Independencia

- **Dado** una ronda creada a partir de otra
- **Cuando** cambio los verbos de una de las dos
- **Entonces** la otra no cambia

### CA6: Solo rondas del mismo curso

- **Dado** que estoy creando una ronda en uno de mis cursos
- **Cuando** elijo el punto de partida
- **Entonces** solo veo las rondas de ese curso

### CA7: Ya había verbos marcados

- **Dado** que he marcado algunos verbos en la ronda nueva
- **Cuando** elijo una ronda como punto de partida
- **Entonces** se me avisa de que se sustituirán y, si confirmo, quedan solo los verbos y el máximo de la ronda elegida; si cancelo, no cambia nada

### CA8: Ronda de otro profesor como punto de partida

- **Dado** una ronda de un curso de otro profesor
- **Cuando** intento partir de ella, también conociendo su dirección
- **Entonces** no veo sus datos ni sus verbos y se me responde igual que si la ronda no existiera

## Fuera de alcance

- Compartir una misma ronda entre varios cursos.
- Copiar las rondas de un curso al curso del año siguiente.

## Decisiones relacionadas

- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Se incluye una ayuda para preparar la lista de verbos? | Responsable de producto | Sí: partir de otra ronda (esta historia), ver qué verbos son nuevos (E04-HU03) y buscar en el catálogo (E04-HU01). |
| ¿Se copian también las fechas o el máximo de la ronda de origen? | Responsable de producto | Se copia el máximo, que el profesor puede cambiar; no se copian las fechas ni el nombre (R2, R4). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-28 | La copia sustituye lo ya marcado, con aviso (R6, CA7), tras revisar los casos límite con el responsable de producto | Enric Miralles (redacción asistida por IA) |
| 2026-12-28 | Validada por el responsable de producto | Enric Miralles (redacción asistida por IA) |
| 2026-12-28 | Implementada. La comprobación por el responsable de producto queda por terminar | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Añadido el control de acceso a rondas ajenas (CA8), a petición del responsable de producto, sin cambiar lo implementado | Enric Miralles (redacción asistida por IA) |
