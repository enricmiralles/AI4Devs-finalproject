# E01-HU15 — Restablecer o fijar la contraseña, o exigir su cambio

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Implementada |
| Prioridad | Media |
| Perfil | Administrador |
| Validada por | Enric Miralles (2026-12-14) |

## Historia

**Como** administrador, **quiero** restablecer la contraseña de una cuenta, fijarle una nueva o exigir que se cambie
en el siguiente acceso **para** ayudar a quien no puede entrar o proteger una cuenta cuya contraseña puede conocer otra
persona.

## Descripción

La plataforma ya permite restablecer la contraseña y exigir su cambio. Fijar una contraseña nueva a mano sirve
cuando la persona no puede recibir correos. Restablecer sirve, por ejemplo, cuando la invitación no ha llegado o la
persona no consigue recuperar la contraseña por sí misma (E01-HU04). Exigir el cambio sirve cuando la contraseña puede
conocerla otra persona. El administrador no puede hacer nada de esto en su propia cuenta (E01-HU14 RN6).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Restablecer: la plataforma genera al azar una contraseña temporal, la envía al correo de la cuenta y pone la marca de cambio obligatorio. La contraseña anterior deja de servir. |
| R2 | Exigir el cambio: la cuenta queda con la marca de cambio obligatorio, sin cambiar la contraseña. |
| R3 | Con cualquiera de las tres acciones se cierran las sesiones que la cuenta tuviera abiertas, como mucho en el minuto siguiente. |
| R4 | El correo se envía en el idioma configurado en la instalación. |
| R5 | *Movido a [E10-HU04](../E10-acceso-con-google/E10-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md) (R1): aviso de que es la contraseña de la plataforma en las cuentas de Google.* |
| R6 | *Movido a [E10-HU04](../E10-acceso-con-google/E10-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md) (R5): estas acciones no obligan a cambiar la contraseña a quien entra con Google.* |
| R7 | Fijar una contraseña nueva: el administrador la escribe dos veces y elige si la persona tiene que cambiarla en su siguiente acceso con contraseña. No se envía ningún correo y la contraseña anterior deja de servir. |
| R8 | Restablecer y fijar una contraseña nueva levantan el bloqueo temporal de la cuenta, si lo tuviera (E01-HU02 R8). Exigir el cambio no lo levanta: el bloqueo indica intentos con una contraseña incorrecta, que pueden ser un acceso fraudulento. |
| R9 | Si el correo de restablecimiento no se puede enviar, la contraseña no cambia y el administrador ve un mensaje de error. |
| R10 | Los enlaces de restablecimiento que se hubieran enviado antes dejan de ser válidos (E01-HU04 R10). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Restablecer la contraseña solo está disponible si la plataforma tiene el envío de correo activado. |
| RN2 | El administrador no ve la contraseña temporal. |
| RN3 | No cambian la situación de la cuenta: una cuenta inactiva sigue inactiva. La única excepción es que restablecer la contraseña confirma el correo (RN8). |
| RN4 | Fijar una contraseña nueva no depende del envío de correo: el administrador la comunica a la persona por su cuenta. |
| RN5 | La contraseña fijada tiene que tener al menos 6 caracteres. No se exige nada más. |
| RN6 | El administrador no puede restablecer, fijar ni exigir el cambio de su propia contraseña (E01-HU14 RN6): la cambia desde «Mi cuenta» (E01-HU05). |
| RN7 | Riesgo aceptado: la contraseña temporal no caduca y, si el correo es erróneo, llega a otro buzón; se acepta porque la cuenta no contiene datos sensibles (E01-HU06 RN9). |
| RN8 | Restablecer la contraseña confirma el correo de la cuenta, si estaba pendiente de confirmarlo: la contraseña temporal solo llega a ese buzón, así que quien entra con ella demuestra que es suyo. Fijar una contraseña nueva y exigir el cambio no lo confirman. |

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
- **Cuando** restablezco su contraseña, le fijo una nueva o exijo que la cambie
- **Entonces** su sesión se cierra, como mucho en el minuto siguiente, y tiene que volver a entrar

### CA4: Sin envío de correo

- **Dado** que la plataforma no tiene el envío de correo activado
- **Cuando** abro las acciones de una cuenta
- **Entonces** no se ofrece restablecer la contraseña, pero sí fijar una nueva y exigir su cambio

### CA5: Cuenta de Google

*Movido a [E10-HU04](../E10-acceso-con-google/E10-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md) (CA4).*

### CA6: Fijar una contraseña nueva

- **Dado** una cuenta
- **Cuando** le fijo una contraseña nueva válida, escrita dos veces, y elijo que tenga que cambiarla
- **Entonces** no se envía ningún correo, la anterior ya no sirve y, al entrar con la nueva, se le pide cambiarla

### CA7: Contraseña fijada no válida

- **Dado** que estoy fijando una contraseña nueva
- **Cuando** las dos no coinciden o tienen menos de 6 caracteres
- **Entonces** veo un mensaje que explica el problema y la contraseña no cambia

### CA8: Mi propia cuenta

- **Dado** que soy administrador y estoy en el listado de usuarios
- **Cuando** busco las acciones de mi propia cuenta
- **Entonces** no puedo restablecer ni fijar mi contraseña ni exigir su cambio

### CA9: Cuenta bloqueada temporalmente

- **Dado** una cuenta bloqueada temporalmente por intentos fallidos
- **Cuando** restablezco su contraseña o le fijo una nueva
- **Entonces** la persona puede entrar enseguida con la contraseña nueva

### CA10: Fallo al enviar el correo

- **Dado** que el correo de restablecimiento no se puede enviar
- **Cuando** restablezco la contraseña de una cuenta
- **Entonces** veo un mensaje de error y la contraseña de la cuenta no cambia

### CA11: Restablecer la contraseña de una cuenta pendiente de confirmar el correo

- **Dado** que la instalación exige confirmar el correo y una cuenta pendiente de confirmarlo
- **Cuando** restablezco su contraseña
- **Entonces** la persona recibe la contraseña temporal, su correo queda confirmado y, al entrar con ella, no llega a la página de cuenta pendiente sino que se le pide cambiar la contraseña

## Fuera de alcance

- Que el profesor restablezca la contraseña de sus alumnos.

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0013: El acceso con Google pasa a una épica propia, la última en implementarse](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| En una cuenta sin contraseña (de un dominio de Google del centro), ¿se ofrecen estas acciones? | Responsable de producto | Ya no hay cuentas sin contraseña: se ofrecen en todas (ADR-N-0009). |
| ¿Restablecer o fijar la contraseña levanta el bloqueo temporal? | Responsable de producto | Sí (R8). |
| Si el correo de restablecimiento no se puede enviar, ¿cambia la contraseña? | Responsable de producto | No: la acción es atómica (R9). |
| ¿Restablecer la contraseña confirma el correo de una cuenta pendiente? | Responsable de producto | Sí (RN8). Fijar una contraseña nueva y exigir el cambio, no. |
| ¿Exigir el cambio (sin cambiar la contraseña) levanta también el bloqueo temporal? | Responsable de producto | No: el bloqueo indica intentos con una contraseña incorrecta, que pueden ser un acceso fraudulento por fuerza bruta, aunque la cuenta deba cambiar la contraseña (R8). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Duda resuelta: todas las cuentas tienen contraseña; aviso en las cuentas de Google | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | El administrador puede fijar a mano una contraseña nueva, con o sin cambio obligatorio | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Revisión de casos límite: las sesiones se cierran al momento (R3); restablecer y fijar levantan el bloqueo (R8, CA9); fallo al enviar el correo (R9, CA10); enlaces anteriores invalidados (R10); contraseña de 6 caracteres (RN5); el administrador no la aplica a su propia cuenta (RN6, CA8); riesgo aceptado de la contraseña temporal (RN7) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Solo cuentas locales: lo relativo a Google se mueve a E09-HU04 (R5, R6, CA5; ADR-N-0013) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Enlace a la decisión vigente (ADR-N-0012 sustituye a ADR-N-0011) | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | El cierre de las sesiones pasa de «al momento» a «como mucho en el minuto siguiente» (R3, CA3), como en el resto de historias; duda resuelta: exigir el cambio no levanta el bloqueo temporal (R8) | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | Validada | Enric Miralles |
| 2026-12-14 | Nueva validación: restablecer la contraseña confirma el correo de una cuenta pendiente, como excepción a RN3 (RN8, CA11); fijar y exigir el cambio no lo confirman | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | Pasa a Implementada | Enric Miralles (redacción asistida por IA) |
