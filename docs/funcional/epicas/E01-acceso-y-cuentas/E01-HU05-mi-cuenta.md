# E01-HU05 — Mi cuenta: cambiar la contraseña y vincular Google

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Cualquier usuario (administrador, profesor, alumno) |
| Validada por | — |

## Historia

**Como** usuario, **quiero** que «Mi cuenta» me deje cambiar mi contraseña y vincular o desvincular mi cuenta de
Google **para** gestionar cómo entro sin tener que dar ni mantener otros datos.

## Descripción

Hoy «Mi cuenta» ofrece más opciones de las necesarias: editar los datos personales y el teléfono, cambiar el correo,
la verificación en dos pasos y descargar o eliminar los propios datos. Como los alumnos son menores y las cuentas las
gestionan el administrador y el profesor, «Mi cuenta» se queda solo con el cambio de contraseña y la vinculación con
Google.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | «Mi cuenta» solo ofrece cambiar la contraseña y, si el acceso con Google está activado, vincular o desvincular la cuenta de Google. |
| R2 | Para cambiar la contraseña se pide la actual y la nueva, escrita dos veces. |
| R3 | Para vincular la cuenta de Google, la persona entra con ella; desde entonces puede iniciar sesión con Google. |
| R4 | Se puede desvincular la cuenta de Google; desde entonces ya no se puede iniciar sesión con ella. |
| R5 | «Mi cuenta» no ofrece editar el nombre, los apellidos ni el teléfono, cambiar el correo, la verificación en dos pasos ni descargar o eliminar los propios datos o la cuenta. |
| R6 | La plataforma no guarda el teléfono de nadie. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Nadie puede quedarse sin forma de entrar: no se puede desvincular Google si la cuenta no tiene contraseña. |
| RN2 | El nombre, los apellidos, la eliminación de la cuenta y el resto de la gestión los hace el administrador (E01-HU14, E01-HU16) ([ADR-N-0008](../../adr-negocio.md#adr-n-0008-cuenta-mínima-y-desactivación-de-cuentas)). |
| RN3 | La contraseña nueva tiene que cumplir los requisitos de seguridad de la plataforma. |
| RN4 | Si la instalación limita los dominios de Google, solo se pueden vincular cuentas de Google de esos dominios. |

## Criterios de aceptación

### CA1: Opciones disponibles

- **Dado** que he iniciado sesión y el acceso con Google está activado
- **Cuando** abro «Mi cuenta»
- **Entonces** solo veo las opciones de cambiar la contraseña y de vincular o desvincular Google

### CA2: Cambio de contraseña correcto

- **Dado** que estoy en «Mi cuenta»
- **Cuando** escribo mi contraseña actual y dos veces una contraseña nueva válida
- **Entonces** veo un mensaje de confirmación y, a partir de ese momento, entro con la contraseña nueva

### CA3: Contraseña actual incorrecta

- **Dado** que estoy en «Mi cuenta»
- **Cuando** intento cambiar la contraseña con una contraseña actual incorrecta
- **Entonces** veo un mensaje de error y la contraseña no cambia

### CA4: Vincular Google

- **Dado** que mi cuenta no está vinculada con Google
- **Cuando** la vinculo entrando con mi cuenta de Google
- **Entonces** a partir de ese momento puedo iniciar sesión con Google

### CA5: Desvincular Google

- **Dado** que mi cuenta tiene contraseña y está vinculada con Google
- **Cuando** desvinculo Google
- **Entonces** ya no puedo iniciar sesión con Google, pero sí con mi contraseña

### CA6: Cuenta sin contraseña

- **Dado** que mi cuenta no tiene contraseña y está vinculada con Google
- **Cuando** abro «Mi cuenta»
- **Entonces** no puedo desvincular Google

### CA7: Acceso con Google desactivado

- **Dado** que el acceso con Google no está activado en la instalación
- **Cuando** abro «Mi cuenta»
- **Entonces** solo veo la opción de cambiar la contraseña

## Fuera de alcance

- Editar los propios datos, cambiar el correo, eliminar la propia cuenta y la verificación en dos pasos.

## Decisiones relacionadas

- [ADR-N-0008: Cuenta mínima y desactivación de cuentas](../../adr-negocio.md#adr-n-0008-cuenta-mínima-y-desactivación-de-cuentas)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Se puede vincular una cuenta de Google con un correo distinto del de la cuenta de la plataforma? | Responsable de producto | |
| Una cuenta sin contraseña (de un dominio de Google del centro), ¿puede crearse una contraseña desde «Mi cuenta»? | Responsable de producto | |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
