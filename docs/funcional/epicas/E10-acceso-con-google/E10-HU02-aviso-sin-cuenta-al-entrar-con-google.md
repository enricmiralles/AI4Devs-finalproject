# E10-HU02 — Aviso de cuenta inexistente al entrar con Google

| Campo | Valor |
|---|---|
| Épica | [E10 — Acceso con Google](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Alta |
| Perfil | Alumno, Profesor (todavía sin cuenta en la plataforma) |
| Validada por | — |

## Historia

**Como** persona sin cuenta que intenta entrar con Google, **quiero** que la plataforma me diga que no tengo cuenta
**para** saber que no puedo entrar y que tengo que pedirla yo mismo a mi profesor.

## Descripción

Como nadie se registra por su cuenta, quien entra con una cuenta de Google que no tiene cuenta en la plataforma no
puede entrar. La plataforma **solo muestra un mensaje** a esa persona: no avisa al profesor ni a nadie, no crea ninguna
cuenta y no guarda ninguna solicitud. Es la propia persona quien habla con su profesor.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | La plataforma muestra el mensaje: «No tienes cuenta en la plataforma. Si crees que deberías tenerla, habla con tu profesor.». |
| R2 | El mensaje ofrece volver a la página de inicio de sesión. |
| R3 | La persona no queda dentro de la plataforma. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | No se crea ninguna cuenta. |
| RN2 | No se avisa a nadie: ni al profesor ni al administrador. |
| RN3 | No se guarda ninguna solicitud de acceso. |
| RN4 | Si la cuenta de Google es de un dominio no habilitado, se ve el mensaje de dominio no habilitado (E10-HU01 R4), no este. |

## Criterios de aceptación

### CA1: Mensaje a quien no tiene cuenta

- **Dado** una cuenta de Google cuyo correo no tiene cuenta en la plataforma
- **Cuando** la persona entra con Google
- **Entonces** ve el mensaje «No tienes cuenta en la plataforma. Si crees que deberías tenerla, habla con tu profesor.» y no entra en la plataforma

### CA2: No se avisa a nadie ni se crea nada

- **Dado** que una persona sin cuenta ha intentado entrar con Google
- **Cuando** el administrador y su profesor revisan la plataforma y su correo
- **Entonces** no hay ninguna cuenta nueva, ninguna solicitud ni ningún aviso de ese intento

### CA3: Intentos repetidos

- **Dado** que una persona sin cuenta ya ha visto el mensaje
- **Cuando** vuelve a entrar con Google
- **Entonces** ve el mismo mensaje y sigue sin crearse nada

### CA4: Volver al inicio de sesión

- **Dado** que veo el mensaje de que no tengo cuenta
- **Cuando** elijo volver
- **Entonces** llego a la página de inicio de sesión

### CA5: Idioma

- **Dado** que he elegido el catalán
- **Cuando** veo el mensaje de que no tengo cuenta
- **Entonces** lo veo en catalán

## Fuera de alcance

- Avisar al profesor o al administrador del intento.
- Pedir acceso o registrarse desde la plataforma.

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)
- [ADR-N-0013: El acceso con Google pasa a una épica propia, la última en implementarse](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Ninguna. | | |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Enlace a la decisión vigente (ADR-N-0009 sustituye a ADR-N-0006) | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Perfil con los perfiles del PRD, según la plantilla | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Con un dominio no habilitado se ve el mensaje de dominio no habilitado (RN4) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Movida de E01 (era E01-HU12) a E09, la última épica (ADR-N-0013). Pendiente de revisar | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Enlace a ADR-N-0012, que afecta a esta historia | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Renumerada: la épica E09 pasa a ser E10 (era E09-HU02) al crearse la nueva E09 de corrección con IA | Enric Miralles (redacción asistida por IA) |
