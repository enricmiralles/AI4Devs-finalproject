# E12-HU05 — Modificar un verbo

| Campo | Valor |
|---|---|
| Épica | [E12 — Mantenimiento del catálogo](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Alta |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** modificar las formas y las traducciones de un verbo **para** corregir errores del
catálogo y completar las traducciones que falten.

## Descripción

El catálogo es único: un verbo es el mismo en todas las rondas que lo incluyen. Por eso un cambio se aplica en todas,
también en las pasadas, y, si afecta a lo que se corrige (las formas o las traducciones), las notas de las pruebas ya
hechas con ese verbo se recalculan. Así, si el administrador añade una traducción que faltaba, el alumno que la había
escrito deja de tenerla mal, y si corrige una forma mal escrita, deja de dar por buena una respuesta incorrecta
([ADR-N-0014](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)).

El recálculo de las notas se resuelve en E12-HU10, con las respuestas de cada prueba que guarda E07-HU03. La imagen se gestiona en
E12-HU04.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El administrador puede modificar el infinitivo, el pasado simple y el participio de un verbo, también si tienen dos palabras o dos alternativas (E12-HU03). |
| R2 | El administrador puede añadir, corregir y quitar traducciones y cambiar cuál es la principal. |
| R3 | Se aplican las mismas reglas que en el alta (E12-HU02 y E12-HU03): datos obligatorios, al menos una traducción, infinitivo único y sin traducciones repetidas. |
| R4 | Se puede modificar un verbo activo o desactivado. |
| R5 | El cambio se aplica desde ese momento en todas las rondas que incluyen el verbo (activas, pasadas o todavía no empezadas): en la práctica, en la prueba y en el historial. |
| R6 | Si cambian las formas o las traducciones, se recalculan las notas de las pruebas ya hechas que incluían el verbo, en cualquier ronda. La nota puede subir o bajar (E12-HU10). |
| R7 | Cambiar solo cuál es la traducción principal no recalcula ninguna nota: cambia la traducción que se muestra como respuesta correcta y como pista, pero se siguen aceptando las mismas. |
| R8 | Si el verbo está en alguna ronda y el cambio va a recalcular notas, antes de guardar se avisa al administrador y se le pide confirmación. |
| R9 | Si algún dato no es válido, se muestra un mensaje junto al dato que falla y el verbo no cambia. |
| R10 | Si el administrador quita la traducción principal y no marca otra, se toma como principal la primera que se añadió de las que quedan (E02-HU09, RN5). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Solo el administrador modifica verbos. Los profesores usan el catálogo, pero no lo modifican. |
| RN2 | Un cambio nunca crea un verbo distinto: el verbo sigue siendo el mismo en todas sus rondas, aunque cambie su infinitivo. |
| RN3 | El número de prácticas y de pruebas hechas no cambia al modificar un verbo: solo puede cambiar la nota de las pruebas. |

## Criterios de aceptación

### CA1: Corregir una forma

- **Dado** un verbo con el participio mal escrito que está en una ronda activa
- **Cuando** corrijo el participio y confirmo el cambio
- **Entonces** el catálogo y la ronda muestran el participio corregido

### CA2: Añadir una traducción

- **Dado** el verbo *get* con la traducción «conseguir»
- **Cuando** le añado la traducción «obtener»
- **Entonces** desde ese momento «obtener» se acepta como respuesta correcta y las notas de las pruebas ya hechas con *get* se recalculan

### CA3: Aviso de recálculo

- **Dado** un verbo que está en una ronda pasada
- **Cuando** cambio una de sus traducciones
- **Entonces** antes de guardar veo un aviso de que se recalcularán las notas de las pruebas ya hechas con este verbo y, si cancelo, el verbo no cambia

### CA4: Quitar la única traducción

- **Dado** un verbo con una sola traducción
- **Cuando** intento quitarla
- **Entonces** veo un mensaje que indica que hace falta al menos una traducción y el verbo no cambia

### CA5: Infinitivo de otro verbo

- **Dado** que el catálogo tiene los verbos *go* y *do*
- **Cuando** cambio el infinitivo de *do* por «GO»
- **Entonces** veo un mensaje que indica que ya existe un verbo con ese infinitivo y el verbo no cambia

### CA6: Cambiar la traducción principal

- **Dado** un verbo con las traducciones «coger» (la principal) y «agafar», que está en una ronda
- **Cuando** marco «agafar» como principal y guardo
- **Entonces** «agafar» pasa a ser la traducción que se muestra como respuesta correcta, no se me avisa de ningún recálculo y no cambia ninguna nota

### CA7: Verbo desactivado

- **Dado** un verbo desactivado
- **Cuando** corrijo una de sus formas
- **Entonces** el cambio se guarda y el verbo sigue desactivado

### CA8: Quitar la traducción principal

- **Dado** un verbo con las traducciones «coger» (la principal), «agafar» y «prendre», añadidas en ese orden
- **Cuando** quito «coger», no marco otra como principal y guardo
- **Entonces** «agafar» pasa a ser la traducción que se muestra como respuesta correcta

## Fuera de alcance

- Cómo se recalculan las notas de las pruebas ya hechas (E12-HU10).
- Cambiar la imagen (E12-HU04).
- Guardar el historial de los cambios del catálogo o deshacer un cambio.
- Avisar a los profesores o a los alumnos de que se ha modificado un verbo.

## Decisiones relacionadas

- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Si se modifica un verbo que ya está en rondas, ¿el cambio se aplica a todas? ¿Se recalculan las notas? | Responsable de producto | Se aplica a todas, también a las pasadas. Si cambian las formas o las traducciones, se recalculan las notas de las pruebas, que pueden subir o bajar (R5, R6). El recálculo se resuelve en E12-HU10. |
| ¿Qué pasa con una prueba que el alumno está haciendo mientras se modifica uno de sus verbos? | Responsable de producto | Se corrige al enviarla, con el catálogo vigente en ese momento (E07-HU03, RN2). |
| Si el administrador quita la traducción principal de un verbo que tiene otras, ¿cuál pasa a ser la principal? | Responsable de producto | La primera que se añadió de las que quedan (R10). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E02-HU05 a E12-HU05: la consulta y la edición del catálogo se aplazan a después de E09 ([ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |
| 2026-12-24 | Las traducciones no tienen orden: una es la principal, la que se muestra (R2, R7, CA6) | Enric Miralles (redacción asistida por IA) |
| 2026-12-24 | Duda resuelta: al quitar la traducción principal sin marcar otra, se toma la primera que se añadió de las que quedan (R10, CA8) | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | Referencias del recálculo actualizadas a E12-HU10 y recogida la respuesta de E07-HU03 sobre la prueba en curso | Enric Miralles (redacción asistida por IA) |
