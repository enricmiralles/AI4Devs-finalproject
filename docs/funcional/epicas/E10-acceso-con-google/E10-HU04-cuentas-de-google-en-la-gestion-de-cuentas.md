# E10-HU04 — Las cuentas de Google en la gestión de cuentas y contraseñas

| Campo | Valor |
|---|---|
| Épica | [E10 — Acceso con Google](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Alta |
| Perfil | Administrador, Profesor, Alumno |
| Validada por | — |

## Historia

**Como** usuario con una cuenta de Google, **quiero** que la plataforma me indique cuándo cambio su contraseña y no la
de Google, y que la gestión de mi cuenta tenga en cuenta su vinculación con Google, **para** no confundir las dos
contraseñas y que solo yo pueda entrar con Google en mi cuenta.

## Descripción

Reúne las reglas de las cuentas de Google que estaban repartidas en las historias de E01 y que se movieron a esta épica
([ADR-N-0013](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)).
Cada requerimiento, regla o criterio indica de qué historia procede.

Una **cuenta de Google** es la que tiene vinculada una cuenta de Google o, si la instalación tiene dominios de Google
habilitados, la que tiene un correo de uno de ellos. Todas las cuentas tienen su contraseña de la plataforma
([ADR-N-0009](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)),
también las de Google.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | En una cuenta de Google se indica que se cambia la contraseña de acceso a la plataforma, no la de Google: en la pantalla del cambio obligatorio (E01-HU03), en el correo y en la página para fijar la contraseña nueva al recuperarla (E01-HU04), al cambiarla en «Mi cuenta» (E01-HU05) y en el correo de restablecimiento que envía el administrador (E01-HU15). *(De E01-HU03 R7, E01-HU04 R8, E01-HU05 R7 y E01-HU15 R5.)* |
| R2 | Si el correo de una cuenta creada por invitación es de un dominio de Google habilitado, el correo de invitación indica además que puede entrar con su cuenta de Google del centro. *(De E01-HU06 R8.)* |
| R3 | Desactivar una cuenta elimina su vinculación con la cuenta de Google, si la tenía. Si se reactiva, se vincula de nuevo cuando la persona entra con Google con el mismo correo (E10-HU01). *(De E01-HU13 R3 y R8.)* |
| R4 | El administrador no puede cambiar el correo de una cuenta con Google vinculado. Tampoco el de una cuenta pendiente de confirmar el correo que ha entrado con Google, porque queda vinculada (E10-HU01 R8). Como desactivar elimina la vinculación (R3), el correo de una cuenta inactiva sí se puede cambiar. *(De E01-HU14 R5 y RN4.)* |
| R5 | Restablecer o fijar la contraseña y exigir su cambio (E01-HU15) solo afectan al acceso con contraseña: quien entra con Google no tiene que cambiarla (E10-HU01 R7). *(De E01-HU15 R6.)* |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Se puede crear una cuenta con un correo de un dominio de Google habilitado, por invitación o con contraseña permanente: también tiene contraseña y, si es por invitación, marca de cambio obligatorio. Lo único que cambia es el mensaje del correo de invitación (R2). *(De E01-HU06 RN5.)* |
| RN2 | Quien entra con Google no tiene que usar la contraseña temporal ni cambiarla (E01-HU03, E10-HU01). *(De E01-HU06 RN6.)* |
| RN3 | Quien entra siempre con Google y no conoce su contraseña actual no puede cambiarla desde «Mi cuenta»: se la pide al administrador, que se la restablece o se la fija (E01-HU15). *(De E01-HU05 RN6.)* |

## Criterios de aceptación

### CA1: Aviso en el cambio obligatorio

*(De E01-HU03 CA7.)*

- **Dado** que mi cuenta es una cuenta de Google y tiene la marca de cambio obligatorio
- **Cuando** entro con contraseña y se me pide una contraseña nueva
- **Entonces** veo un aviso que indica que cambio la contraseña de acceso a la plataforma, no la de Google

### CA2: Aviso al recuperar la contraseña

*(De E01-HU04 CA6.)*

- **Dado** que mi cuenta es una cuenta de Google
- **Cuando** pido restablecer la contraseña y abro el enlace del correo
- **Entonces** el correo y la página indican que cambio la contraseña de acceso a la plataforma, no la de Google

### CA3: Aviso en «Mi cuenta»

*(De E01-HU05 CA8.)*

- **Dado** que mi cuenta es una cuenta de Google
- **Cuando** voy a cambiar la contraseña en «Mi cuenta»
- **Entonces** veo un aviso que indica que cambio la contraseña de acceso a la plataforma, no la de Google

### CA4: Aviso al restablecer la contraseña

*(De E01-HU15 CA5.)*

- **Dado** una cuenta de Google
- **Cuando** el administrador restablece su contraseña
- **Entonces** el correo indica que la contraseña nueva es la de acceso a la plataforma, no la de Google, y la persona puede seguir entrando con Google sin cambiarla

### CA5: Cambio en «Mi cuenta» con la marca de cambio obligatorio

*(De E01-HU05 CA9.)*

- **Dado** que mi cuenta tiene la marca de cambio obligatorio, he entrado con Google y conozco mi contraseña actual
- **Cuando** cambio la contraseña en «Mi cuenta»
- **Entonces** la marca desaparece y, al entrar con la contraseña nueva, no se me pide cambiarla

### CA6: Invitación con un correo de un dominio de Google habilitado

*(De E01-HU06 CA6.)*

- **Dado** que la instalación tiene habilitado el dominio de Google del centro
- **Cuando** el administrador crea una cuenta por invitación con un correo de ese dominio
- **Entonces** la cuenta se crea con una contraseña temporal y la marca de cambio obligatorio, y el correo de invitación indica además que puede entrar con su cuenta de Google del centro

### CA7: Invitación con un correo de otro dominio

*(De E01-HU06 CA7.)*

- **Dado** que la instalación tiene habilitado el dominio de Google del centro
- **Cuando** el administrador crea una cuenta por invitación con un correo de otro dominio
- **Entonces** la cuenta se crea con una contraseña temporal y el correo de invitación no menciona Google

### CA8: Contraseña permanente con un correo de un dominio de Google habilitado

*(De E01-HU07 CA5.)*

- **Dado** que la instalación tiene habilitado el dominio de Google del centro
- **Cuando** el administrador crea una cuenta con contraseña permanente con un correo de ese dominio
- **Entonces** la cuenta se crea con esa contraseña y la persona puede entrar con ella o con su cuenta de Google

### CA9: Desactivar elimina la vinculación con Google

*(De E01-HU13 CA10.)*

- **Dado** una cuenta vinculada con la cuenta de Google de la persona
- **Cuando** el administrador la desactiva y, más tarde, la reactiva
- **Entonces** la cuenta ya no está vinculada y se vincula de nuevo cuando la persona entra con Google con el mismo correo

### CA10: Correo de una cuenta con Google vinculado

*(De E01-HU14 CA8.)*

- **Dado** una cuenta con una cuenta de Google vinculada
- **Cuando** el administrador va a cambiar su correo
- **Entonces** no se le permite cambiarlo

## Fuera de alcance

- Desvincular la cuenta de Google, también por el administrador: solo la quita desactivar la cuenta.
- Las reglas de las cuentas que no dependen de Google (E01).

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)
- [ADR-N-0013: El acceso con Google pasa a una épica propia, la última en implementarse](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Quien entra siempre con Google y no conoce su contraseña actual, ¿cómo la cambia? | Responsable de producto | Se la pide al administrador (RN3). |
| Como no se puede desvincular Google, el correo de una cuenta con Google vinculado no se podrá cambiar nunca. ¿Se acepta, o el administrador puede quitar la vinculación? | Responsable de producto | Se acepta: el correo de una cuenta vinculada no lo cambia nadie, tampoco el administrador. Solo desactivar la cuenta quita la vinculación (R3, R4). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación de las reglas, como parte de E01-HU03, E01-HU04, E01-HU05, E01-HU06, E01-HU07, E01-HU13, E01-HU14 y E01-HU15 (ver su historial) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Se reúnen en esta historia al mover el acceso con Google a E09, la última épica (ADR-N-0013). Pendiente de revisar | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Renumerada: la épica E09 pasa a ser E10 (era E09-HU04) al crearse la nueva E09 de corrección con IA | Enric Miralles (redacción asistida por IA) |
