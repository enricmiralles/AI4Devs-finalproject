# Spec Delta

## Purpose

Define cómo crea el administrador una cuenta: qué datos pide, cómo trata el correo, qué pasa si el correo ya tiene cuenta y
las formas de alta (por invitación y con contraseña permanente). Origen: E01-HU06 y E01-HU07.

## ADDED Requirements

### Requirement: Alta con contraseña permanente
Al crear una cuenta, el administrador SHALL poder elegir fijar una contraseña permanente, que escribe dos veces (R1). La
cuenta SHALL crearse sin la marca de cambio obligatorio (R3) y sin ningún perfil (RN4), SHALL aparecer en el listado de
usuarios (R4) y SHALL NOT enviarse ningún correo con la contraseña: el administrador la comunica por su cuenta (R2, RN1).

#### Scenario: CA1 Creación correcta
- **GIVEN** un correo que no tiene cuenta
- **WHEN** el administrador crea una cuenta con ese correo, un nombre, unos apellidos y una contraseña permanente válida escrita dos veces
- **THEN** la cuenta aparece en el listado, sin ningún perfil, y no se envía ningún correo con la contraseña

#### Scenario: CA2 Acceso con la contraseña permanente
- **GIVEN** una cuenta creada con contraseña permanente
- **WHEN** la persona inicia sesión con esa contraseña
- **THEN** entra en la plataforma sin que se le pida cambiarla

### Requirement: Requisitos de la contraseña permanente
La contraseña permanente SHALL tener al menos 6 caracteres y SHALL escribirse dos veces igual; no se exige nada más (RN2). Si
no se cumple, el administrador SHALL ver un mensaje que explica el problema y la cuenta SHALL NOT crearse.

#### Scenario: CA3 Contraseñas distintas o débiles
- **GIVEN** un administrador que está creando una cuenta con contraseña permanente
- **WHEN** las dos contraseñas no coinciden o tienen menos de 6 caracteres
- **THEN** ve un mensaje que explica el problema y no se crea la cuenta

### Requirement: Correo que ya tiene cuenta con contraseña permanente
Si el correo ya tiene cuenta y no se ha elegido el perfil de profesor, el alta con contraseña permanente SHALL mostrar la
misma advertencia que la invitación, SHALL NOT crear otra cuenta y la existente SHALL conservar su contraseña (RN3).

#### Scenario: CA4 Correo que ya tiene cuenta
- **GIVEN** un correo que ya tiene cuenta
- **WHEN** el administrador intenta crear una cuenta con contraseña permanente con él, sin elegir el perfil de profesor
- **THEN** ve una advertencia, no se crea otra cuenta y la existente conserva su contraseña

### Requirement: Contraseña permanente sin envío de correo
El alta con contraseña permanente SHALL ofrecerse aunque la plataforma no tenga el envío de correo activado (RN5).

#### Scenario: RN5 Sin envío de correo
- **GIVEN** una plataforma que no tiene el envío de correo activado
- **WHEN** el administrador va a crear una cuenta
- **THEN** puede crearla con contraseña permanente

### Requirement: Confirmación del correo con contraseña permanente
Si la instalación exige confirmar el correo, al crear una cuenta con contraseña permanente la plataforma SHALL enviar el
correo de confirmación y la persona SHALL NOT poder entrar hasta confirmarlo. Si ese correo no se puede enviar, la cuenta
SHALL NOT crearse y el administrador SHALL ver un mensaje de error (R2).

#### Scenario: R2 Instalación que exige confirmar el correo
- **GIVEN** una instalación que exige confirmar el correo
- **WHEN** el administrador crea una cuenta con contraseña permanente
- **THEN** la persona recibe el correo de confirmación, que no contiene la contraseña, y no puede entrar hasta que lo confirma

#### Scenario: CA6 Fallo al enviar el correo de confirmación
- **GIVEN** una instalación que exige confirmar el correo y un correo de confirmación que no se puede enviar
- **WHEN** el administrador crea una cuenta con contraseña permanente
- **THEN** ve un mensaje de error y la cuenta no se crea
