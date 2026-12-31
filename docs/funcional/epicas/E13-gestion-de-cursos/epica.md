# E13 — Gestión de cursos

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Media |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-31 |

## Objetivo de negocio

Que el profesor organice a sus alumnos en cursos desde la plataforma y que el alumno conserve sus cursos pasados. Hasta
esta épica solo hay un curso de pruebas con alumnos de pruebas, que trae la propia versión de la plataforma (E03). Se
implementa después de E12 y antes de E10
([ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)).

## Perfiles implicados

- Profesor
- Alumno
- Administrador (consulta todos los cursos y los pasa de un profesor a otro)

## Alcance

### Incluido

- El profesor crea sus cursos, con un nombre que no repite entre sus cursos, y les cambia el nombre. Puede borrar un
  curso que nunca ha tenido alumnos y no tiene rondas.
- El profesor invita a un alumno a un curso por su correo. Si el correo no tiene cuenta, se crea por invitación, con
  la contraseña temporal por correo y la marca de cambio obligatorio (E01-HU06), sea cual sea el dominio de su correo.
  Si ya tiene cuenta, se reutiliza y se vincula al curso, también si está inactiva (el profesor puede reactivarla).
  No se avisa a quien ya tenía cuenta.
- La cuenta que crea el profesor no tiene ningún perfil: es alumno porque tiene un curso asignado.
- Un alumno solo está en un curso activo a la vez, pero conserva los cursos de años anteriores. Si ya está en otro
  curso activo, no se puede añadir a uno nuevo: quien lleva ese curso tiene que darlo de baja antes.
- El profesor ve los alumnos de sus cursos, con el nombre, los apellidos, el correo y la situación de su cuenta.
- El profesor puede dar de baja a un alumno de su curso: el alumno conserva su cuenta y el curso como curso pasado, y el
  profesor sigue viendo sus resultados.
- El profesor puede corregir el nombre y los apellidos de los alumnos de sus cursos activos, y desactivar, reactivar y
  desbloquear sus cuentas (E01-HU13): una cuenta inactiva no puede entrar. Nunca sobre cuentas con el perfil de profesor o de
  administrador.
- Al terminar el año escolar, el profesor da el curso por finalizado: sus rondas dejan de admitir pruebas y sus alumnos
  quedan libres para otro curso activo. Puede reabrirla si se ha equivocado.
- El administrador consulta todos los cursos y puede pasar un curso a otro profesor.
- No se puede quitar el perfil de profesor a quien tiene cursos activos (completa E01-HU09).
- El alumno consulta sus cursos pasados (finalizados o de los que lo han dado de baja) y repasa sus rondas. Si no tiene
  curso activo, los ve al entrar.

### Fuera de alcance

- Varios centros.
- Que el alumno se una a un curso por su cuenta.
- Que el profesor cree cuentas con contraseña permanente, cambie el correo de sus alumnos o restablezca su contraseña
  (lo hace el administrador, E01).
- Cursos con varios profesores a la vez.
- Dar de alta o importar varios alumnos a la vez.

## Historias de usuario

| Historia | Título | Prioridad | Estado |
|---|---|---|---|
| [E13-HU01](E13-HU01-crear-y-consultar-mis-cursos.md) | Crear y consultar mis cursos | Alta | Pendiente de revisar |
| [E13-HU02](E13-HU02-invitar-a-un-alumno-nuevo.md) | Invitar a un alumno nuevo a mi curso | Alta | Pendiente de revisar |
| [E13-HU03](E13-HU03-anadir-a-quien-ya-tiene-cuenta.md) | Añadir a mi curso a alguien que ya tiene cuenta | Alta | Pendiente de revisar |
| [E13-HU04](E13-HU04-consultar-los-alumnos-de-mi-curso.md) | Consultar los alumnos de mi curso | Alta | Pendiente de revisar |
| [E13-HU05](E13-HU05-dar-de-baja-a-un-alumno.md) | Dar de baja a un alumno de mi curso | Media | Pendiente de revisar |
| [E13-HU06](E13-HU06-corregir-el-nombre-de-un-alumno.md) | Corregir el nombre y los apellidos de un alumno | Baja | Pendiente de revisar |
| [E13-HU07](E13-HU07-desactivar-reactivar-y-desbloquear-a-un-alumno.md) | Desactivar, reactivar y desbloquear a un alumno | Media | Pendiente de revisar |
| [E13-HU08](E13-HU08-finalizar-un-curso.md) | Finalizar un curso | Alta | Pendiente de revisar |
| [E13-HU09](E13-HU09-reabrir-un-curso-finalizado.md) | Reabrir un curso finalizado | Baja | Pendiente de revisar |
| [E13-HU10](E13-HU10-borrar-un-curso-vacio.md) | Borrar un curso sin uso | Baja | Pendiente de revisar |
| [E13-HU11](E13-HU11-consultar-todos-los-cursos.md) | Consultar todos los cursos | Media | Pendiente de revisar |
| [E13-HU12](E13-HU12-pasar-un-curso-a-otro-profesor.md) | Pasar un curso a otro profesor | Media | Pendiente de revisar |
| [E13-HU13](E13-HU13-perfil-de-profesor-con-cursos-activos.md) | No quitar el perfil de profesor a quien tiene cursos activos | Media | Pendiente de revisar |
| [E13-HU14](E13-HU14-consultar-mis-cursos-pasados.md) | Consultar mis cursos pasados | Media | Pendiente de revisar |
| [E13-HU15](E13-HU15-repasar-las-rondas-de-un-curso-pasado.md) | Repasar las rondas de un curso pasado | Media | Pendiente de revisar |
| [E13-HU16](E13-HU16-entrar-sin-curso-activo.md) | Entrar cuando no tengo curso activo | Alta | Pendiente de revisar |

Procedencia: E13-HU01 a E13-HU13 eran E03-HU01 a E03-HU13; E13-HU14 era E08-HU03; E13-HU15, E08-HU04, y
E13-HU16, E08-HU01. Están
pendientes de revisar: antes de volver a validarlas hay que comprobar que siguen siendo coherentes con E03 a E12 tal
como se hayan implementado.

Orden de implementación propuesto: E13-HU01 a E13-HU04 (el profesor tiene sus cursos con alumnos), después E13-HU08 y
E13-HU05 con E13-HU14 a E13-HU16, E13-HU07 y E13-HU06 y, por último, E13-HU11 a E13-HU13, E13-HU09 y E13-HU10.

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0015: Varios administradores](../../adr-negocio.md#adr-n-0015-varios-administradores)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)
- [ADR-N-0023: Seguimiento e historial: vistas del alumno y del profesor](../../adr-negocio.md#adr-n-0023-seguimiento-e-historial-vistas-del-alumno-y-del-profesor)
- [ADR-N-0026: La gestión de cursos se aplaza: primera fase con un curso de pruebas](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)

## Dudas abiertas

- Revisar las dieciséis historias (estado «Pendiente de revisar») antes de validarlas de nuevo.
- Qué pasa con el curso y los alumnos de pruebas de E03 al llegar esta épica (duda abierta en E03-HU14).
- Las dudas pendientes de cada historia están en su apartado «Dudas abiertas».
