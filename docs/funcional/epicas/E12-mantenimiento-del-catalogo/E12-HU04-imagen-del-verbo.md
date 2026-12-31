# E12-HU04 — Imagen del verbo

| Campo | Valor |
|---|---|
| Épica | [E12 — Mantenimiento del catálogo](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Media |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** añadir, cambiar o quitar la imagen de un verbo **para** que la tarjeta del verbo
ayude a los alumnos a recordarlo.

## Descripción

Cada verbo puede tener una imagen de uso libre que el alumno ve en su tarjeta y en la práctica (E06), nunca en la prueba (E07-HU02). La imagen es opcional: el catálogo
llega precargado con las imágenes de algunos verbos (E02-HU09) y el administrador añade las que faltan o las cambia; un verbo sin imagen se puede usar en las
rondas igualmente. Para localizar los verbos que todavía no tienen imagen, el catálogo tiene un filtro (E12-HU01).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El administrador puede añadir una imagen a un verbo al darlo de alta o después. |
| R2 | El administrador puede cambiar la imagen de un verbo por otra o quitarla. |
| R3 | Antes de guardar, el administrador ve cómo queda la imagen. |
| R4 | Se admiten los formatos de imagen habituales (fotografías y dibujos) hasta un tamaño máximo que se indica al administrador. |
| R5 | La imagen se ve bien en el móvil, la tableta y el ordenador. |
| R6 | Si el fichero no es una imagen admitida o supera el tamaño máximo, se muestra un mensaje que lo indica y el verbo conserva la imagen que tenía, o sigue sin imagen. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | La imagen es opcional. Un verbo sin imagen se puede incluir en las rondas, practicar y entrar en la prueba ([ADR-N-0014](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)). |
| RN2 | Cada verbo tiene como máximo una imagen. |
| RN3 | El administrador es responsable de que la imagen sea de uso libre. La plataforma no guarda su autor ni su fuente. |
| RN4 | Cambiar o quitar la imagen se ve desde ese momento en todas las rondas que incluyen el verbo y no cambia ninguna nota. |
| RN5 | Solo el administrador gestiona las imágenes. |

## Criterios de aceptación

### CA1: Añadir una imagen

- **Dado** un verbo sin imagen
- **Cuando** le añado una imagen y guardo
- **Entonces** su ficha muestra la imagen y el verbo deja de aparecer entre los verbos sin imagen

### CA2: Vista previa

- **Dado** que estoy añadiendo una imagen a un verbo
- **Cuando** elijo la imagen
- **Entonces** veo cómo queda antes de guardarla

### CA3: Cambiar la imagen

- **Dado** un verbo con una imagen
- **Cuando** la cambio por otra y guardo
- **Entonces** su ficha muestra la imagen nueva

### CA4: Quitar la imagen

- **Dado** un verbo con una imagen
- **Cuando** la quito y guardo
- **Entonces** el verbo queda sin imagen y aparece entre los verbos sin imagen

### CA5: Fichero que no es una imagen

- **Dado** un verbo con una imagen
- **Cuando** intento poner en su lugar un fichero que no es una imagen admitida
- **Entonces** veo un mensaje que lo indica y el verbo conserva la imagen que tenía

### CA6: Imagen demasiado grande

- **Dado** un verbo sin imagen
- **Cuando** intento añadirle una imagen que supera el tamaño máximo
- **Entonces** veo un mensaje que indica el tamaño máximo y el verbo sigue sin imagen

### CA7: En el móvil

- **Dado** un verbo con imagen
- **Cuando** abro su ficha en el móvil
- **Entonces** la imagen se ve entera y sin deformar

## Fuera de alcance

- Guardar el autor, la fuente o la licencia de la imagen.
- Buscar imágenes desde la plataforma o editarlas (recortar, girar...).
- Varias imágenes por verbo.
- Cómo se muestra la tarjeta de un verbo sin imagen al alumno (E06).

## Decisiones relacionadas

- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿La imagen es obligatoria? | Responsable de producto | No: es opcional y un verbo sin imagen se puede usar en las rondas (RN1). |
| ¿Se guarda la autoría o la fuente de la imagen? | Responsable de producto | No: el administrador es responsable de que sea de uso libre (RN3). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E02-HU04 a E12-HU04: la consulta y la edición del catálogo se aplazan a después de E09 ([ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | El catálogo precargado trae las imágenes de algunos verbos (E02-HU09, [ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)): Descripción | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | Precisado dónde se ve la imagen: en las tarjetas y en la práctica, nunca en la prueba (E07-HU02) | Enric Miralles (redacción asistida por IA) |
