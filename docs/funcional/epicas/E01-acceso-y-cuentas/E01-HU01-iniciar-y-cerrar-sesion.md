# E01-HU01 — Iniciar y cerrar sesión con correo y contraseña

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Cualquier usuario (administrador, profesor, alumno) |
| Validada por | — |

## Historia

**Como** usuario con cuenta, **quiero** entrar en la plataforma con mi correo y mi contraseña y cerrar la sesión al
terminar **para** usar la plataforma según mi perfil sin que otra persona pueda seguir con mi sesión en un dispositivo
compartido.

## Descripción

Es la forma básica de entrar. La plataforma ya lo permite; lo que cambia es que la página de inicio de sesión deja de
ofrecer la opción de registrarse, porque las cuentas solo las crean el administrador y el profesor. Lo que ve cada
persona después de entrar lo definen las demás épicas (por ejemplo, el alumno va directamente a su clase activa, E08).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | La página de inicio de sesión pide el correo y la contraseña. |
| R2 | Con un correo y una contraseña correctos, la persona entra en la plataforma. |
| R3 | Si el correo o la contraseña no son correctos, la persona no entra y ve un mensaje que no indica cuál de los dos falla ni si el correo tiene cuenta. |
| R4 | La página de inicio de sesión no ofrece ninguna opción para registrarse. |
| R5 | Una cuenta inactiva no puede entrar y ve un mensaje que se lo indica (ver E01-HU13). |
| R6 | Desde cualquier pantalla de la plataforma se puede cerrar la sesión. |
| R7 | Después de cerrar la sesión, para volver a usar la plataforma hay que iniciar sesión de nuevo. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Solo pueden entrar las cuentas creadas por el administrador o por el profesor ([ADR-N-0006](../../adr-negocio.md#adr-n-0006-alta-de-cuentas-por-invitación-o-con-contraseña-permanente)). |
| RN2 | Tras varios intentos con una contraseña incorrecta, la cuenta se bloquea durante un tiempo (E01-HU02). |
| RN3 | Si la cuenta tiene la marca de cambio obligatorio de contraseña, antes de seguir tiene que cambiarla (E01-HU03). |
| RN4 | Las pantallas se ven en castellano o en catalán, según el idioma elegido, y se pueden usar en el móvil, la tableta y el ordenador. |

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
- **Cuando** inicio sesión con mi correo y mi contraseña correctos
- **Entonces** no entro y veo un mensaje que indica que mi cuenta está inactiva

### CA6: Cerrar la sesión

- **Dado** que he iniciado sesión
- **Cuando** cierro la sesión
- **Entonces** salgo de la plataforma y, si intento abrir una de sus pantallas, se me pide iniciar sesión

### CA7: Idioma

- **Dado** que he elegido el catalán
- **Cuando** abro la página de inicio de sesión o veo uno de sus mensajes
- **Entonces** lo veo en catalán

## Fuera de alcance

- Registrarse por cuenta propia.
- Recuperar la contraseña olvidada (E01-HU04) y entrar con Google (E01-HU11).
- La pantalla a la que se llega después de entrar (E03, E08).

## Decisiones relacionadas

- [ADR-N-0006: Alta de cuentas por invitación o con contraseña permanente](../../adr-negocio.md#adr-n-0006-alta-de-cuentas-por-invitación-o-con-contraseña-permanente)
- [ADR-N-0008: Cuenta mínima y desactivación de cuentas](../../adr-negocio.md#adr-n-0008-cuenta-mínima-y-desactivación-de-cuentas)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Texto exacto del mensaje de cuenta inactiva (p. ej. «Tu cuenta está inactiva. Habla con tu profesor.»). | Responsable de producto | |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
