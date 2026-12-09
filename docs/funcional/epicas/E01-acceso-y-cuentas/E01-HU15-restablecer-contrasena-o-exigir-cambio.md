# E01-HU15 — Restablecer o fijar la contraseña, o exigir su cambio

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Media |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** restablecer la contraseña de una cuenta, fijarle una nueva o exigir que se cambie
en el siguiente acceso **para** ayudar a quien no puede entrar o proteger una cuenta cuya contraseña puede conocer otra
persona.

## Descripción

La plataforma ya permite restablecer la contraseña y exigir su cambio. Fijar una contraseña nueva a mano sirve
cuando la persona no puede recibir correos. Restablecer sirve, por ejemplo, cuando la invitación no ha llegado o la
persona no consigue recuperar la contraseña por sí misma (E01-HU04). Exigir el cambio sirve cuando la contraseña puede
conocerla otra persona.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Restablecer: la plataforma genera al azar una contraseña temporal, la envía al correo de la cuenta y pone la marca de cambio obligatorio. La contraseña anterior deja de servir. |
| R2 | Exigir el cambio: la cuenta queda con la marca de cambio obligatorio, sin cambiar la contraseña. |
| R3 | Con cualquiera de las tres acciones se cierran las sesiones abiertas de la cuenta. |
| R4 | El correo se envía en el idioma configurado en la instalación. |
| R5 | Si es una cuenta de Google (con una cuenta de Google vinculada o, si la instalación tiene dominios de Google habilitados, con un correo de uno de ellos), en el correo de restablecimiento se indica que se cambia la contraseña de acceso a la plataforma, no la de Google. |
| R6 | Las tres acciones solo afectan al acceso con contraseña: quien entra con Google no tiene que cambiarla (E01-HU03). |
| R7 | Fijar una contraseña nueva: el administrador la escribe dos veces y elige si la persona tiene que cambiarla en su siguiente acceso con contraseña. No se envía ningún correo y la contraseña anterior deja de servir. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Restablecer la contraseña solo está disponible si la plataforma tiene el envío de correo activado. |
| RN2 | El administrador no ve la contraseña temporal. |
| RN3 | No cambian la situación de la cuenta: una cuenta inactiva sigue inactiva. |
| RN4 | Fijar una contraseña nueva no depende del envío de correo: el administrador la comunica a la persona por su cuenta. |
| RN5 | La contraseña fijada tiene que cumplir los requisitos de seguridad de la plataforma. |

## Criterios de aceptación

### CA1: Restablecer la contraseña

- **Dado** una cuenta
- **Cuando** restablezco su contraseña
- **Entonces** la persona recibe por correo una contraseña temporal, la anterior ya no sirve y, al entrar, se le pide cambiarla

### CA2: Exigir el cambio

- **Dado** una cuenta
- **Cuando** exijo que cambie la contraseña
- **Entonces** la persona entra con su contraseña de siempre y se le pide una nueva antes de seguir

### CA3: Sesiones abiertas

- **Dado** que la persona tiene la sesión abierta
- **Cuando** restablezco su contraseña o exijo que la cambie
- **Entonces** su sesión se cierra en un plazo breve y tiene que volver a entrar

### CA4: Sin envío de correo

- **Dado** que la plataforma no tiene el envío de correo activado
- **Cuando** abro las acciones de una cuenta
- **Entonces** no se ofrece restablecer la contraseña, pero sí fijar una nueva y exigir su cambio

### CA5: Cuenta de Google

- **Dado** una cuenta de Google
- **Cuando** restablezco su contraseña
- **Entonces** el correo indica que la contraseña nueva es la de acceso a la plataforma, no la de Google, y la persona puede seguir entrando con Google sin cambiarla

### CA6: Fijar una contraseña nueva

- **Dado** una cuenta
- **Cuando** le fijo una contraseña nueva válida, escrita dos veces, y elijo que tenga que cambiarla
- **Entonces** no se envía ningún correo, la anterior ya no sirve y, al entrar con la nueva, se le pide cambiarla

### CA7: Contraseña fijada no válida

- **Dado** que estoy fijando una contraseña nueva
- **Cuando** las dos no coinciden o no cumplen los requisitos de seguridad
- **Entonces** veo un mensaje que explica el problema y la contraseña no cambia

## Fuera de alcance

- Que el profesor restablezca la contraseña de sus alumnos.

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0011: Cuenta mínima sin desvincular Google y gestión de cuentas por el administrador y el profesor](../../adr-negocio.md#adr-n-0011-cuenta-mínima-sin-desvincular-google-y-gestión-de-cuentas-por-el-administrador-y-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| En una cuenta sin contraseña (de un dominio de Google del centro), ¿se ofrecen estas acciones? | Responsable de producto | Ya no hay cuentas sin contraseña: se ofrecen en todas (ADR-N-0009). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Duda resuelta: todas las cuentas tienen contraseña; aviso en las cuentas de Google | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | El administrador puede fijar a mano una contraseña nueva, con o sin cambio obligatorio | Enric Miralles (redacción asistida por IA) |
