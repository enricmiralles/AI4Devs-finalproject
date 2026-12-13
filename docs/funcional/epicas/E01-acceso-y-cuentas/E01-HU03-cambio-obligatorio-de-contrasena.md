# E01-HU03 — Cambio obligatorio de contraseña

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Implementada |
| Prioridad | Alta |
| Perfil | Administrador, Profesor, Alumno |
| Validada por | Enric Miralles (2026-12-13) |

## Historia

**Como** usuario cuya cuenta tiene la marca de cambio obligatorio de contraseña, **quiero** que la plataforma me pida
una contraseña nueva al entrar **para** que solo yo conozca mi contraseña.

## Descripción

La plataforma ya lo permite. Una cuenta puede tener una marca que obliga a cambiar la contraseña en el siguiente
acceso. La plataforma solo mira si la cuenta tiene la marca, no cómo se creó: hoy la llevan por defecto las cuentas
creadas por invitación, pero es un criterio que puede cambiar sin afectar a esta historia. Qué pasa con la marca al entrar
con Google lo define E10-HU01.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Al entrar con contraseña con una cuenta que tiene la marca, antes de usar la plataforma se pide una contraseña nueva, escrita dos veces. |
| R2 | Hasta que no la cambie, la persona no puede usar ninguna otra pantalla; si sale y vuelve a entrar con contraseña, se le vuelve a pedir. |
| R3 | La contraseña nueva tiene que tener al menos 6 caracteres. No se exige nada más (mayúsculas, números, símbolos...). |
| R4 | Al cambiarla, se quita la marca y la persona sigue a la plataforma. |
| R5 | Si la cuenta no tiene la marca, no se pide nada. |
| R6 | *Movido a [E10-HU01](../E10-acceso-con-google/E10-HU01-entrar-con-google.md) (R7): al entrar con Google no se pide el cambio y la marca se conserva.* |
| R7 | *Movido a [E10-HU04](../E10-acceso-con-google/E10-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md) (R1): aviso de que es la contraseña de la plataforma en las cuentas de Google.* |
| R8 | Al cambiar la contraseña se cierran las demás sesiones que la cuenta tuviera abiertas, como mucho en el minuto siguiente. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Ponen la marca: la creación de una cuenta por invitación (E01-HU06), el restablecimiento de la contraseña y la orden del administrador de cambiarla (E01-HU15). No la llevan las cuentas creadas con contraseña permanente (E01-HU07). |
| RN2 | Solo se quita la marca cambiando la contraseña, aquí o desde «Mi cuenta» (E01-HU05). |

## Criterios de aceptación

### CA1: Se pide el cambio

- **Dado** que mi cuenta tiene la marca de cambio obligatorio
- **Cuando** inicio sesión con mi contraseña
- **Entonces** se me pide una contraseña nueva antes de poder usar la plataforma

### CA2: No se puede saltar el cambio

- **Dado** que se me está pidiendo una contraseña nueva
- **Cuando** intento ir a otra pantalla de la plataforma
- **Entonces** no puedo usarla, porque todavía no he entrado: se me pide iniciar sesión y, al volver a entrar con mi
  contraseña, vuelvo a la pantalla de cambio de contraseña

### CA3: Contraseña que no cumple los requisitos

- **Dado** que se me está pidiendo una contraseña nueva
- **Cuando** escribo una de menos de 6 caracteres, o las dos veces no coinciden
- **Entonces** veo un mensaje que explica el problema y mi cuenta conserva la marca

### CA4: Cambio correcto

- **Dado** que se me está pidiendo una contraseña nueva
- **Cuando** escribo dos veces una contraseña válida
- **Entonces** entro en la plataforma y, en mis siguientes accesos, ya no se me pide cambiarla

### CA5: Cuenta sin la marca

- **Dado** que mi cuenta no tiene la marca de cambio obligatorio
- **Cuando** inicio sesión
- **Entonces** entro directamente, sin que se me pida cambiar la contraseña

### CA6: Entrar con Google con la marca

*Movido a [E10-HU01](../E10-acceso-con-google/E10-HU01-entrar-con-google.md) (CA6).*

### CA7: Aviso en una cuenta de Google

*Movido a [E10-HU04](../E10-acceso-con-google/E10-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md) (CA1).*

### CA8: Otras sesiones abiertas

- **Dado** que mi cuenta tiene la marca de cambio obligatorio y tengo una sesión abierta en otro dispositivo
- **Cuando** cambio la contraseña al entrar con contraseña
- **Entonces** la sesión del otro dispositivo se cierra, como mucho en el minuto siguiente

## Fuera de alcance

- Cambiar la contraseña de forma voluntaria (E01-HU05).
- Caducidad periódica de las contraseñas.
- Otras exigencias sobre la contraseña (que sea distinta de la anterior o de la temporal, mayúsculas, números...).

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)
- [ADR-N-0013: El acceso con Google pasa a una épica propia, la última en implementarse](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Si una cuenta con la marca entra con Google, ¿se le pide igualmente que cambie la contraseña? | Responsable de producto | No: solo se pide al entrar con contraseña (ADR-N-0009). Se ha movido a E10-HU01 (R7). |
| ¿Qué requisitos tiene la contraseña nueva? | Responsable de producto | Al menos 6 caracteres y nada más (R3). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Dudas resueltas: el cambio obligatorio solo se pide al entrar con contraseña; aviso en las cuentas de Google | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | La marca también se quita al cambiar la contraseña desde «Mi cuenta» | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Perfil con los perfiles del PRD, según la plantilla | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Revisión de casos límite: la contraseña exige 6 caracteres y nada más; al cambiarla se cierran las demás sesiones (R8, CA8) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Solo cuentas locales: lo relativo a Google se mueve a E09-HU01 (R6, CA6) y E09-HU04 (R7, CA7) (ADR-N-0013) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Enlace a ADR-N-0012, que afecta a esta historia | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | Pasa a Validada | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | CA2 precisado (nueva validación): mientras se pide el cambio no se ha entrado, así que otra pantalla pide iniciar sesión y, al volver a entrar, se vuelve a la de cambio | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | El cierre de las demás sesiones pasa de «al momento» a «como mucho en el minuto siguiente» (R8, CA8), para reflejar lo implementado y alinearlo con la spec de OpenSpec | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | Pasa a Implementada | Enric Miralles (redacción asistida por IA) |
