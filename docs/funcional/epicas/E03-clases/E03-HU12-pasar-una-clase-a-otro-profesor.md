# E03-HU12 — Pasar una clase a otro profesor

| Campo | Valor |
|---|---|
| Épica | [E03 — Clases](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Media |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** pasar una clase a otro profesor **para** que los alumnos puedan seguir trabajando
cuando su profesor deja de llevarla, por ejemplo si cambia de centro a mitad de curso.

## Descripción

Una clase pertenece al profesor que la creó. Si ese profesor se va, sus alumnos se quedarían sin nadie que prepare sus
rondas y no se le podría quitar el perfil de profesor mientras tenga clases activas (E03-HU13). El administrador pasa
la clase entera, con sus alumnos, sus rondas y sus resultados, a otro profesor.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Desde la consulta de clases (E03-HU11), el administrador pasa una clase, activa o finalizada, a otra cuenta con el perfil de profesor, tras confirmarlo. |
| R2 | La clase pasa entera: sus alumnos (también los dados de baja), sus rondas y los resultados de sus alumnos. Para los alumnos no cambia nada. |
| R3 | Desde ese momento, la clase aparece en la lista del nuevo profesor, que la gestiona como cualquier clase suya, y desaparece de la del anterior, que ya no puede verla. |
| R4 | Si el nuevo profesor ya tiene una clase con el mismo nombre, no se pasa: el administrador ve un mensaje que lo indica. |
| R5 | No se avisa a ninguno de los dos profesores ni a los alumnos. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Solo se puede pasar una clase a una cuenta activa con el perfil de profesor. El administrador puede pasársela a sí mismo si tiene ese perfil. |
| RN2 | La clase solo tiene un profesor a la vez. |
| RN3 | Pasar una clase no cambia ninguna cuenta ni cierra ninguna sesión. |

## Criterios de aceptación

### CA1: Pasar una clase activa

- **Dado** una clase activa del profesor A y otro profesor B
- **Cuando** paso la clase al profesor B y confirmo
- **Entonces** la clase aparece en la lista de B con sus alumnos y sus rondas, y deja de aparecer en la de A

### CA2: Los alumnos no notan el cambio

- **Dado** que he pasado una clase a otro profesor
- **Cuando** uno de sus alumnos entra en la plataforma
- **Entonces** sigue en la misma clase, con sus rondas y sus resultados

### CA3: Nombre repetido

- **Dado** que el profesor B ya tiene una clase llamada «3.º ESO B»
- **Cuando** intento pasarle otra clase con ese nombre
- **Entonces** veo un mensaje que lo indica y la clase no cambia de profesor

### CA4: Cuenta sin perfil de profesor

- **Dado** que estoy pasando una clase
- **Cuando** busco a quién pasársela
- **Entonces** solo puedo elegir cuentas activas con el perfil de profesor

### CA5: Cancelar

- **Dado** que estoy pasando una clase a otro profesor
- **Cuando** cancelo
- **Entonces** la clase sigue con su profesor

## Fuera de alcance

- Clases con varios profesores a la vez.
- Pasar todas las clases de un profesor en un solo paso.

## Decisiones relacionadas

- [ADR-N-0015: Varios administradores](../../adr-negocio.md#adr-n-0015-varios-administradores)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué pasa con las clases de un profesor que se va? | Responsable de producto | El administrador las pasa a otro profesor (R1 a R3). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
