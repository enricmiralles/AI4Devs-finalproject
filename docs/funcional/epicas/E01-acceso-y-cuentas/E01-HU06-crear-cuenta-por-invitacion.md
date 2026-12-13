# E01-HU06 — Crear una cuenta por invitación

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Implementada |
| Prioridad | Alta |
| Perfil | Administrador |
| Validada por | Enric Miralles (2026-12-13) |

## Historia

**Como** administrador, **quiero** crear una cuenta por invitación **para** que la persona reciba por correo una
contraseña temporal y la cambie al entrar, sin que yo tenga que inventarla ni comunicarla.

## Descripción

Es la forma habitual de crear una cuenta. La plataforma ya permite crear cuentas con la contraseña enviada por correo;
esta historia fija cómo funciona la invitación. El profesor usará la misma invitación para dar de alta a sus alumnos
desde su curso (E03). Los perfiles de profesor y de administrador se eligen al crearla (E01-HU08). Vale para un correo de cualquier
dominio ([ADR-N-0009](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Desde la gestión de usuarios, el administrador crea una cuenta indicando el correo, el nombre y los apellidos, todos obligatorios, y elige crearla por invitación. |
| R2 | La plataforma genera al azar una contraseña temporal; nadie, tampoco el administrador, la ve en pantalla. |
| R3 | La cuenta queda con la marca de cambio obligatorio de contraseña (E01-HU03). |
| R4 | La plataforma envía al correo de la cuenta un mensaje con la contraseña temporal y cómo entrar. |
| R5 | El correo se envía en el idioma configurado en la instalación. |
| R6 | La cuenta nueva aparece en el listado de usuarios. |
| R7 | Si la instalación exige confirmar el correo, la persona recibe también el correo de confirmación y no puede entrar, de ninguna forma, hasta confirmarlo. |
| R8 | *Movido a [E10-HU04](../E10-acceso-con-google/E10-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md) (R2): el correo de invitación de un dominio de Google habilitado indica que puede entrar con Google.* |
| R9 | El correo, el nombre y los apellidos admiten como máximo 200 caracteres cada uno. |
| R10 | Si el correo de invitación no se puede enviar, o el de confirmación cuando la instalación exige confirmar el correo, la cuenta no se crea y el administrador ve un mensaje de error. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Si el correo ya tiene cuenta (también si está inactiva: para devolverle el acceso se reactiva, E01-HU13), se hayan elegido o no perfiles (E01-HU08), se muestra una advertencia, no se crea otra cuenta, no cambia nada y no se envía ningún correo. |
| RN2 | La cuenta creada no tiene ningún perfil, salvo los que se elijan al crearla (E01-HU08): será alumno cuando tenga un curso asignado ([ADR-N-0007](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)). |
| RN3 | La invitación solo está disponible si la plataforma tiene el envío de correo activado. |
| RN4 | El correo tiene que tener un formato válido y solo admite letras sin acentos, números y los signos habituales de una dirección de correo. |
| RN5 | Se puede crear una cuenta con un correo de cualquier dominio. *Lo relativo a los dominios de Google se ha movido a E10-HU04 (RN1).* |
| RN6 | *Movido a [E10-HU04](../E10-acceso-con-google/E10-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md) (RN2): quien entra con Google no usa la contraseña temporal.* |
| RN7 | El correo se compara sin espacios al principio ni al final y sin distinguir mayúsculas de minúsculas (también para saber si ya tiene cuenta), y se guarda en minúsculas. |
| RN8 | Un correo con «+» (un alias) se admite. |
| RN9 | Riesgo aceptado: la contraseña temporal no caduca y, si el correo se escribe mal, llega a otro buzón. Se acepta porque una cuenta nueva no contiene datos sensibles; si hace falta, el administrador restablece la contraseña (E01-HU15). |

## Criterios de aceptación

### CA1: Creación correcta

- **Dado** un correo que no tiene cuenta
- **Cuando** creo una cuenta por invitación con ese correo, un nombre y unos apellidos
- **Entonces** la cuenta aparece en el listado de usuarios y la persona recibe un correo con una contraseña temporal

### CA2: Primer acceso

- **Dado** que he recibido el correo de invitación
- **Cuando** inicio sesión con la contraseña temporal
- **Entonces** se me pide una contraseña nueva antes de usar la plataforma

### CA3: Correo que ya tiene cuenta

- **Dado** un correo que ya tiene cuenta
- **Cuando** intento crear una cuenta por invitación con él, elija o no algún perfil
- **Entonces** veo una advertencia de que ya existe una cuenta con ese correo, no se crea otra, la existente no cambia y no se envía ningún correo

### CA4: Datos incompletos o no válidos

- **Dado** que estoy creando una cuenta
- **Cuando** dejo el correo, el nombre o los apellidos sin rellenar, escribo un correo no válido o un dato de más de 200 caracteres
- **Entonces** veo un mensaje junto al dato que falla y no se crea la cuenta

### CA5: Sin envío de correo

- **Dado** que la plataforma no tiene el envío de correo activado
- **Cuando** voy a crear una cuenta
- **Entonces** no se ofrece la creación por invitación

### CA6: Correo de un dominio de Google habilitado

*Movido a [E10-HU04](../E10-acceso-con-google/E10-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md) (CA6).*

### CA7: Correo de otro dominio

*Movido a [E10-HU04](../E10-acceso-con-google/E10-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md) (CA7).*

### CA8: Instalación que exige confirmar el correo

- **Dado** que la instalación exige confirmar el correo
- **Cuando** creo una cuenta por invitación
- **Entonces** la persona recibe también el correo de confirmación y no puede entrar hasta que lo confirma

### CA9: Fallo al enviar el correo

- **Dado** que el correo de invitación no se puede enviar
- **Cuando** creo una cuenta por invitación
- **Entonces** veo un mensaje de error y la cuenta no se crea

### CA10: Correo con mayúsculas o espacios

- **Dado** que existe una cuenta con el correo laura@centro.org y que otro correo no tiene cuenta
- **Cuando** intento crear una cuenta con « LAURA@centro.org » y otra con « Marta@Centro.org »
- **Entonces** la primera da la advertencia de que ya existe y la segunda se crea con el correo marta@centro.org

### CA11: Fallo al enviar el correo de confirmación

- **Dado** que la instalación exige confirmar el correo y el correo de confirmación no se puede enviar
- **Cuando** creo una cuenta por invitación
- **Entonces** veo un mensaje de error y la cuenta no se crea

## Fuera de alcance

- La invitación de alumnos por el profesor desde su curso (E03).
- Reenviar la invitación: si no llega, el administrador restablece la contraseña (E01-HU15).

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)
- [ADR-N-0013: El acceso con Google pasa a una épica propia, la última en implementarse](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Son obligatorios los apellidos? | Responsable de producto | Sí: el nombre y los apellidos son obligatorios, con un máximo de 200 caracteres (R1, R9). |
| ¿Caduca la contraseña temporal? ¿Qué pasa si el correo se escribe mal? | Responsable de producto | No caduca y llega a otro buzón: riesgo aceptado, sin datos sensibles (RN9). |
| Si el correo de invitación no se puede enviar, ¿se crea la cuenta? | Responsable de producto | No: la acción es atómica (R10). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Dudas resueltas: apellidos obligatorios; incorpora el mensaje para los dominios de Google de la eliminada E01-HU10; confirmación del correo según la instalación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Revisión de casos límite: nombre y apellidos obligatorios con 200 caracteres como máximo (R1, R9), fallo al enviar el correo (R10), correo sin espacios ni mayúsculas (RN7), alias «+» (RN8), riesgo aceptado de la contraseña temporal (RN9) y cuenta inactiva con el mismo correo (RN1) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Solo cuentas locales: el correo de invitación de los dominios de Google se mueve a E09-HU04 (R8, RN5, RN6, RN8, CA6, CA7; ADR-N-0013) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Enlace a ADR-N-0012, que afecta a esta historia | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | Si el correo de confirmación no se puede enviar, la cuenta tampoco se crea (R10, CA11), como en E01-HU07 (R2, CA6) | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | Pasa a Implementada | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | Nueva validación: un correo que ya tiene cuenta da la advertencia aunque se elijan perfiles (RN1, CA3) y los perfiles se eligen al crear la cuenta (descripción, RN2; E01-HU08) | Enric Miralles (redacción asistida por IA) |
