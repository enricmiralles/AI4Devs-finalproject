# E01-HU07 — Crear una cuenta con contraseña permanente

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Implementada |
| Prioridad | Media |
| Perfil | Administrador |
| Validada por | Enric Miralles (2026-12-13) |

## Historia

**Como** administrador, **quiero** crear una cuenta fijando yo una contraseña permanente **para** dar acceso a una
persona cuando no se le puede enviar un correo.

## Descripción

Es la alternativa a la invitación (E01-HU06). La plataforma ya permite crear una cuenta escribiendo la contraseña. La
persona conserva esa contraseña hasta que decida cambiarla desde «Mi cuenta» (E01-HU05). Vale para un correo de
cualquier dominio ([ADR-N-0009](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Al crear una cuenta, el administrador puede elegir fijar una contraseña permanente, que escribe dos veces. |
| R2 | No se envía ningún correo con la contraseña. Si la instalación exige confirmar el correo, se envía el correo de confirmación y la persona no puede entrar hasta confirmarlo; si ese correo no se puede enviar, la cuenta no se crea y el administrador ve un mensaje de error. |
| R3 | La cuenta no lleva la marca de cambio obligatorio: la persona entra con esa contraseña sin que se le pida cambiarla. |
| R4 | La cuenta nueva aparece en el listado de usuarios. |
| R5 | Se piden el correo, el nombre y los apellidos, todos obligatorios y de 200 caracteres como máximo, como en la invitación (E01-HU06). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | El administrador comunica la contraseña a la persona por su cuenta. |
| RN2 | La contraseña tiene que tener al menos 6 caracteres. No se exige nada más. |
| RN3 | Si el correo ya tiene cuenta, se aplica lo mismo que en la invitación: advertencia y no cambia nada, se hayan elegido o no perfiles (E01-HU08). |
| RN4 | La cuenta creada no tiene ningún perfil, salvo los que se elijan al crearla (E01-HU08; [ADR-N-0007](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)). |
| RN5 | Esta forma de alta no depende de que la plataforma tenga el envío de correo activado. La instalación solo puede exigir confirmar el correo si tiene el envío activado (E01-HU17). |
| RN6 | El correo se trata como en la invitación: sin espacios ni mayúsculas, y se admite un correo con «+» (E01-HU06 RN7, RN8). |

## Criterios de aceptación

### CA1: Creación correcta

- **Dado** un correo que no tiene cuenta
- **Cuando** creo una cuenta con ese correo, un nombre, unos apellidos y una contraseña permanente válida escrita dos veces
- **Entonces** la cuenta aparece en el listado y no se envía ningún correo con la contraseña

### CA2: Acceso con la contraseña permanente

- **Dado** una cuenta creada con contraseña permanente
- **Cuando** la persona inicia sesión con esa contraseña
- **Entonces** entra en la plataforma sin que se le pida cambiarla

### CA3: Contraseñas distintas o débiles

- **Dado** que estoy creando una cuenta con contraseña permanente
- **Cuando** las dos contraseñas no coinciden o tienen menos de 6 caracteres
- **Entonces** veo un mensaje que explica el problema y no se crea la cuenta

### CA4: Correo que ya tiene cuenta

- **Dado** un correo que ya tiene cuenta
- **Cuando** intento crear una cuenta con contraseña permanente con él, elija o no algún perfil
- **Entonces** veo una advertencia, no se crea otra cuenta y la existente conserva su contraseña

### CA5: Correo de un dominio de Google habilitado

*Movido a [E10-HU04](../E10-acceso-con-google/E10-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md) (CA8).*

### CA6: Fallo al enviar el correo de confirmación

- **Dado** que la instalación exige confirmar el correo y el correo de confirmación no se puede enviar
- **Cuando** creo una cuenta con contraseña permanente
- **Entonces** veo un mensaje de error y la cuenta no se crea

## Fuera de alcance

- Que el profesor cree cuentas con contraseña permanente.

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)
- [ADR-N-0013: El acceso con Google pasa a una épica propia, la última en implementarse](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Se ofrece la contraseña permanente para un correo de un dominio de Google del centro, o esas cuentas se crean siempre sin contraseña (E01-HU10, eliminada)? | Responsable de producto | Sí: todas las cuentas tienen contraseña (ADR-N-0009). |
| Si la instalación exige confirmar el correo, ¿se envía el correo de confirmación a una cuenta con contraseña permanente? | Responsable de producto | Sí (R2). |
| ¿Qué requisitos tiene la contraseña? | Responsable de producto | Al menos 6 caracteres y nada más (RN2). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Dudas resueltas: vale para cualquier dominio; apellidos obligatorios; confirmación del correo según la instalación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Confirmada la regla del correo sin confirmar | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Se indica que E01-HU10 está eliminada | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Revisión de casos límite: contraseña de 6 caracteres (RN2), nombre y apellidos obligatorios (R5), fallo al enviar la confirmación (R2, CA6) y tratamiento del correo (RN6) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Solo cuentas locales: lo relativo a los dominios de Google se mueve a E09-HU04 (CA5, RN6; ADR-N-0013) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Enlace a ADR-N-0012, que afecta a esta historia | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | Pasa a Implementada | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | Nueva validación: un correo que ya tiene cuenta da la advertencia aunque se elijan perfiles (RN3, CA4) y los perfiles se eligen al crear la cuenta (RN4; E01-HU08) | Enric Miralles (redacción asistida por IA) |
