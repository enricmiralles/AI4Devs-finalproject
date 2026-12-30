# E04-HU01 — Crear una ronda

| Campo | Valor |
|---|---|
| Épica | [E04 — Rondas](epica.md) |
| Estado | Implementada |
| Prioridad | Alta |
| Perfil | Profesor |
| Validada por | Enric Miralles (2026-12-28) |

## Historia

**Como** profesor, **quiero** crear una ronda en uno de mis cursos, con su nombre, sus fechas, sus verbos y el máximo
de verbos de la prueba, **para** que mis alumnos sepan qué verbos tienen que estudiar y se evalúen con ellos.

## Descripción

La ronda es la unidad de estudio de un curso, normalmente una semana. El profesor le pone un nombre, indica entre qué
días está activa, elige sus verbos del catálogo y, si quiere, limita cuántos verbos tendrá cada prueba. La lista de
verbos es siempre completa: no se suma a la de las rondas anteriores, aunque normalmente las acumula (para partir de
una lista ya hecha, ver E04-HU02). Puede haber varias rondas activas a la vez.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El profesor crea una ronda en un curso suyo activo, indicando un nombre, una fecha de inicio, una fecha de fin y los verbos. |
| R2 | Opcionalmente indica el número máximo de verbos de la prueba. Si no lo indica, la prueba incluye todos los verbos de la ronda. |
| R3 | Para elegir los verbos, el profesor busca en el catálogo (solo los verbos activos) por el infinitivo, escribiéndolo entero o en parte, sin que importen las mayúsculas ni los acentos, y marca los que quiere. |
| R4 | La ronda debe tener al menos un verbo. |
| R5 | Si falta el nombre, una fecha o los verbos, o los datos no son válidos, se le indica qué hay que corregir y no se crea la ronda. |
| R6 | La ronda creada aparece en la lista de rondas del curso (E04-HU03). |
| R7 | No se avisa a los alumnos. |
| R8 | El nombre admite como máximo 100 caracteres. Se guarda sin los espacios del principio y del final, y uno formado solo por espacios cuenta como no indicado. |
| R9 | Los verbos marcados siguen marcados aunque el profesor cambie la búsqueda, y en todo momento ve cuántos y cuáles ha elegido. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | El nombre de la ronda no se repite entre las rondas del mismo curso, sin distinguir mayúsculas ni acentos. Dos cursos pueden tener rondas con el mismo nombre. |
| RN2 | Las fechas son días completos: la ronda está activa desde el primer instante de su fecha de inicio hasta el último de su fecha de fin, ambos incluidos. «Hoy» es el día en la zona horaria de la plataforma, que es la de España peninsular salvo que la instalación indique otra. |
| RN3 | La fecha de fin no puede ser anterior a la de inicio. Pueden ser el mismo día. |
| RN4 | Las rondas de un curso pueden solaparse en el tiempo. No hay duración mínima ni máxima. |
| RN5 | Se puede crear una ronda con fechas ya pasadas: se muestra como activa o como pasada según el día de hoy. |
| RN6 | El máximo de verbos de la prueba, si se indica, es un número entero de 1 o más. Puede ser mayor que el número de verbos de la ronda: entonces entran todos. |
| RN7 | No se pueden crear rondas en un curso finalizado (E13-HU08), ni en un curso de otro profesor. |
| RN8 | Solo se pueden añadir verbos activos del catálogo (E12-HU06). |

## Criterios de aceptación

### CA1: Crear una ronda

- **Dado** un curso mío activo
- **Cuando** creo una ronda con nombre, fechas y tres verbos del catálogo
- **Entonces** la ronda aparece en la lista de rondas del curso con esos datos

### CA2: Máximo opcional

- **Dado** que creo una ronda de diez verbos
- **Cuando** no indico el máximo de verbos de la prueba
- **Entonces** la ronda se crea y su prueba incluirá todos sus verbos

### CA3: Buscar verbos sin acentos

- **Dado** que estoy eligiendo los verbos de una ronda
- **Cuando** busco «sw» o «SW»
- **Entonces** veo los verbos activos cuyo infinitivo contiene ese texto, como *swim*, y puedo marcarlos

### CA4: Sin verbos

- **Dado** que estoy creando una ronda
- **Cuando** intento guardarla sin ningún verbo
- **Entonces** se me indica que hace falta al menos uno y no se crea

### CA5: Fechas incoherentes

- **Dado** que estoy creando una ronda
- **Cuando** indico una fecha de fin anterior a la de inicio
- **Entonces** se me indica el error y no se crea

### CA6: Nombre repetido

- **Dado** un curso mío con una ronda llamada «Semana 1»
- **Cuando** creo otra ronda en ese curso llamada «semana 1»
- **Entonces** se me indica que ese nombre ya existe en el curso y no se crea

### CA7: Mismo nombre en otro curso

- **Dado** una ronda «Semana 1» en un curso mío
- **Cuando** creo una ronda «Semana 1» en otro curso mío
- **Entonces** se crea sin problema

### CA8: Máximo no válido

- **Dado** que estoy creando una ronda
- **Cuando** indico 0 o un número con decimales como máximo de verbos de la prueba
- **Entonces** se me indica el error y no se crea

### CA9: Rondas solapadas

- **Dado** una ronda activa en mi curso
- **Cuando** creo otra que coincide en parte con sus fechas
- **Entonces** se crea, y las dos están activas a la vez

### CA10: Curso finalizado

- **Dado** un curso mío finalizado
- **Cuando** busco crear una ronda en ella
- **Entonces** no puedo

### CA11: Nombre demasiado largo o en blanco

- **Dado** que estoy creando una ronda
- **Cuando** indico un nombre de más de 100 caracteres o formado solo por espacios
- **Entonces** se me indica el error y no se crea

### CA12: Los marcados se conservan al buscar

- **Dado** que he marcado *swim* y después busco otro verbo
- **Cuando** marco el segundo
- **Entonces** los dos siguen elegidos y veo que son dos y cuáles son

### CA13: Curso de otro profesor

- **Dado** un curso de otro profesor
- **Cuando** intento crear una ronda en él, también conociendo su dirección
- **Entonces** la ronda no se crea y se me responde igual que si el curso no existiera

## Fuera de alcance

- Partir de los verbos de otra ronda (E04-HU02).
- Cambiar una ronda después de crearla (E04-HU04, E04-HU05).
- Cómo se eligen los verbos de la prueba cuando hay más que el máximo (E07).

## Decisiones relacionadas

- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)
- [ADR-N-0016: Los acentos en las búsquedas y en la corrección](../../adr-negocio.md#adr-n-0016-los-acentos-en-las-búsquedas-y-en-la-corrección)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Cómo se identifica una ronda y cómo se definen sus fechas? | Responsable de producto | Con un nombre libre, único en el curso, y fechas de día completo, inicio y fin incluidos (RN1, RN2). |
| ¿Qué restricciones tienen las fechas? | Responsable de producto | El fin no es anterior al inicio; se pueden solapar y no hay límite de duración (RN3, RN4). |
| ¿Se puede crear una ronda sin verbos? | Responsable de producto | No: siempre al menos uno (R4). |
| ¿Es obligatorio el máximo de verbos de la prueba? | Responsable de producto | No: si no se indica, entran todos los verbos de la ronda (R2). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E12 (E12-HU06) por [ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E13 (E13-HU08) por [ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-28 | Nombre de 100 caracteres como máximo, búsqueda por el infinitivo, verbos marcados que se conservan y zona horaria (R3, R8, R9, RN2, CA3, CA11, CA12), tras revisar los casos límite con el responsable de producto | Enric Miralles (redacción asistida por IA) |
| 2026-12-28 | Validada por el responsable de producto | Enric Miralles (redacción asistida por IA) |
| 2026-12-28 | Implementada. La comprobación por el responsable de producto queda por terminar | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Añadido el control de acceso a cursos ajenos (CA13), a petición del responsable de producto, sin cambiar lo implementado | Enric Miralles (redacción asistida por IA) |
