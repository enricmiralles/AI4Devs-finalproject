# E01-HU03 — Cambio obligatorio de contraseña

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Cualquier usuario (administrador, profesor, alumno) |
| Validada por | — |

## Historia

**Como** usuario cuya cuenta tiene la marca de cambio obligatorio de contraseña, **quiero** que la plataforma me pida
una contraseña nueva al entrar **para** que solo yo conozca mi contraseña.

## Descripción

La plataforma ya lo permite. Una cuenta puede tener una marca que obliga a cambiar la contraseña en el siguiente
acceso. La plataforma solo mira si la cuenta tiene la marca, no cómo se creó: hoy la llevan por defecto las cuentas
creadas por invitación, pero es un criterio que puede cambiar sin afectar a esta historia.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Al entrar con una cuenta que tiene la marca, antes de usar la plataforma se pide una contraseña nueva, escrita dos veces. |
| R2 | Hasta que no la cambie, la persona no puede usar ninguna otra pantalla; si sale y vuelve a entrar, se le vuelve a pedir. |
| R3 | La contraseña nueva tiene que cumplir los requisitos de seguridad de la plataforma. |
| R4 | Al cambiarla, se quita la marca y la persona sigue a la plataforma. |
| R5 | Si la cuenta no tiene la marca, no se pide nada. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Ponen la marca: la creación de una cuenta por invitación (E01-HU06), el restablecimiento de la contraseña y la orden del administrador de cambiarla (E01-HU15). No la llevan las cuentas creadas con contraseña permanente (E01-HU07). |
| RN2 | Solo se quita la marca cambiando la contraseña. |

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
- **Cuando** escribo una que no cumple los requisitos, o las dos veces no coinciden
- **Entonces** veo un mensaje que explica el problema y mi cuenta conserva la marca

### CA4: Cambio correcto

- **Dado** que se me está pidiendo una contraseña nueva
- **Cuando** escribo dos veces una contraseña válida
- **Entonces** entro en la plataforma y, en mis siguientes accesos, ya no se me pide cambiarla

### CA5: Cuenta sin la marca

- **Dado** que mi cuenta no tiene la marca de cambio obligatorio
- **Cuando** inicio sesión
- **Entonces** entro directamente, sin que se me pida cambiar la contraseña

## Fuera de alcance

- Cambiar la contraseña de forma voluntaria (E01-HU05).
- Caducidad periódica de las contraseñas.

## Decisiones relacionadas

- [ADR-N-0006: Alta de cuentas por invitación o con contraseña permanente](../../adr-negocio.md#adr-n-0006-alta-de-cuentas-por-invitación-o-con-contraseña-permanente)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Si una cuenta con la marca entra con Google, ¿se le pide igualmente que cambie la contraseña? | Responsable de producto | |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
