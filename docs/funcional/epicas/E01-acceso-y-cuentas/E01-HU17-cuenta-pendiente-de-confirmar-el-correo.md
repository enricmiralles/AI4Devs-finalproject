# E01-HU17 — Cuenta pendiente de confirmar el correo

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Implementada |
| Prioridad | Media |
| Perfil | Administrador, Profesor, Alumno |
| Validada por | Enric Miralles (2026-12-14) |

## Historia

**Como** usuario cuya cuenta está pendiente de confirmar el correo, **quiero** que al intentar entrar se me indique y
se me deje pedir otra vez el correo de confirmación **para** poder activar mi cuenta aunque el primer correo se haya
perdido o haya caducado.

## Descripción

Solo se aplica si la instalación exige confirmar el correo ([ADR-N-0009](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)), algo que solo puede
hacerse si la plataforma tiene el envío de correo activado. Una cuenta queda pendiente de confirmar el correo al crearla
(E01-HU06, E01-HU07) o cuando el administrador le cambia el correo (E01-HU14), hasta que la persona abre el enlace del
correo de confirmación y lo confirma. Si la instalación empieza a exigir confirmar el correo cuando ya hay cuentas en uso,
las que no lo habían confirmado quedan pendientes hasta que lo confirmen. La cuenta del administrador inicial se crea con
el correo ya confirmado.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Al entrar con una cuenta pendiente de confirmar el correo, la persona no entra y llega a una página que indica que su cuenta está pendiente de activación y que tiene que confirmar el correo. *Lo que pasa al entrar con Google se ha movido a [E10-HU01](../E10-acceso-con-google/E10-HU01-entrar-con-google.md) (R8).* |
| R2 | Si no hay ningún enlace de confirmación vigente (porque el del último correo ya ha caducado o porque nunca se envió ninguno, como en las cuentas que ya existían al exigir confirmar el correo), la página permite enviarlo. |
| R3 | Si el enlace todavía no ha caducado, la página indica que el correo ya se ha enviado y que en unos minutos se podrá reenviar. |
| R4 | El enlace de confirmación solo sirve una vez, caduca pasado un tiempo y deja de ser válido si se envía otro más reciente o si se cambia el correo de la cuenta. |
| R5 | Al abrir el enlace se muestra una página con un botón para confirmar el correo; solo abrir el enlace no lo confirma. Al pulsar el botón, el correo queda confirmado y la persona puede entrar. |
| R6 | El correo se envía en el idioma configurado en la instalación. |
| R7 | Si el correo de confirmación no se puede enviar, la persona ve un mensaje de error. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Si la instalación no exige confirmar el correo, esta página no aparece nunca. |
| RN2 | Solo se llega a la página después de escribir la contraseña correcta, así que no revela a nadie más si un correo tiene cuenta. |
| RN3 | Una cuenta inactiva ve el mensaje de cuenta inactiva, no esta página (E01-HU01). |
| RN4 | El administrador también puede reenviar el correo de confirmación (E01-HU14). |
| RN5 | La cuenta del administrador inicial se crea con el correo confirmado: nunca está pendiente. |
| RN6 | *Movido a [E10-HU01](../E10-acceso-con-google/E10-HU01-entrar-con-google.md) (RN4): la verificación del correo que hace Google no cuenta como correo confirmado.* |
| RN7 | Confirmar el correo de una cuenta inactiva no la reactiva: sigue inactiva hasta que el administrador la reactive (E01-HU13). |
| RN8 | El administrador que restablece la contraseña de una cuenta pendiente le confirma el correo (E01-HU15 RN8): no tiene que abrir el enlace. |

## Criterios de aceptación

### CA1: Acceso con una cuenta pendiente

- **Dado** que la instalación exige confirmar el correo y mi cuenta todavía no lo ha confirmado
- **Cuando** inicio sesión con mi correo y mi contraseña correctos
- **Entonces** no entro y llego a la página que indica que mi cuenta está pendiente de activación

### CA2: Acceso con Google

*Movido a [E10-HU01](../E10-acceso-con-google/E10-HU01-entrar-con-google.md) (CA10).*

### CA3: Reenviar con el enlace caducado

- **Dado** que estoy en la página de cuenta pendiente y el enlace del último correo de confirmación ya ha caducado
- **Cuando** pido que se reenvíe el correo
- **Entonces** recibo un correo nuevo de confirmación

### CA4: Enlace todavía vigente

- **Dado** que estoy en la página de cuenta pendiente y el enlace del último correo de confirmación todavía no ha caducado
- **Cuando** veo la página
- **Entonces** no se me ofrece reenviarlo y veo un mensaje que indica que el correo ya se ha enviado y que en unos minutos podré reenviarlo

### CA5: Confirmar el correo

- **Dado** que he recibido el correo de confirmación
- **Cuando** abro su enlace y pulso el botón de confirmar
- **Entonces** mi correo queda confirmado y, a partir de ese momento, puedo entrar

### CA6: Primer acceso con Google

*Movido a [E10-HU01](../E10-acceso-con-google/E10-HU01-entrar-con-google.md) (CA8).*

### CA7: Abrir el enlace sin confirmar

- **Dado** que he recibido el correo de confirmación
- **Cuando** abro su enlace y no pulso el botón de confirmar
- **Entonces** mi correo sigue sin confirmar y no puedo entrar

### CA8: Enlace ya usado, caducado u obsoleto

- **Dado** un enlace de confirmación que ya se ha usado, que ha caducado o que ha dejado de ser válido porque se ha enviado otro más reciente o se ha cambiado el correo de la cuenta
- **Cuando** lo abro e intento confirmar el correo
- **Entonces** veo un mensaje que indica que el enlace no es válido y el correo no queda confirmado

### CA9: Cuenta anterior a exigir la confirmación

- **Dado** que la instalación no exigía confirmar el correo, mi cuenta no tenía el correo confirmado y ahora la instalación lo exige
- **Cuando** inicio sesión con mi correo y mi contraseña correctos
- **Entonces** no entro, llego a la página de cuenta pendiente y puedo pedir el correo de confirmación

### CA10: Fallo al enviar el correo

- **Dado** que estoy en la página de cuenta pendiente y el correo de confirmación no se puede enviar
- **Cuando** pido que se reenvíe el correo
- **Entonces** veo un mensaje de error

### CA11: Administrador inicial

- **Dado** que la instalación exige confirmar el correo y soy el administrador inicial
- **Cuando** inicio sesión con mi correo y mi contraseña
- **Entonces** entro directamente, sin llegar a la página de cuenta pendiente

## Fuera de alcance

- Cambiar el correo desde la página de cuenta pendiente: lo hace el administrador (E01-HU14).

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0013: El acceso con Google pasa a una épica propia, la última en implementarse](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Texto de la página de cuenta pendiente de activación. | Responsable de producto | Depende de la situación. Con un enlace vigente (R3, CA4): «Tu cuenta está pendiente de activación: tienes que confirmar tu correo. Te hemos enviado un correo con un enlace; ábrelo y pulsa el botón para confirmarlo. Si no lo encuentras, revisa la carpeta de correo no deseado. Podrás pedir otro cuando caduque el enlace.» Sin un enlace vigente (R2, CA3, CA9): «Tu cuenta está pendiente de activación: tienes que confirmar tu correo. Pide el correo de confirmación y, cuando te llegue, abre el enlace y pulsa el botón para confirmarlo. Si no lo encuentras, revisa la carpeta de correo no deseado.», con el botón «Enviar el correo de confirmación». |
| Si la instalación empieza a exigir confirmar el correo con cuentas ya en uso, ¿qué pasa con las que no lo habían confirmado? | Responsable de producto | Quedan pendientes y no pueden entrar hasta confirmarlo (R2, CA9). |
| ¿La verificación de Google cuenta como correo confirmado? | Responsable de producto | No. Se ha movido a E10-HU01 (RN4). |
| Confirmar el correo de una cuenta inactiva, ¿la reactiva? | Responsable de producto | No (RN7). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Perfil con los perfiles del PRD, según la plantilla | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Revisión de casos límite: el enlace abre una página con un botón y solo el botón confirma (R5, CA7); enlaces obsoletos (R4, CA8); cuentas anteriores a exigir la confirmación (R2, CA9); el primer acceso con Google vincula la cuenta pero no confirma el correo (R1, RN6, CA6); fallo al enviar (R7, CA10); el administrador inicial nace confirmado (RN5, CA11) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Solo cuentas locales: el acceso con Google de una cuenta pendiente se mueve a E09-HU01 (R1, RN2, RN6, CA2, CA6; ADR-N-0013) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Enlace a la decisión vigente (ADR-N-0012 sustituye a ADR-N-0011) | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | Duda resuelta: confirmar el correo no reactiva una cuenta inactiva (RN7) | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | Validada | Enric Miralles |
| 2026-12-14 | Duda resuelta: texto de la página de cuenta pendiente, uno con un enlace vigente y otro sin él (validado por el responsable de producto) | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | Se anota que restablecer la contraseña confirma el correo (RN8; E01-HU15 RN8) | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | Pasa a Implementada | Enric Miralles (redacción asistida por IA) |
