# E12-HU01 — Consultar el catálogo

| Campo | Valor |
|---|---|
| Épica | [E12 — Mantenimiento del catálogo](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Alta |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** ver y buscar los verbos del catálogo **para** revisarlo y saber qué me falta
completar antes de que los profesores preparen sus rondas.

## Descripción

El catálogo es único para toda la plataforma y lo mantiene el administrador. Esta historia le da la vista de conjunto
desde la que trabaja el resto de historias de la épica: dar de alta (E12-HU02), modificar (E12-HU05), desactivar
(E12-HU06) y borrar (E12-HU07) verbos. Como el catálogo precargado no trae imagen de todos los verbos (E02-HU09), el administrador
necesita localizar con facilidad los verbos que todavía no tienen imagen. El profesor consulta el catálogo con su
propia vista, de solo lectura (E12-HU08).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El listado muestra de cada verbo su infinitivo, su pasado simple, su participio, su traducción principal, si tiene imagen y su situación (activo o desactivado). |
| R2 | Los verbos se ordenan alfabéticamente por el infinitivo. |
| R3 | El listado se puede buscar por un texto que se busca en las tres formas y en todas las traducciones del verbo, no solo en la principal. |
| R4 | El listado se puede filtrar por situación: «Activos» (la opción inicial), «Desactivados» y «Todos». |
| R5 | El listado se puede filtrar para ver solo los verbos que no tienen imagen. |
| R6 | El listado indica cuántos verbos se muestran con los filtros aplicados. |
| R7 | Al abrir un verbo se ve su ficha: las tres formas, todas sus traducciones (la principal, señalada como la que se muestra como respuesta correcta) y su imagen, si la tiene. |
| R8 | Si ningún verbo cumple los filtros, o el catálogo está vacío, se muestra un mensaje que lo indica en lugar de un listado vacío. |
| R9 | El listado y la ficha se pueden usar en el móvil, la tableta y el ordenador, en castellano y en catalán. |
| R10 | La precarga del catálogo (E02-HU09) solo se hace al poner en marcha una instalación nueva. Después no añade, cambia ni recupera ningún verbo: los cambios del administrador se conservan y los verbos que haya borrado no vuelven. *Procede de E02-HU09 (R5).* |
| R11 | Los verbos precargados se consultan, modifican, desactivan y borran como cualquier otro (E12-HU01, E12-HU05 a E12-HU07). *Procede de E02-HU09 (R6).* |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Solo el administrador ve el catálogo completo, con los verbos desactivados. El profesor tiene su propia consulta, que solo muestra los activos (E12-HU08). Quien no es administrador ni profesor no accede al catálogo. |
| RN2 | La búsqueda por texto no distingue mayúsculas de minúsculas ni palabras con o sin acento (buscar «reir» encuentra «reír», y al revés), y encuentra el verbo aunque el texto sea solo una parte de una forma o de una traducción. |
| RN3 | Los textos del catálogo (formas y traducciones) son los mismos sea cual sea el idioma en que se usa la plataforma: solo cambian los textos de la propia plataforma. |

## Criterios de aceptación

### CA1: Listado

- **Dado** que soy administrador y el catálogo tiene verbos
- **Cuando** abro el catálogo
- **Entonces** veo los verbos activos ordenados por el infinitivo, con sus tres formas, su traducción principal, si tienen imagen y su situación

### CA2: Buscar por una forma

- **Dado** el verbo *go – went – gone*
- **Cuando** busco «went»
- **Entonces** el verbo *go* aparece en el listado

### CA3: Buscar por una traducción que no es la principal

- **Dado** un verbo con las traducciones «coger» (la principal) y «agafar»
- **Cuando** busco «Agafar»
- **Entonces** el verbo aparece en el listado

### CA4: Ver los desactivados

- **Dado** que hay verbos activos y desactivados
- **Cuando** filtro por «Desactivados»
- **Entonces** solo veo los verbos desactivados, y con «Todos» veo los dos

### CA5: Verbos sin imagen

- **Dado** que hay verbos con imagen y sin ella
- **Cuando** filtro por los que no tienen imagen
- **Entonces** solo veo los verbos sin imagen y el número de verbos que se muestran

### CA6: Sin resultados

- **Dado** que estoy en el catálogo
- **Cuando** busco un texto que no está en ningún verbo
- **Entonces** veo un mensaje que indica que ningún verbo coincide con la búsqueda

### CA7: Ficha del verbo

- **Dado** un verbo con varias traducciones y una imagen
- **Cuando** abro su ficha
- **Entonces** veo sus tres formas, todas sus traducciones, con la principal señalada, y su imagen

### CA8: Sin acceso

- **Dado** que entro con una cuenta que no es de administrador ni de profesor
- **Cuando** intento abrir el catálogo
- **Entonces** no puedo verlo

### CA9: Buscar sin acentos

- **Dado** un verbo con la traducción «reír»
- **Cuando** busco «reir»
- **Entonces** el verbo aparece en el listado

### CA10: Los cambios se conservan

*Procede de E02-HU09 (CA4).*

- **Dado** que el administrador ha modificado un verbo precargado y ha desactivado otro
- **Cuando** la plataforma se vuelve a poner en marcha (p. ej. tras una actualización)
- **Entonces** los dos verbos siguen como los dejó el administrador

### CA11: Un verbo borrado no vuelve

*Procede de E02-HU09 (CA5).*

- **Dado** que el administrador ha borrado un verbo precargado
- **Cuando** la plataforma se vuelve a poner en marcha
- **Entonces** el verbo borrado no vuelve al catálogo

### CA12: Verbos precargados sin imagen

*Procede de E02-HU09 (CA3).*

- **Dado** que el administrador todavía no ha añadido ni quitado ninguna imagen
- **Cuando** filtra los verbos sin imagen
- **Entonces** aparecen los verbos precargados que no traían imagen

## Fuera de alcance

- La consulta del profesor, de solo lectura (E12-HU08).
- Dar de alta, modificar, desactivar o borrar verbos (E12-HU02 a E12-HU07).
- Exportar o imprimir el catálogo.

## Decisiones relacionadas

- [ADR-N-0001: Traducción válida en cualquier idioma de la plataforma](../../adr-negocio.md#adr-n-0001-traducción-válida-en-cualquier-idioma-de-la-plataforma)
- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)
- [ADR-N-0016: Los acentos en las búsquedas y en la corrección](../../adr-negocio.md#adr-n-0016-los-acentos-en-las-búsquedas-y-en-la-corrección)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿La búsqueda ignora los acentos (buscar «reir» y encontrar «reír»)? Es la misma duda que en la búsqueda de cuentas (E01-HU14). | Responsable de producto | Sí: las búsquedas no distinguen las palabras con o sin acento (RN2). La corrección, en cambio, sí las distingue (E05). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Duda resuelta: la búsqueda no distingue las palabras con o sin acento (RN2, CA9) | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E02-HU01 a E12-HU01: la consulta y la edición del catálogo se aplazan a después de E09 ([ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)). Recibe de E02-HU09 R5, R6, CA3, CA4 y CA5 (R10, R11, CA10 a CA12). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | El catálogo precargado trae las imágenes de algunos verbos (E02-HU09, [ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)): Descripción y CA12 | Enric Miralles (redacción asistida por IA) |
| 2026-12-24 | Las traducciones no tienen orden: una es la principal, la que se muestra (R1, R3, R7, CA1, CA3 y ficha del verbo) | Enric Miralles (redacción asistida por IA) |
