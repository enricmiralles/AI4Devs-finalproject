# E03-HU09 — Reabrir una clase finalizada

| Campo | Valor |
|---|---|
| Épica | [E03 — Clases](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Baja |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** reabrir una clase que he dado por finalizada **para** corregir un error sin tener que
crear otra clase y volver a añadir a los alumnos.

## Descripción

Si el profesor finaliza una clase por error, o antes de tiempo, la puede volver a activar. Mientras ha estado
finalizada, algunos de sus alumnos han podido entrar en otra clase activa; como un alumno solo puede estar en una clase
activa a la vez, esos alumnos no vuelven a ella.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El profesor reabre una clase finalizada suya, tras confirmarlo. La clase vuelve a estar activa. |
| R2 | Los alumnos que no están en ninguna otra clase activa vuelven a ser alumnos de la clase. |
| R3 | Los alumnos que, mientras tanto, han entrado en otra clase activa quedan como baja en la clase reabierta y conservan lo que hicieron en ella (E03-HU05). Antes de confirmar, el profesor ve cuáles son. |
| R4 | Las rondas de la clase vuelven a comportarse según sus fechas: la que esté dentro de sus fechas vuelve a admitir pruebas, y la que todavía no haya empezado se abrirá en su fecha. |
| R5 | No se avisa a los alumnos. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Se puede reabrir una clase finalizada en cualquier momento, sin límite de tiempo. |
| RN2 | Reabrir una clase no cambia ninguna cuenta. |

## Criterios de aceptación

### CA1: Reabrir una clase

- **Dado** una clase mía finalizada cuyos alumnos no están en ninguna otra clase activa
- **Cuando** la reabro y confirmo
- **Entonces** la clase vuelve a estar activa con todos sus alumnos

### CA2: Alumno que ya está en otra clase activa

- **Dado** una clase finalizada con un alumno que, después, se ha añadido a otra clase activa
- **Cuando** pido reabrirla
- **Entonces** veo que ese alumno quedará como baja y, al confirmar, la clase se reabre con los demás alumnos y él aparece como baja

### CA3: Ronda dentro de sus fechas

- **Dado** una clase finalizada con una ronda cuyas fechas incluyen el día de hoy
- **Cuando** la reabro
- **Entonces** los alumnos de la clase pueden volver a hacer pruebas en esa ronda

### CA4: Cancelar

- **Dado** que estoy reabriendo una clase finalizada
- **Cuando** cancelo
- **Entonces** la clase sigue finalizada

## Fuera de alcance

- Volver a añadir a la clase reabierta a los alumnos que están en otra clase activa: hay que darlos de baja antes de esa clase (E03-HU03, E03-HU05).

## Decisiones relacionadas

- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Se puede deshacer la finalización de una clase? | Responsable de producto | Sí: se reabre, salvo para los alumnos que ya están en otra clase activa, que quedan como baja (R1 a R3). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
