# E03 — Clases

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Alta |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-09 |

## Objetivo de negocio

Que el profesor organice a sus alumnos en clases, de modo que cada alumno trabaje con las rondas de su clase y el
profesor solo vea los datos de sus alumnos.

## Perfiles implicados

- Profesor
- Alumno

## Alcance

### Incluido

- El profesor crea sus clases.
- El profesor invita a un alumno a una clase por su correo. Si el correo no tiene cuenta, se crea por invitación, con
  la contraseña temporal por correo y la marca de cambio obligatorio (E01-HU06), sea cual sea el dominio de su correo.
  Si ya tiene cuenta, se reutiliza y se vincula a la clase. No se avisa a quien ya
  tenía cuenta.
- La cuenta que crea el profesor no tiene ningún perfil: es alumno porque tiene una clase asignada.
- El profesor puede dar de baja a un alumno de su clase; el alumno conserva su cuenta.
- El profesor puede desactivar y reactivar a sus alumnos (E01-HU13): una cuenta inactiva no puede entrar.
- No se puede quitar el perfil de profesor a quien tiene clases activas (completa E01-HU09).
- Un alumno solo está en una clase activa a la vez, pero conserva las clases de cursos anteriores.
- Al terminar el curso, el profesor da la clase por finalizada.

### Fuera de alcance

- Varios centros.
- Que el alumno se una a una clase por su cuenta.
- Que el profesor cree cuentas con contraseña permanente o restablezca la contraseña de sus alumnos
  (lo hace el administrador, E01).

## Historias de usuario

Pendientes de redactar.

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella) (sustituye a [ADR-N-0006](../../adr-negocio.md#adr-n-0006-alta-de-cuentas-por-invitación-o-con-contraseña-permanente))
- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0011: Cuenta mínima sin desvincular Google y gestión de cuentas por el administrador y el profesor](../../adr-negocio.md#adr-n-0011-cuenta-mínima-sin-desvincular-google-y-gestión-de-cuentas-por-el-administrador-y-el-profesor) (sustituye a [ADR-N-0011](../../adr-negocio.md#adr-n-0011-cuenta-mínima-sin-desvincular-google-y-gestión-de-cuentas-por-el-administrador-y-el-profesor))

## Dudas abiertas

- Qué pasa si el profesor añade a su clase a un alumno que ya está en otra clase activa.
- Qué puede consultar o editar el profesor de las cuentas de sus alumnos (E01-HU14).
- A qué alumnos puede desactivar el profesor (por ejemplo, solo los de sus clases activas, y nunca cuentas de profesor
  o de administrador).
- Qué pasa con las clases de un profesor al que se le quita el perfil, y con las clases y los resultados de un alumno
  cuya cuenta se elimina (E01-HU09, E01-HU16).
