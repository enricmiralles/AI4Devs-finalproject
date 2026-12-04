# E01 — Acceso y cuentas

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Alta |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-04 |

## Objetivo de negocio

Que solo entren en la plataforma las personas que el administrador o un profesor han dado de alta, con un acceso
sencillo para alumnos menores de edad que usan la cuenta de correo de su centro. Es la base de todas las demás épicas.

## Perfiles implicados

- Administrador
- Profesor
- Alumno

## Alcance

### Incluido

- El perfil de profesor.
- El administrador da de alta a un profesor, o da el perfil de profesor a una persona que ya tiene cuenta.
- El profesor da de alta la cuenta de un alumno. Asociarlo a su clase es parte de E03.
- Al darle de alta, la persona recibe por correo una contraseña provisional y tiene que cambiarla en su primer
  acceso.
- Acceso con la cuenta de Google del centro, solo para quien ya tiene cuenta en la plataforma.
- Quien entra con Google sin tener cuenta ve un mensaje que le dice que hable con su profesor, y no se le crea ninguna
  cuenta.
- No se pide confirmar el correo.

### Fuera de alcance

- Que alguien se registre por su cuenta, sea alumno o profesor.
- Importar alumnos desde el centro o unirse a una clase con un código.

## Historias de usuario

Pendientes de redactar.

## Decisiones relacionadas

- [ADR-N-0003: Alta de cuentas sin autorregistro](../../adr-negocio.md#adr-n-0003-alta-de-cuentas-sin-autorregistro)

## Dudas abiertas

- Parte de lo necesario ya existe en la plataforma: el alta de cuentas por el administrador, el envío de la
  contraseña provisional, el cambio obligatorio de contraseña y el acceso con Google. Lo nuevo es el perfil de
  profesor, que el profesor pueda dar de alta cuentas, quitar el autorregistro y que el mensaje de quien entra con
  Google sin cuenta remita al profesor.
