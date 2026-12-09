# E01-HU15 — Restablecer la contraseña o exigir su cambio

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Media |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** restablecer la contraseña de una cuenta o exigir que se cambie en el siguiente
acceso **para** ayudar a quien no puede entrar o proteger una cuenta cuya contraseña puede conocer otra persona.

## Descripción

La plataforma ya permite las dos acciones. Restablecer sirve, por ejemplo, cuando la invitación no ha llegado o la
persona no consigue recuperar la contraseña por sí misma (E01-HU04). Exigir el cambio sirve cuando la contraseña puede
conocerla otra persona.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Restablecer: la plataforma genera al azar una contraseña temporal, la envía al correo de la cuenta y pone la marca de cambio obligatorio. La contraseña anterior deja de servir. |
| R2 | Exigir el cambio: la cuenta queda con la marca de cambio obligatorio, sin cambiar la contraseña. |
| R3 | Con cualquiera de las dos acciones se cierran las sesiones abiertas de la cuenta. |
| R4 | El correo se envía en el idioma configurado en la instalación. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Restablecer la contraseña solo está disponible si la plataforma tiene el envío de correo activado. |
| RN2 | El administrador no ve la contraseña temporal. |
| RN3 | No cambian la situación de la cuenta: una cuenta inactiva sigue inactiva. |

## Criterios de aceptación

### CA1: Restablecer la contraseña

- **Dado** una cuenta con contraseña
- **Cuando** restablezco su contraseña
- **Entonces** la persona recibe por correo una contraseña temporal, la anterior ya no sirve y, al entrar, se le pide cambiarla

### CA2: Exigir el cambio

- **Dado** una cuenta con contraseña
- **Cuando** exijo que cambie la contraseña
- **Entonces** la persona entra con su contraseña de siempre y se le pide una nueva antes de seguir

### CA3: Sesiones abiertas

- **Dado** que la persona tiene la sesión abierta
- **Cuando** restablezco su contraseña o exijo que la cambie
- **Entonces** su sesión se cierra en un plazo breve y tiene que volver a entrar

### CA4: Sin envío de correo

- **Dado** que la plataforma no tiene el envío de correo activado
- **Cuando** abro las acciones de una cuenta
- **Entonces** no se ofrece restablecer la contraseña

## Fuera de alcance

- Que el profesor restablezca la contraseña de sus alumnos.
- Fijar a mano una contraseña nueva a una cuenta que ya existe.

## Decisiones relacionadas

- [ADR-N-0006: Alta de cuentas por invitación o con contraseña permanente](../../adr-negocio.md#adr-n-0006-alta-de-cuentas-por-invitación-o-con-contraseña-permanente)
- [ADR-N-0008: Cuenta mínima y desactivación de cuentas](../../adr-negocio.md#adr-n-0008-cuenta-mínima-y-desactivación-de-cuentas)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| En una cuenta sin contraseña (de un dominio de Google del centro), ¿se ofrecen estas acciones? | Responsable de producto | |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
