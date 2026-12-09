# E01-HU11 — Entrar con la cuenta de Google del centro

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Cualquier usuario (administrador, profesor, alumno) |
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

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Entrar con Google nunca crea una cuenta ([ADR-N-0006](../../adr-negocio.md#adr-n-0006-alta-de-cuentas-por-invitación-o-con-contraseña-permanente)). |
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

## Fuera de alcance

- Otros proveedores de acceso.
- Qué ve quien entra con Google sin cuenta (E01-HU12).

## Decisiones relacionadas

- [ADR-N-0006: Alta de cuentas por invitación o con contraseña permanente](../../adr-negocio.md#adr-n-0006-alta-de-cuentas-por-invitación-o-con-contraseña-permanente)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Texto del mensaje de dominio no habilitado (propuesta: «Solo se puede entrar con la cuenta de Google del centro.»). | Responsable de producto | |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
