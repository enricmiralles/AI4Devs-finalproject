# E03 — Cursos

| Campo | Valor |
|---|---|
| Estado | Completada |
| Prioridad | Alta |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-24 |

## Objetivo de negocio

Que los alumnos trabajen con las rondas de su curso y que el profesor solo vea los datos de sus alumnos.

En esta primera fase hay un único curso de pruebas, con varios alumnos de pruebas, que trae la propia versión
de la plataforma, sin gestión de cursos. La gestión de cursos desde la plataforma es la épica
[E13](../E13-gestion-de-cursos/epica.md), que se implementa después de E12
([ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)).

## Perfiles implicados

- Profesor (la cuenta administradora inicial, profesor del curso de pruebas)
- Alumno (los alumnos de pruebas y la propia cuenta administradora inicial)

## Alcance

### Incluido

- Una instalación nueva trae un curso de pruebas, activo. Su profesor es la cuenta administradora inicial, que recibe
  también el perfil de profesor y es además alumna del curso.
- Los demás alumnos de pruebas se definen en la configuración de cada instalación, que puede ampliarse después.
- Los alumnos de pruebas no tienen ningún perfil: son alumnos porque están en el curso
  ([ADR-N-0007](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)).
- Las demás épicas usan el curso: el profesor prepara en él las rondas (E04) y ve los resultados de sus alumnos (E08), y
  los alumnos entran directamente en él (E08-HU01).
- No hay gestión de cursos desde la plataforma.

### Fuera de alcance

- Crear, cambiar, finalizar, reabrir, borrar y pasar cursos, invitar o añadir alumnos, darlos de baja y gestionar sus
  cuentas desde el curso, y los cursos pasados del alumno: épica [E13](../E13-gestion-de-cursos/epica.md).
- Varios centros.
- Cursos con varios profesores a la vez.

## Historias de usuario

| Historia | Título | Prioridad | Estado |
|---|---|---|---|
| [E03-HU14](E03-HU14-curso-de-pruebas-precargado.md) | Curso de pruebas precargado | Alta | Implementada |

E03-HU01 a E03-HU13 se han movido a la épica [E13](../E13-gestion-de-cursos/epica.md) como E13-HU01 a E13-HU13; sus
identificadores no se reutilizan.

E03-HU14 se comprueba del todo con las épicas que usan el curso: al preparar las rondas (E04) y al entrar los alumnos
(E08).

## Decisiones relacionadas

- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)
- [ADR-N-0026: La gestión de cursos se aplaza: primera fase con un curso de pruebas](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)

## Dudas abiertas

Las dudas pendientes están en la historia, en su apartado «Dudas abiertas».
