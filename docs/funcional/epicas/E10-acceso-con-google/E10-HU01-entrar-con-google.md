# E10-HU01 — Entrar con la cuenta de Google del centro

| Campo | Valor |
|---|---|
| Épica | [E10 — Acceso con Google](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Alta |
| Perfil | Administrador, Profesor, Alumno |
| Validada por | — |

## Historia

**Como** usuario con cuenta, **quiero** entrar con la cuenta de Google de mi centro **para** no tener que recordar
otra contraseña.

## Descripción

La plataforma ya permite entrar con Google y vincula la cuenta de Google con la de la plataforma por el correo. El
acceso con Google se activará en el piloto cuando se implemente esta épica, la última
([ADR-N-0013](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)); hasta entonces solo hay cuentas locales (E01). Cada instalación puede limitarlo a los dominios de correo del centro.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Si el acceso con Google está activado, la página de inicio de sesión ofrece entrar con Google. |
| R2 | Si la cuenta de Google tiene el mismo correo que una cuenta de la plataforma (se comparan sin espacios y sin distinguir mayúsculas), la persona entra en esa cuenta y, la primera vez, quedan vinculadas. |
| R3 | Si la cuenta de Google ya está vinculada a una cuenta de la plataforma, la persona entra en ella. |
| R4 | Si la instalación tiene dominios habilitados, solo se puede entrar con cuentas de Google de esos dominios; con otra, la persona no entra y ve un mensaje que se lo indica. Este mensaje se muestra antes que cualquier otro: también si la cuenta está inactiva o pendiente de confirmar el correo. |
| R5 | Una cuenta inactiva no puede entrar con Google y ve el mensaje de cuenta inactiva. |
| R6 | Si la cuenta de Google no corresponde a ninguna cuenta de la plataforma, se aplica E10-HU02. |
| R7 | Entrar con Google no pide la contraseña ni su cambio obligatorio, aunque la cuenta tenga la marca (E01-HU03), que se conserva hasta que se cambia la contraseña, y el bloqueo temporal de la contraseña no lo impide (E01-HU02). |
| R8 | Si la instalación exige confirmar el correo, una cuenta que todavía no lo ha confirmado no puede entrar con Google y va a la página de cuenta pendiente de activación (E01-HU17). Si la cuenta no estaba vinculada, queda vinculada igualmente. |
| R9 | Una entrada con Google que se rechaza porque la cuenta está inactiva o porque el dominio no está habilitado no vincula la cuenta. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Entrar con Google nunca crea una cuenta ([ADR-N-0009](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)). |
| RN2 | Una cuenta de Google solo se vincula por el correo si Google confirma que ese correo es de quien entra. |
| RN3 | Sin acceso con Google activado, la página de inicio de sesión no lo ofrece. |
| RN4 | La verificación del correo que hace Google no cuenta como correo confirmado de la cuenta (E01-HU17): la cuenta pendiente que entra con Google queda vinculada, pero sigue pendiente hasta que se confirma el correo. |
| RN5 | Una cuenta con un correo con «+» (un alias) no podrá entrar con Google. |
| RN6 | Como la vinculación no se puede deshacer desde «Mi cuenta» (E10-HU03), solo la quita desactivar la cuenta (E10-HU04). |
| RN7 | Mientras dura el bloqueo temporal de la contraseña, aunque otra persona lo mantenga repitiendo intentos fallidos (E01-HU02 RN5), se puede entrar con Google. |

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
- **Entonces** no entro, veo un mensaje que indica que solo se puede entrar con la cuenta de Google del centro y mi cuenta no queda vinculada

### CA4: Cuenta inactiva

- **Dado** que mi cuenta está inactiva (y, por tanto, sin vinculación con Google)
- **Cuando** entro con Google
- **Entonces** no entro, veo el mensaje de cuenta inactiva y mi cuenta no queda vinculada

### CA5: Acceso con Google desactivado

- **Dado** que el acceso con Google no está activado en la instalación
- **Cuando** abro la página de inicio de sesión
- **Entonces** no veo la opción de entrar con Google

### CA6: Cuenta con la marca de cambio obligatorio

- **Dado** que mi cuenta tiene la marca de cambio obligatorio de contraseña
- **Cuando** entro con Google
- **Entonces** entro directamente, sin que se me pida la contraseña ni cambiarla, y la próxima vez que entre con contraseña se me pedirá

### CA7: Cuenta bloqueada temporalmente

- **Dado** que no puedo entrar con contraseña por el bloqueo temporal
- **Cuando** entro con Google
- **Entonces** entro en la plataforma

### CA8: Primer acceso con Google de una cuenta pendiente de confirmar el correo

- **Dado** que la instalación exige confirmar el correo y mi cuenta todavía no lo ha confirmado ni está vinculada con Google
- **Cuando** entro con Google con el mismo correo
- **Entonces** no entro, llego a la página de cuenta pendiente de activación (E01-HU17), mi cuenta queda vinculada con Google y mi correo sigue sin confirmar

### CA9: Dominio no habilitado con cuenta inactiva o pendiente

- **Dado** que la instalación solo habilita el dominio del centro y mi cuenta está inactiva o pendiente de confirmar el correo
- **Cuando** intento entrar con una cuenta de Google de otro dominio
- **Entonces** veo el mensaje de dominio no habilitado, no el de cuenta inactiva ni la página de cuenta pendiente

### CA10: Cuenta pendiente ya vinculada

- **Dado** que la instalación exige confirmar el correo y mi cuenta está pendiente de confirmarlo y ya tiene vinculada mi cuenta de Google
- **Cuando** entro con Google
- **Entonces** no entro y llego a la página de cuenta pendiente de activación (E01-HU17)

## Fuera de alcance

- Otros proveedores de acceso.
- Qué ve quien entra con Google sin cuenta (E10-HU02).

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)
- [ADR-N-0013: El acceso con Google pasa a una épica propia, la última en implementarse](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Texto del mensaje de dominio no habilitado (propuesta: «Solo se puede entrar con la cuenta de Google del centro.»). | Responsable de producto | |
| Una cuenta con el correo sin confirmar, ¿puede entrar con Google? | Responsable de producto | No, si la instalación exige confirmar el correo (R8). |
| Si alguien entra con una cuenta de Google de un dominio no habilitado y sin cuenta en la plataforma, ¿qué mensaje ve, el de R4 o el de E10-HU02 (antes E01-HU12)? | Responsable de producto | El de dominio no habilitado, que se muestra antes que cualquier otro (R4). |
| ¿La verificación de Google cuenta como correo confirmado? ¿Se vincula una cuenta cuya entrada se rechaza? | Responsable de producto | No cuenta como confirmación. Si se rechaza por cuenta inactiva o dominio no habilitado, no se vincula; si la cuenta está pendiente de confirmar, sí queda vinculada (R8, R9, RN4). |
| ¿Qué ve quien cancela el acceso en Google, o entra con una cuenta de Google cuyo correo Google no ha verificado (RN2)? ¿Los subdominios cuentan como dominio habilitado? ¿Qué pasa con las cuentas ya vinculadas de un dominio que se retira de la lista? | Responsable de producto | |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | El acceso con Google no depende de la contraseña, de su cambio obligatorio ni del bloqueo temporal (ADR-N-0009, ADR-N-0010) | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Confirmada la regla del correo sin confirmar | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Cuenta pendiente de confirmar (E01-HU17); orden de los mensajes, a definir en la implementación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Perfil con los perfiles del PRD, según la plantilla | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Revisión de casos límite: la verificación de Google no confirma el correo; la entrada rechazada por cuenta inactiva o dominio no habilitado no vincula y la de una cuenta pendiente sí (R8, R9, RN4, CA8); el dominio no habilitado prevalece sobre cualquier otro mensaje (R4, CA9); alias «+» (RN5) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Movida de E01 (era E01-HU11) a E09, la última épica (ADR-N-0013). Incorpora lo relativo a Google de E01-HU02 (RN7), E01-HU03 (R7, CA6) y E01-HU17 (CA10). Pendiente de revisar | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Enlace a la decisión vigente (ADR-N-0012 sustituye a ADR-N-0011) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Renumerada: la épica E09 pasa a ser E10 (era E09-HU01) al crearse la nueva E09 de corrección con IA | Enric Miralles (redacción asistida por IA) |
