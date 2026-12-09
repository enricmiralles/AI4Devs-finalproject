# E01-HU14 — Consultar y editar las cuentas

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** consultar todas las cuentas y corregir el nombre, los apellidos y el correo de
cualquiera **para** mantener al día los datos de las personas, que ellas no pueden editar.

## Descripción

La plataforma ya tiene la gestión de usuarios. Como «Mi cuenta» ya no permite editar los datos (E01-HU05), el
administrador es quien los corrige. De cada cuenta solo se guardan los datos imprescindibles: correo, nombre y
apellidos.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El listado de usuarios muestra de cada cuenta el correo, el nombre, los apellidos, sus perfiles y su situación (activa, inactiva, bloqueada temporalmente o pendiente de confirmar el correo). |
| R2 | El listado se puede filtrar por situación, por perfil y por un texto que se busca en el correo, el nombre y los apellidos. |
| R3 | El administrador puede corregir el nombre y los apellidos (al menos uno) de una cuenta. |
| R4 | No se pide ni se guarda el teléfono. |
| R5 | El administrador puede cambiar el correo de una cuenta, salvo si tiene una cuenta de Google vinculada. |
| R6 | Si la instalación no exige confirmar el correo, el cambio se aplica enseguida y la persona entra con el correo nuevo. |
| R7 | Si la instalación exige confirmar el correo, la cuenta queda pendiente de confirmar, recibe en el correo nuevo el mismo correo de confirmación que una cuenta nueva y no puede entrar hasta confirmarlo. |
| R8 | El administrador puede reenviar el correo de confirmación a cualquier cuenta pendiente de confirmar el correo, sea nueva o por un cambio de correo. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Solo el administrador ve el listado de todas las cuentas. El profesor solo verá a los alumnos de sus clases (E03). |
| RN2 | De cada cuenta solo se guardan el correo, el nombre y los apellidos ([ADR-N-0011](../../adr-negocio.md#adr-n-0011-cuenta-mínima-sin-desvincular-google-y-gestión-de-cuentas-por-el-administrador-y-el-profesor)). |
| RN3 | La búsqueda por texto no distingue mayúsculas de minúsculas. |
| RN4 | El correo de una cuenta con Google vinculado no se puede cambiar ([ADR-N-0011](../../adr-negocio.md#adr-n-0011-cuenta-mínima-sin-desvincular-google-y-gestión-de-cuentas-por-el-administrador-y-el-profesor)). |
| RN5 | El correo nuevo tiene que tener un formato válido, con las mismas reglas que al crear la cuenta (E01-HU06), y no puede ser el de otra cuenta. |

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

### CA6: Cambiar el correo

- **Dado** que la instalación no exige confirmar el correo y una cuenta sin Google vinculado
- **Cuando** cambio su correo por uno que no tiene cuenta
- **Entonces** el listado muestra el correo nuevo y la persona entra con él

### CA7: Cambiar el correo con confirmación

- **Dado** que la instalación exige confirmar el correo y una cuenta sin Google vinculado
- **Cuando** cambio su correo
- **Entonces** la cuenta queda pendiente de confirmar, el correo nuevo recibe el correo de confirmación y la persona no puede entrar hasta confirmarlo

### CA8: Cuenta con Google vinculado

- **Dado** una cuenta con una cuenta de Google vinculada
- **Cuando** voy a cambiar su correo
- **Entonces** no se me permite cambiarlo

### CA9: Correo de otra cuenta

- **Dado** que estoy cambiando el correo de una cuenta
- **Cuando** escribo el correo de otra cuenta
- **Entonces** veo un mensaje que lo indica y el correo no cambia

### CA10: Reenviar el correo de confirmación

- **Dado** una cuenta pendiente de confirmar el correo
- **Cuando** reenvío su correo de confirmación
- **Entonces** la persona recibe un correo nuevo de confirmación y, al confirmarlo, puede entrar

## Fuera de alcance

- Que cada persona cambie su propio correo (E01-HU05).
- Qué puede consultar o editar el profesor de las cuentas de sus alumnos: se decide en E03.

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0011: Cuenta mínima sin desvincular Google y gestión de cuentas por el administrador y el profesor](../../adr-negocio.md#adr-n-0011-cuenta-mínima-sin-desvincular-google-y-gestión-de-cuentas-por-el-administrador-y-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Si una persona cambia de correo, ¿el administrador puede cambiárselo, o se le crea una cuenta nueva? | Responsable de producto | Puede cambiarlo, salvo con Google vinculado; si la instalación exige confirmar el correo, hay que confirmarlo de nuevo (R5 a R7). |
| ¿Se separa el cambio de correo en otra historia? ¿El correo nuevo puede ser el de otra cuenta? | Responsable de producto | Se mantiene una única historia. El correo nuevo no puede ser el de otra cuenta y sigue las reglas de formato del alta (RN5). |
| Como ya no se puede desvincular Google, el correo de una cuenta con Google vinculado no se podrá cambiar nunca. ¿Se acepta, o el administrador puede quitar la vinculación con Google? | Responsable de producto | Se acepta: el correo de una cuenta vinculada no lo cambia nadie, tampoco el administrador (RN4). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Dudas resueltas: apellidos obligatorios; el administrador cambia el correo, salvo con Google vinculado, con confirmación según la instalación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Confirmadas las reglas del cambio de correo; se mantiene como una única historia | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Situación «pendiente de confirmar el correo» y reenvío del correo de confirmación por el administrador | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Dudas resueltas: el correo de una cuenta vinculada no se cambia; lo que puede hacer el profesor se decide en E03 | Enric Miralles (redacción asistida por IA) |
