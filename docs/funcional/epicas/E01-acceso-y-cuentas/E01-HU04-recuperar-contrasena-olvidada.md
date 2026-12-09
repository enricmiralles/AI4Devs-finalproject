# E01-HU04 — Recuperar la contraseña olvidada

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Administrador, Profesor, Alumno |
| Validada por | — |

## Historia

**Como** usuario que ha olvidado su contraseña, **quiero** pedir desde la página de inicio de sesión un correo para
restablecerla **para** volver a entrar sin depender del profesor ni del administrador.

## Descripción

La plataforma ya lo permite: la página de inicio de sesión tiene el enlace «¿Has olvidado tu contraseña?», que envía al
correo de la cuenta un mensaje para fijar una contraseña nueva. Solo funciona si la plataforma tiene el envío de
correo activado.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | La página de inicio de sesión ofrece el enlace «¿Has olvidado tu contraseña?». |
| R2 | El enlace pide el correo de la cuenta. |
| R3 | Si el correo tiene cuenta, se le envía un mensaje con un enlace para fijar una contraseña nueva. |
| R4 | La respuesta en pantalla es la misma tanto si el correo tiene cuenta como si no. |
| R5 | El enlace del correo solo sirve una vez y caduca pasado un tiempo. |
| R6 | Después de fijar la contraseña nueva, la persona entra con ella y la anterior deja de servir. |
| R7 | El correo se envía en el idioma configurado en la instalación. |
| R8 | Si es una cuenta de Google (con una cuenta de Google vinculada o, si la instalación tiene dominios de Google habilitados, con un correo de uno de ellos), en el correo y en la página para fijar la contraseña nueva se indica que se cambia la contraseña de acceso a la plataforma, no la de Google. |
| R9 | Si ya se ha enviado un enlace a ese correo y todavía no ha caducado, no se envía otro: se indica que ya se ha enviado y que en unos minutos se podrá pedir de nuevo. Para no revelar si el correo tiene cuenta, se muestra el mismo mensaje tanto si lo tiene como si no. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Sin envío de correo activado, la página de inicio de sesión no ofrece el enlace. |
| RN2 | La contraseña nueva tiene que cumplir los requisitos de seguridad de la plataforma. |
| RN3 | Fijar una contraseña nueva quita la marca de cambio obligatorio, porque ya la ha elegido la persona. |
| RN4 | Restablecer la contraseña no reactiva una cuenta inactiva. |

## Criterios de aceptación

### CA1: Enlace disponible

- **Dado** que la plataforma tiene el envío de correo activado
- **Cuando** abro la página de inicio de sesión
- **Entonces** veo el enlace «¿Has olvidado tu contraseña?»

### CA2: Correo con cuenta

- **Dado** que mi correo tiene cuenta
- **Cuando** pido restablecer la contraseña con él
- **Entonces** veo un mensaje que indica que, si el correo tiene cuenta, recibiré las instrucciones, y recibo el correo

### CA3: Correo sin cuenta

- **Dado** un correo que no tiene cuenta
- **Cuando** se pide restablecer la contraseña con él
- **Entonces** se ve el mismo mensaje que en CA2 y no se envía ningún correo

### CA4: Contraseña nueva

- **Dado** que he recibido el correo para restablecer la contraseña
- **Cuando** abro su enlace y escribo una contraseña nueva válida
- **Entonces** puedo entrar con la contraseña nueva y la anterior ya no sirve

### CA5: Enlace ya usado o caducado

- **Dado** un enlace de restablecimiento que ya se ha usado o ha caducado
- **Cuando** lo abro e intento fijar una contraseña nueva
- **Entonces** veo un mensaje que indica que el enlace no es válido y la contraseña no cambia

### CA6: Cuenta de Google

- **Dado** que mi cuenta es una cuenta de Google
- **Cuando** pido restablecer la contraseña y abro el enlace del correo
- **Entonces** el correo y la página indican que cambio la contraseña de acceso a la plataforma, no la de Google

### CA7: Enlace todavía vigente

- **Dado** que hace poco he pedido restablecer la contraseña y el enlace que se me envió todavía no ha caducado
- **Cuando** vuelvo a pedirlo con el mismo correo
- **Entonces** no se envía otro correo y veo un mensaje que indica que ya se ha enviado y que en unos minutos podré pedirlo de nuevo

## Fuera de alcance

- Que el profesor restablezca la contraseña de sus alumnos.
- Recuperar el acceso sin correo (lo resuelve el administrador, E01-HU15).

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0011: Cuenta mínima sin desvincular Google y gestión de cuentas por el administrador y el profesor](../../adr-negocio.md#adr-n-0011-cuenta-mínima-sin-desvincular-google-y-gestión-de-cuentas-por-el-administrador-y-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Una cuenta de un dominio de Google del centro no tiene contraseña (E01-HU10, eliminada). Si pide restablecerla, ¿se le envía un correo que le recuerda entrar con Google, o no se envía nada? | Responsable de producto | Ya no hay cuentas sin contraseña (ADR-N-0009): recibe el correo de siempre, con el aviso de R8. |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Duda resuelta: todas las cuentas tienen contraseña; aviso en las cuentas de Google | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | No se reenvía el enlace mientras el anterior siga vigente (R9, CA7) | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Se indica que E01-HU10 está eliminada | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Perfil con los perfiles del PRD, según la plantilla | Enric Miralles (redacción asistida por IA) |
