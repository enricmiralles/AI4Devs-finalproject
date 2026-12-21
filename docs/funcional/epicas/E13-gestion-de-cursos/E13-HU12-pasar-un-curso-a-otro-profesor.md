# E13-HU12 — Pasar un curso a otro profesor

| Campo | Valor |
|---|---|
| Épica | [E13 — Gestión de cursos](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Media |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** pasar un curso a otro profesor **para** que los alumnos puedan seguir trabajando
cuando su profesor deja de llevarla, por ejemplo si cambia de centro a mitad del año escolar.

## Descripción

Un curso pertenece al profesor que lo creó. Si ese profesor se va, sus alumnos se quedarían sin nadie que prepare sus
rondas y no se le podría quitar el perfil de profesor mientras tenga cursos activos (E13-HU13). El administrador pasa
el curso entera, con sus alumnos, sus rondas y sus resultados, a otro profesor.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Desde la consulta de cursos (E13-HU11), el administrador pasa un curso, activo o finalizado, a otra cuenta con el perfil de profesor, tras confirmarlo. |
| R2 | El curso pasa entera: sus alumnos (también los dados de baja), sus rondas y los resultados de sus alumnos. Para los alumnos no cambia nada. |
| R3 | Desde ese momento, el curso aparece en la lista del nuevo profesor, que lo gestiona como cualquier curso suyo, y desaparece de la del anterior, que ya no puede verlo. |
| R4 | Si el nuevo profesor ya tiene un curso con el mismo nombre, no se pasa: el administrador ve un mensaje que lo indica. |
| R5 | No se avisa a ninguno de los dos profesores ni a los alumnos. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Solo se puede pasar un curso a una cuenta activa con el perfil de profesor. El administrador puede pasárselo a sí mismo si tiene ese perfil. |
| RN2 | El curso solo tiene un profesor a la vez. |
| RN3 | Pasar un curso no cambia ninguna cuenta ni cierra ninguna sesión. |

## Criterios de aceptación

### CA1: Pasar un curso activo

- **Dado** un curso activo del profesor A y otro profesor B
- **Cuando** paso el curso al profesor B y confirmo
- **Entonces** el curso aparece en la lista de B con sus alumnos y sus rondas, y deja de aparecer en la de A

### CA2: Los alumnos no notan el cambio

- **Dado** que he pasado un curso a otro profesor
- **Cuando** uno de sus alumnos entra en la plataforma
- **Entonces** sigue en el mismo curso, con sus rondas y sus resultados

### CA3: Nombre repetido

- **Dado** que el profesor B ya tiene un curso llamado «3.º ESO B»
- **Cuando** intento pasarle otro curso con ese nombre
- **Entonces** veo un mensaje que lo indica y el curso no cambia de profesor

### CA4: Cuenta sin perfil de profesor

- **Dado** que estoy pasando un curso
- **Cuando** busco a quién pasársela
- **Entonces** solo puedo elegir cuentas activas con el perfil de profesor

### CA5: Cancelar

- **Dado** que estoy pasando un curso a otro profesor
- **Cuando** cancelo
- **Entonces** el curso sigue con su profesor

## Fuera de alcance

- Cursos con varios profesores a la vez.
- Pasar todos los cursos de un profesor en un solo paso.

## Decisiones relacionadas

- [ADR-N-0015: Varios administradores](../../adr-negocio.md#adr-n-0015-varios-administradores)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué pasa con los cursos de un profesor que se va? | Responsable de producto | El administrador los pasa a otro profesor (R1 a R3). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E03-HU12 a E13-HU12: la gestión de cursos se aplaza a después de E12 ([ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |
