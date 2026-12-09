# E01-HU11 — Entrar con la cuenta de Google del centro

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Administrador, Profesor, Alumno |
| Validada por | — |

## Historia

**Como** usuario con cuenta, **quiero** entrar con la cuenta de Google de mi centro **para** no tener que recordar
otra contraseña.

## Descripción

La plataforma ya permite entrar con Google y vincula la cuenta de Google con la de la plataforma por el correo. El
acceso con Google estará activado en el piloto. Cada instalación puede limitarlo a los dominios de correo del centro.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Si el acceso con Google está activado, la página de inicio de sesión ofrece entrar con Google. |
| R2 | Si la cuenta de Google tiene el mismo correo que una cuenta de la plataforma, la persona entra en esa cuenta y, la primera vez, quedan vinculadas. |
| R3 | Si la cuenta de Google ya está vinculada a una cuenta de la plataforma, la persona entra en ella. |
| R4 | Si la instalación tiene dominios habilitados, solo se puede entrar con cuentas de Google de esos dominios; con otra, la persona no entra y ve un mensaje que se lo indica. |
| R5 | Una cuenta inactiva no puede entrar con Google y ve el mensaje de cuenta inactiva. |
| R6 | Si la cuenta de Google no corresponde a ninguna cuenta de la plataforma, se aplica E01-HU12. |
| R7 | Entrar con Google no pide la contraseña ni su cambio obligatorio, aunque la cuenta tenga la marca (E01-HU03), y el bloqueo temporal de la contraseña no lo impide (E01-HU02). |
| R8 | Si la instalación exige confirmar el correo, una cuenta que todavía no lo ha confirmado no puede entrar con Google y va a la página de cuenta pendiente de activación (E01-HU17). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Entrar con Google nunca crea una cuenta ([ADR-N-0009](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)). |
| RN2 | Una cuenta de Google solo se vincula por el correo si Google confirma que ese correo es de quien entra. |
| RN3 | Sin acceso con Google activado, la página de inicio de sesión no lo ofrece. |

## Criterios de aceptación

### CA1: Primer acceso con Google

- **Dado** que tengo una cuenta en la plataforma con el correo de mi cuenta de Google del centro
- **Cuando** entro con Google por primera vez
- **Entonces** entro en mi cuenta de la plataforma y queda vinculada a mi cuenta de Google

### CA2: Accesos siguientes

- **Dado** que mi cuenta ya está vinculada a mi cuenta de Google
- **Cuando** entro con Google
- **Entonces** entro en mi cuenta de la plataforma

### CA3: Dominio no habilitado

- **Dado** que la instalación solo habilita el dominio del centro
- **Cuando** intento entrar con una cuenta de Google de otro dominio
- **Entonces** no entro y veo un mensaje que indica que solo se puede entrar con la cuenta de Google del centro

### CA4: Cuenta inactiva

- **Dado** que mi cuenta está inactiva
- **Cuando** entro con Google
- **Entonces** no entro y veo el mensaje de cuenta inactiva

### CA5: Acceso con Google desactivado

- **Dado** que el acceso con Google no está activado en la instalación
- **Cuando** abro la página de inicio de sesión
- **Entonces** no veo la opción de entrar con Google

### CA6: Cuenta con la marca de cambio obligatorio

- **Dado** que mi cuenta tiene la marca de cambio obligatorio de contraseña
- **Cuando** entro con Google
- **Entonces** entro directamente, sin que se me pida la contraseña ni cambiarla

### CA7: Cuenta bloqueada temporalmente

- **Dado** que no puedo entrar con contraseña por el bloqueo temporal
- **Cuando** entro con Google
- **Entonces** entro en la plataforma

## Fuera de alcance

- Otros proveedores de acceso.
- Qué ve quien entra con Google sin cuenta (E01-HU12).

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0011: Cuenta mínima sin desvincular Google y gestión de cuentas por el administrador y el profesor](../../adr-negocio.md#adr-n-0011-cuenta-mínima-sin-desvincular-google-y-gestión-de-cuentas-por-el-administrador-y-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Texto del mensaje de dominio no habilitado (propuesta: «Solo se puede entrar con la cuenta de Google del centro.»). | Responsable de producto | |
| Una cuenta con el correo sin confirmar, ¿puede entrar con Google? | Responsable de producto | No, si la instalación exige confirmar el correo (R8). |
| Si alguien entra con una cuenta de Google de un dominio no habilitado y sin cuenta en la plataforma, ¿qué mensaje ve, el de R4 o el de E01-HU12? | Responsable de producto | Se define en la implementación. |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | El acceso con Google no depende de la contraseña, de su cambio obligatorio ni del bloqueo temporal (ADR-N-0009, ADR-N-0010) | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Confirmada la regla del correo sin confirmar | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Cuenta pendiente de confirmar (E01-HU17); orden de los mensajes, a definir en la implementación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Perfil con los perfiles del PRD, según la plantilla | Enric Miralles (redacción asistida por IA) |
