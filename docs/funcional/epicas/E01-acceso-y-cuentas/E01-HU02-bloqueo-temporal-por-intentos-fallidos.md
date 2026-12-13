# E01-HU02 — Bloqueo temporal por intentos fallidos

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Implementada |
| Prioridad | Alta |
| Perfil | Administrador, Profesor, Alumno |
| Validada por | Enric Miralles (2026-12-13) |

## Historia

**Como** usuario con cuenta, **quiero** que no se pueda entrar con contraseña en mi cuenta durante un tiempo después
de varios intentos con una contraseña incorrecta **para** que nadie pueda entrar en ella probando contraseñas.

## Descripción

La plataforma ya bloquea temporalmente las cuentas tras varios intentos fallidos. El bloqueo temporal es distinto de
una cuenta inactiva: se levanta solo al pasar el tiempo, sin que nadie intervenga. Solo afecta al acceso con
contraseña ([ADR-N-0012](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)). En el piloto se mantienen los valores
actuales: 5 intentos y 15 minutos.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Tras un número de intentos seguidos con una contraseña incorrecta, no se puede entrar con contraseña durante un tiempo. |
| R2 | El número de intentos y la duración del bloqueo son ajustes de cada instalación; en el piloto, 5 intentos y 15 minutos. |
| R3 | Mientras dura el bloqueo, la persona no entra con contraseña aunque escriba la correcta, y ve un mensaje que indica que la cuenta está bloqueada temporalmente y que lo intente más tarde. Si escribe una contraseña incorrecta, ve siempre el mensaje de acceso no válido, sin referencia al bloqueo (E01-HU01 RN6). Si además la cuenta está inactiva o pendiente de confirmar el correo, con la contraseña correcta ve el mensaje de esa situación (E01-HU01 RN6). |
| R4 | Pasado el tiempo del bloqueo, la persona puede volver a entrar sin que nadie intervenga. |
| R5 | Un acceso correcto antes de llegar al límite vuelve a contar los intentos desde cero. |
| R6 | El administrador puede levantar el bloqueo antes de tiempo (E01-HU13). |
| R7 | *Movido a [E10-HU01](../E10-acceso-con-google/E10-HU01-entrar-con-google.md) (R7): el bloqueo temporal no impide entrar con Google.* |
| R8 | También levantan el bloqueo: fijar una contraseña nueva con el enlace de recuperación (E01-HU04), que el administrador restablezca o fije la contraseña de la cuenta (E01-HU15) y que se reactive la cuenta (E01-HU13). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | El bloqueo temporal y la cuenta inactiva son situaciones distintas: el primero se levanta solo; la segunda, solo cuando se reactiva la cuenta ([ADR-N-0012](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)). |
| RN2 | Solo cuentan los intentos con contraseña. |
| RN3 | El mensaje de bloqueo temporal revela que el correo tiene cuenta, pero solo a quien escribe la contraseña correcta; se acepta como excepción a E01-HU01 R3 ([ADR-N-0024](../../adr-negocio.md#adr-n-0024-los-mensajes-que-impiden-entrar-solo-se-muestran-con-la-contraseña-correcta)). |
| RN4 | El recuento de los intentos fallidos y del bloqueo funciona como hasta ahora en la plataforma: no se define ninguna regla nueva (ventana de tiempo, prórroga del bloqueo...). |
| RN5 | Riesgo aceptado: quien conozca el correo de otra persona puede mantener bloqueado su acceso con contraseña repitiendo intentos fallidos. Mientras tanto, el administrador puede desbloquearla. |

## Criterios de aceptación

### CA1: Se alcanza el límite de intentos

- **Dado** que he escrito una contraseña incorrecta tantas veces seguidas como el límite menos una
- **Cuando** vuelvo a escribir una contraseña incorrecta
- **Entonces** mi cuenta queda bloqueada temporalmente, pero veo el mensaje de acceso no válido, como con cualquier contraseña incorrecta
- **Y** si inmediatamente después escribo la contraseña correcta, veo el mensaje de bloqueo temporal

### CA2: Contraseña correcta durante el bloqueo

- **Dado** que mi cuenta está bloqueada temporalmente
- **Cuando** inicio sesión con la contraseña correcta
- **Entonces** no entro y veo el mensaje de bloqueo temporal

### CA2b: Contraseña incorrecta durante el bloqueo

- **Dado** que mi cuenta está bloqueada temporalmente
- **Cuando** inicio sesión con una contraseña incorrecta
- **Entonces** no entro y veo el mensaje de acceso no válido, sin ninguna referencia al bloqueo

### CA3: Fin del bloqueo

- **Dado** que mi cuenta estaba bloqueada temporalmente y ya ha pasado el tiempo del bloqueo
- **Cuando** inicio sesión con la contraseña correcta
- **Entonces** entro en la plataforma

### CA4: Los intentos vuelven a contar desde cero

- **Dado** que he escrito una contraseña incorrecta menos veces que el límite
- **Cuando** inicio sesión con la contraseña correcta
- **Entonces** entro, y un intento fallido posterior vuelve a contar como el primero

### CA5: Desbloqueo por el administrador

- **Dado** que mi cuenta está bloqueada temporalmente
- **Cuando** el administrador la desbloquea antes de que pase el tiempo (E01-HU13)
- **Entonces** puedo entrar enseguida con mi contraseña correcta

### CA6: Entrar con Google durante el bloqueo

*Movido a [E10-HU01](../E10-acceso-con-google/E10-HU01-entrar-con-google.md) (CA7).*

### CA7: Recuperar la contraseña levanta el bloqueo

- **Dado** que mi cuenta está bloqueada temporalmente y he pedido restablecer la contraseña (E01-HU04)
- **Cuando** fijo una contraseña nueva con el enlace del correo
- **Entonces** puedo entrar enseguida con la contraseña nueva

### CA8: Restablecer o fijar la contraseña levanta el bloqueo

- **Dado** que mi cuenta está bloqueada temporalmente
- **Cuando** el administrador restablece mi contraseña o me fija una nueva (E01-HU15)
- **Entonces** puedo entrar enseguida con la contraseña nueva

## Fuera de alcance

- Avisar a la persona o al administrador del bloqueo.

## Decisiones relacionadas

- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)
- [ADR-N-0013: El acceso con Google pasa a una épica propia, la última en implementarse](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)
- [ADR-N-0024: Los mensajes que impiden entrar solo se muestran con la contraseña correcta](../../adr-negocio.md#adr-n-0024-los-mensajes-que-impiden-entrar-solo-se-muestran-con-la-contraseña-correcta)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Se puede entrar con Google mientras la cuenta está bloqueada temporalmente? | Responsable de producto | Sí: el bloqueo solo afecta a la contraseña (ADR-N-0010). Se ha movido a E10-HU01 (R7). |
| ¿Se mantienen 5 intentos y 15 minutos en el piloto? | Responsable de producto | Sí (R2). |
| ¿Cómo se cuentan los intentos (ventana de tiempo, si el bloqueo se prorroga, qué pasa al caducar)? | Responsable de producto | Se mantiene el funcionamiento actual (RN4). |
| ¿Recuperar, restablecer o fijar la contraseña levanta el bloqueo? | Responsable de producto | Sí (R8). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Dudas resueltas: el bloqueo solo afecta al acceso con contraseña; se mantienen 5 intentos y 15 minutos | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | El desbloqueo por el administrador deja de estar fuera de alcance (R6, CA5) | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Excepción aceptada: el mensaje de bloqueo revela que el correo tiene cuenta | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Perfil con los perfiles del PRD, según la plantilla | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Revisión de casos límite: recuperar, restablecer, fijar y reactivar levantan el bloqueo (R8); el recuento no cambia (RN4); riesgo aceptado de bloqueo por terceros (RN5); precedencia con cuenta inactiva o pendiente (R3) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Solo cuentas locales: entrar con Google durante el bloqueo se mueve a E09-HU01 (R7, RN5, CA6; ADR-N-0013) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Enlace a la decisión vigente (ADR-N-0012 sustituye a ADR-N-0011) | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | El mensaje de bloqueo temporal solo se muestra con la contraseña correcta; con una incorrecta, acceso no válido, también en el intento que activa el bloqueo (R3, RN3, CA1, nuevo CA2b; E01-HU01 RN6, ADR-N-0024) | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | Pasa a Validada | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | Pasa a Implementada | Enric Miralles (redacción asistida por IA) |
