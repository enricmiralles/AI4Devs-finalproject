# E12-HU08 — Consultar el catálogo como profesor

| Campo | Valor |
|---|---|
| Épica | [E12 — Mantenimiento del catálogo](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Media |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** consultar los verbos del catálogo **para** conocer los verbos disponibles y cómo los verán
mis alumnos antes de preparar las rondas de mis cursos.

## Descripción

Los profesores usan el catálogo, pero no lo modifican. Esta consulta es de solo lectura y muestra únicamente los
verbos que el profesor puede incluir en sus rondas, es decir, los activos. Elegir los verbos de una ronda es parte de la
preparación de la ronda (E04).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El profesor ve el listado de los verbos activos del catálogo con la misma información, el mismo orden y la misma búsqueda que el administrador (E12-HU01, R1 a R3 y RN2: sin distinguir mayúsculas ni acentos), sin la situación. |
| R2 | El profesor puede abrir la ficha de un verbo: sus tres formas, sus traducciones (la principal, señalada) y su imagen, si la tiene. |
| R3 | El profesor no ve los verbos desactivados ni el filtro por situación. |
| R4 | El profesor no puede dar de alta, modificar, desactivar ni borrar verbos, ni cambiar su imagen: no se le ofrece ninguna de esas acciones. |
| R5 | La consulta se puede usar en el móvil, la tableta y el ordenador, en castellano y en catalán. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Pueden hacer esta consulta las cuentas con el perfil de profesor. El administrador consulta el catálogo completo (E12-HU01). |
| RN2 | Un alumno (una cuenta sin el perfil de profesor) no puede consultar el catálogo: ve los verbos de sus rondas (E06, E08). |

## Criterios de aceptación

### CA1: Verbos activos

- **Dado** que soy profesor y el catálogo tiene verbos activos y desactivados
- **Cuando** consulto el catálogo
- **Entonces** solo veo los verbos activos, ordenados por el infinitivo

### CA2: Buscar

- **Dado** que soy profesor y el catálogo tiene el verbo *go – went – gone*
- **Cuando** busco «gone»
- **Entonces** el verbo *go* aparece en el listado

### CA3: Ficha del verbo

- **Dado** que soy profesor
- **Cuando** abro la ficha de un verbo
- **Entonces** veo sus tres formas, sus traducciones con la principal señalada y su imagen, si la tiene

### CA4: Solo lectura

- **Dado** que soy profesor y estoy consultando el catálogo
- **Cuando** busco las acciones sobre un verbo
- **Entonces** no puedo darlo de alta, modificarlo, desactivarlo, borrarlo ni cambiar su imagen

### CA5: Alumno sin acceso

- **Dado** que entro con una cuenta sin el perfil de profesor ni de administrador
- **Cuando** intento consultar el catálogo
- **Entonces** no puedo verlo

## Fuera de alcance

- Elegir los verbos de una ronda (E04).
- Que el profesor proponga cambios o verbos nuevos al administrador.
- Que el profesor vea los verbos desactivados.

## Decisiones relacionadas

- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)
- [ADR-N-0016: Los acentos en las búsquedas y en la corrección](../../adr-negocio.md#adr-n-0016-los-acentos-en-las-búsquedas-y-en-la-corrección)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿El profesor puede consultar el catálogo además de usarlo al preparar las rondas? | Responsable de producto | Sí, en solo lectura (R4). |
| ¿Qué verbos ve el profesor? | Responsable de producto | Solo los activos (R1, R3). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | La búsqueda no distingue las palabras con o sin acento, como en E02-HU01 (R1) | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E02-HU08 a E12-HU08: la consulta y la edición del catálogo se aplazan a después de E09 ([ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |
| 2026-12-24 | Las traducciones no tienen orden: una es la principal, la que se muestra (R2 y ficha del verbo) | Enric Miralles (redacción asistida por IA) |
