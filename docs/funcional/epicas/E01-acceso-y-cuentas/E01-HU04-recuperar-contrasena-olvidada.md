# E01-HU04 — Recuperar la contraseña olvidada

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Implementada |
| Prioridad | Alta |
| Perfil | Administrador, Profesor, Alumno |
| Validada por | Enric Miralles (2026-12-13) |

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
| R3 | Si el correo tiene cuenta y esta no está pendiente de confirmar el correo, se le envía un mensaje con un enlace para fijar una contraseña nueva. |
| R4 | La respuesta en pantalla es la misma tanto si el correo tiene cuenta como si no (con la excepción de RN6). |
| R5 | El enlace del correo solo sirve una vez y caduca pasado un tiempo. |
| R6 | Después de fijar la contraseña nueva, la persona entra con ella y la anterior deja de servir. |
| R7 | El correo se envía en el idioma configurado en la instalación. |
| R8 | *Movido a [E10-HU04](../E10-acceso-con-google/E10-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md) (R1): aviso de que es la contraseña de la plataforma en las cuentas de Google.* |
| R9 | Si ya se ha enviado un enlace a ese correo y todavía no ha caducado, no se envía otro: se indica que ya se ha enviado y que en unos minutos se podrá pedir de nuevo. |
| R10 | Un enlace deja de ser válido, además de al usarlo o al caducar, cuando se cambia la contraseña de la cuenta por otra vía (E01-HU03, E01-HU05, E01-HU15) o cuando se cambia su correo (E01-HU14). |
| R11 | Al fijar la contraseña nueva se cierran, como mucho en el minuto siguiente, las demás sesiones que la cuenta tuviera abiertas y se levanta el bloqueo temporal, si lo hubiera (E01-HU02 R8). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Sin envío de correo activado, la página de inicio de sesión no ofrece el enlace. |
| RN2 | La contraseña nueva tiene que tener al menos 6 caracteres. No se exige nada más. |
| RN3 | Fijar una contraseña nueva quita la marca de cambio obligatorio, porque ya la ha elegido la persona. |
| RN4 | Restablecer la contraseña no reactiva una cuenta inactiva. |
| RN5 | Una cuenta pendiente de confirmar el correo no recibe el correo de restablecimiento, aunque la persona ve el mismo mensaje (R4): no puede recuperar la contraseña por sí misma y se lo pide al administrador (E01-HU14, E01-HU15). |
| RN6 | Excepción aceptada: el mensaje de «ya se ha enviado» (R9) solo lo ven los correos que tienen una cuenta con un enlace vigente, así que revela que ese correo tiene cuenta (como el bloqueo temporal, E01-HU01 RN5). |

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

*Movido a [E10-HU04](../E10-acceso-con-google/E10-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md) (CA2).*

### CA7: Enlace todavía vigente

- **Dado** que hace poco he pedido restablecer la contraseña y el enlace que se me envió todavía no ha caducado
- **Cuando** vuelvo a pedirlo con el mismo correo
- **Entonces** no se envía otro correo y veo un mensaje que indica que ya se ha enviado y que en unos minutos podré pedirlo de nuevo

### CA8: Cuenta pendiente de confirmar el correo

- **Dado** que la instalación exige confirmar el correo y mi cuenta todavía no lo ha confirmado
- **Cuando** pido restablecer la contraseña con mi correo
- **Entonces** veo el mismo mensaje que en CA2 y no recibo ningún correo

### CA9: Enlace anterior a otro cambio de contraseña

- **Dado** que he recibido un enlace para restablecer la contraseña y, después, el administrador me ha restablecido o fijado una contraseña
- **Cuando** abro el enlace del correo
- **Entonces** veo un mensaje que indica que el enlace no es válido y la contraseña no cambia

### CA10: Sesiones abiertas

- **Dado** que tengo una sesión abierta en otro dispositivo
- **Cuando** fijo una contraseña nueva con el enlace del correo
- **Entonces** la sesión del otro dispositivo se cierra, como mucho en el minuto siguiente

## Fuera de alcance

- Que el profesor restablezca la contraseña de sus alumnos.
- Recuperar el acceso sin correo (lo resuelve el administrador, E01-HU15).

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)
- [ADR-N-0013: El acceso con Google pasa a una épica propia, la última en implementarse](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Una cuenta de un dominio de Google del centro no tiene contraseña (E01-HU10, eliminada). Si pide restablecerla, ¿se le envía un correo que le recuerda entrar con Google, o no se envía nada? | Responsable de producto | Ya no hay cuentas sin contraseña (ADR-N-0009): recibe el correo de siempre. El aviso de las cuentas de Google se ha movido a E10-HU04 (R1). |
| Una cuenta pendiente de confirmar el correo, ¿puede recuperar la contraseña por sí misma? | Responsable de producto | No: queda en manos del administrador (RN5). |
| El mensaje de «ya se ha enviado» distingue las cuentas que existen de las que no, ¿se acepta? | Responsable de producto | Sí, como excepción (RN6). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Duda resuelta: todas las cuentas tienen contraseña; aviso en las cuentas de Google | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | No se reenvía el enlace mientras el anterior siga vigente (R9, CA7) | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Se indica que E01-HU10 está eliminada | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Perfil con los perfiles del PRD, según la plantilla | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Revisión de casos límite: contraseña de 6 caracteres (RN2), cuenta pendiente sin correo de restablecimiento (RN5, CA8), enlaces obsoletos (R10, CA9), sesiones y bloqueo (R11, CA10), excepción aceptada del mensaje «ya se ha enviado» (RN6) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Solo cuentas locales: el aviso de las cuentas de Google se mueve a E09-HU04 (R8, CA6; ADR-N-0013) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Enlace a la decisión vigente (ADR-N-0012 sustituye a ADR-N-0011) | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | El cierre de las demás sesiones pasa de «al momento» a «como mucho en el minuto siguiente» (R11, CA10), para reflejar lo implementado y alinearlo con la spec de OpenSpec | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | Pasa a Implementada | Enric Miralles (redacción asistida por IA) |
