# E13-HU09 — Reabrir un curso finalizado

| Campo | Valor |
|---|---|
| Épica | [E13 — Gestión de cursos](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Baja |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** reabrir un curso que he dado por finalizado **para** corregir un error sin tener que
crear otro curso y volver a añadir a los alumnos.

## Descripción

Si el profesor finaliza un curso por error, o antes de tiempo, lo puede volver a activar. Mientras ha estado
finalizado, algunos de sus alumnos han podido entrar en otro curso activo; como un alumno solo puede estar en un curso
activo a la vez, esos alumnos no vuelven a él.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El profesor reabre un curso finalizado suyo, tras confirmarlo. El curso vuelve a estar activo. |
| R2 | Los alumnos que no están en ningún otro curso activo vuelven a ser alumnos del curso. |
| R3 | Los alumnos que, mientras tanto, han entrado en otro curso activo quedan como baja en el curso reabierto y conservan lo que hicieron en él (E13-HU05). Antes de confirmar, el profesor ve cuáles son. |
| R4 | Las rondas del curso vuelven a comportarse según sus fechas: la que esté dentro de sus fechas vuelve a admitir pruebas, y la que todavía no haya empezado se abrirá en su fecha. |
| R5 | No se avisa a los alumnos. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Se puede reabrir un curso finalizado en cualquier momento, sin límite de tiempo. |
| RN2 | Reabrir un curso no cambia ninguna cuenta. |

## Criterios de aceptación

### CA1: Reabrir un curso

- **Dado** un curso mío finalizado cuyos alumnos no están en ningún otro curso activo
- **Cuando** lo reabro y confirmo
- **Entonces** el curso vuelve a estar activo con todos sus alumnos

### CA2: Alumno que ya está en otro curso activo

- **Dado** un curso finalizado con un alumno que, después, se ha añadido a otro curso activo
- **Cuando** pido reabrirla
- **Entonces** veo que ese alumno quedará como baja y, al confirmar, el curso se reabre con los demás alumnos y él aparece como baja

### CA3: Ronda dentro de sus fechas

- **Dado** un curso finalizado con una ronda cuyas fechas incluyen el día de hoy
- **Cuando** lo reabro
- **Entonces** los alumnos del curso pueden volver a hacer pruebas en esa ronda

### CA4: Cancelar

- **Dado** que estoy reabriendo un curso finalizado
- **Cuando** cancelo
- **Entonces** el curso sigue finalizado

## Fuera de alcance

- Volver a añadir al curso reabierto a los alumnos que están en otro curso activo: hay que darlos de baja antes de ese curso (E13-HU03, E13-HU05).

## Decisiones relacionadas

- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Se puede deshacer la finalización de un curso? | Responsable de producto | Sí: se reabre, salvo para los alumnos que ya están en otro curso activo, que quedan como baja (R1 a R3). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E03-HU09 a E13-HU09: la gestión de cursos se aplaza a después de E12 ([ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |
