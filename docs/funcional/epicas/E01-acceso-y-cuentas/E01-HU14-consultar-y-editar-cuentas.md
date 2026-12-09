# E01-HU14 — Consultar y editar las cuentas

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** consultar todas las cuentas y corregir el nombre y los apellidos de cualquiera
**para** mantener al día los datos de las personas, que ellas no pueden editar.

## Descripción

La plataforma ya tiene la gestión de usuarios. Como «Mi cuenta» ya no permite editar los datos (E01-HU05), el
administrador es quien los corrige. De cada cuenta solo se guardan los datos imprescindibles: correo, nombre y
apellidos.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El listado de usuarios muestra de cada cuenta el correo, el nombre, los apellidos, sus perfiles y su situación (activa, inactiva o bloqueada temporalmente). |
| R2 | El listado se puede filtrar por situación, por perfil y por un texto que se busca en el correo, el nombre y los apellidos. |
| R3 | El administrador puede corregir el nombre y los apellidos de una cuenta. |
| R4 | No se pide ni se guarda el teléfono. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Solo el administrador ve el listado de todas las cuentas. El profesor solo verá a los alumnos de sus clases (E03). |
| RN2 | De cada cuenta solo se guardan el correo, el nombre y los apellidos ([ADR-N-0008](../../adr-negocio.md#adr-n-0008-cuenta-mínima-y-desactivación-de-cuentas)). |
| RN3 | La búsqueda por texto no distingue mayúsculas de minúsculas. |

## Criterios de aceptación

### CA1: Listado

- **Dado** que soy administrador
- **Cuando** abro la gestión de usuarios
- **Entonces** veo las cuentas con su correo, nombre, apellidos, perfiles y situación

### CA2: Búsqueda por texto

- **Dado** una cuenta con el nombre «Laura»
- **Cuando** busco «laura»
- **Entonces** la cuenta aparece en el listado

### CA3: Filtro por perfil

- **Dado** que hay cuentas con y sin perfil de profesor
- **Cuando** filtro por el perfil de profesor
- **Entonces** solo veo las cuentas que lo tienen

### CA4: Corregir el nombre

- **Dado** una cuenta con un nombre mal escrito
- **Cuando** corrijo el nombre y los apellidos
- **Entonces** el listado muestra los datos corregidos

### CA5: Sin teléfono

- **Dado** que edito una cuenta
- **Cuando** veo sus datos
- **Entonces** no se me pide el teléfono

## Fuera de alcance

- Cambiar el correo de una cuenta.
- Que el profesor consulte o edite cuentas (E03).

## Decisiones relacionadas

- [ADR-N-0008: Cuenta mínima y desactivación de cuentas](../../adr-negocio.md#adr-n-0008-cuenta-mínima-y-desactivación-de-cuentas)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Si una persona cambia de correo, ¿el administrador puede cambiárselo, o se le crea una cuenta nueva? | Responsable de producto | |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
