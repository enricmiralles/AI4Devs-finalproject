# E03-HU03 — Añadir a mi clase a alguien que ya tiene cuenta

| Campo | Valor |
|---|---|
| Épica | [E03 — Clases](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** añadir a mi clase a una persona que ya tiene cuenta, indicando su correo, **para** que
trabaje en mi clase con la cuenta que ya usa, sin crearle otra.

## Descripción

Un alumno que ya estuvo en otra clase (de un curso anterior, o de la que lo dieron de baja), un profesor que quiere ver
lo que ve un alumno o una persona dada de alta por el administrador ya tienen cuenta. Al indicar su correo desde la
clase, no se crea otra cuenta: se añade la existente a la clase. Un alumno solo puede estar en una clase activa a la
vez, pero conserva las clases que ya ha tenido.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Desde una clase activa suya, el profesor indica el correo. Si ese correo ya tiene cuenta, basta con el correo: no se crea otra cuenta ni cambian sus datos. |
| R2 | La cuenta queda como alumno de la clase y aparece en su lista de alumnos (E03-HU04). |
| R3 | No se avisa a la persona ni se le envía ningún correo. |
| R4 | Si la persona ya es alumno de otra clase activa, no se añade: el profesor ve un mensaje que indica la clase y el profesor que la lleva. Quien lleva esa clase tiene que darla de baja antes (E03-HU05). |
| R5 | Si la persona ya es alumno de esta misma clase, el profesor ve un mensaje que lo indica y no cambia nada. |
| R6 | Si la cuenta está inactiva, se añade a la clase y el profesor ve un aviso de que la cuenta está inactiva y no puede entrar hasta que se reactive. Como ya es su alumno, el profesor puede reactivarla (E03-HU07). |
| R7 | Si la cuenta está pendiente de confirmar el correo o bloqueada temporalmente, se añade a la clase sin más: esas situaciones no cambian. |
| R8 | Si la persona estuvo en esta clase y la dieron de baja, vuelve a ser alumno de ella y recupera la clase como activa, con todo lo que ya había hecho en ella. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Un alumno solo está en una clase activa a la vez. Las clases finalizadas y las clases de las que lo dieron de baja no cuentan. |
| RN2 | Se puede añadir como alumno cualquier cuenta, también una con el perfil de profesor o de administrador, incluida la del propio profesor. Ser alumno no le da ningún perfil ni le quita los que tiene ([ADR-N-0007](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)). |
| RN3 | El correo se compara sin espacios al principio ni al final y sin distinguir mayúsculas de minúsculas (E01-HU06 RN7). |
| RN4 | Solo se pueden añadir alumnos a una clase activa. |
| RN5 | Riesgo aceptado: al añadir un correo, el profesor sabe si tiene cuenta y, si está en otra clase activa, en cuál y con qué profesor. |

## Criterios de aceptación

### CA1: Añadir una cuenta existente

- **Dado** una persona con cuenta que no está en ninguna clase activa
- **Cuando** añado su correo a mi clase activa
- **Entonces** aparece en la lista de alumnos de la clase, no se crea otra cuenta, sus datos no cambian y no recibe ningún correo

### CA2: Alumno de otra clase activa

- **Dado** un alumno que está en una clase activa de otro profesor
- **Cuando** intento añadirlo a mi clase
- **Entonces** veo un mensaje con el nombre de esa clase y de su profesor, y no se añade a la mía

### CA3: Alumno de otra clase activa mía

- **Dado** un alumno que está en otra de mis clases activas
- **Cuando** intento añadirlo a una segunda clase activa mía
- **Entonces** veo el mensaje de que ya está en otra clase activa y no se añade

### CA4: Alumno de una clase finalizada

- **Dado** una persona que fue alumno de una clase ya finalizada y no está en ninguna activa
- **Cuando** la añado a mi clase
- **Entonces** queda como alumno de mi clase y sigue conservando la clase finalizada

### CA5: Ya está en esta clase

- **Dado** un alumno de mi clase
- **Cuando** intento volver a añadirlo
- **Entonces** veo un mensaje que indica que ya está en la clase y no cambia nada

### CA6: Cuenta inactiva

- **Dado** una cuenta inactiva que no está en ninguna clase activa
- **Cuando** la añado a mi clase
- **Entonces** aparece en la lista de alumnos como inactiva y veo un aviso de que no podrá entrar hasta que se reactive

### CA7: Un profesor como alumno

- **Dado** que soy profesor y no estoy en ninguna clase activa como alumno
- **Cuando** añado mi propio correo a mi clase
- **Entonces** aparezco como alumno de la clase y sigo teniendo el perfil de profesor

### CA8: Volver a añadir a un alumno dado de baja

- **Dado** un alumno al que di de baja de mi clase activa y que no está en ninguna otra clase activa
- **Cuando** vuelvo a añadirlo
- **Entonces** vuelve a ser alumno de la clase y conserva lo que ya había hecho en ella

### CA9: Correo con mayúsculas o espacios

- **Dado** una cuenta con el correo laura@centro.org
- **Cuando** añado « LAURA@centro.org » a mi clase
- **Entonces** se añade esa cuenta y no se crea ninguna otra

## Fuera de alcance

- Mover a un alumno de una clase activa a otra en un solo paso: primero se le da de baja (E03-HU05).
- Avisar a la persona de que se le ha añadido a una clase.

## Decisiones relacionadas

- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué pasa si el profesor añade a su clase a un alumno que ya está en otra clase activa? | Responsable de producto | Se rechaza con un mensaje que indica la clase y su profesor; quien lleva esa clase tiene que darlo de baja antes (R4). |
| ¿Qué pasa si la cuenta que se añade está inactiva? | Responsable de producto | Se añade, sigue inactiva y se avisa al profesor, que puede reactivarla (R6). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
