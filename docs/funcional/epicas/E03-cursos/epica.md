# E03 — Cursos

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Alta |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-10 |

## Objetivo de negocio

Que el profesor organice a sus alumnos en cursos, de modo que cada alumno trabaje con las rondas de su curso y el
profesor solo vea los datos de sus alumnos.

## Perfiles implicados

- Profesor
- Alumno
- Administrador (consulta todos los cursos y los pasa de un profesor a otro)

## Alcance

### Incluido

- El profesor crea sus cursos, con un nombre que no repite entre sus cursos, y les cambia el nombre. Puede borrar un
  curso que nunca ha tenido alumnos ni rondas.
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
| [E03-HU01](E03-HU01-crear-y-consultar-mis-cursos.md) | Crear y consultar mis cursos | Alta | Pendiente de validar |
| [E03-HU02](E03-HU02-invitar-a-un-alumno-nuevo.md) | Invitar a un alumno nuevo a mi curso | Alta | Pendiente de validar |
| [E03-HU03](E03-HU03-anadir-a-quien-ya-tiene-cuenta.md) | Añadir a mi curso a alguien que ya tiene cuenta | Alta | Pendiente de validar |
| [E03-HU04](E03-HU04-consultar-los-alumnos-de-mi-curso.md) | Consultar los alumnos de mi curso | Alta | Pendiente de validar |
| [E03-HU05](E03-HU05-dar-de-baja-a-un-alumno.md) | Dar de baja a un alumno de mi curso | Media | Pendiente de validar |
| [E03-HU06](E03-HU06-corregir-el-nombre-de-un-alumno.md) | Corregir el nombre y los apellidos de un alumno | Baja | Pendiente de validar |
| [E03-HU07](E03-HU07-desactivar-reactivar-y-desbloquear-a-un-alumno.md) | Desactivar, reactivar y desbloquear a un alumno | Media | Pendiente de validar |
| [E03-HU08](E03-HU08-finalizar-un-curso.md) | Finalizar un curso | Alta | Pendiente de validar |
| [E03-HU09](E03-HU09-reabrir-un-curso-finalizado.md) | Reabrir un curso finalizado | Baja | Pendiente de validar |
| [E03-HU10](E03-HU10-borrar-un-curso-vacio.md) | Borrar un curso sin uso | Baja | Pendiente de validar |
| [E03-HU11](E03-HU11-consultar-todos-los-cursos.md) | Consultar todos los cursos | Media | Pendiente de validar |
| [E03-HU12](E03-HU12-pasar-un-curso-a-otro-profesor.md) | Pasar un curso a otro profesor | Media | Pendiente de validar |
| [E03-HU13](E03-HU13-perfil-de-profesor-con-cursos-activos.md) | No quitar el perfil de profesor a quien tiene cursos activos | Media | Pendiente de validar |

Orden de implementación propuesto: E03-HU01 a E03-HU04 (el profesor tiene su curso con alumnos, lo mínimo para el
piloto), después E03-HU08 y E03-HU05, E03-HU07 y E03-HU06 y, por último, E03-HU11 a E03-HU13, E03-HU09 y E03-HU10. Lo
relativo a las rondas en E03-HU05, E03-HU08 a E03-HU10 se puede validar del todo cuando estén las rondas (E04), y lo
que ve el alumno de sus cursos pasados, con el historial (E08).

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella) (sustituye a [ADR-N-0006](../../adr-negocio.md#adr-n-0006-alta-de-cuentas-por-invitación-o-con-contraseña-permanente))
- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas) (sustituye a [ADR-N-0011](../../adr-negocio.md#adr-n-0011-cuenta-mínima-sin-desvincular-google-y-gestión-de-cuentas-por-el-administrador-y-el-profesor))
- [ADR-N-0015: Varios administradores](../../adr-negocio.md#adr-n-0015-varios-administradores)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

Las dudas pendientes están en cada historia, en su apartado «Dudas abiertas». Las que tenía la épica se han resuelto
así ([ADR-N-0017](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)):

- Un alumno que ya está en otro curso activo no se puede añadir a otro (E03-HU03).
- El profesor ve el nombre, los apellidos, el correo y la situación de la cuenta de sus alumnos (E03-HU04) y corrige su
  nombre y sus apellidos (E03-HU06).
- El profesor desactiva, reactiva y desbloquea solo a los alumnos de sus cursos activos, y nunca cuentas con el perfil
  de profesor o de administrador (E03-HU07).
- No se puede quitar el perfil de profesor a quien tiene cursos activos; sus cursos finalizados se conservan y el
  administrador puede pasarlas a otro profesor (E03-HU12, E03-HU13).
