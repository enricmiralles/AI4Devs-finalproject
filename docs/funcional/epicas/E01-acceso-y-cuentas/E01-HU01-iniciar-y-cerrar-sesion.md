# E01-HU01 — Iniciar y cerrar sesión con correo y contraseña

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Implementada |
| Prioridad | Alta |
| Perfil | Administrador, Profesor, Alumno |
| Validada por | Enric Miralles (2026-12-13) |

## Historia

**Como** usuario con cuenta, **quiero** entrar en la plataforma con mi correo y mi contraseña y cerrar la sesión al
terminar **para** usar la plataforma según mi perfil sin que otra persona pueda seguir con mi sesión en un dispositivo
compartido.

## Descripción

Es la forma básica de entrar. La plataforma ya lo permite; lo que cambia es que la página de inicio de sesión deja de
ofrecer la opción de registrarse, porque las cuentas solo las crean el administrador y el profesor. Lo que ve cada
persona después de entrar lo definen las demás épicas (por ejemplo, el alumno va directamente a su curso activo, E08).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | La página de inicio de sesión pide el correo y la contraseña. |
| R2 | Con un correo y una contraseña correctos, la persona entra en la plataforma. |
| R3 | Si el correo o la contraseña no son correctos, la persona no entra y ve un mensaje que no indica cuál de los dos falla ni si el correo tiene cuenta, sea cual sea el estado de la cuenta (inactiva, pendiente de confirmar el correo o con bloqueo temporal). |
| R4 | La página de inicio de sesión no ofrece ninguna opción para registrarse. |
| R5 | Una cuenta inactiva no puede entrar. Si la contraseña escrita es correcta, ve un mensaje que se lo indica (ver E01-HU13); si es incorrecta, ve el mensaje de acceso no válido (R3). |
| R6 | Desde cualquier pantalla de la plataforma se puede cerrar la sesión. |
| R7 | Después de cerrar la sesión, para volver a usar la plataforma hay que iniciar sesión de nuevo. |
| R8 | Si la instalación exige confirmar el correo, una cuenta que todavía no lo ha confirmado no puede entrar y, si la contraseña escrita es correcta, va a la página de cuenta pendiente de activación (E01-HU17); si es incorrecta, ve el mensaje de acceso no válido (R3). |
| R9 | El correo se compara sin espacios al principio ni al final y sin distinguir mayúsculas de minúsculas: `Laura@Centro.org ` y `laura@centro.org` son el mismo correo. |
| R10 | Si la persona marca «recordarme», al volver a abrir la plataforma entra sin escribir la contraseña, pero se considera una sesión nueva: se vuelve a comprobar si la cuenta puede entrar y se leen de nuevo sus perfiles. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Solo pueden entrar las cuentas creadas por el administrador o por el profesor ([ADR-N-0009](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)). |
| RN2 | Tras varios intentos con una contraseña incorrecta, no se puede entrar con contraseña durante un tiempo (E01-HU02). |
| RN3 | Si la cuenta tiene la marca de cambio obligatorio de contraseña, antes de seguir tiene que cambiarla (E01-HU03). |
| RN4 | Las pantallas se ven en castellano o en catalán, según el idioma elegido, y se pueden usar en el móvil, la tableta y el ordenador. |
| RN5 | Excepciones aceptadas a R3: el mensaje de bloqueo temporal (E01-HU02) y el de cuenta inactiva (R5) revelan que el correo tiene cuenta, pero solo a quien ya ha escrito la contraseña correcta. Con una contraseña incorrecta nunca se revela nada de la cuenta ([ADR-N-0024](../../adr-negocio.md#adr-n-0024-los-mensajes-que-impiden-entrar-solo-se-muestran-con-la-contraseña-correcta), que sustituye este punto de ADR-N-0012). |
| RN6 | Una situación que impide entrar (cuenta inactiva, pendiente de confirmar el correo o bloqueo temporal) solo se muestra cuando la contraseña escrita es correcta. Con una contraseña incorrecta, el mensaje es siempre el de acceso no válido (R3), sin detallar nada de la cuenta. Con la contraseña correcta y varias situaciones a la vez, se muestra solo el mensaje de la primera de esta lista: 1) cuenta inactiva; 2) cuenta pendiente de confirmar el correo (E01-HU17); 3) bloqueo temporal (E01-HU02). |

## Criterios de aceptación

### CA1: Acceso correcto

- **Dado** que tengo una cuenta activa
- **Cuando** inicio sesión con mi correo y mi contraseña
- **Entonces** entro en la plataforma

### CA2: Contraseña incorrecta

- **Dado** que tengo una cuenta activa
- **Cuando** inicio sesión con mi correo y una contraseña incorrecta
- **Entonces** no entro y veo un mensaje que indica que el acceso no es válido, sin decir qué dato falla

### CA3: Correo sin cuenta

- **Dado** un correo que no tiene cuenta en la plataforma
- **Cuando** se intenta iniciar sesión con él
- **Entonces** no se entra y se ve el mismo mensaje que con una contraseña incorrecta

### CA4: Sin opción de registro

- **Dado** que no tengo sesión
- **Cuando** abro la página de inicio de sesión
- **Entonces** no veo ninguna opción para registrarme ni para crear una cuenta

### CA5: Cuenta inactiva

- **Dado** que mi cuenta está inactiva
- **Cuando** inicio sesión con mi correo y mi contraseña correcta
- **Entonces** no entro y veo un mensaje que indica que mi cuenta está inactiva

### CA6: Correo sin confirmar

- **Dado** que la instalación exige confirmar el correo y mi cuenta todavía no lo ha confirmado
- **Cuando** inicio sesión con mi correo y mi contraseña correctos
- **Entonces** no entro y llego a la página que indica que mi cuenta está pendiente de activación (E01-HU17)

### CA7: Cerrar la sesión

- **Dado** que he iniciado sesión
- **Cuando** cierro la sesión
- **Entonces** salgo de la plataforma y, si intento abrir una de sus pantallas (que se cargue o se visualice, por ejemplo con el botón Atrás del navegador o desde otra pestaña), se me pide iniciar sesión

### CA8: Idioma

- **Dado** que he elegido el catalán
- **Cuando** abro la página de inicio de sesión o veo uno de sus mensajes
- **Entonces** lo veo en catalán

### CA9: Correo con mayúsculas o espacios

- **Dado** que tengo una cuenta activa con el correo laura@centro.org
- **Cuando** inicio sesión escribiendo « Laura@Centro.org » con mi contraseña correcta
- **Entonces** entro en la plataforma

### CA10: Volver a entrar con «recordarme»

- **Dado** que inicié sesión con «recordarme» y que, mientras tanto, a mi cuenta se le ha quitado un perfil
- **Cuando** vuelvo a abrir la plataforma
- **Entonces** entro sin escribir la contraseña, pero como una sesión nueva: solo tengo los perfiles que tiene ahora mi cuenta

### CA11: Cuenta inactiva y bloqueada temporalmente

- **Dado** que mi cuenta está inactiva y además bloqueada temporalmente
- **Cuando** inicio sesión con mi contraseña correcta
- **Entonces** veo el mensaje de cuenta inactiva, no el de bloqueo temporal

### CA12: Cuenta pendiente y bloqueada temporalmente

- **Dado** que la instalación exige confirmar el correo y mi cuenta está pendiente de confirmarlo y además bloqueada temporalmente
- **Cuando** inicio sesión con mi contraseña correcta
- **Entonces** llego a la página de cuenta pendiente de activación, no al mensaje de bloqueo temporal

### CA13: Cuenta inactiva con contraseña incorrecta

- **Dado** que mi cuenta está inactiva
- **Cuando** inicio sesión con mi correo y una contraseña incorrecta
- **Entonces** no entro y veo el mismo mensaje de acceso no válido que con cualquier otra contraseña incorrecta, sin ninguna referencia a que la cuenta esté inactiva

### CA14: Cuenta pendiente o bloqueada con contraseña incorrecta

- **Dado** que mi cuenta está pendiente de confirmar el correo, o bloqueada temporalmente
- **Cuando** inicio sesión con mi correo y una contraseña incorrecta
- **Entonces** no entro y veo el mensaje de acceso no válido, sin ninguna referencia al estado de mi cuenta

## Fuera de alcance

- Registrarse por cuenta propia.
- Recuperar la contraseña olvidada (E01-HU04).
- Entrar con la cuenta de Google del centro: se ha movido a E10, la última épica en implementarse.
- La pantalla a la que se llega después de entrar (E03, E08).

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)
- [ADR-N-0013: El acceso con Google pasa a una épica propia, la última en implementarse](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)
- [ADR-N-0024: Los mensajes que impiden entrar solo se muestran con la contraseña correcta](../../adr-negocio.md#adr-n-0024-los-mensajes-que-impiden-entrar-solo-se-muestran-con-la-contraseña-correcta)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Texto exacto del mensaje de cuenta inactiva (p. ej. «Tu cuenta está inactiva. Habla con tu profesor.»). | Responsable de producto | |
| Una cuenta con el correo sin confirmar, ¿puede entrar? | Responsable de producto | No, si la instalación exige confirmar el correo (R8). |
| Si una cuenta está inactiva, bloqueada o pendiente a la vez, ¿qué mensaje ve? | Responsable de producto | El de la primera situación de la lista de RN6, solo con la contraseña correcta; con una incorrecta, el de acceso no válido. |
| ¿La cuenta inactiva ve su mensaje aunque la contraseña sea incorrecta? | Responsable de producto | No: solo con la contraseña correcta; con una incorrecta ve el acceso no válido (R5, RN6). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Bloqueo temporal solo de la contraseña y cuentas con el correo sin confirmar (ADR-N-0009, ADR-N-0010) | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Confirmada la regla del correo sin confirmar | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | La cuenta con el correo sin confirmar va a la página de cuenta pendiente de activación (E01-HU17) | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Excepción aceptada: el mensaje de bloqueo temporal revela que el correo tiene cuenta | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Perfil con los perfiles del PRD, según la plantilla | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Revisión de casos límite: orden de los mensajes (RN6), cuenta inactiva con cualquier contraseña, correo sin espacios ni mayúsculas, «recordarme» como sesión nueva y cierre de sesión sin pantallas cargadas | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Solo cuentas locales: entrar con Google se mueve a E09 (ADR-N-0013) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Enlace a la decisión vigente (ADR-N-0012 sustituye a ADR-N-0011) | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | Las situaciones que impiden entrar solo se muestran con la contraseña correcta; con una incorrecta, siempre el acceso no válido (R3, R5, R8, RN5, RN6, CA5, CA13, CA14). Pasa a Validada | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | Pasa a Implementada | Enric Miralles (redacción asistida por IA) |
