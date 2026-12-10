# E10-HU03 — Vincular la cuenta de Google desde «Mi cuenta»

| Campo | Valor |
|---|---|
| Épica | [E10 — Acceso con Google](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Alta |
| Perfil | Administrador, Profesor, Alumno |
| Validada por | — |

## Historia

**Como** usuario, **quiero** vincular mi cuenta de Google desde «Mi cuenta» **para** poder entrar con ella sin usar mi
contraseña.

## Descripción

Procede de E01-HU05, de la que se separó al mover el acceso con Google a esta épica
([ADR-N-0013](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)).
En E01, «Mi cuenta» solo permite cambiar la contraseña (E01-HU05). Con el acceso con Google activado, permite también
vincular la cuenta de Google; la vinculación no se puede deshacer desde «Mi cuenta».

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Si el acceso con Google está activado y la cuenta todavía no está vinculada, «Mi cuenta» ofrece, además de cambiar la contraseña (E01-HU05), vincular la cuenta de Google. *(De E01-HU05 R1.)* |
| R2 | Para vincular la cuenta de Google, la persona entra con ella; desde entonces puede iniciar sesión con Google. Solo se puede vincular una cuenta de Google con el mismo correo que la cuenta de la plataforma y, si la instalación limita los dominios de Google, de uno de esos dominios; en otro caso, se muestra un error y no se vincula. *(De E01-HU05 R3.)* |
| R3 | «Mi cuenta» no permite desvincular la cuenta de Google: una vez vinculada, se mantiene. *(De E01-HU05 R4.)* |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Si la instalación limita los dominios de Google, solo se pueden vincular cuentas de Google de esos dominios. *(De E01-HU05 RN4.)* |
| RN2 | Todas las cuentas tienen contraseña ([ADR-N-0009](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)): aunque tengan Google vinculado, también pueden entrar con ella. *(De E01-HU05 RN1.)* |
| RN3 | Solo quita la vinculación desactivar la cuenta (E10-HU04 R3). |

## Criterios de aceptación

### CA1: Opciones disponibles

*(De E01-HU05 CA1.)*

- **Dado** que he iniciado sesión, el acceso con Google está activado y mi cuenta no está vinculada con Google
- **Cuando** abro «Mi cuenta»
- **Entonces** solo veo las opciones de cambiar la contraseña y de vincular Google

### CA2: Vincular Google

*(De E01-HU05 CA4.)*

- **Dado** que mi cuenta no está vinculada con Google
- **Cuando** la vinculo entrando con mi cuenta de Google
- **Entonces** a partir de ese momento puedo iniciar sesión con Google

### CA3: Cuenta ya vinculada

*(De E01-HU05 CA5.)*

- **Dado** que mi cuenta ya está vinculada con Google
- **Cuando** abro «Mi cuenta»
- **Entonces** veo que está vinculada y no se me ofrece desvincularla

### CA4: Cuenta de Google con otro correo

*(De E01-HU05 CA6.)*

- **Dado** que mi cuenta no está vinculada con Google
- **Cuando** intento vincularla entrando con una cuenta de Google de un correo distinto del de mi cuenta
- **Entonces** veo un mensaje de error y mi cuenta no queda vinculada

### CA5: Acceso con Google desactivado

*(De E01-HU05 CA7.)*

- **Dado** que el acceso con Google no está activado en la instalación
- **Cuando** abro «Mi cuenta»
- **Entonces** solo veo la opción de cambiar la contraseña

### CA6: Cuenta de Google de un dominio no habilitado

*(De E01-HU05 CA10.)*

- **Dado** que mi cuenta no está vinculada con Google y la instalación solo habilita el dominio del centro
- **Cuando** intento vincularla entrando con una cuenta de Google de otro dominio
- **Entonces** veo un mensaje de error y mi cuenta no queda vinculada

## Fuera de alcance

- Desvincular la cuenta de Google.
- Cambiar la contraseña desde «Mi cuenta» (E01-HU05).

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)
- [ADR-N-0013: El acceso con Google pasa a una épica propia, la última en implementarse](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Se puede vincular una cuenta de Google con un correo distinto del de la cuenta de la plataforma? | Responsable de producto | No: se muestra un error (R2, ADR-N-0010). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación, como parte de E01-HU05 (ver su historial) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Separada de E01-HU05 y movida a E09, la última épica (ADR-N-0013). Pendiente de revisar | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Enlace a la decisión vigente (ADR-N-0012 sustituye a ADR-N-0011) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Renumerada: la épica E09 pasa a ser E10 (era E09-HU03) al crearse la nueva E09 de corrección con IA | Enric Miralles (redacción asistida por IA) |
