# E02-HU09 — Catálogo inicial precargado

| Campo | Valor |
|---|---|
| Épica | [E02 — Catálogo de verbos](epica.md) |
| Estado | Implementada |
| Prioridad | Alta |
| Perfil | Profesor |
| Validada por | Enric Miralles (2026-12-24) |

## Historia

**Como** profesor, **quiero** que la plataforma traiga ya el listado de verbos irregulares con sus formas, sus
traducciones y sus imágenes **para** preparar las rondas de mis cursos desde el primer día.

## Descripción

El listado de verbos irregulares que se estudia en ESO tiene más de un centenar de verbos. Darlos de alta a mano antes
de la primera ronda sería lento y fácil de equivocar, así que la plataforma los trae ya cargados
([ADR-N-0014](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)), con las imágenes de
los verbos que la tienen, que trae la propia versión de la plataforma.

En una primera fase el catálogo es fijo: no se puede consultar ni modificar desde la plataforma, y lo usan las rondas
(E04), la corrección (E05), la práctica (E06), la prueba (E07) y el seguimiento (E08). La consulta y la edición del
catálogo llegan con E12, después de E09
([ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)).
Por eso esta historia se comprueba a través de esas épicas: eligiendo los verbos de una ronda y viéndolos en la
práctica.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Una instalación nueva tiene el catálogo cargado con el listado de verbos irregulares, sin que nadie haga nada. |
| R2 | Cada verbo precargado tiene sus tres formas, con las dos palabras obligatorias y las dos alternativas ya indicadas, y sus traducciones en castellano y en catalán. |
| R3 | La propia versión de la plataforma trae las imágenes del catálogo, cada una asociada a su verbo. La imagen es opcional: algunos verbos pueden venir sin imagen y se usan igualmente en las rondas, la práctica y la prueba. |
| R4 | Todos los verbos precargados están activos. |
| R5 | *Movido a [E12-HU01](../E12-mantenimiento-del-catalogo/E12-HU01-consultar-el-catalogo.md) (R10): que la precarga no sobrescriba los cambios del administrador solo tiene sentido cuando el administrador puede cambiar el catálogo.* |
| R6 | *Movido a [E12-HU01](../E12-mantenimiento-del-catalogo/E12-HU01-consultar-el-catalogo.md) (R11): los verbos precargados se gestionan como cualquier otro.* |
| R7 | En cada verbo precargado, la traducción principal es la primera del listado aportado (normalmente la catalana), que es la que se muestra como respuesta correcta. El orden de las demás no importa. Cambiar la principal lo podrá hacer el administrador con E12 (E12-HU05, R2). |
| R8 | Hasta E12, el catálogo no se puede cambiar desde la plataforma. Para corregir un verbo precargado (una errata, una traducción que falta o su imagen), el cambio lo hace el equipo de desarrollo y llega con una nueva versión de la plataforma; a partir de entonces, el verbo se ve corregido en todas las rondas que lo incluyen. Solo se prevén cambios menores. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Los verbos precargados cumplen las mismas reglas que un verbo dado de alta por el administrador con E12 (E12-HU02 y E12-HU03): infinitivo único, al menos una traducción, sin traducciones repetidas y como máximo dos palabras por forma (dos obligatorias o dos alternativas). |
| RN2 | El listado que se precarga y sus imágenes los aporta y los revisa el responsable de producto antes de implementar esta historia. Las imágenes son de uso libre. |
| RN3 | No se indica el idioma de las traducciones ([ADR-N-0001](../../adr-negocio.md#adr-n-0001-traducción-válida-en-cualquier-idioma-de-la-plataforma)): la principal de cada verbo (en la precarga, la primera del listado; R7) es la que se muestra como respuesta correcta en los dos idiomas de la plataforma. |
| RN4 | Una corrección de un verbo con una nueva versión (R8) no vuelve a corregir las pruebas ya hechas: su nota no cambia. Si hiciera falta un cambio más importante, el equipo de desarrollo decide qué hacer con las pruebas ya registradas (borrarlas o volver a corregirlas). Volver a corregir las pruebas al modificar un verbo llega con E12 (E12-HU10). |
| RN5 | Un verbo tiene una sola traducción principal. Si no hubiera ninguna marcada, se toma como principal la primera que se añadió; si por error hubiera más de una, la primera que se añadió de las marcadas. |

## Criterios de aceptación

### CA1: Instalación nueva

- **Dado** una instalación nueva de la plataforma
- **Cuando** un profesor elige los verbos de una ronda (E04-HU01)
- **Entonces** puede elegir entre el listado de verbos irregulares, todos activos

### CA2: Formas especiales ya indicadas

- **Dado** una instalación nueva y una ronda con *be* y *learn*
- **Cuando** un alumno ve sus tarjetas en la práctica (E06-HU01)
- **Entonces** el pasado de *be* aparece como *was / were* (las dos) y el de *learn*, como *learnt / learned* (cualquiera)

### CA3: Sin imágenes

*Movido a [E12-HU01](../E12-mantenimiento-del-catalogo/E12-HU01-consultar-el-catalogo.md) (CA12): se comprueba con el
filtro de verbos sin imagen del catálogo.* En la primera fase, las imágenes precargadas se comprueban con CA9.

### CA4: Los cambios se conservan

*Movido a [E12-HU01](../E12-mantenimiento-del-catalogo/E12-HU01-consultar-el-catalogo.md) (CA10).*

### CA5: Un verbo borrado no vuelve

*Movido a [E12-HU01](../E12-mantenimiento-del-catalogo/E12-HU01-consultar-el-catalogo.md) (CA11).*

### CA6: Traducción principal de la precarga

- **Dado** una instalación nueva y una ronda con *swim*
- **Cuando** un alumno ve su tarjeta en la práctica
- **Entonces** «nadar», la primera del listado, aparece como su traducción, la principal, que es la que se muestra como respuesta correcta

### CA7: Corrección de un verbo con una nueva versión

- **Dado** que un verbo precargado tiene una errata y está en una ronda
- **Cuando** se pone en marcha una nueva versión de la plataforma que la corrige
- **Entonces** la ronda muestra el verbo corregido

### CA8: Las pruebas ya hechas no se vuelven a corregir

- **Dado** una prueba hecha con un verbo que tenía una errata
- **Cuando** se pone en marcha una nueva versión de la plataforma que la corrige
- **Entonces** la nota de esa prueba no cambia

### CA9: Imágenes precargadas

- **Dado** una instalación nueva y una ronda con un verbo que trae imagen y otro que no
- **Cuando** un alumno ve sus tarjetas en la práctica (E06-HU01)
- **Entonces** el primero muestra su imagen y el segundo se muestra sin imagen

### CA10: Verbo sin traducción principal marcada

- **Dado** un verbo con las traducciones «coger» y «agafar», añadidas en ese orden, sin ninguna marcada como principal
- **Cuando** se muestra su traducción
- **Entonces** se muestra «coger»

### CA11: Verbo con más de una traducción principal por error

- **Dado** un verbo con las traducciones «coger», «agafar» y «prendre», añadidas en ese orden, con las dos últimas marcadas por
  error como principales
- **Cuando** se muestra su traducción
- **Entonces** se muestra «agafar»

## Fuera de alcance

- Consultar el catálogo, dar de alta, modificar, desactivar o borrar verbos y gestionar sus imágenes (E12).
- Añadir, cambiar o quitar imágenes desde la plataforma (E12-HU04).
- Importar verbos desde un fichero o volver a cargar el listado en una instalación que ya está en uso.

## Decisiones relacionadas

- [ADR-N-0001: Traducción válida en cualquier idioma de la plataforma](../../adr-negocio.md#adr-n-0001-traducción-válida-en-cualquier-idioma-de-la-plataforma)
- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)
- [ADR-N-0025: El mantenimiento del catálogo se aplaza: primera fase con un catálogo fijo precargado](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Cómo se carga el catálogo inicial? | Responsable de producto | Viene precargado en la plataforma, con formas y traducciones en castellano y catalán (R1, R2). Las imágenes de los verbos que la tienen también vienen precargadas (R3; antes se había decidido sin imágenes). |
| ¿Qué listado de verbos se precarga (el listado en papel que usa el centro u otro)? | Responsable de producto | El de la hoja de cálculo aportada por el responsable de producto: 127 verbos. De los dos con infinitivo *lie* solo se carga «mentir», porque el infinitivo no se repite (RN1). Las traducciones separadas por comas son traducciones distintas. |
| ¿Qué traducción va primera en cada verbo, que es la que se muestra como respuesta correcta en los dos idiomas? Propuesta: la castellana. | Responsable de producto | La primera del listado aportado, aunque sea la catalana; el administrador puede cambiar cuál es la principal con E12 (R7). |
| Cuando una nueva versión corrige un verbo antes de E12 (R8), ¿se vuelven a corregir las pruebas ya hechas con él, como hará E12-HU10? | Responsable de producto | No: solo se prevén cambios menores y las pruebas ya hechas no se vuelven a corregir; un cambio más importante lo gestiona el equipo de desarrollo, que decide si borra o vuelve a corregir las pruebas afectadas (R8, RN4, CA8). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Duda resuelta: en la precarga la traducción castellana va primera y el administrador puede cambiar el orden (R7, RN3, CA6) | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Primera fase con un catálogo fijo ([ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)): la historia pasa a ser del profesor, se comprueba con las rondas y la práctica (CA1, CA2, CA6), el catálogo solo cambia con una nueva versión (R8, CA7) y R5, R6, CA3, CA4 y CA5 se mueven a E12-HU01 | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Duda resuelta: una corrección con una nueva versión antes de E12 no vuelve a corregir las pruebas ya hechas; solo se prevén cambios menores y uno más importante lo gestiona el equipo de desarrollo (R8, RN4, CA8) | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Las imágenes se precargan con la propia versión, asociadas a sus verbos, y siguen siendo opcionales ([ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)): Historia, Descripción, R3, R8, RN2, CA3, CA9 y Fuera de alcance | Enric Miralles (redacción asistida por IA) |
| 2026-12-24 | Validada | Enric Miralles |
| 2026-12-24 | Las traducciones no tienen orden: una es la principal, la que se muestra como respuesta correcta; en la precarga, la castellana (R7, RN3, CA6). Cambio decidido por el responsable de producto; la historia sigue Validada | Enric Miralles (redacción asistida por IA) |
| 2026-12-24 | Qué traducción se toma como principal si no hay ninguna marcada o si hay más de una por error (RN5, CA10, CA11). Cambio decidido por el responsable de producto; la historia sigue Validada | Enric Miralles (redacción asistida por IA) |
| 2026-12-24 | Listado aportado y cargado (127 verbos, sin «lie, lay, lain»); la traducción principal es la primera del listado, no necesariamente la castellana (R7, RN3, CA6). Cambio decidido por el responsable de producto; la historia sigue Validada | Enric Miralles (redacción asistida por IA) |
| 2026-12-24 | Las imágenes las busca la IA a petición del responsable de producto, en dominio público (123 de 127 verbos), para que él las revise (RN2) | Enric Miralles (redacción asistida por IA) |
| 2026-12-24 | Implementada: validada la implementación por el responsable de producto | Enric Miralles |
