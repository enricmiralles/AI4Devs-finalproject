# E04-HU09 — Entrar a mis cursos

| Campo | Valor |
|---|---|
| Épica | [E04 — Rondas](epica.md) |
| Estado | Implementada |
| Prioridad | Alta |
| Perfil | Profesor, alumno y administrador |
| Validada por | Enric Miralles (2026-12-28) |

## Historia

**Como** persona con uno o más cursos, **quiero** ver mis cursos y entrar en ellos **para** llegar a sus rondas.

## Descripción

«Mis cursos» es la pantalla intermedia entre la entrada en la plataforma y las rondas de un curso. El profesor y el
administrador pasan siempre por ella, donde más adelante podrán crear cursos (E13-HU01). El alumno que solo tiene un
curso no se detiene en ella: va directamente a su curso. Es de solo lectura: la gestión de cursos llega con E13.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Quien ha iniciado sesión tiene la opción «Mis cursos» en el menú, y al iniciar sesión sin haber pedido una página concreta llega a ella. |
| R2 | La lista muestra los cursos de los que la persona es profesora, si tiene el perfil de profesor, y su curso activo como alumna. De cada uno se ve el nombre y su situación y, en los que es profesora, el número de alumnos y de rondas. |
| R3 | Desde cada curso se entra en su apartado «Rondas». |
| R4 | Quien no tiene el perfil de profesor ni el de administrador y solo tiene un curso va directamente a ese curso, con el apartado «Rondas» seleccionado. |
| R5 | El profesor y el administrador ven siempre la lista, aunque solo tengan un curso. |
| R6 | En el curso en el que la persona es profesora, el apartado «Rondas» muestra sus rondas (E04-HU03). En el curso en el que es alumna, el apartado «Rondas» está vacío hasta E04-HU08. |
| R7 | A quien no tiene ningún curso se le indica que todavía no tiene cursos. |
| R8 | La pantalla se ve bien en el móvil, la tableta y el ordenador, y en castellano y en catalán. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Cada persona solo ve sus cursos y no puede entrar en los de otras, tampoco el administrador. |
| RN2 | Un curso del que la persona es profesora y alumna aparece una sola vez y se abre como profesora. |
| RN3 | Desde esta pantalla no se crea, cambia, finaliza ni borra ningún curso (E03-HU14 R5). |

## Criterios de aceptación

### CA1: El profesor pasa por la lista

- **Dado** un profesor con un solo curso
- **Cuando** inicia sesión
- **Entonces** ve «Mis cursos» con ese curso, su número de alumnos y de rondas, y entra en él desde la lista

### CA2: El alumno salta a su curso

- **Dado** un alumno sin perfiles que está en un curso
- **Cuando** inicia sesión
- **Entonces** llega directamente a su curso, con el apartado «Rondas» seleccionado y vacío

### CA3: El administrador no salta

- **Dado** un administrador sin perfil de profesor que es alumno de un curso
- **Cuando** inicia sesión
- **Entonces** ve la lista de «Mis cursos»

### CA4: Profesor y alumno del mismo curso

- **Dado** la cuenta administradora inicial, profesora y alumna del curso de pruebas
- **Cuando** abre «Mis cursos»
- **Entonces** ve el curso una sola vez y al entrar ve sus rondas como profesora

### CA5: Sin cursos

- **Dado** una persona que no está en ningún curso
- **Cuando** abre «Mis cursos»
- **Entonces** se le indica que todavía no tiene cursos

### CA6: Curso ajeno

- **Dado** un curso del que no soy profesor ni alumno
- **Cuando** intento entrar en él
- **Entonces** no puedo verlo

### CA7: Sin gestión de cursos

- **Dado** que soy profesor
- **Cuando** abro «Mis cursos»
- **Entonces** no se me ofrece crear, cambiar ni borrar cursos

## Fuera de alcance

- Crear, renombrar y gestionar cursos (E13).
- Las rondas vistas por el alumno (E04-HU08).
- Los cursos pasados (E13-HU14) y la consulta de todos los cursos por el administrador (E13-HU11).

## Decisiones relacionadas

- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0026: La gestión de cursos se aplaza: primera fase con un curso de pruebas](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Cómo se llega a las rondas sin gestión de cursos? | Responsable de producto | Con una pantalla «Mis cursos» de solo lectura (R1 a R3). |
| ¿Quién salta directamente a su curso? | Responsable de producto | Solo el alumno con un curso; el profesor y el administrador pasan por la lista (R4, R5). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-28 | Creación y validación | Enric Miralles (redacción asistida por IA) |
| 2026-12-28 | Implementada. La comprobación por el responsable de producto queda por terminar | Enric Miralles (redacción asistida por IA) |
