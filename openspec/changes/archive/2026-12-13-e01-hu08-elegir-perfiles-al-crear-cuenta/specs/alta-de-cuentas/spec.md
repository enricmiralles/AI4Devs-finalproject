# Spec Delta

## ADDED Requirements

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

## MODIFIED Requirements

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

### Requirement: Correo que ya tiene cuenta con contraseña permanente
Si el correo ya tiene cuenta, se hayan elegido o no perfiles, el alta con contraseña permanente SHALL mostrar la misma
advertencia que la invitación, SHALL NOT crear otra cuenta y la existente SHALL conservar su contraseña y sus perfiles (RN3,
E01-HU08 R7).

#### Scenario: CA4 Correo que ya tiene cuenta
- **GIVEN** un correo que ya tiene cuenta
- **WHEN** el administrador intenta crear una cuenta con contraseña permanente con él, elija o no algún perfil
- **THEN** ve una advertencia, no se crea otra cuenta y la existente conserva su contraseña y sus perfiles
