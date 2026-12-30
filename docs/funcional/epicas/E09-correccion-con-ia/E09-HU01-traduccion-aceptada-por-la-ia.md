# E09-HU01 — Traducción aceptada por la IA

| Campo | Valor |
|---|---|
| Épica | [E09 — Corrección con IA](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Baja (prioridad 3 del plazo, condicional) |
| Perfil | Alumno |
| Validada por | — |

## Historia

**Como** alumno, **quiero** que una traducción válida que no está en el catálogo (un sinónimo o una traducción en otro
idioma) se dé por buena, **para** que no se me penalice por usar una palabra correcta distinta de las previstas.

## Descripción

El catálogo no puede recoger todos los sinónimos de cada verbo. La corrección determinista (E05: catálogo, errores
leves de escritura y acentos) se hace siempre primero y no depende de la IA. Solo si, con ella, la traducción queda
**incorrecta** (no es correcta ni parcialmente correcta por un error leve), un servicio de IA comprueba si es un
sinónimo o una traducción del verbo a otro idioma; si lo es, se da por correcta. Es el último paso de la corrección,
solo para la traducción, para limitar su coste
([ADR-N-0005](../../adr-negocio.md#adr-n-0005-corrección-por-pasos-con-la-ia-como-último-recurso)). Así solo se
consulta la IA por lo que la corrección con los datos existentes no ha podido resolver.

Es de prioridad 3 del plazo y condicional: si no cabe, la corrección de E05 funciona igual (esas traducciones valen 0).
La IA nunca cambia el resultado de una respuesta que ya es correcta o parcialmente correcta.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Solo se consulta la IA para la traducción, nunca para las formas en inglés. |
| R2 | Solo se consulta si la corrección de E05 ha dado la traducción por incorrecta: no es correcta (E05-HU03) ni un error leve de escritura o de acento (E05-HU05 y E05-HU06), y no está en blanco. Una traducción correcta o parcialmente correcta no se consulta. |
| R3 | La IA comprueba si la respuesta es un sinónimo de las traducciones del verbo o una traducción del verbo en cualquier idioma, salvo el inglés. |
| R4 | Si la IA la acepta, la traducción es correcta y vale 1 punto. Se muestra un aviso («Aceptada como sinónimo» o «Aceptada como traducción en otro idioma») y la traducción principal del catálogo. |
| R5 | Si la IA no la acepta, la traducción sigue siendo incorrecta y vale 0, como en E05-HU03. |
| R6 | Si el servicio de IA no responde a tiempo o no está disponible, la traducción se corrige como si no hubiera IA (vale 0) y no se muestra ningún aviso. |
| R7 | Se consulta la IA cada vez que hay que corregir, también cuando se vuelve a corregir una prueba porque el administrador ha modificado el verbo (E12-HU10 y E07). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | El orden de la corrección es: catálogo, errores leves y, por último, IA ([ADR-N-0005](../../adr-negocio.md#adr-n-0005-corrección-por-pasos-con-la-ia-como-último-recurso)). |
| RN2 | A la IA no se le envía ningún dato del alumno: solo el verbo y la respuesta. Los alumnos son menores de edad. |
| RN3 | Lo que acepta la IA no se añade al catálogo. |
| RN4 | Como no se recuerda lo que decidió la IA, la misma respuesta puede corregirse de forma distinta en dos momentos. Es un riesgo asumido. |
| RN5 | El criterio es el mismo en la práctica y en la prueba. |
| RN6 | La IA solo puede cambiar una traducción incorrecta a correcta. Todo lo que se corrige con datos existentes (catálogo, errores leves de escritura y acentos) es determinista: da siempre el mismo resultado y no depende de la IA. |

## Criterios de aceptación

### CA1: Sinónimo

- **Dado** el verbo *get*, con las traducciones «conseguir» y «aconseguir»
- **Cuando** respondo «obtener» y la IA lo acepta como sinónimo
- **Entonces** la traducción es correcta, vale 1 punto, se me avisa de que se ha aceptado como sinónimo y veo «conseguir» como traducción del catálogo

### CA2: Traducción en otro idioma

- **Dado** el verbo *eat*, con las traducciones «comer» y «menjar»
- **Cuando** respondo «manger» (en francés) y la IA lo acepta
- **Entonces** la traducción es correcta, vale 1 punto y se me avisa de que se ha aceptado como traducción en otro idioma

### CA3: La IA no la acepta

- **Dado** el verbo *eat*, con las traducciones «comer» y «menjar»
- **Cuando** respondo «correr»
- **Entonces** la traducción es incorrecta, vale 0 y veo «comer» como respuesta correcta

### CA4: Respuesta en inglés

- **Dado** el verbo *eat*
- **Cuando** respondo «eat» en la traducción
- **Entonces** la traducción es incorrecta y vale 0

### CA5: Antes, los errores leves

- **Dado** el verbo *get*, con la traducción «conseguir»
- **Cuando** respondo «conseguri»
- **Entonces** se corrige como un error leve de escritura (medio punto) sin consultar la IA

### CA6: Las formas no se consultan

- **Dado** que tengo que completar el pasado de *go*
- **Cuando** respondo «walked»
- **Entonces** la forma es incorrecta y vale 0, sin consultar la IA

### CA7: La IA no está disponible

- **Dado** que el servicio de IA no está disponible
- **Cuando** respondo «obtener» a la traducción de *get*
- **Entonces** la traducción es incorrecta, vale 0 y no veo ningún aviso sobre la IA

### CA8: En blanco

- **Dado** el verbo *get*
- **Cuando** dejo la traducción en blanco
- **Entonces** vale 0 y no se consulta la IA

## Fuera de alcance

- Usar la IA para corregir las formas en inglés.
- Recordar lo que decidió la IA para corregir igual la misma respuesta.
- Añadir al catálogo las traducciones aceptadas por la IA, o que el administrador las revise.
- Limitar el número de consultas a la IA o su coste por alumno.

## Decisiones relacionadas

- [ADR-N-0001: Traducción válida en cualquier idioma de la plataforma](../../adr-negocio.md#adr-n-0001-traducción-válida-en-cualquier-idioma-de-la-plataforma)
- [ADR-N-0005: Corrección por pasos con la IA como último recurso](../../adr-negocio.md#adr-n-0005-corrección-por-pasos-con-la-ia-como-último-recurso)
- [ADR-N-0019: Criterios de corrección: proporción de palabras, errores leves y corrección con IA](../../adr-negocio.md#adr-n-0019-criterios-de-corrección-proporción-de-palabras-errores-leves-y-corrección-con-ia)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿En qué idiomas se acepta la traducción? | Responsable de producto | En cualquiera (R3). Se excluye el inglés, porque es el idioma del verbo que se pregunta. |
| Si la IA no responde, ¿qué pasa? | Responsable de producto | Se corrige sin IA (vale 0), sin aviso (R6). |
| ¿Se recuerda lo que decidió la IA para la misma respuesta? | Responsable de producto | No: se consulta cada vez, también al volver a corregir (R7, RN4). |
| ¿La IA también interviene cuando una forma en inglés es incorrecta? | Responsable de producto | Pendiente de confirmar: se mantiene lo decidido hasta ahora, solo la traducción (R1). |
| ¿Cuánto tiempo se espera a la IA antes de corregir sin ella? | Responsable de producto | Se fija en el diseño; el alumno no debe notar una espera larga. |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Movida de E05 (era E05-HU07) a E09, la nueva épica de corrección con IA. La IA solo actúa cuando la corrección de E05 da la traducción por incorrecta (R2, RN6). Pendiente de revisar | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E12 (E12-HU05) por [ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-24 | Las traducciones no tienen orden: una es la principal, la que se muestra (R4) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Referencia corregida a E12-HU10 (R7) | Enric Miralles (redacción asistida por IA) |
