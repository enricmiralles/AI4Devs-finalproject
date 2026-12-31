# E13-HU16 — Entrar cuando no tengo curso activo

| Campo | Valor |
|---|---|
| Épica | [E13 — Gestión de cursos](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Alta |
| Perfil | Alumno |
| Validada por | — |

## Historia

**Como** alumno sin curso activo, **quiero** que al entrar en la plataforma se me explique y vea mis cursos pasados
**para** poder consultarlos sin buscar nada.

## Descripción

Quien solo es alumno y tiene un curso activo entra directamente en él (E04-HU09). Esta historia cubre al que ha tenido
algún curso pero ahora no tiene ninguno activo, porque su curso se ha finalizado (E13-HU08) o le han dado de baja
(E13-HU05): ve un mensaje que se lo explica y, debajo, sus cursos pasados (E13-HU14), que puede consultar.

Era E08-HU01. Lo que ya cumple E04-HU09 se ha quitado; los identificadores se conservan.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | *Eliminado: ya lo cumple E04-HU09 (R4). El identificador no se reutiliza.* |
| R2 | Si no tiene ningún curso activo, ve un mensaje que se lo indica, con la indicación de que hable con su profesor si cree que debería tenerlo, y debajo la lista de sus cursos pasados (E13-HU14). |
| R3 | *Eliminado: a quien no ha tenido ningún curso ya se le indica en E04-HU09 (R7). El identificador no se reutiliza.* |
| R4 | *Eliminado: ya lo cumple E04-HU09 (R5). El identificador no se reutiliza.* |
| R5 | *Eliminado: ya lo cumple E04-HU09 (R5). El identificador no se reutiliza.* |
| R6 | La pantalla se ve bien en el móvil, la tableta y el ordenador, y en castellano y en catalán. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | El curso activo del alumno es el único curso activo en el que está (E13-HU03): nunca hay dos. |
| RN2 | Se puede volver a esta pantalla en cualquier momento desde el menú. |
| RN3 | No se avisa a nadie de que un alumno no tiene curso activo. |

## Criterios de aceptación

### CA1: Entrar con curso activo

*Eliminado: ya se comprueba en E04-HU09 (CA2). El identificador no se reutiliza.*

### CA2: Sin curso activo pero con cursos pasados

- **Dado** un alumno cuyo curso se ha finalizado y que no está en otro curso activo
- **Cuando** inicia sesión
- **Entonces** ve un mensaje que le indica que no tiene curso activo y la lista de sus cursos pasados

### CA3: Dado de baja

- **Dado** un alumno al que han dado de baja de su curso
- **Cuando** inicia sesión
- **Entonces** ve el mensaje de que no tiene curso activo y ese curso en su lista de cursos pasados

### CA4 a CA7

*Eliminados: ya los cumple E04-HU09 (R1, R4, R5 y R7). Los identificadores no se reutilizan.*

### CA8: Ronda que estaba activa en un curso finalizado

Procede de [E04-HU08](../E04-rondas/E04-HU08-consultar-las-rondas-como-alumno.md), CA8.

- **Dado** un alumno cuyo curso ha sido finalizado
- **Cuando** abre una ronda que estaba activa
- **Entonces** la ve como pasada y no puede practicar ni hacer pruebas en ella (E13-HU15)

## Fuera de alcance

- Entrar cuando se tiene un curso activo, y la pantalla «Mis cursos» (E04-HU09).
- La lista de los cursos pasados y sus rondas (E13-HU14 y E13-HU15).
- Iniciar sesión (E01-HU01).

## Decisiones relacionadas

- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué ve el alumno que no tiene ningún curso activo? | Responsable de producto | Un mensaje y la lista de sus cursos pasados (R2). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E13 (E13-HU03, E13-HU14, E13-HU15) por [ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-28 | El profesor y el administrador pasan por «Mis cursos» aunque sean alumnos (R4, CA5), por E04-HU09 | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Recibe CA8 de E04-HU08. Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | Movida de E08-HU01 a E13-HU16, porque lo que queda depende de los cursos pasados (E13). Se quita lo que ya cumple E04-HU09 (R1, R3, R4, R5, CA1, CA4 a CA7) y CA8 indica que tampoco se practica, como en E13-HU15 | Enric Miralles (redacción asistida por IA) |
