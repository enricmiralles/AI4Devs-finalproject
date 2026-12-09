# E01-HU05 — Mi cuenta: cambiar la contraseña y vincular Google

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Administrador, Profesor, Alumno |
| Validada por | — |

## Historia

**Como** usuario, **quiero** que «Mi cuenta» me deje cambiar mi contraseña y vincular mi cuenta de Google **para**
gestionar cómo entro sin tener que dar ni mantener otros datos.

## Descripción

Hoy «Mi cuenta» ofrece más opciones de las necesarias: editar los datos personales y el teléfono, cambiar el correo,
la verificación en dos pasos y descargar o eliminar los propios datos. Como los alumnos son menores y las cuentas las
gestionan el administrador y el profesor, «Mi cuenta» se queda solo con el cambio de contraseña y la vinculación con
Google.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | «Mi cuenta» solo ofrece cambiar la contraseña y, si el acceso con Google está activado y la cuenta todavía no está vinculada, vincular la cuenta de Google. |
| R2 | Para cambiar la contraseña se pide la actual y la nueva, escrita dos veces. |
| R3 | Para vincular la cuenta de Google, la persona entra con ella; desde entonces puede iniciar sesión con Google. Solo se puede vincular una cuenta de Google con el mismo correo que la cuenta de la plataforma y, si la instalación limita los dominios de Google, de uno de esos dominios; en otro caso, se muestra un error y no se vincula. |
| R4 | «Mi cuenta» no permite desvincular la cuenta de Google: una vez vinculada, se mantiene. |
| R5 | «Mi cuenta» no ofrece editar el nombre, los apellidos ni el teléfono, cambiar el correo, la verificación en dos pasos ni descargar o eliminar los propios datos o la cuenta. |
| R6 | La plataforma no guarda el teléfono de nadie. |
| R7 | Si es una cuenta de Google (con una cuenta de Google vinculada o, si la instalación tiene dominios de Google habilitados, con un correo de uno de ellos), al cambiar la contraseña se indica que se cambia la contraseña de acceso a la plataforma, no la de Google. |
| R8 | Al cambiar la contraseña se cierran al momento las demás sesiones abiertas de la cuenta; la sesión desde la que se cambia sigue abierta. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Todas las cuentas tienen contraseña ([ADR-N-0009](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)): aunque tengan Google vinculado, también pueden entrar con ella. |
| RN2 | El nombre, los apellidos y el resto de la gestión de la cuenta, incluido desactivarla, los hace el administrador (E01-HU13, E01-HU14) ([ADR-N-0011](../../adr-negocio.md#adr-n-0011-cuenta-mínima-sin-desvincular-google-y-gestión-de-cuentas-por-el-administrador-y-el-profesor)). |
| RN3 | La contraseña nueva tiene que tener al menos 6 caracteres. No se exige nada más. |
| RN4 | Si la instalación limita los dominios de Google, solo se pueden vincular cuentas de Google de esos dominios. |
| RN5 | Cambiar la contraseña quita la marca de cambio obligatorio, si la cuenta la tenía (E01-HU03). |
| RN6 | Quien entra siempre con Google y no conoce su contraseña actual no puede cambiarla desde «Mi cuenta»: se la pide al administrador, que se la restablece o se la fija (E01-HU15). |
| RN7 | El administrador cambia su propia contraseña aquí: es lo único que puede hacer sobre su propia cuenta (E01-HU14 RN6). |

## Criterios de aceptación

### CA1: Opciones disponibles

- **Dado** que he iniciado sesión y el acceso con Google está activado
- **Cuando** abro «Mi cuenta»
- **Entonces** solo veo las opciones de cambiar la contraseña y de vincular Google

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

### CA5: Cuenta ya vinculada

- **Dado** que mi cuenta ya está vinculada con Google
- **Cuando** abro «Mi cuenta»
- **Entonces** veo que está vinculada y no se me ofrece desvincularla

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

### CA9: Cambio con la marca de cambio obligatorio

- **Dado** que mi cuenta tiene la marca de cambio obligatorio, he entrado con Google y conozco mi contraseña actual
- **Cuando** cambio la contraseña en «Mi cuenta»
- **Entonces** la marca desaparece y, al entrar con la contraseña nueva, no se me pide cambiarla

### CA10: Cuenta de Google de un dominio no habilitado

- **Dado** que mi cuenta no está vinculada con Google y la instalación solo habilita el dominio del centro
- **Cuando** intento vincularla entrando con una cuenta de Google de otro dominio
- **Entonces** veo un mensaje de error y mi cuenta no queda vinculada

### CA11: Otras sesiones abiertas

- **Dado** que tengo una sesión abierta en otro dispositivo
- **Cuando** cambio la contraseña en «Mi cuenta»
- **Entonces** la sesión del otro dispositivo se cierra al momento y la sesión actual sigue abierta

## Fuera de alcance

- Editar los propios datos, cambiar el correo, eliminar la propia cuenta y la verificación en dos pasos.
- Desvincular la cuenta de Google.

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0011: Cuenta mínima sin desvincular Google y gestión de cuentas por el administrador y el profesor](../../adr-negocio.md#adr-n-0011-cuenta-mínima-sin-desvincular-google-y-gestión-de-cuentas-por-el-administrador-y-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Se puede vincular una cuenta de Google con un correo distinto del de la cuenta de la plataforma? | Responsable de producto | No: se muestra un error (R3, ADR-N-0010). |
| Una cuenta sin contraseña (de un dominio de Google del centro), ¿puede crearse una contraseña desde «Mi cuenta»? | Responsable de producto | Ya no hay cuentas sin contraseña (ADR-N-0009). |
| Quien entra siempre con Google y no conoce su contraseña actual, ¿cómo la cambia? | Responsable de producto | Se la pide al administrador (RN6). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Dudas resueltas: solo se vincula Google con el mismo correo; todas las cuentas tienen contraseña; aviso en las cuentas de Google | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Se quita desvincular la cuenta de Google de «Mi cuenta» | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Cambiar la contraseña quita la marca de cambio obligatorio (RN5, CA9) | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Perfil con los perfiles del PRD, según la plantilla | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Revisión de casos límite: contraseña de 6 caracteres (RN3), vincular solo con dominios habilitados (R3, CA10), cierre de las demás sesiones (R8, CA11), quien no conoce su contraseña la pide al administrador (RN6), sin eliminación de cuentas (RN2) y el administrador cambia su contraseña aquí (RN7) | Enric Miralles (redacción asistida por IA) |
