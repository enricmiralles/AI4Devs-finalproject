# recuperacion-de-contrasena Specification

## Purpose

Define cómo una persona sin sesión que ha olvidado su contraseña pide un enlace para fijar una nueva, cuándo se le envía,
cuánto vale el enlace y qué ocurre al usarlo. Origen: E01-HU04.

## Requirements

### Requirement: Opción de recuperar la contraseña
La página de inicio de sesión SHALL ofrecer el enlace «¿Has olvidado tu contraseña?», que pide el correo de la cuenta, solo
cuando la plataforma tiene el envío de correo activado; sin él SHALL NOT ofrecerlo (R1, R2, RN1).

#### Scenario: CA1 Enlace disponible
- **WHEN** la plataforma tiene el envío de correo activado y una persona abre la página de inicio de sesión
- **THEN** ve el enlace «¿Has olvidado tu contraseña?»

#### Scenario: RN1 Sin envío de correo
- **WHEN** la plataforma no tiene el envío de correo activado y una persona abre la página de inicio de sesión
- **THEN** no ve el enlace «¿Has olvidado tu contraseña?»

### Requirement: Envío del enlace sin revelar si el correo tiene cuenta
Al pedir el enlace con un correo que tiene cuenta, no pendiente de confirmar el correo y sin otro enlace vigente, la
plataforma SHALL enviarle un correo con un enlace para fijar una contraseña nueva, en el idioma de la instalación (R3, R7).
Con un correo sin cuenta o pendiente de confirmar SHALL NOT enviar nada (RN5). En todos estos casos SHALL mostrar el mismo
mensaje, que indica que, si el correo tiene cuenta, se recibirán las instrucciones (R4).

#### Scenario: CA2 Correo con cuenta
- **WHEN** una persona cuyo correo tiene cuenta pide restablecer la contraseña con él
- **THEN** ve un mensaje que indica que, si el correo tiene cuenta, recibirá las instrucciones, y recibe el correo con el enlace

#### Scenario: CA3 Correo sin cuenta
- **WHEN** se pide restablecer la contraseña con un correo que no tiene cuenta
- **THEN** se ve el mismo mensaje que en CA2 y no se envía ningún correo

#### Scenario: CA8 Cuenta pendiente de confirmar el correo
- **WHEN** la instalación exige confirmar el correo y una persona cuya cuenta todavía no lo ha confirmado pide restablecer la contraseña con su correo
- **THEN** ve el mismo mensaje que en CA2 y no recibe ningún correo

#### Scenario: R7 Idioma del correo
- **WHEN** una persona que usa la plataforma en catalán pide restablecer la contraseña con un correo que tiene cuenta
- **THEN** recibe el correo en el idioma configurado en la instalación, no en el de la página

### Requirement: Sin reenvío mientras el enlace siga vigente
Si ya se ha enviado un enlace a esa cuenta y sigue vigente (ni usado, ni caducado, ni invalidado), la plataforma SHALL NOT
enviar otro y SHALL mostrar que ya se ha enviado y que en unos minutos se podrá pedir de nuevo (R9). Este mensaje revela que
el correo tiene cuenta: es una excepción aceptada (RN6). En cuanto el enlace deja de estar vigente, SHALL poder pedirse otro.

#### Scenario: CA7 Enlace todavía vigente
- **WHEN** una persona que hace poco pidió restablecer la contraseña, y cuyo enlace todavía no ha caducado, vuelve a pedirlo con el mismo correo
- **THEN** no se envía otro correo y ve un mensaje que indica que ya se ha enviado y que en unos minutos podrá pedirlo de nuevo

#### Scenario: R9 Enlace ya caducado
- **WHEN** una persona vuelve a pedir restablecer la contraseña después de que caduque el enlace anterior
- **THEN** ve el mensaje de CA2 y recibe un correo con un enlace nuevo

### Requirement: Validez del enlace
El enlace SHALL servir una sola vez y SHALL caducar pasado el tiempo que fije la instalación, 30 minutos si no fija otro
(R5). También SHALL dejar de valer cuando la contraseña de la cuenta cambia por otra vía o cuando cambia su correo (R10). Un
enlace que no vale SHALL mostrar un mensaje que indica que no es válido y SHALL NOT cambiar la contraseña.

#### Scenario: CA5 Enlace ya usado o caducado
- **WHEN** una persona abre un enlace de restablecimiento que ya se ha usado o ha caducado e intenta fijar una contraseña nueva
- **THEN** ve un mensaje que indica que el enlace no es válido y la contraseña no cambia

#### Scenario: CA9 Enlace anterior a otro cambio de contraseña
- **WHEN** una persona que recibió un enlace de restablecimiento, y a la que después el administrador ha restablecido la contraseña, abre el enlace e intenta fijar una contraseña nueva
- **THEN** ve un mensaje que indica que el enlace no es válido y la contraseña no cambia

### Requirement: Contraseña nueva
La contraseña nueva SHALL tener al menos 6 caracteres, sin más exigencias (RN2). Al fijarla, la persona SHALL entrar con ella
y la anterior SHALL dejar de servir (R6); la cuenta SHALL perder la marca de cambio obligatorio (RN3) y SHALL NOT
reactivarse si estaba inactiva (RN4).

#### Scenario: CA4 Contraseña nueva
- **WHEN** una persona que ha recibido el correo para restablecer la contraseña abre su enlace y escribe una contraseña nueva válida
- **THEN** puede entrar con la contraseña nueva y la anterior ya no sirve

#### Scenario: RN2 Contraseña demasiado corta
- **WHEN** una persona abre un enlace de restablecimiento válido y escribe una contraseña nueva de menos de 6 caracteres
- **THEN** ve un mensaje que explica el problema y la contraseña no cambia

#### Scenario: RN3 Se quita la marca de cambio obligatorio
- **WHEN** una persona cuya cuenta tiene la marca de cambio obligatorio fija una contraseña nueva con el enlace del correo
- **THEN** entra con la contraseña nueva sin que se le pida cambiarla

#### Scenario: RN4 Cuenta inactiva
- **WHEN** una persona con la cuenta inactiva fija una contraseña nueva con el enlace del correo e inicia sesión con ella
- **THEN** no entra y ve el mensaje de cuenta inactiva

### Requirement: Cierre de las demás sesiones y fin del bloqueo
Al fijar la contraseña nueva, la plataforma SHALL cerrar las demás sesiones que la cuenta tuviera abiertas y SHALL levantar el
bloqueo temporal, si lo hubiera (R11). Una sesión abierta en otro dispositivo deja de valer como mucho en el minuto
siguiente, sin esperar a que caduque.

#### Scenario: CA10 Sesiones abiertas
- **WHEN** una persona con una sesión abierta en otro dispositivo fija una contraseña nueva con el enlace del correo
- **THEN** la sesión del otro dispositivo se cierra

#### Scenario: R11 Bloqueo temporal
- **WHEN** una persona con la cuenta bloqueada temporalmente fija una contraseña nueva con el enlace del correo
- **THEN** puede entrar enseguida con la contraseña nueva
