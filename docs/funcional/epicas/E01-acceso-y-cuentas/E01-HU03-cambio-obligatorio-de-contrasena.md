# E01-HU03 — Cambio obligatorio de contraseña

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Administrador, Profesor, Alumno |
| Validada por | — |

## Historia

**Como** usuario cuya cuenta tiene la marca de cambio obligatorio de contraseña, **quiero** que la plataforma me pida
una contraseña nueva al entrar **para** que solo yo conozca mi contraseña.

## Descripción

La plataforma ya lo permite. Una cuenta puede tener una marca que obliga a cambiar la contraseña en el siguiente
acceso. La plataforma solo mira si la cuenta tiene la marca, no cómo se creó: hoy la llevan por defecto las cuentas
creadas por invitación, pero es un criterio que puede cambiar sin afectar a esta historia. La marca solo cuenta al
entrar con contraseña: quien entra con Google entra directamente y la cuenta conserva la marca hasta que cambie la
contraseña ([ADR-N-0009](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Al entrar con contraseña con una cuenta que tiene la marca, antes de usar la plataforma se pide una contraseña nueva, escrita dos veces. |
| R2 | Hasta que no la cambie, la persona no puede usar ninguna otra pantalla; si sale y vuelve a entrar con contraseña, se le vuelve a pedir. |
| R3 | La contraseña nueva tiene que tener al menos 6 caracteres. No se exige nada más (mayúsculas, números, símbolos...). |
| R4 | Al cambiarla, se quita la marca y la persona sigue a la plataforma. |
| R5 | Si la cuenta no tiene la marca, no se pide nada. |
| R6 | Al entrar con Google no se pide el cambio aunque la cuenta tenga la marca, y la marca se conserva. |
| R7 | Si es una cuenta de Google (con una cuenta de Google vinculada o, si la instalación tiene dominios de Google habilitados, con un correo de uno de ellos), en la pantalla del cambio se indica que se cambia la contraseña de acceso a la plataforma, no la de Google. |
| R8 | Al cambiar la contraseña se cierran al momento las demás sesiones que la cuenta tuviera abiertas. |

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
- **Entonces** vuelvo a la pantalla de cambio de contraseña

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

- **Dado** que mi cuenta tiene la marca de cambio obligatorio y tiene vinculada mi cuenta de Google
- **Cuando** entro con Google
- **Entonces** entro directamente, sin que se me pida cambiar la contraseña, y la próxima vez que entre con contraseña se me pedirá

### CA7: Aviso en una cuenta de Google

- **Dado** que mi cuenta es una cuenta de Google y tiene la marca de cambio obligatorio
- **Cuando** entro con contraseña y se me pide una contraseña nueva
- **Entonces** veo un aviso que indica que cambio la contraseña de acceso a la plataforma, no la de Google

### CA8: Otras sesiones abiertas

- **Dado** que mi cuenta tiene la marca de cambio obligatorio y tengo una sesión abierta en otro dispositivo (porque entré con Google)
- **Cuando** cambio la contraseña al entrar con contraseña
- **Entonces** la sesión del otro dispositivo se cierra al momento

## Fuera de alcance

- Cambiar la contraseña de forma voluntaria (E01-HU05).
- Caducidad periódica de las contraseñas.
- Otras exigencias sobre la contraseña (que sea distinta de la anterior o de la temporal, mayúsculas, números...).

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Si una cuenta con la marca entra con Google, ¿se le pide igualmente que cambie la contraseña? | Responsable de producto | No: solo se pide al entrar con contraseña (R6, ADR-N-0009). |
| ¿Qué requisitos tiene la contraseña nueva? | Responsable de producto | Al menos 6 caracteres y nada más (R3). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Dudas resueltas: el cambio obligatorio solo se pide al entrar con contraseña; aviso en las cuentas de Google | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | La marca también se quita al cambiar la contraseña desde «Mi cuenta» | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Perfil con los perfiles del PRD, según la plantilla | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Revisión de casos límite: la contraseña exige 6 caracteres y nada más; al cambiarla se cierran las demás sesiones (R8, CA8) | Enric Miralles (redacción asistida por IA) |
