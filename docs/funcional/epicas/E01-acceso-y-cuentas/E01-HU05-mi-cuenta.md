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
| R3 | Para vincular la cuenta de Google, la persona entra con ella; desde entonces puede iniciar sesión con Google. Solo se puede vincular una cuenta de Google con el mismo correo que la cuenta de la plataforma; con otro, se muestra un error y no se vincula. |
| R4 | Se puede desvincular la cuenta de Google; desde entonces ya no se puede iniciar sesión con ella. |
| R5 | «Mi cuenta» no ofrece editar el nombre, los apellidos ni el teléfono, cambiar el correo, la verificación en dos pasos ni descargar o eliminar los propios datos o la cuenta. |
| R6 | La plataforma no guarda el teléfono de nadie. |
| R7 | Si es una cuenta de Google (con una cuenta de Google vinculada o, si la instalación tiene dominios de Google habilitados, con un correo de uno de ellos), al cambiar la contraseña se indica que se cambia la contraseña de acceso a la plataforma, no la de Google. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Todas las cuentas tienen contraseña ([ADR-N-0009](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)), así que siempre se puede desvincular Google. |
| RN2 | El nombre, los apellidos, la eliminación de la cuenta y el resto de la gestión los hace el administrador (E01-HU14, E01-HU16) ([ADR-N-0010](../../adr-negocio.md#adr-n-0010-cuenta-mínima-bloqueo-temporal-de-la-contraseña-y-desactivación-de-cuentas)). |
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

- **Dado** que mi cuenta está vinculada con Google
- **Cuando** desvinculo Google
- **Entonces** ya no puedo iniciar sesión con Google, pero sí con mi contraseña

### CA6: Cuenta de Google con otro correo

- **Dado** que mi cuenta no está vinculada con Google
- **Cuando** intento vincularla entrando con una cuenta de Google de un correo distinto del de mi cuenta
- **Entonces** veo un mensaje de error y mi cuenta no queda vinculada

### CA7: Acceso con Google desactivado

- **Dado** que el acceso con Google no está activado en la instalación
- **Cuando** abro «Mi cuenta»
- **Entonces** solo veo la opción de cambiar la contraseña

### CA8: Aviso en una cuenta de Google

- **Dado** que mi cuenta es una cuenta de Google
- **Cuando** voy a cambiar la contraseña en «Mi cuenta»
- **Entonces** veo un aviso que indica que cambio la contraseña de acceso a la plataforma, no la de Google

## Fuera de alcance

- Editar los propios datos, cambiar el correo, eliminar la propia cuenta y la verificación en dos pasos.

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0010: Cuenta mínima, bloqueo temporal de la contraseña y desactivación de cuentas](../../adr-negocio.md#adr-n-0010-cuenta-mínima-bloqueo-temporal-de-la-contraseña-y-desactivación-de-cuentas)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Se puede vincular una cuenta de Google con un correo distinto del de la cuenta de la plataforma? | Responsable de producto | No: se muestra un error (R3, ADR-N-0010). |
| Una cuenta sin contraseña (de un dominio de Google del centro), ¿puede crearse una contraseña desde «Mi cuenta»? | Responsable de producto | Ya no hay cuentas sin contraseña (ADR-N-0009). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Dudas resueltas: solo se vincula Google con el mismo correo; todas las cuentas tienen contraseña; aviso en las cuentas de Google | Enric Miralles (redacción asistida por IA) |
