# E03 — Clases

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Alta |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-10 |

## Objetivo de negocio

Que el profesor organice a sus alumnos en clases, de modo que cada alumno trabaje con las rondas de su clase y el
profesor solo vea los datos de sus alumnos.

## Perfiles implicados

- Profesor
- Alumno
- Administrador (consulta todas las clases y las pasa de un profesor a otro)

## Alcance

### Incluido

- El profesor crea sus clases, con un nombre que no repite entre sus clases, y les cambia el nombre. Puede borrar una
  clase que nunca ha tenido alumnos ni rondas.
- El profesor invita a un alumno a una clase por su correo. Si el correo no tiene cuenta, se crea por invitación, con
  la contraseña temporal por correo y la marca de cambio obligatorio (E01-HU06), sea cual sea el dominio de su correo.
  Si ya tiene cuenta, se reutiliza y se vincula a la clase, también si está inactiva (el profesor puede reactivarla).
  No se avisa a quien ya tenía cuenta.
- La cuenta que crea el profesor no tiene ningún perfil: es alumno porque tiene una clase asignada.
- Un alumno solo está en una clase activa a la vez, pero conserva las clases de cursos anteriores. Si ya está en otra
  clase activa, no se puede añadir a una nueva: quien lleva esa clase tiene que darlo de baja antes.
- El profesor ve los alumnos de sus clases, con el nombre, los apellidos, el correo y la situación de su cuenta.
- El profesor puede dar de baja a un alumno de su clase: el alumno conserva su cuenta y la clase como clase pasada, y el
  profesor sigue viendo sus resultados.
- El profesor puede corregir el nombre y los apellidos de los alumnos de sus clases activas, y desactivar, reactivar y
  desbloquear sus cuentas (E01-HU13): una cuenta inactiva no puede entrar. Nunca sobre cuentas con el perfil de profesor o de
  administrador.
- Al terminar el curso, el profesor da la clase por finalizada: sus rondas dejan de admitir pruebas y sus alumnos
  quedan libres para otra clase activa. Puede reabrirla si se ha equivocado.
- El administrador consulta todas las clases y puede pasar una clase a otro profesor.
- No se puede quitar el perfil de profesor a quien tiene clases activas (completa E01-HU09).

### Fuera de alcance

- Varios centros.
- Que el alumno se una a una clase por su cuenta.
- Que el profesor cree cuentas con contraseña permanente, cambie el correo de sus alumnos o restablezca su contraseña
  (lo hace el administrador, E01).
- Clases con varios profesores a la vez.
- Dar de alta o importar varios alumnos a la vez.

## Historias de usuario

| Historia | Título | Prioridad | Estado |
|---|---|---|---|
| [E03-HU01](E03-HU01-crear-y-consultar-mis-clases.md) | Crear y consultar mis clases | Alta | Pendiente de validar |
| [E03-HU02](E03-HU02-invitar-a-un-alumno-nuevo.md) | Invitar a un alumno nuevo a mi clase | Alta | Pendiente de validar |
| [E03-HU03](E03-HU03-anadir-a-quien-ya-tiene-cuenta.md) | Añadir a mi clase a alguien que ya tiene cuenta | Alta | Pendiente de validar |
| [E03-HU04](E03-HU04-consultar-los-alumnos-de-mi-clase.md) | Consultar los alumnos de mi clase | Alta | Pendiente de validar |
| [E03-HU05](E03-HU05-dar-de-baja-a-un-alumno.md) | Dar de baja a un alumno de mi clase | Media | Pendiente de validar |
| [E03-HU06](E03-HU06-corregir-el-nombre-de-un-alumno.md) | Corregir el nombre y los apellidos de un alumno | Baja | Pendiente de validar |
| [E03-HU07](E03-HU07-desactivar-reactivar-y-desbloquear-a-un-alumno.md) | Desactivar, reactivar y desbloquear a un alumno | Media | Pendiente de validar |
| [E03-HU08](E03-HU08-finalizar-una-clase.md) | Finalizar una clase | Alta | Pendiente de validar |
| [E03-HU09](E03-HU09-reabrir-una-clase-finalizada.md) | Reabrir una clase finalizada | Baja | Pendiente de validar |
| [E03-HU10](E03-HU10-borrar-una-clase-vacia.md) | Borrar una clase sin uso | Baja | Pendiente de validar |
| [E03-HU11](E03-HU11-consultar-todas-las-clases.md) | Consultar todas las clases | Media | Pendiente de validar |
| [E03-HU12](E03-HU12-pasar-una-clase-a-otro-profesor.md) | Pasar una clase a otro profesor | Media | Pendiente de validar |
| [E03-HU13](E03-HU13-perfil-de-profesor-con-clases-activas.md) | No quitar el perfil de profesor a quien tiene clases activas | Media | Pendiente de validar |

Orden de implementación propuesto: E03-HU01 a E03-HU04 (el profesor tiene su clase con alumnos, lo mínimo para el
piloto), después E03-HU08 y E03-HU05, E03-HU07 y E03-HU06 y, por último, E03-HU11 a E03-HU13, E03-HU09 y E03-HU10. Lo
relativo a las rondas en E03-HU05, E03-HU08 a E03-HU10 se puede validar del todo cuando estén las rondas (E04), y lo
que ve el alumno de sus clases pasadas, con el historial (E08).

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella) (sustituye a [ADR-N-0006](../../adr-negocio.md#adr-n-0006-alta-de-cuentas-por-invitación-o-con-contraseña-permanente))
- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas) (sustituye a [ADR-N-0011](../../adr-negocio.md#adr-n-0011-cuenta-mínima-sin-desvincular-google-y-gestión-de-cuentas-por-el-administrador-y-el-profesor))
- [ADR-N-0015: Varios administradores](../../adr-negocio.md#adr-n-0015-varios-administradores)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

Las dudas pendientes están en cada historia, en su apartado «Dudas abiertas». Las que tenía la épica se han resuelto
así ([ADR-N-0017](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)):

- Un alumno que ya está en otra clase activa no se puede añadir a otra (E03-HU03).
- El profesor ve el nombre, los apellidos, el correo y la situación de la cuenta de sus alumnos (E03-HU04) y corrige su
  nombre y sus apellidos (E03-HU06).
- El profesor desactiva, reactiva y desbloquea solo a los alumnos de sus clases activas, y nunca cuentas con el perfil
  de profesor o de administrador (E03-HU07).
- No se puede quitar el perfil de profesor a quien tiene clases activas; sus clases finalizadas se conservan y el
  administrador puede pasarlas a otro profesor (E03-HU12, E03-HU13).
