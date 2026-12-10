# E03-HU10 — Borrar una clase sin uso

| Campo | Valor |
|---|---|
| Épica | [E03 — Clases](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Baja |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** borrar una clase que he creado por error y no he llegado a usar **para** que no aparezca
en mi lista.

## Descripción

Una clase que nunca ha tenido alumnos ni rondas no contiene nada que conservar, así que se puede borrar. Una clase que
ya se ha usado no se borra: se finaliza (E03-HU08), para no perder lo que hicieron sus alumnos.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El profesor borra una clase suya que nunca ha tenido alumnos (ni actuales ni dados de baja) ni rondas, tras confirmarlo. |
| R2 | La clase desaparece de su lista y su nombre queda libre para otra clase. |
| R3 | Si la clase ha tenido alumnos o rondas, no se ofrece borrarla. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Una clase borrada no se puede recuperar. |
| RN2 | Se puede borrar una clase sin uso tanto activa como finalizada. |

## Criterios de aceptación

### CA1: Borrar una clase sin uso

- **Dado** una clase mía sin alumnos ni rondas
- **Cuando** la borro y confirmo
- **Entonces** la clase desaparece de mi lista

### CA2: Clase con alumnos

- **Dado** una clase mía con un alumno, aunque esté dado de baja
- **Cuando** busco la opción de borrarla
- **Entonces** no la tengo disponible; solo puedo finalizarla

### CA3: Clase con rondas

- **Dado** una clase mía sin alumnos pero con una ronda
- **Cuando** busco la opción de borrarla
- **Entonces** no la tengo disponible

### CA4: Cancelar

- **Dado** que estoy borrando una clase sin uso
- **Cuando** cancelo
- **Entonces** la clase sigue en mi lista

## Fuera de alcance

- Borrar una clase con alumnos o rondas, o borrar sus rondas para poder borrarla (E04).

## Decisiones relacionadas

- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Se puede borrar una clase? | Responsable de producto | Solo si nunca ha tenido alumnos ni rondas (R1, R3). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
