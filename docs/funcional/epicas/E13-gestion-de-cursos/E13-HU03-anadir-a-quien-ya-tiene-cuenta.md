# E13-HU03 — Añadir a mi curso a alguien que ya tiene cuenta

| Campo | Valor |
|---|---|
| Épica | [E13 — Gestión de cursos](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Alta |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** añadir a mi curso a una persona que ya tiene cuenta, indicando su correo, **para** que
trabaje en mi curso con la cuenta que ya usa, sin crearle otra.

## Descripción

Un alumno que ya estuvo en otro curso (de un año anterior, o del que lo dieron de baja), un profesor que quiere ver
lo que ve un alumno o una persona dada de alta por el administrador ya tienen cuenta. Al indicar su correo desde el
curso, no se crea otra cuenta: se añade la existente al curso. Un alumno solo puede estar en un curso activo a la
vez, pero conserva los cursos que ya ha tenido.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Desde un curso activo suyo, el profesor indica el correo. Si ese correo ya tiene cuenta, basta con el correo: no se crea otra cuenta ni cambian sus datos. |
| R2 | La cuenta queda como alumno del curso y aparece en su lista de alumnos (E13-HU04). |
| R3 | No se avisa a la persona ni se le envía ningún correo. |
| R4 | Si la persona ya es alumno de otro curso activo, no se añade: el profesor ve un mensaje que indica el curso y el profesor que lo lleva. Quien lleva ese curso tiene que darla de baja antes (E13-HU05). |
| R5 | Si la persona ya es alumno de este mismo curso, el profesor ve un mensaje que lo indica y no cambia nada. |
| R6 | Si la cuenta está inactiva, se añade al curso y el profesor ve un aviso de que la cuenta está inactiva y no puede entrar hasta que se reactive. Como ya es su alumno, el profesor puede reactivarla (E13-HU07). |
| R7 | Si la cuenta está pendiente de confirmar el correo o bloqueada temporalmente, se añade al curso sin más: esas situaciones no cambian. |
| R8 | Si la persona estuvo en este curso y la dieron de baja, vuelve a ser alumno de él y recupera el curso como activo, con todo lo que ya había hecho en él. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Un alumno solo está en un curso activo a la vez. Los cursos finalizados y los cursos de los que lo dieron de baja no cuentan. |
| RN2 | Se puede añadir como alumno cualquier cuenta, también una con el perfil de profesor o de administrador, incluida la del propio profesor. Ser alumno no le da ningún perfil ni le quita los que tiene ([ADR-N-0007](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)). |
| RN3 | El correo se compara sin espacios al principio ni al final y sin distinguir mayúsculas de minúsculas (E01-HU06 RN7). |
| RN4 | Solo se pueden añadir alumnos a un curso activo. |
| RN5 | Riesgo aceptado: al añadir un correo, el profesor sabe si tiene cuenta y, si está en otro curso activo, en cuál y con qué profesor. |

## Criterios de aceptación

### CA1: Añadir una cuenta existente

- **Dado** una persona con cuenta que no está en ningún curso activo
- **Cuando** añado su correo a mi curso activo
- **Entonces** aparece en la lista de alumnos del curso, no se crea otra cuenta, sus datos no cambian y no recibe ningún correo

### CA2: Alumno de otro curso activo

- **Dado** un alumno que está en un curso activo de otro profesor
- **Cuando** intento añadirlo a mi curso
- **Entonces** veo un mensaje con el nombre de ese curso y de su profesor, y no se añade al mío

### CA3: Alumno de otro curso activo mío

- **Dado** un alumno que está en otro de mis cursos activos
- **Cuando** intento añadirlo a un segundo curso activo mío
- **Entonces** veo el mensaje de que ya está en otro curso activo y no se añade

### CA4: Alumno de un curso finalizado

- **Dado** una persona que fue alumno de un curso ya finalizado y no está en ninguno activo
- **Cuando** la añado a mi curso
- **Entonces** queda como alumno de mi curso y sigue conservando el curso finalizado

### CA5: Ya está en este curso

- **Dado** un alumno de mi curso
- **Cuando** intento volver a añadirlo
- **Entonces** veo un mensaje que indica que ya está en el curso y no cambia nada

### CA6: Cuenta inactiva

- **Dado** una cuenta inactiva que no está en ningún curso activo
- **Cuando** la añado a mi curso
- **Entonces** aparece en la lista de alumnos como inactiva y veo un aviso de que no podrá entrar hasta que se reactive

### CA7: Un profesor como alumno

- **Dado** que soy profesor y no estoy en ningún curso activo como alumno
- **Cuando** añado mi propio correo a mi curso
- **Entonces** aparezco como alumno del curso y sigo teniendo el perfil de profesor

### CA8: Volver a añadir a un alumno dado de baja

- **Dado** un alumno al que di de baja de mi curso activo y que no está en ningún otro curso activo
- **Cuando** vuelvo a añadirlo
- **Entonces** vuelve a ser alumno del curso y conserva lo que ya había hecho en él

### CA9: Correo con mayúsculas o espacios

- **Dado** una cuenta con el correo laura@centro.org
- **Cuando** añado « LAURA@centro.org » a mi curso
- **Entonces** se añade esa cuenta y no se crea ninguna otra

## Fuera de alcance

- Mover a un alumno de un curso activo a otro en un solo paso: primero se le da de baja (E13-HU05).
- Avisar a la persona de que se le ha añadido a un curso.

## Decisiones relacionadas

- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué pasa si el profesor añade a su curso a un alumno que ya está en otro curso activo? | Responsable de producto | Se rechaza con un mensaje que indica el curso y su profesor; quien lleva ese curso tiene que darlo de baja antes (R4). |
| ¿Qué pasa si la cuenta que se añade está inactiva? | Responsable de producto | Se añade, sigue inactiva y se avisa al profesor, que puede reactivarla (R6). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E03-HU03 a E13-HU03: la gestión de cursos se aplaza a después de E12 ([ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |
