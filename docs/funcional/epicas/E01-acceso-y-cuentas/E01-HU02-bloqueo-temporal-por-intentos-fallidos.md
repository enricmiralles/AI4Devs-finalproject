# E01-HU02 — Bloqueo temporal por intentos fallidos

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Cualquier usuario (administrador, profesor, alumno) |
| Validada por | — |

## Historia

**Como** usuario con cuenta, **quiero** que mi cuenta se bloquee durante un tiempo después de varios intentos con una
contraseña incorrecta **para** que nadie pueda entrar en ella probando contraseñas.

## Descripción

La plataforma ya bloquea temporalmente las cuentas tras varios intentos fallidos. El bloqueo temporal es distinto de
una cuenta inactiva: se levanta solo al pasar el tiempo, sin que nadie intervenga. Hoy son 5 intentos y 15 minutos.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Tras un número de intentos seguidos con una contraseña incorrecta, la cuenta queda bloqueada durante un tiempo. |
| R2 | El número de intentos y la duración del bloqueo son ajustes de cada instalación. |
| R3 | Mientras dura el bloqueo, la persona no entra aunque escriba la contraseña correcta, y ve un mensaje que indica que la cuenta está bloqueada temporalmente y que lo intente más tarde. |
| R4 | Pasado el tiempo del bloqueo, la persona puede volver a entrar sin que nadie intervenga. |
| R5 | Un acceso correcto antes de llegar al límite vuelve a contar los intentos desde cero. |
| R6 | El administrador puede levantar el bloqueo antes de tiempo (E01-HU13). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | El bloqueo temporal y la cuenta inactiva son situaciones distintas: el primero se levanta solo; la segunda, solo cuando se reactiva la cuenta ([ADR-N-0008](../../adr-negocio.md#adr-n-0008-cuenta-mínima-y-desactivación-de-cuentas)). |
| RN2 | Solo cuentan los intentos con contraseña. |

## Criterios de aceptación

### CA1: Se alcanza el límite de intentos

- **Dado** que he escrito una contraseña incorrecta tantas veces seguidas como el límite menos una
- **Cuando** vuelvo a escribir una contraseña incorrecta
- **Entonces** mi cuenta queda bloqueada temporalmente y veo el mensaje de bloqueo temporal

### CA2: Contraseña correcta durante el bloqueo

- **Dado** que mi cuenta está bloqueada temporalmente
- **Cuando** inicio sesión con la contraseña correcta
- **Entonces** no entro y veo el mensaje de bloqueo temporal

### CA3: Fin del bloqueo

- **Dado** que mi cuenta estaba bloqueada temporalmente y ya ha pasado el tiempo del bloqueo
- **Cuando** inicio sesión con la contraseña correcta
- **Entonces** entro en la plataforma

### CA4: Los intentos vuelven a contar desde cero

- **Dado** que he escrito una contraseña incorrecta menos veces que el límite
- **Cuando** inicio sesión con la contraseña correcta
- **Entonces** entro, y un intento fallido posterior vuelve a contar como el primero

## Fuera de alcance

- Avisar a la persona o al administrador del bloqueo.
- Desbloquear la cuenta antes de tiempo (E01-HU13).

## Decisiones relacionadas

- [ADR-N-0008: Cuenta mínima y desactivación de cuentas](../../adr-negocio.md#adr-n-0008-cuenta-mínima-y-desactivación-de-cuentas)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Se puede entrar con Google mientras la cuenta está bloqueada temporalmente? | Responsable de producto | |
| ¿Se mantienen 5 intentos y 15 minutos en el piloto? | Responsable de producto | |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
