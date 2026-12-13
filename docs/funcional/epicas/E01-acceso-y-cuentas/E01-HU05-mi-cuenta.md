# E01-HU05 — Mi cuenta: cambiar la contraseña

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Implementada |
| Prioridad | Alta |
| Perfil | Administrador, Profesor, Alumno |
| Validada por | Enric Miralles (2026-12-13) |

## Historia

**Como** usuario, **quiero** que «Mi cuenta» me deje cambiar mi contraseña **para**
gestionar cómo entro sin tener que dar ni mantener otros datos.

## Descripción

Hoy «Mi cuenta» ofrece más opciones de las necesarias: editar los datos personales y el teléfono, cambiar el correo,
la verificación en dos pasos y descargar o eliminar los propios datos. Como los alumnos son menores y las cuentas las
gestionan el administrador y el profesor, «Mi cuenta» se queda solo con el cambio de contraseña. Vincular
la cuenta de Google se ha movido a E10-HU03.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | «Mi cuenta» solo ofrece cambiar la contraseña. |
| R2 | Para cambiar la contraseña se pide la actual y la nueva, escrita dos veces. |
| R3 | *Movido a [E10-HU03](../E10-acceso-con-google/E10-HU03-vincular-cuenta-de-google.md) (R2): vincular la cuenta de Google.* |
| R4 | *Movido a [E10-HU03](../E10-acceso-con-google/E10-HU03-vincular-cuenta-de-google.md) (R3): no se puede desvincular la cuenta de Google.* |
| R5 | «Mi cuenta» no ofrece editar el nombre, los apellidos ni el teléfono, cambiar el correo, la verificación en dos pasos ni descargar o eliminar los propios datos o la cuenta. |
| R6 | La plataforma no guarda el teléfono de nadie. |
| R7 | *Movido a [E10-HU04](../E10-acceso-con-google/E10-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md) (R1): aviso de que es la contraseña de la plataforma en las cuentas de Google.* |
| R8 | Al cambiar la contraseña se cierran las demás sesiones abiertas de la cuenta, como mucho en el minuto siguiente; la sesión desde la que se cambia sigue abierta. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Todas las cuentas tienen contraseña ([ADR-N-0009](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)). |
| RN2 | El nombre, los apellidos y el resto de la gestión de la cuenta, incluido desactivarla, los hace el administrador (E01-HU13, E01-HU14) ([ADR-N-0012](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)). |
| RN3 | La contraseña nueva tiene que tener al menos 6 caracteres. No se exige nada más. |
| RN4 | *Movido a [E10-HU03](../E10-acceso-con-google/E10-HU03-vincular-cuenta-de-google.md) (RN1): solo se vinculan cuentas de Google de los dominios habilitados.* |
| RN5 | Cambiar la contraseña quita la marca de cambio obligatorio, si la cuenta la tenía (E01-HU03). |
| RN6 | *Movido a [E10-HU04](../E10-acceso-con-google/E10-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md) (RN3): quien entra siempre con Google y no conoce su contraseña se la pide al administrador.* |
| RN7 | El administrador cambia su propia contraseña aquí: es lo único que puede hacer sobre su propia cuenta (E01-HU14 RN6). |

## Criterios de aceptación

### CA1: Opciones disponibles

- **Dado** que he iniciado sesión
- **Cuando** abro «Mi cuenta»
- **Entonces** solo veo la opción de cambiar la contraseña

### CA2: Cambio de contraseña correcto

- **Dado** que estoy en «Mi cuenta»
- **Cuando** escribo mi contraseña actual y dos veces una contraseña nueva válida
- **Entonces** veo un mensaje de confirmación y, a partir de ese momento, entro con la contraseña nueva

### CA3: Contraseña actual incorrecta

- **Dado** que estoy en «Mi cuenta»
- **Cuando** intento cambiar la contraseña con una contraseña actual incorrecta
- **Entonces** veo un mensaje de error y la contraseña no cambia

### CA4: Vincular Google

*Movido a [E10-HU03](../E10-acceso-con-google/E10-HU03-vincular-cuenta-de-google.md) (CA2).*

### CA5: Cuenta ya vinculada

*Movido a [E10-HU03](../E10-acceso-con-google/E10-HU03-vincular-cuenta-de-google.md) (CA3).*

### CA6: Cuenta de Google con otro correo

*Movido a [E10-HU03](../E10-acceso-con-google/E10-HU03-vincular-cuenta-de-google.md) (CA4).*

### CA7: Acceso con Google desactivado

*Movido a [E10-HU03](../E10-acceso-con-google/E10-HU03-vincular-cuenta-de-google.md) (CA5).*

### CA8: Aviso en una cuenta de Google

*Movido a [E10-HU04](../E10-acceso-con-google/E10-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md) (CA3).*

### CA9: Cambio con la marca de cambio obligatorio

*Movido a [E10-HU04](../E10-acceso-con-google/E10-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md) (CA5).*

### CA10: Cuenta de Google de un dominio no habilitado

*Movido a [E10-HU03](../E10-acceso-con-google/E10-HU03-vincular-cuenta-de-google.md) (CA6).*

### CA11: Otras sesiones abiertas

- **Dado** que tengo una sesión abierta en otro dispositivo
- **Cuando** cambio la contraseña en «Mi cuenta»
- **Entonces** la sesión del otro dispositivo se cierra, como mucho en el minuto siguiente, y la sesión actual sigue abierta

## Fuera de alcance

- Editar los propios datos, cambiar el correo, eliminar la propia cuenta y la verificación en dos pasos.
- Vincular la cuenta de Google (E10-HU03) y desvincularla.

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)
- [ADR-N-0013: El acceso con Google pasa a una épica propia, la última en implementarse](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Se puede vincular una cuenta de Google con un correo distinto del de la cuenta de la plataforma? | Responsable de producto | No: se muestra un error (ADR-N-0010). Se ha movido a E10-HU03 (R2). |
| Una cuenta sin contraseña (de un dominio de Google del centro), ¿puede crearse una contraseña desde «Mi cuenta»? | Responsable de producto | Ya no hay cuentas sin contraseña (ADR-N-0009). |
| Quien entra siempre con Google y no conoce su contraseña actual, ¿cómo la cambia? | Responsable de producto | Se la pide al administrador. Se ha movido a E10-HU04 (RN3). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Dudas resueltas: solo se vincula Google con el mismo correo; todas las cuentas tienen contraseña; aviso en las cuentas de Google | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Se quita desvincular la cuenta de Google de «Mi cuenta» | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Cambiar la contraseña quita la marca de cambio obligatorio (RN5, CA9) | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Perfil con los perfiles del PRD, según la plantilla | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Revisión de casos límite: contraseña de 6 caracteres (RN3), vincular solo con dominios habilitados (R3, CA10), cierre de las demás sesiones (R8, CA11), quien no conoce su contraseña la pide al administrador (RN6), sin eliminación de cuentas (RN2) y el administrador cambia su contraseña aquí (RN7) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Solo cuentas locales: «Mi cuenta» solo cambia la contraseña; vincular Google se separa en E09-HU03 y el aviso de las cuentas de Google pasa a E09-HU04 (ADR-N-0013) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Enlace a la decisión vigente (ADR-N-0012 sustituye a ADR-N-0011) | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | El cierre de las demás sesiones pasa de «al momento» a «como mucho en el minuto siguiente» (R8, CA11), para reflejar lo implementado y alinearlo con la spec de OpenSpec | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | Pasa a Implementada | Enric Miralles (redacción asistida por IA) |
