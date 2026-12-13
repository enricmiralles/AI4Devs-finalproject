# Spec Delta

## Purpose

Define cómo crea el administrador una cuenta: qué datos pide, cómo trata el correo, qué pasa si el correo ya tiene cuenta y
las formas de alta (por invitación y con contraseña permanente). Origen: E01-HU06 y E01-HU07.

## ADDED Requirements

### Requirement: Datos de la cuenta nueva
Desde la gestión de usuarios, el administrador SHALL crear una cuenta indicando el correo, el nombre y los apellidos, todos
obligatorios y de 200 caracteres como máximo (R1, R9). El correo SHALL tener un formato válido y solo letras sin acentos,
números y los signos habituales de una dirección (RN4), de cualquier dominio (RN5). Un dato que no cumple SHALL mostrar un
mensaje junto a él y la cuenta SHALL NOT crearse.

#### Scenario: CA4 Datos incompletos o no válidos
- **GIVEN** un administrador que está creando una cuenta
- **WHEN** deja el correo, el nombre o los apellidos sin rellenar, escribe un correo no válido o un dato de más de 200 caracteres
- **THEN** ve un mensaje junto al dato que falla y no se crea la cuenta

### Requirement: Tratamiento del correo
El correo SHALL compararse sin espacios al principio ni al final y sin distinguir mayúsculas de minúsculas, también para saber
si ya tiene cuenta, y SHALL guardarse así, en minúsculas (RN7). Un correo con «+» (un alias) SHALL admitirse (RN8).

#### Scenario: CA10 Correo con mayúsculas o espacios
- **GIVEN** una cuenta con el correo laura@centro.org y otro correo, marta@centro.org, que no tiene cuenta
- **WHEN** el administrador intenta crear una cuenta con « LAURA@centro.org » y otra con « Marta@Centro.org »
- **THEN** la primera da la advertencia de que ya existe y la segunda se crea con el correo marta@centro.org

#### Scenario: RN8 Correo con alias
- **GIVEN** un correo con «+», como laura+ingles@centro.org, que no tiene cuenta
- **WHEN** el administrador crea una cuenta con él
- **THEN** la cuenta se crea con ese correo

### Requirement: Correo que ya tiene cuenta
Si el correo ya tiene cuenta, también si está inactiva, y no se ha elegido el perfil de profesor, la plataforma SHALL mostrar
una advertencia de que ya existe una cuenta con ese correo, SHALL NOT crear otra, SHALL NOT cambiar la existente y SHALL NOT
enviar ningún correo (RN1).

#### Scenario: CA3 Correo que ya tiene cuenta
- **GIVEN** un correo que ya tiene cuenta
- **WHEN** el administrador intenta crear una cuenta por invitación con él, sin elegir el perfil de profesor
- **THEN** ve una advertencia de que ya existe una cuenta con ese correo, no se crea otra, la existente no cambia y no se envía ningún correo

#### Scenario: RN1 Cuenta inactiva con ese correo
- **GIVEN** un correo cuya cuenta está inactiva
- **WHEN** el administrador intenta crear una cuenta con él
- **THEN** ve la misma advertencia, la cuenta sigue inactiva y no se envía ningún correo

### Requirement: Alta por invitación
Al crear una cuenta por invitación, la plataforma SHALL generar al azar una contraseña temporal que nadie, tampoco el
administrador, ve en pantalla (R2); SHALL dejar la cuenta con la marca de cambio obligatorio (R3) y sin ningún perfil (RN2);
SHALL enviar al correo de la cuenta un mensaje con la contraseña temporal y cómo entrar (R4), y la cuenta SHALL aparecer en el
listado de usuarios (R6).

#### Scenario: CA1 Creación correcta
- **GIVEN** un correo que no tiene cuenta
- **WHEN** el administrador crea una cuenta por invitación con ese correo, un nombre y unos apellidos
- **THEN** la cuenta aparece en el listado de usuarios, sin ningún perfil, y la persona recibe un correo con una contraseña temporal que el administrador no ha visto

#### Scenario: CA2 Primer acceso
- **GIVEN** una persona que ha recibido el correo de invitación
- **WHEN** inicia sesión con la contraseña temporal
- **THEN** se le pide una contraseña nueva antes de usar la plataforma

### Requirement: Invitación solo con envío de correo
La creación por invitación SHALL ofrecerse solo si la plataforma tiene el envío de correo activado (RN3).

#### Scenario: CA5 Sin envío de correo
- **GIVEN** una plataforma que no tiene el envío de correo activado
- **WHEN** el administrador va a crear una cuenta
- **THEN** no se ofrece la creación por invitación

### Requirement: Idioma del correo de invitación
El correo de invitación SHALL enviarse en el idioma configurado en la instalación, sea cual sea el idioma en que el
administrador usa la plataforma (R5).

#### Scenario: R5 Idioma del correo
- **GIVEN** un administrador que usa la plataforma en catalán
- **WHEN** crea una cuenta por invitación
- **THEN** el correo de invitación sale en el idioma configurado en la instalación

### Requirement: Confirmación del correo en la invitación
Si la instalación exige confirmar el correo, la persona invitada SHALL recibir también el correo de confirmación y SHALL NOT
poder entrar, de ninguna forma, hasta confirmarlo (R7).

#### Scenario: CA8 Instalación que exige confirmar el correo
- **GIVEN** una instalación que exige confirmar el correo
- **WHEN** el administrador crea una cuenta por invitación
- **THEN** la persona recibe también el correo de confirmación y no puede entrar hasta que lo confirma

### Requirement: Alta atómica con el envío del correo
Si el correo de invitación no se puede enviar, o el de confirmación cuando la instalación exige confirmar el correo, la
cuenta SHALL NOT crearse y el administrador SHALL ver un mensaje de error (R10).

#### Scenario: CA9 Fallo al enviar el correo
- **GIVEN** un correo de invitación que no se puede enviar
- **WHEN** el administrador crea una cuenta por invitación
- **THEN** ve un mensaje de error y la cuenta no se crea

#### Scenario: CA11 Fallo al enviar el correo de confirmación
- **GIVEN** una instalación que exige confirmar el correo y un correo de confirmación que no se puede enviar
- **WHEN** el administrador crea una cuenta por invitación
- **THEN** ve un mensaje de error y la cuenta no se crea
