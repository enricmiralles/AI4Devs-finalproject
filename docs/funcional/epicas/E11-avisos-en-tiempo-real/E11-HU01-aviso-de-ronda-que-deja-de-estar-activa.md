# E11-HU01 — Aviso de ronda que deja de estar activa

| Campo | Valor |
|---|---|
| Épica | [E11 — Avisos en tiempo real](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Baja (fuera del MVP) |
| Perfil | Alumno |
| Validada por | — |

## Historia

**Como** alumno, **quiero** que se me avise al momento si la ronda en la que estoy haciendo una prueba deja de estar
activa **para** no seguir respondiendo una prueba que ya no va a contar.

## Descripción

Esta historia viene de E07-HU05 y queda fuera del MVP: hasta que se implemente, la prueba en curso de una ronda que
deja de estar activa se descarta al intentar enviarla, con un mensaje (E07-HU03), sin aviso previo.

Una ronda puede dejar de estar activa mientras el alumno hace la prueba: porque llega su fecha de fin, porque el
profesor le cambia las fechas (E04-HU04) o porque finaliza el curso (E13-HU08). En ese caso, la prueba en curso ya no
se puede enviar (E07-HU03). Para que el alumno no pierda el tiempo, la plataforma avisa en tiempo real a los alumnos de
ese curso que estén conectados, sin que tengan que recargar la página ni intentar enviar la prueba.

El aviso es solo informativo. A los que no están conectados en ese momento no se les avisa: lo verán al volver a
entrar.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Cuando una ronda deja de estar activa, se avisa en ese momento a los alumnos de su curso que estén conectados. |
| R2 | Los avisados que estaban haciendo una prueba en esa ronda ven que la prueba ya no se podrá enviar y no contará. |
| R3 | Los avisados que no estaban haciendo una prueba en esa ronda, y están en una pantalla de la ronda, ven que ya no admite pruebas. |
| R4 | El aviso dice qué ronda es y por qué deja de estar activa: ha llegado su fecha de fin, el profesor ha cambiado sus fechas o el curso se ha finalizado. |
| R5 | Si la ronda cambia otra vez y vuelve a estar activa, no se avisa; el alumno la ve activa al entrar. |
| R6 | Si el profesor cambia los verbos de una ronda con una prueba en curso (E04-HU05), se avisa de la misma forma de que la prueba ya no se podrá enviar. |
| R7 | Solo se avisa a los alumnos del curso de esa ronda, nunca a los de otros cursos. |
| R8 | El aviso se ve en el móvil, la tableta y el ordenador. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | La fecha de fin de una ronda es de día completo: la ronda deja de estar activa cuando acaba ese día (E04-HU03, RN1). |
| RN2 | Aunque el alumno no esté conectado, o no vea el aviso, la prueba en curso no se puede enviar si la ronda ya no está activa (E07-HU03, R7). |
| RN3 | Avisar no descarta la prueba: se descarta cuando el alumno la abandona o intenta enviarla. Mientras tanto, puede seguir viendo sus tarjetas. |
| RN4 | El aviso se muestra una sola vez por cambio. |
| RN5 | Es un aviso dentro de la plataforma, no un correo ni una notificación fuera de ella. |

## Criterios de aceptación

### CA1: Llega la fecha de fin

- **Dado** que estoy haciendo una prueba en una ronda que termina hoy y estoy conectado
- **Cuando** acaba el día
- **Entonces** veo un aviso de que la ronda ha terminado y de que mi prueba ya no se podrá enviar

### CA2: El profesor acorta las fechas

- **Dado** que estoy haciendo una prueba en una ronda activa
- **Cuando** el profesor cambia su fecha de fin a ayer
- **Entonces** veo al momento un aviso de que la ronda ya no está activa, sin recargar la página

### CA3: Se finaliza el curso

- **Dado** que estoy haciendo una prueba en una ronda de mi curso
- **Cuando** el profesor finaliza el curso
- **Entonces** veo un aviso de que el curso se ha finalizado y de que mi prueba ya no se podrá enviar

### CA4: El profesor cambia los verbos

- **Dado** que estoy haciendo una prueba en una ronda activa
- **Cuando** el profesor cambia los verbos de la ronda
- **Entonces** veo un aviso de que la ronda ha cambiado y de que mi prueba ya no se podrá enviar

### CA5: Un alumno sin prueba en curso

- **Dado** que estoy conectado viendo una ronda activa en la que no hago ninguna prueba
- **Cuando** la ronda deja de estar activa
- **Entonces** veo que ya no admite pruebas

### CA6: Alumnos de otro curso

- **Dado** que estoy conectado y pertenezco a otro curso
- **Cuando** una ronda del curso del profesor deja de estar activa
- **Entonces** no recibo ningún aviso

### CA7: Alumno no conectado

- **Dado** que tenía una prueba en curso y cerré la plataforma
- **Cuando** la ronda deja de estar activa y vuelvo a entrar
- **Entonces** no tengo ninguna prueba en curso y veo la ronda como pasada

### CA8: Enviar tras el aviso

- **Dado** que he visto el aviso de que la ronda ya no está activa
- **Cuando** intento enviar la prueba
- **Entonces** no se envía y se me explica que ya no es posible

## Fuera de alcance

- Avisos fuera de la plataforma (correo, notificaciones del móvil) y recordatorios de fin de ronda.
- Avisar al profesor.
- Avisar de otros cambios (nuevas rondas, cambios de verbos del catálogo).
- Avisar a quien no está conectado.

## Decisiones relacionadas

- [ADR-N-0028: Rondas: edición, borrado con actividad, verbos desactivados y rondas sin verbos](../../adr-negocio.md#adr-n-0028-rondas-edición-borrado-con-actividad-verbos-desactivados-y-rondas-sin-verbos)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué pasa si la ronda deja de estar activa mientras se hace la prueba? | Responsable de producto | Se avisa en tiempo real a los conectados del curso (R1, R2); en el MVP no se avisa y la prueba, si se envía ya caducada, se descarta (E07-HU03). |
| ¿Entra en el MVP? | Responsable de producto | No: se trata en una épica final, fuera del MVP (E11). |
| ¿Es una notificación fuera del alcance del PRD? | Responsable de producto | Es un aviso dentro de la plataforma, solo a quien está conectado (RN5); el PRD sigue dejando fuera recordatorios y notificaciones fuera de ella. |
| ¿El aviso también cubre un cambio de verbos de la ronda? | Responsable de producto | Propuesta: sí (R6). Pendiente de confirmar. |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación, como E07-HU05 | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Movida a la nueva épica E11, fuera del MVP; pasa a E11-HU01 y a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E13 (E13-HU08) por [ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Enlace actualizado a ADR-N-0027, que sustituye a ADR-N-0018, sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Enlace actualizado a ADR-N-0028, que sustituye a ADR-N-0027, sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
