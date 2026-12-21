# E13-HU01 — Crear y consultar mis cursos

| Campo | Valor |
|---|---|
| Épica | [E13 — Gestión de cursos](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Alta |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** crear mis cursos, cambiarles el nombre y verlas todas en una lista **para** organizar a
mis alumnos por grupos.

## Descripción

El curso es el punto de partida del trabajo del profesor: en él están sus alumnos (E13-HU02 a E13-HU07) y sus rondas
(E04). Un profesor puede llevar varios cursos a la vez (por ejemplo, dos grupos del mismo nivel) y conserva los de los
años anteriores, ya finalizados (E13-HU08). De un curso solo se guarda su nombre, que el profesor elige libremente
(por ejemplo, «3.º ESO B 2026-27»).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El profesor crea un curso indicando su nombre, que es obligatorio y admite como máximo 100 caracteres. |
| R2 | Un curso nuevo está activo y no tiene alumnos ni rondas. |
| R3 | El profesor ve la lista de sus cursos, con el nombre, su situación (activo o finalizado) y el número de alumnos que tiene. Primero aparecen los activos y después los finalizados. |
| R4 | El profesor puede cambiar el nombre de un curso suyo, activo o finalizado, con las mismas reglas que al crearlo. |
| R5 | Desde la lista, el profesor entra en un curso para ver sus alumnos (E13-HU04) y sus rondas (E04). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Solo las cuentas con el perfil de profesor crean cursos. |
| RN2 | Cada profesor solo ve y gestiona sus propios cursos. El administrador los consulta todos (E13-HU11). |
| RN3 | Un profesor no puede tener dos cursos con el mismo nombre, estén activos o finalizados. El nombre se compara sin espacios al principio ni al final y sin distinguir mayúsculas de minúsculas. Dos profesores distintos sí pueden usar el mismo nombre. |
| RN4 | No hay un número máximo de cursos por profesor, ni de cursos activos a la vez. |

## Criterios de aceptación

### CA1: Crear un curso

- **Dado** que soy profesor
- **Cuando** creo un curso con el nombre «3.º ESO B 2026-27»
- **Entonces** el curso aparece en mi lista como activo y sin alumnos

### CA2: Nombre obligatorio o demasiado largo

- **Dado** que estoy creando un curso
- **Cuando** dejo el nombre sin rellenar o escribo uno de más de 100 caracteres
- **Entonces** veo un mensaje junto al nombre y no se crea el curso

### CA3: Nombre repetido

- **Dado** que ya tengo un curso finalizado llamado «3.º ESO B»
- **Cuando** creo otro curso con el nombre « 3.º eso b »
- **Entonces** veo un mensaje que indica que ya tengo un curso con ese nombre y no se crea

### CA4: Mismo nombre que el curso de otro profesor

- **Dado** que otro profesor tiene un curso llamado «3.º ESO B»
- **Cuando** creo un curso con ese mismo nombre
- **Entonces** el curso se crea

### CA5: Cambiar el nombre

- **Dado** un curso mío
- **Cuando** le cambio el nombre por otro que no uso en ningún otro curso
- **Entonces** la lista muestra el nombre nuevo, y el curso conserva sus alumnos y sus rondas

### CA6: Lista de mis cursos

- **Dado** que tengo dos cursos activos y uno finalizado
- **Cuando** abro mis cursos
- **Entonces** veo primero los dos activos y después el finalizado, cada uno con su número de alumnos

### CA7: Solo mis cursos

- **Dado** que otro profesor tiene cursos
- **Cuando** abro mis cursos
- **Entonces** no veo ninguno de los suyos

### CA8: Sin perfil de profesor

- **Dado** que mi cuenta no tiene el perfil de profesor
- **Cuando** entro en la plataforma
- **Entonces** no tengo la opción de crear cursos

## Fuera de alcance

- Finalizar, reabrir y borrar un curso (E13-HU08 a E13-HU10).
- Otros datos del curso, como el año escolar o el nivel: el profesor los incluye en el nombre si quiere.
- Cursos compartidos por varios profesores.
- Crear rondas en el curso (E04).

## Decisiones relacionadas

- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué datos tiene un curso? | Responsable de producto | Solo un nombre obligatorio, único entre los cursos del profesor y que se puede cambiar (R1, R4, RN3). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E03-HU01 a E13-HU01: la gestión de cursos se aplaza a después de E12 ([ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |
