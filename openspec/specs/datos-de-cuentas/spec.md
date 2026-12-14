# datos-de-cuentas Specification

## Purpose

Define cómo consulta el administrador las cuentas (contenido del listado, búsqueda por texto y filtro por perfil) y cómo corrige
sus datos: nombre, apellidos y correo, con la confirmación del correo nuevo y su reenvío. Origen: E01-HU14.

## Requirements

### Requirement: Contenido del listado de cuentas
Solo los administradores SHALL ver el listado de todas las cuentas, también las de otros administradores (E01-HU14 RN1). El
listado SHALL mostrar de cada cuenta el correo, el nombre, los apellidos, sus perfiles y su situación (R1). La situación y su
filtro se definen en `estado-de-cuentas`.

#### Scenario: CA1 Listado
- **GIVEN** que soy administrador
- **WHEN** abro la gestión de usuarios
- **THEN** veo las cuentas con su correo, nombre, apellidos, perfiles y situación

### Requirement: Búsqueda por texto
El listado SHALL poder filtrarse por un texto que se busca en el correo, el nombre y los apellidos (R2), sin distinguir
mayúsculas de minúsculas ni palabras con o sin acento, en los dos sentidos (RN3, ADR-N-0016).

#### Scenario: CA2 Búsqueda por texto
- **GIVEN** una cuenta con el nombre «Laura»
- **WHEN** busco «laura»
- **THEN** la cuenta aparece en el listado

#### Scenario: CA17 Búsqueda sin acentos
- **GIVEN** una cuenta con el nombre «Núria»
- **WHEN** busco «nuria»
- **THEN** la cuenta aparece en el listado

### Requirement: Filtro por perfil
El listado SHALL poder filtrarse por perfil (R2).

#### Scenario: CA3 Filtro por perfil
- **GIVEN** que hay cuentas con y sin perfil de profesor
- **WHEN** filtro por el perfil de profesor
- **THEN** solo veo las cuentas que lo tienen

### Requirement: Corrección del nombre y los apellidos
El administrador SHALL poder corregir el nombre y los apellidos de una cuenta. Los dos SHALL ser obligatorios y de 200
caracteres como máximo; si alguno no lo cumple, SHALL verse un mensaje junto al dato que falla y SHALL NOT guardarse nada (R3).

#### Scenario: CA4 Corregir el nombre
- **GIVEN** una cuenta con un nombre mal escrito
- **WHEN** corrijo el nombre y los apellidos
- **THEN** el listado muestra los datos corregidos

#### Scenario: CA16 Nombre o apellidos no válidos
- **GIVEN** que estoy corrigiendo una cuenta
- **WHEN** dejo el nombre o los apellidos sin rellenar o escribo uno de más de 200 caracteres
- **THEN** veo un mensaje junto al dato que falla y no se guarda

### Requirement: Sin teléfono
La plataforma SHALL NOT pedir, mostrar ni guardar el teléfono de una cuenta; de cada cuenta solo se guardan el correo, el
nombre y los apellidos (R4, RN2).

#### Scenario: CA5 Sin teléfono
- **GIVEN** que edito una cuenta
- **WHEN** veo sus datos
- **THEN** no se me pide el teléfono

### Requirement: Cambio del correo sin confirmación
El administrador SHALL poder cambiar el correo de una cuenta (R5). Si la instalación no exige confirmar el correo, el cambio
SHALL aplicarse enseguida y la persona SHALL entrar con el correo nuevo y no con el anterior (R6). Cambiar el correo SHALL NOT
enviar ningún aviso a la persona ni al correo anterior (duda resuelta de la historia).

#### Scenario: CA6 Cambiar el correo
- **GIVEN** que la instalación no exige confirmar el correo
- **WHEN** cambio su correo por uno que no tiene cuenta
- **THEN** el listado muestra el correo nuevo y la persona entra con él

### Requirement: Cambio del correo con confirmación
Si la instalación exige confirmar el correo, al cambiarlo la cuenta SHALL quedar pendiente de confirmar, SHALL recibir en el
correo nuevo el mismo correo de confirmación que una cuenta nueva y SHALL NOT poder entrar hasta confirmarlo (R7).

#### Scenario: CA7 Cambiar el correo con confirmación
- **GIVEN** que la instalación exige confirmar el correo
- **WHEN** cambio su correo
- **THEN** la cuenta queda pendiente de confirmar, el correo nuevo recibe el correo de confirmación y la persona no puede entrar hasta confirmarlo

### Requirement: Reglas del correo nuevo
El correo nuevo SHALL cumplir las mismas reglas de formato que al crear la cuenta (`alta-de-cuentas`) y SHALL NOT ser el de
otra cuenta, aunque difiera en mayúsculas o en espacios; si no las cumple, el administrador SHALL ver un mensaje que lo indica
y el correo SHALL NOT cambiar (RN5).

#### Scenario: CA9 Correo de otra cuenta
- **GIVEN** que estoy cambiando el correo de una cuenta
- **WHEN** escribo el correo de otra cuenta, aunque con otras mayúsculas
- **THEN** veo un mensaje que lo indica y el correo no cambia

### Requirement: Solo un cambio real del correo
El correo SHALL considerarse cambiado solo si es distinto del actual, comparados sin espacios al principio ni al final y sin
distinguir mayúsculas. Guardar la cuenta sin cambiar el correo SHALL NOT pedir de nuevo la confirmación, enviar ningún correo
ni cerrar las sesiones (R10).

#### Scenario: CA12 Guardar sin cambiar el correo
- **GIVEN** que la instalación exige confirmar el correo y una cuenta con el correo ya confirmado
- **WHEN** corrijo solo el nombre y guardo
- **THEN** la cuenta sigue con el correo confirmado y no se envía ningún correo

### Requirement: Cierre de las sesiones al cambiar el correo
Cambiar el correo SHALL cerrar las sesiones que la cuenta tuviera abiertas como mucho en el minuto siguiente, haya o no que
confirmarlo (R9).

#### Scenario: CA13 Sesión abierta al cambiar el correo
- **GIVEN** que la persona tiene la sesión abierta
- **WHEN** le cambio el correo
- **THEN** su sesión se cierra, como mucho en el minuto siguiente

### Requirement: Enlaces anteriores al cambio de correo
Los enlaces de confirmación del correo y de restablecimiento de la contraseña enviados antes de cambiar el correo SHALL dejar
de ser válidos: al abrirlos se ve que el enlace no es válido y no se confirma ni se cambia nada (R12).

#### Scenario: CA14 Enlace anterior al cambio de correo
- **GIVEN** una cuenta a la que se ha enviado un enlace de confirmación o de restablecimiento de la contraseña
- **WHEN** le cambio el correo y alguien abre el enlace anterior
- **THEN** veo un mensaje que indica que el enlace no es válido y no se confirma ni se cambia nada

### Requirement: Cambio del correo atómico con el envío
Si el correo de confirmación no se puede enviar, el correo de la cuenta SHALL NOT cambiar, nada de la cuenta SHALL cambiar y
el administrador SHALL ver un mensaje de error (R11).

#### Scenario: CA15 Fallo al enviar la confirmación
- **GIVEN** que la instalación exige confirmar el correo y el correo de confirmación no se puede enviar
- **WHEN** cambio el correo de una cuenta
- **THEN** veo un mensaje de error y el correo de la cuenta no cambia

### Requirement: Reenvío del correo de confirmación
El administrador SHALL poder reenviar el correo de confirmación a cualquier cuenta pendiente de confirmar el correo, sea nueva
o por un cambio de correo (R8). Al reenviarlo, el enlace anterior SHALL dejar de ser válido (R12). Si no se puede enviar, el
administrador SHALL ver un mensaje de error (R11).

#### Scenario: CA10 Reenviar el correo de confirmación
- **GIVEN** una cuenta pendiente de confirmar el correo
- **WHEN** reenvío su correo de confirmación
- **THEN** la persona recibe un correo nuevo de confirmación, el enlace del correo anterior deja de ser válido y, al confirmarlo, puede entrar

#### Scenario: R11 Fallo al reenviar la confirmación
- **GIVEN** una cuenta pendiente de confirmar el correo y un correo de confirmación que no se puede enviar
- **WHEN** reenvío su correo de confirmación
- **THEN** veo un mensaje de error y no se envía nada

### Requirement: Gestión limitada de la propia cuenta
El administrador SHALL NOT poder cambiar su propio correo ni reenviarse la confirmación del correo; sí SHALL poder corregir
su nombre y sus apellidos desde la edición de su cuenta (RN6). En las cuentas de otros administradores SHALL poder hacer todo
ello (ADR-N-0015). El resto de acciones de RN6 las definen `estado-de-cuentas` y `perfiles-de-cuenta`, y las de la
contraseña, E01-HU15.

#### Scenario: CA11 Mi propia cuenta
- **GIVEN** que soy administrador y estoy en el listado de usuarios
- **WHEN** busco las acciones de mi propia cuenta
- **THEN** no puedo cambiar mi correo ni reenviar la confirmación, pero sí abrir su edición para corregir mi nombre y mis apellidos

### Requirement: Datos y perfiles en una sola acción
La edición de una cuenta SHALL reunir el nombre, los apellidos, el correo y los perfiles, y SHALL guardarlos juntos, en una
sola acción: si algún dato no es válido o no se puede aplicar, SHALL NOT guardarse ninguno (E01-HU14 R13).

#### Scenario: CA18 Datos y perfiles en una sola acción
- **GIVEN** una cuenta cuya edición está abierta
- **WHEN** el administrador corrige el nombre, cambia un perfil y guarda
- **THEN** se guardan los dos cambios a la vez

#### Scenario: Un dato no válido no guarda nada
- **GIVEN** una cuenta cuya edición está abierta
- **WHEN** el administrador deja el nombre vacío, cambia un perfil y guarda
- **THEN** ve el mensaje junto al nombre y el perfil no cambia
