# confirmacion-de-correo Specification

## Purpose

Define qué ocurre cuando una cuenta está pendiente de confirmar el correo: cómo se le indica a la persona al intentar entrar,
cuándo puede pedir otro correo de confirmación y cómo funciona el enlace (un solo uso, un solo enlace vigente, botón). Solo se
aplica si la instalación exige confirmar el correo. Origen: E01-HU17.

## Requirements

### Requirement: Acceso con una cuenta pendiente
Si la instalación exige confirmar el correo, al entrar con una cuenta pendiente de confirmarlo y la contraseña correcta, la
persona SHALL NOT entrar y SHALL llegar a una página que indica que su cuenta está pendiente de activación y que tiene que
confirmar el correo (E01-HU17 R1). La página SHALL alcanzarse solo tras escribir la contraseña correcta (RN2) y SHALL NOT
aparecer si la instalación no exige confirmar el correo (RN1). Una cuenta inactiva SHALL ver el mensaje de cuenta inactiva y no
esta página (RN3).

#### Scenario: CA1 Acceso con una cuenta pendiente
- **GIVEN** que la instalación exige confirmar el correo y mi cuenta todavía no lo ha confirmado
- **WHEN** inicio sesión con mi correo y mi contraseña correctos
- **THEN** no entro y llego a la página que indica que mi cuenta está pendiente de activación

#### Scenario: Contraseña incorrecta
- **GIVEN** una cuenta pendiente de confirmar el correo
- **WHEN** se inicia sesión con una contraseña incorrecta
- **THEN** se ve el mensaje de acceso no válido, sin llegar a la página ni revelar que falta confirmar el correo

#### Scenario: Instalación que no exige confirmar el correo
- **GIVEN** que la instalación no exige confirmar el correo y una cuenta con el correo sin confirmar
- **WHEN** inicia sesión con su correo y su contraseña correctos
- **THEN** entra directamente, sin llegar a la página de cuenta pendiente

#### Scenario: Cuenta inactiva y pendiente
- **GIVEN** una cuenta inactiva y pendiente de confirmar el correo
- **WHEN** inicia sesión con su correo y su contraseña correctos
- **THEN** ve el mensaje de cuenta inactiva y no llega a la página de cuenta pendiente

### Requirement: Texto de la página de cuenta pendiente
Con un enlace vigente, la página SHALL decir que la cuenta está pendiente de activación, que se ha enviado un correo con un
enlace, que hay que abrirlo y pulsar el botón, que se revise la carpeta de correo no deseado y que se podrá pedir otro cuando
caduque el enlace. Sin un enlace vigente, SHALL decir que la cuenta está pendiente de activación, que se pida el correo de
confirmación y que se revise la carpeta de correo no deseado, y SHALL ofrecer el botón «Enviar el correo de confirmación»
(E01-HU17, dudas abiertas: texto de la página).

#### Scenario: Texto con un enlace vigente
- **GIVEN** una cuenta pendiente con un enlace de confirmación vigente
- **WHEN** llega a la página de cuenta pendiente
- **THEN** ve el texto de «enlace ya enviado» y no ve el botón de enviar el correo

#### Scenario: Texto sin un enlace vigente
- **GIVEN** una cuenta pendiente sin un enlace de confirmación vigente
- **WHEN** llega a la página de cuenta pendiente
- **THEN** ve el texto de «pide el correo» y el botón «Enviar el correo de confirmación»

### Requirement: Reenviar el correo si no hay un enlace vigente
Si no hay ningún enlace de confirmación vigente, porque el del último correo ha caducado o porque nunca se envió ninguno (cuentas
anteriores a exigir la confirmación), la página SHALL permitir enviarlo (E01-HU17 R2). Una cuenta que existía antes de que la
instalación exigiera confirmar el correo y no lo había confirmado SHALL quedar pendiente y SHALL poder pedirlo.

#### Scenario: CA3 Reenviar con el enlace caducado
- **GIVEN** que estoy en la página de cuenta pendiente y el enlace del último correo de confirmación ya ha caducado
- **WHEN** pido que se reenvíe el correo
- **THEN** recibo un correo nuevo de confirmación

#### Scenario: CA9 Cuenta anterior a exigir la confirmación
- **GIVEN** que la instalación no exigía confirmar el correo, mi cuenta no tenía el correo confirmado y ahora la instalación lo exige
- **WHEN** inicio sesión con mi correo y mi contraseña correctos
- **THEN** no entro, llego a la página de cuenta pendiente y puedo pedir el correo de confirmación

### Requirement: Enlace todavía vigente
Si el enlace del último correo todavía no ha caducado, la página SHALL indicar que el correo ya se ha enviado y SHALL NOT ofrecer
reenviarlo hasta que caduque (E01-HU17 R3).

#### Scenario: CA4 Enlace todavía vigente
- **GIVEN** que estoy en la página de cuenta pendiente y el enlace del último correo de confirmación todavía no ha caducado
- **WHEN** veo la página
- **THEN** no se me ofrece reenviarlo y veo un mensaje que indica que el correo ya se ha enviado y que podré pedir otro cuando caduque

### Requirement: Validez del enlace de confirmación
El enlace de confirmación SHALL servir una sola vez, SHALL caducar pasado un tiempo y SHALL dejar de ser válido si se envía otro
más reciente o si se cambia el correo de la cuenta (E01-HU17 R4).

#### Scenario: CA8 Enlace ya usado, caducado u obsoleto
- **GIVEN** un enlace de confirmación que ya se ha usado, que ha caducado o que ha dejado de ser válido porque se ha enviado otro más reciente o se ha cambiado el correo de la cuenta
- **WHEN** lo abro e intento confirmar el correo
- **THEN** veo un mensaje que indica que el enlace no es válido y el correo no queda confirmado

### Requirement: Confirmar el correo con un botón
Al abrir el enlace, la plataforma SHALL mostrar una página con un botón para confirmar el correo; abrir el enlace SHALL NOT
confirmarlo. Al pulsar el botón, el correo SHALL quedar confirmado y la persona SHALL poder entrar (E01-HU17 R5).

#### Scenario: CA5 Confirmar el correo
- **GIVEN** que he recibido el correo de confirmación
- **WHEN** abro su enlace y pulso el botón de confirmar
- **THEN** mi correo queda confirmado y, a partir de ese momento, puedo entrar

#### Scenario: CA7 Abrir el enlace sin confirmar
- **GIVEN** que he recibido el correo de confirmación
- **WHEN** abro su enlace y no pulso el botón de confirmar
- **THEN** mi correo sigue sin confirmar y no puedo entrar

### Requirement: Confirmar no reactiva la cuenta
Confirmar el correo de una cuenta inactiva SHALL NOT reactivarla: sigue inactiva hasta que el administrador la reactive
(E01-HU17 RN7; E01-HU13).

#### Scenario: Confirmar el correo de una cuenta inactiva
- **GIVEN** una cuenta inactiva y pendiente de confirmar el correo
- **WHEN** su titular abre el enlace y pulsa el botón de confirmar
- **THEN** el correo queda confirmado y la cuenta sigue inactiva

### Requirement: Idioma del correo
El correo de confirmación SHALL enviarse en el idioma configurado en la instalación (E01-HU17 R6).

#### Scenario: Idioma del correo
- **GIVEN** una instalación configurada en catalán
- **WHEN** se reenvía el correo de confirmación
- **THEN** el correo sale en catalán

### Requirement: Fallo al enviar el correo de confirmación
Si el correo de confirmación no se puede enviar, la persona SHALL ver un mensaje de error y la plataforma SHALL NOT considerar
vigente un enlace que nadie ha recibido (E01-HU17 R7).

#### Scenario: CA10 Fallo al enviar el correo
- **GIVEN** que estoy en la página de cuenta pendiente y el correo de confirmación no se puede enviar
- **WHEN** pido que se reenvíe el correo
- **THEN** veo un mensaje de error y puedo volver a pedirlo

### Requirement: Administrador inicial
La cuenta del administrador inicial SHALL crearse con el correo confirmado y no estar nunca pendiente (E01-HU17 RN5).

#### Scenario: CA11 Administrador inicial
- **GIVEN** que la instalación exige confirmar el correo y soy el administrador inicial
- **WHEN** inicio sesión con mi correo y mi contraseña
- **THEN** entro directamente, sin llegar a la página de cuenta pendiente
