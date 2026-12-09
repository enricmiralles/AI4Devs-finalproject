# E01-HU17 — Cuenta pendiente de confirmar el correo

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Media |
| Perfil | Administrador, Profesor, Alumno |
| Validada por | — |

## Historia

**Como** usuario cuya cuenta está pendiente de confirmar el correo, **quiero** que al intentar entrar se me indique y
se me deje pedir otra vez el correo de confirmación **para** poder activar mi cuenta aunque el primer correo se haya
perdido o haya caducado.

## Descripción

Solo se aplica si la instalación exige confirmar el correo ([ADR-N-0009](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)). Una cuenta queda pendiente de
confirmar el correo al crearla (E01-HU06, E01-HU07) o cuando el administrador le cambia el correo (E01-HU14), hasta que
la persona abre el enlace del correo de confirmación.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Al entrar, con contraseña o con Google, con una cuenta pendiente de confirmar el correo, la persona no entra y llega a una página que indica que su cuenta está pendiente de activación y que tiene que confirmar el correo. |
| R2 | Si el enlace del último correo de confirmación ya ha caducado, la página permite reenviarlo. |
| R3 | Si el enlace todavía no ha caducado, la página indica que el correo ya se ha enviado y que en unos minutos se podrá reenviar. |
| R4 | El enlace de confirmación solo sirve una vez y caduca pasado un tiempo. |
| R5 | Al abrir el enlace, el correo queda confirmado y la persona puede entrar. |
| R6 | El correo se envía en el idioma configurado en la instalación. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Si la instalación no exige confirmar el correo, esta página no aparece nunca. |
| RN2 | Solo se llega a la página después de escribir la contraseña correcta o de entrar con Google, así que no revela a nadie más si un correo tiene cuenta. |
| RN3 | Una cuenta inactiva ve el mensaje de cuenta inactiva, no esta página (E01-HU01). |
| RN4 | El administrador también puede reenviar el correo de confirmación (E01-HU14). |

## Criterios de aceptación

### CA1: Acceso con una cuenta pendiente

- **Dado** que la instalación exige confirmar el correo y mi cuenta todavía no lo ha confirmado
- **Cuando** inicio sesión con mi correo y mi contraseña correctos
- **Entonces** no entro y llego a la página que indica que mi cuenta está pendiente de activación

### CA2: Acceso con Google

- **Dado** que mi cuenta está pendiente de confirmar el correo y tiene vinculada mi cuenta de Google
- **Cuando** entro con Google
- **Entonces** no entro y llego a la misma página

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
- **Cuando** abro su enlace
- **Entonces** mi correo queda confirmado y, a partir de ese momento, puedo entrar

## Fuera de alcance

- Cambiar el correo desde la página de cuenta pendiente: lo hace el administrador (E01-HU14).

## Decisiones relacionadas

- [ADR-N-0011: Cuenta mínima sin desvincular Google y gestión de cuentas por el administrador y el profesor](../../adr-negocio.md#adr-n-0011-cuenta-mínima-sin-desvincular-google-y-gestión-de-cuentas-por-el-administrador-y-el-profesor)
- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Texto de la página de cuenta pendiente de activación. | Responsable de producto | |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Perfil con los perfiles del PRD, según la plantilla | Enric Miralles (redacción asistida por IA) |
