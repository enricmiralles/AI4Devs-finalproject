# E02-HU09 — Catálogo inicial precargado

| Campo | Valor |
|---|---|
| Épica | [E02 — Catálogo de verbos](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** que una instalación nueva traiga ya el listado de verbos irregulares con sus formas
y sus traducciones **para** no tener que darlos de alta uno a uno antes de la primera ronda.

## Descripción

El listado de verbos irregulares que se estudia en ESO tiene más de un centenar de verbos. Darlos de alta a mano antes
de la primera ronda sería lento y fácil de equivocar, así que la plataforma los trae ya cargados
([ADR-N-0014](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)). El catálogo
precargado no trae imágenes: el administrador las añade después (E02-HU04), localizándolas con el filtro de verbos sin
imagen (E02-HU01). A partir de ahí, los verbos precargados se gestionan como cualquier otro.

Depende de E02-HU02 y E02-HU03, porque los verbos precargados cumplen sus reglas.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Una instalación nueva tiene el catálogo cargado con el listado de verbos irregulares, sin que el administrador haga nada. |
| R2 | Cada verbo precargado tiene sus tres formas, con las dos palabras obligatorias y las dos alternativas ya indicadas (E02-HU03), y sus traducciones en castellano y en catalán. |
| R3 | Los verbos precargados no tienen imagen. |
| R4 | Todos los verbos precargados están activos. |
| R5 | La precarga solo se hace al poner en marcha una instalación nueva. Después no añade, cambia ni recupera ningún verbo: los cambios del administrador se conservan y los verbos que haya borrado no vuelven. |
| R6 | Los verbos precargados se consultan, modifican, desactivan y borran como cualquier otro (E02-HU01, E02-HU05 a E02-HU07). |
| R7 | En cada verbo precargado, la primera traducción es la castellana, que es la que se muestra como respuesta correcta. El administrador puede cambiar el orden después, como en cualquier verbo (E02-HU05). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Los verbos precargados cumplen las mismas reglas que un verbo dado de alta por el administrador (E02-HU02 y E02-HU03): infinitivo único, al menos una traducción, sin traducciones repetidas y como máximo dos palabras por forma. |
| RN2 | El listado que se precarga lo aporta y lo revisa el responsable de producto antes de implementar esta historia. |
| RN3 | No se indica el idioma de las traducciones ([ADR-N-0001](../../adr-negocio.md#adr-n-0001-traducción-válida-en-cualquier-idioma-de-la-plataforma)): la primera de cada verbo (la castellana, en la precarga; R7) es la que se muestra como respuesta correcta en los dos idiomas de la plataforma. |

## Criterios de aceptación

### CA1: Instalación nueva

- **Dado** una instalación nueva de la plataforma
- **Cuando** el administrador abre el catálogo por primera vez
- **Entonces** ve el listado de verbos irregulares, todos activos, con sus tres formas y sus traducciones en castellano y en catalán

### CA2: Formas especiales ya indicadas

- **Dado** una instalación nueva
- **Cuando** el administrador abre las fichas de *be* y de *learn*
- **Entonces** el pasado de *be* aparece como *was / were* (las dos) y el de *learn*, como *learnt / learned* (cualquiera)

### CA3: Sin imágenes

- **Dado** una instalación nueva
- **Cuando** el administrador filtra los verbos sin imagen
- **Entonces** aparecen todos los verbos precargados

### CA4: Los cambios se conservan

- **Dado** que el administrador ha modificado un verbo precargado y ha desactivado otro
- **Cuando** la plataforma se vuelve a poner en marcha (p. ej. tras una actualización)
- **Entonces** los dos verbos siguen como los dejó el administrador

### CA5: Un verbo borrado no vuelve

- **Dado** que el administrador ha borrado un verbo precargado
- **Cuando** la plataforma se vuelve a poner en marcha
- **Entonces** el verbo borrado no vuelve al catálogo

### CA6: Traducción castellana primero

- **Dado** una instalación nueva
- **Cuando** el administrador abre la ficha de *swim*
- **Entonces** «nadar» aparece como primera traducción, la que se muestra como respuesta correcta, y el administrador puede poner «nedar» en primer lugar

## Fuera de alcance

- Imágenes en el catálogo precargado (las añade el administrador, E02-HU04).
- Importar verbos desde un fichero o volver a cargar el listado en una instalación que ya está en uso.
- Actualizar el catálogo de una instalación en uso cuando cambie el listado precargado.

## Decisiones relacionadas

- [ADR-N-0001: Traducción válida en cualquier idioma de la plataforma](../../adr-negocio.md#adr-n-0001-traducción-válida-en-cualquier-idioma-de-la-plataforma)
- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Cómo se carga el catálogo inicial? | Responsable de producto | Viene precargado en la plataforma, con formas y traducciones en castellano y catalán, sin imágenes (R1 a R3). |
| ¿Qué listado de verbos se precarga (el listado en papel que usa el centro u otro)? | Responsable de producto | |
| ¿Qué traducción va primera en cada verbo, que es la que se muestra como respuesta correcta en los dos idiomas? Propuesta: la castellana. | Responsable de producto | La castellana va primera en la precarga; el administrador puede cambiar el orden (R7). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Duda resuelta: en la precarga la traducción castellana va primera y el administrador puede cambiar el orden (R7, RN3, CA6) | Enric Miralles (redacción asistida por IA) |
