# E01-HU14 — Consultar y editar las cuentas

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Implementada |
| Prioridad | Alta |
| Perfil | Administrador |
| Validada por | Enric Miralles (2026-12-14) |

## Historia

**Como** administrador, **quiero** consultar todas las cuentas y corregir el nombre, los apellidos y el correo de
cualquiera **para** mantener al día los datos de las personas, que ellas no pueden editar.

## Descripción

La plataforma ya tiene la gestión de usuarios. Como «Mi cuenta» ya no permite editar los datos (E01-HU05), el
administrador es quien los corrige. De cada cuenta solo se guardan los datos imprescindibles: correo, nombre y
apellidos. El administrador no puede editar su propia cuenta (RN6).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El listado de usuarios muestra de cada cuenta el correo, el nombre, los apellidos, sus perfiles y su situación (activa, inactiva, bloqueada temporalmente o pendiente de confirmar el correo). |
| R2 | El listado se puede filtrar por situación, por perfil y por un texto que se busca en el correo, el nombre y los apellidos. |
| R3 | El administrador puede corregir el nombre y los apellidos de una cuenta. Los dos son obligatorios y admiten hasta 200 caracteres cada uno. |
| R4 | No se pide ni se guarda el teléfono. |
| R5 | El administrador puede cambiar el correo de una cuenta. *La excepción de las cuentas con Google vinculado se ha movido a [E10-HU04](../E10-acceso-con-google/E10-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md) (R4).* |
| R6 | Si la instalación no exige confirmar el correo, el cambio se aplica enseguida y la persona entra con el correo nuevo. |
| R7 | Si la instalación exige confirmar el correo, la cuenta queda pendiente de confirmar, recibe en el correo nuevo el mismo correo de confirmación que una cuenta nueva y no puede entrar hasta confirmarlo. |
| R8 | El administrador puede reenviar el correo de confirmación a cualquier cuenta pendiente de confirmar el correo, sea nueva o por un cambio de correo. |
| R9 | Cambiar el correo cierra las sesiones que la cuenta tuviera abiertas, como mucho en el minuto siguiente, haya o no que confirmarlo. |
| R10 | Solo se pide confirmar el correo y se envía el correo de confirmación si el correo ha cambiado de verdad: guardar la cuenta con otro cambio (por ejemplo, el nombre) no vuelve a pedir la confirmación ni envía ningún correo. |
| R11 | Si el correo de confirmación no se puede enviar, el correo no se cambia y el administrador ve un mensaje de error. Lo mismo al reenviar el correo de confirmación (R8): no se envía nada y se ve el error. |
| R12 | Los enlaces de confirmación y de restablecimiento de la contraseña enviados antes de cambiar el correo dejan de ser válidos. Al reenviar el correo de confirmación, el enlace anterior también deja de serlo. |
| R13 | La edición de una cuenta reúne en un mismo sitio el nombre, los apellidos, el correo y los perfiles (E01-HU09, E01-HU18), y se guardan juntos, en una sola acción: si algo no es válido o no se puede aplicar, no se guarda nada. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Solo los administradores ven el listado de todas las cuentas, también las de los demás administradores. El profesor solo verá a los alumnos de sus cursos (E03). *Resuelto en [E13-HU04](../E13-gestion-de-cursos/E13-HU04-consultar-los-alumnos-de-mi-curso.md): ve el nombre, los apellidos, el correo y la situación de la cuenta de los alumnos de sus cursos, y corrige el nombre y los apellidos de los de sus cursos activos ([E13-HU06](../E13-gestion-de-cursos/E13-HU06-corregir-el-nombre-de-un-alumno.md)).* |
| RN2 | De cada cuenta solo se guardan el correo, el nombre y los apellidos. |
| RN3 | La búsqueda por texto no distingue mayúsculas de minúsculas ni palabras con o sin acento (buscar «nuria» encuentra «Núria», y al revés). |
| RN4 | *Movido a [E10-HU04](../E10-acceso-con-google/E10-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md) (R4): el correo de una cuenta con Google vinculado no se puede cambiar.* |
| RN5 | El correo nuevo tiene que tener un formato válido, con las mismas reglas que al crear la cuenta (E01-HU06), y no puede ser el de otra cuenta, aunque difiera en mayúsculas o en espacios (E01-HU06 RN7). |
| RN6 | El administrador no puede aplicar a su propia cuenta ninguna acción de gestión: cambiar su correo, desactivarla, restablecer o fijar su contraseña, exigir su cambio ni reenviar la confirmación del correo. Solo puede cambiar su contraseña, desde «Mi cuenta» (E01-HU05). Excepción: desde la edición de su cuenta puede corregir su nombre y sus apellidos y darse y quitarse el perfil de profesor (E01-HU09 RN4), porque en el piloto es la misma persona. Tampoco puede quitarse el perfil de administrador (E01-HU18). Sí puede aplicar todas estas acciones a las cuentas de otros administradores ([ADR-N-0015](../../adr-negocio.md#adr-n-0015-varios-administradores)). |

## Criterios de aceptación

### CA1: Listado

- **Dado** que soy administrador
- **Cuando** abro la gestión de usuarios
- **Entonces** veo las cuentas con su correo, nombre, apellidos, perfiles y situación

### CA2: Búsqueda por texto

- **Dado** una cuenta con el nombre «Laura»
- **Cuando** busco «laura»
- **Entonces** la cuenta aparece en el listado

### CA3: Filtro por perfil

- **Dado** que hay cuentas con y sin perfil de profesor
- **Cuando** filtro por el perfil de profesor
- **Entonces** solo veo las cuentas que lo tienen

### CA4: Corregir el nombre

- **Dado** una cuenta con un nombre mal escrito
- **Cuando** corrijo el nombre y los apellidos
- **Entonces** el listado muestra los datos corregidos

### CA5: Sin teléfono

- **Dado** que edito una cuenta
- **Cuando** veo sus datos
- **Entonces** no se me pide el teléfono

### CA6: Cambiar el correo

- **Dado** que la instalación no exige confirmar el correo
- **Cuando** cambio su correo por uno que no tiene cuenta
- **Entonces** el listado muestra el correo nuevo y la persona entra con él

### CA7: Cambiar el correo con confirmación

- **Dado** que la instalación exige confirmar el correo
- **Cuando** cambio su correo
- **Entonces** la cuenta queda pendiente de confirmar, el correo nuevo recibe el correo de confirmación y la persona no puede entrar hasta confirmarlo

### CA8: Cuenta con Google vinculado

*Movido a [E10-HU04](../E10-acceso-con-google/E10-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md) (CA10).*

### CA9: Correo de otra cuenta

- **Dado** que estoy cambiando el correo de una cuenta
- **Cuando** escribo el correo de otra cuenta, aunque con otras mayúsculas
- **Entonces** veo un mensaje que lo indica y el correo no cambia

### CA10: Reenviar el correo de confirmación

- **Dado** una cuenta pendiente de confirmar el correo
- **Cuando** reenvío su correo de confirmación
- **Entonces** la persona recibe un correo nuevo de confirmación, el enlace del correo anterior deja de ser válido y, al confirmarlo, puede entrar

### CA11: Mi propia cuenta

- **Dado** que soy administrador y estoy en el listado de usuarios
- **Cuando** busco las acciones de mi propia cuenta
- **Entonces** no puedo cambiar mi correo, ni desactivarla, restablecer o fijar mi contraseña, exigir su cambio ni reenviar la confirmación; sí puedo abrir su edición para corregir mi nombre y mis apellidos y cambiar mi perfil de profesor

### CA12: Guardar sin cambiar el correo

- **Dado** que la instalación exige confirmar el correo y una cuenta con el correo ya confirmado
- **Cuando** corrijo solo el nombre y guardo
- **Entonces** la cuenta sigue con el correo confirmado y no se envía ningún correo

### CA13: Sesión abierta al cambiar el correo

- **Dado** que la persona tiene la sesión abierta
- **Cuando** le cambio el correo
- **Entonces** su sesión se cierra, como mucho en el minuto siguiente

### CA14: Enlace anterior al cambio de correo

- **Dado** una cuenta a la que se ha enviado un enlace de confirmación o de restablecimiento de la contraseña
- **Cuando** le cambio el correo y alguien abre el enlace anterior
- **Entonces** veo un mensaje que indica que el enlace no es válido y no se confirma ni se cambia nada

### CA15: Fallo al enviar la confirmación

- **Dado** que la instalación exige confirmar el correo y el correo de confirmación no se puede enviar
- **Cuando** cambio el correo de una cuenta
- **Entonces** veo un mensaje de error y el correo de la cuenta no cambia

### CA16: Nombre o apellidos no válidos

- **Dado** que estoy corrigiendo una cuenta
- **Cuando** dejo el nombre o los apellidos sin rellenar o escribo uno de más de 200 caracteres
- **Entonces** veo un mensaje junto al dato que falla y no se guarda

### CA17: Búsqueda sin acentos

- **Dado** una cuenta con el nombre «Núria»
- **Cuando** busco «nuria»
- **Entonces** la cuenta aparece en el listado
### CA18: Datos y perfiles en una sola acción

- **Dado** una cuenta cuya edición tengo abierta
- **Cuando** corrijo el nombre y cambio un perfil, y guardo
- **Entonces** se guardan los dos cambios a la vez; si alguno no se puede aplicar (por ejemplo, un nombre vacío), no se guarda ninguno


## Fuera de alcance

- Que cada persona cambie su propio correo (E01-HU05).
- Qué puede consultar o editar el profesor de las cuentas de sus alumnos: se decide en E03 (E13-HU04 y E13-HU06).
- Avisar a la persona, o a su correo anterior, de que se le ha cambiado el correo.

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0013: El acceso con Google pasa a una épica propia, la última en implementarse](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)
- [ADR-N-0015: Varios administradores](../../adr-negocio.md#adr-n-0015-varios-administradores)
- [ADR-N-0016: Los acentos en las búsquedas y en la corrección](../../adr-negocio.md#adr-n-0016-los-acentos-en-las-búsquedas-y-en-la-corrección)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Si una persona cambia de correo, ¿el administrador puede cambiárselo, o se le crea una cuenta nueva? | Responsable de producto | Puede cambiarlo; si la instalación exige confirmar el correo, hay que confirmarlo de nuevo (R5 a R7). |
| ¿Se separa el cambio de correo en otra historia? ¿El correo nuevo puede ser el de otra cuenta? | Responsable de producto | Se mantiene una única historia. El correo nuevo no puede ser el de otra cuenta y sigue las reglas de formato del alta (RN5). |
| Como ya no se puede desvincular Google, el correo de una cuenta con Google vinculado no se podrá cambiar nunca. ¿Se acepta, o el administrador puede quitar la vinculación con Google? | Responsable de producto | Se acepta: el correo de una cuenta vinculada no lo cambia nadie, tampoco el administrador (RN4). Solo desactivar la cuenta quita la vinculación. Se ha movido a E10-HU04 (R3, R4). |
| ¿Puede el administrador gestionar su propia cuenta (cambiar su correo, restablecer su contraseña...)? | Responsable de producto | No: solo cambia su contraseña desde «Mi cuenta» y, desde la edición de su cuenta, corrige su nombre y apellidos y se da o se quita el perfil de profesor (RN6). |
| ¿Guardar una cuenta sin cambiar el correo vuelve a pedir la confirmación? | Responsable de producto | No: solo si el correo ha cambiado de verdad (R10). |
| ¿Se avisa a la persona, o al correo anterior, de que se le ha cambiado el correo? | Responsable de producto | No: no se envía ningún aviso. El cambio de correo está pensado para casos muy puntuales, para corregir un error. |
| ¿La búsqueda por texto ignora los acentos (buscar «nuria» y encontrar «Núria»)? | Responsable de producto | Sí: las búsquedas no distinguen las palabras con o sin acento (RN3, CA17). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Dudas resueltas: apellidos obligatorios; el administrador cambia el correo, salvo con Google vinculado, con confirmación según la instalación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Confirmadas las reglas del cambio de correo; se mantiene como una única historia | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Situación «pendiente de confirmar el correo» y reenvío del correo de confirmación por el administrador | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Dudas resueltas: el correo de una cuenta vinculada no se cambia; lo que puede hacer el profesor se decide en E03 | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Revisión de casos límite: el administrador no gestiona su propia cuenta (RN6, CA11); nombre y apellidos obligatorios de hasta 200 caracteres (R3, CA16); cambiar el correo cierra las sesiones (R9, CA13), solo confirma si cambia de verdad (R10, CA12), falla de forma atómica (R11, CA15) e invalida los enlaces anteriores (R12, CA14); correo comparado sin mayúsculas (RN5) y vinculación de las cuentas pendientes (RN4) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Solo cuentas locales: la excepción de las cuentas con Google vinculado se mueve a E09-HU04 (R5, RN4, CA6 a CA8; ADR-N-0013) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Enlace a la decisión vigente (ADR-N-0012 sustituye a ADR-N-0011) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Duda resuelta: la búsqueda no distingue las palabras con o sin acento (RN3, CA17) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Varios administradores: el administrador gestiona las cuentas de otros administradores y no puede quitarse su perfil (RN1, RN6; ADR-N-0015) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Nota en RN1 con lo que el profesor consulta y edita de sus alumnos, resuelto en E03-HU04 y E03-HU06 (ADR-N-0017) | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | RN6: darse el perfil de profesor pasa a E01-HU09 (antes E01-HU08) | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | El cierre de las sesiones al cambiar el correo pasa de «al momento» a «como mucho en el minuto siguiente» (R9, CA13), como en el resto de historias | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | Validada | Enric Miralles |
| 2026-12-14 | Duda resuelta: el cambio de correo no envía ningún aviso a la persona ni al correo anterior | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | Pasa a Implementada | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | La edición de la cuenta reúne datos y perfiles y se guarda en una sola acción (R13, CA18); el administrador puede corregir su propio nombre y apellidos desde la edición de su cuenta (RN6, CA11) | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | Vuelve a Validada tras la nueva validación de la edición unificada de la cuenta (datos y perfiles en una sola acción, edición de la cuenta propia) | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | Pasa a Implementada | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E13 (E13-HU04, E13-HU06) por [ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
