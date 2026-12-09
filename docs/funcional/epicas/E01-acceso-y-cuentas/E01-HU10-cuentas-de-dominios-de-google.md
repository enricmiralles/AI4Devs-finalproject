# E01-HU10 — Cuentas de los dominios de Google del centro

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** que las cuentas de los dominios de Google del centro se creen sin contraseña
**para** que sus usuarios entren solo con su cuenta de Google y no tengan que recordar otra contraseña.

## Descripción

Cada instalación puede habilitar uno o varios dominios de correo de Google (los del centro). Las cuentas de esos
dominios entran con Google (E01-HU11), así que no necesitan ninguna contraseña de la plataforma. En desarrollo no se
habilita ningún dominio; en producción se decide en cada centro.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Cada instalación puede habilitar uno o varios dominios de correo de Google como ajuste de instalación. |
| R2 | Al crear una cuenta con un correo de un dominio habilitado, no se genera ni se envía ninguna contraseña. |
| R3 | La persona recibe un correo que le indica que puede entrar con su cuenta de Google del centro. |
| R4 | La cuenta no lleva la marca de cambio obligatorio de contraseña. |
| R5 | Las cuentas con un correo que no es de un dominio habilitado se crean con contraseña, por invitación o con contraseña permanente (E01-HU06, E01-HU07). |
| R6 | Si no hay ningún dominio habilitado, todas las cuentas se crean con contraseña. |
| R7 | El correo se envía en el idioma configurado en la instalación. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Vale para todas las altas: las del administrador y las invitaciones del profesor (E03). |
| RN2 | Solo tiene sentido si el acceso con Google está activado en la instalación. |
| RN3 | Si el correo ya tiene cuenta, se aplican las reglas de E01-HU06 y E01-HU08. |

## Criterios de aceptación

### CA1: Correo de un dominio habilitado

- **Dado** que la instalación tiene habilitado el dominio de Google del centro
- **Cuando** creo una cuenta con un correo de ese dominio
- **Entonces** no se genera ninguna contraseña y la persona recibe un correo que le indica que entre con su cuenta de Google

### CA2: Primer acceso con Google

- **Dado** una cuenta creada con un correo de un dominio habilitado
- **Cuando** la persona entra con su cuenta de Google
- **Entonces** entra en la plataforma sin que se le pida ninguna contraseña

### CA3: Correo de otro dominio

- **Dado** que la instalación tiene habilitado el dominio de Google del centro
- **Cuando** creo una cuenta por invitación con un correo de otro dominio
- **Entonces** la cuenta se crea con una contraseña temporal enviada por correo

### CA4: Varios dominios

- **Dado** que la instalación tiene habilitados dos dominios
- **Cuando** creo cuentas con correos de cualquiera de los dos
- **Entonces** las dos se crean sin contraseña

### CA5: Sin dominios habilitados

- **Dado** que la instalación no tiene ningún dominio habilitado
- **Cuando** creo una cuenta por invitación
- **Entonces** la cuenta se crea con una contraseña temporal enviada por correo

## Fuera de alcance

- Gestionar los dominios desde la plataforma: es un ajuste de instalación.

## Decisiones relacionadas

- [ADR-N-0006: Alta de cuentas por invitación o con contraseña permanente](../../adr-negocio.md#adr-n-0006-alta-de-cuentas-por-invitación-o-con-contraseña-permanente)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Con dominios habilitados, ¿se pueden crear cuentas con correos de otros dominios (como se ha supuesto en R5), o solo de los habilitados? | Responsable de producto | |
| El aviso de R3, ¿se envía por correo, o solo se le indica al administrador en pantalla para que lo comunique? | Responsable de producto | |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
