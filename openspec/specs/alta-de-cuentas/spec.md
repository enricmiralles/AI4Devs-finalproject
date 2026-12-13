# alta-de-cuentas Specification

## Purpose

Define cómo crea el administrador una cuenta: qué datos pide, cómo trata el correo, qué pasa si el correo ya tiene cuenta y
las formas de alta (por invitación y con contraseña permanente). Origen: E01-HU06 y E01-HU07.

## Requirements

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
Si el correo ya tiene cuenta, también si está inactiva, se hayan elegido o no perfiles, la plataforma SHALL mostrar una
advertencia de que ya existe una cuenta con ese correo, SHALL NOT crear otra, SHALL NOT cambiar la existente (tampoco sus
perfiles) y SHALL NOT enviar ningún correo (E01-HU06 RN1, E01-HU08 R7).

#### Scenario: CA3 Correo que ya tiene cuenta
- **GIVEN** un correo que ya tiene cuenta
- **WHEN** el administrador intenta crear una cuenta por invitación con él, elija o no algún perfil
- **THEN** ve una advertencia de que ya existe una cuenta con ese correo, no se crea otra, la existente no cambia y no se envía ningún correo

#### Scenario: RN1 Cuenta inactiva con ese correo
- **GIVEN** un correo cuya cuenta está inactiva
- **WHEN** el administrador intenta crear una cuenta con él
- **THEN** ve la misma advertencia, la cuenta sigue inactiva y no se envía ningún correo

#### Scenario: E01-HU08 CA2 Correo que ya tiene cuenta eligiendo perfiles
- **GIVEN** un correo que ya tiene cuenta
- **WHEN** el administrador crea una cuenta con ese correo eligiendo el perfil de profesor, el de administrador o los dos
- **THEN** ve la advertencia de que ya existe una cuenta con ese correo, no se crea otra, la existente conserva sus datos, su contraseña y sus perfiles, y no se envía ningún correo

### Requirement: Alta por invitación
Al crear una cuenta por invitación, la plataforma SHALL generar al azar una contraseña temporal que nadie, tampoco el
administrador, ve en pantalla (R2); SHALL dejar la cuenta con la marca de cambio obligatorio (R3) y solo con los perfiles
elegidos al crearla, ninguno si no se elige ninguno (RN2, E01-HU08); SHALL enviar al correo de la cuenta un mensaje con la
contraseña temporal y cómo entrar (R4), y la cuenta SHALL aparecer en el listado de usuarios (R6).

#### Scenario: CA1 Creación correcta
- **GIVEN** un correo que no tiene cuenta
- **WHEN** el administrador crea una cuenta por invitación con ese correo, un nombre y unos apellidos, sin elegir ningún perfil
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

### Requirement: Alta con contraseña permanente
Al crear una cuenta, el administrador SHALL poder elegir fijar una contraseña permanente, que escribe dos veces (R1). La
cuenta SHALL crearse sin la marca de cambio obligatorio (R3) y solo con los perfiles elegidos al crearla, ninguno si no se
elige ninguno (RN4, E01-HU08), SHALL aparecer en el listado de usuarios (R4) y SHALL NOT enviarse ningún correo con la
contraseña: el administrador la comunica por su cuenta (R2, RN1).

#### Scenario: CA1 Creación correcta
- **GIVEN** un correo que no tiene cuenta
- **WHEN** el administrador crea una cuenta con ese correo, un nombre, unos apellidos y una contraseña permanente válida escrita dos veces, sin elegir ningún perfil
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
Si el correo ya tiene cuenta, se hayan elegido o no perfiles, el alta con contraseña permanente SHALL mostrar la misma
advertencia que la invitación, SHALL NOT crear otra cuenta y la existente SHALL conservar su contraseña y sus perfiles (RN3,
E01-HU08 R7).

#### Scenario: CA4 Correo que ya tiene cuenta
- **GIVEN** un correo que ya tiene cuenta
- **WHEN** el administrador intenta crear una cuenta con contraseña permanente con él, elija o no algún perfil
- **THEN** ve una advertencia, no se crea otra cuenta y la existente conserva su contraseña y sus perfiles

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

### Requirement: Elección de perfiles en el alta
Al crear una cuenta, por invitación o con contraseña permanente, el administrador SHALL poder elegir el perfil de profesor,
el de administrador, los dos o ninguno, y la cuenta SHALL crearse con los perfiles elegidos (E01-HU08 R1, R2). Solo el
administrador SHALL elegir los perfiles al crear una cuenta (RN4) y no se avisa a la persona (RN1).

#### Scenario: CA1 Cuenta nueva de profesor
- **GIVEN** un correo que no tiene cuenta
- **WHEN** el administrador crea una cuenta con ese correo eligiendo el perfil de profesor
- **THEN** se crea la cuenta con el perfil de profesor y el listado lo muestra

#### Scenario: CA6 Cuenta nueva de administrador
- **GIVEN** un correo que no tiene cuenta
- **WHEN** el administrador crea una cuenta con ese correo eligiendo el perfil de administrador
- **THEN** se crea la cuenta con el perfil de administrador y el listado lo muestra

#### Scenario: CA7 Cuenta nueva sin perfiles
- **GIVEN** un correo que no tiene cuenta
- **WHEN** el administrador crea una cuenta con ese correo sin elegir ningún perfil
- **THEN** se crea la cuenta sin perfiles

#### Scenario: R1 Los dos perfiles
- **GIVEN** un correo que no tiene cuenta
- **WHEN** el administrador crea una cuenta con ese correo eligiendo el perfil de profesor y el de administrador
- **THEN** se crea la cuenta con los dos perfiles

### Requirement: Perfiles en el primer acceso
Una cuenta creada con perfiles SHALL tener las opciones de esos perfiles desde su primer acceso (E01-HU08 CA4).

#### Scenario: CA4 El perfil se aplica en el primer acceso
- **GIVEN** una cuenta creada con el perfil de profesor
- **WHEN** la persona entra por primera vez
- **THEN** tiene las opciones de profesor

### Requirement: Los perfiles no cambian la forma de alta ni el acceso
Los perfiles elegidos SHALL NOT cambiar la forma de alta: la invitación SHALL seguir exigiendo el envío de correo (E01-HU08
RN6). Tampoco SHALL cambiar cuándo puede entrar la persona: una cuenta pendiente de confirmar el correo SHALL NOT entrar
hasta confirmarlo, tenga los perfiles que tenga (RN7).

#### Scenario: CA8 Cuenta de profesor pendiente de confirmar el correo
- **GIVEN** una instalación que exige confirmar el correo
- **WHEN** el administrador crea una cuenta eligiendo el perfil de profesor y la persona intenta entrar sin haber confirmado el correo
- **THEN** no puede entrar hasta confirmarlo, como cualquier otra cuenta

#### Scenario: RN6 Invitación sin envío de correo
- **GIVEN** una plataforma que no tiene el envío de correo activado
- **WHEN** el administrador va a crear una cuenta eligiendo algún perfil
- **THEN** no se ofrece la creación por invitación, solo la de contraseña permanente
