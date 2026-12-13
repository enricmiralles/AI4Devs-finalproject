# acceso-con-contrasena Specification

## Purpose
Define cómo entra y sale de la plataforma una persona con cuenta local mediante correo y contraseña, qué ve cuando no
puede entrar y cuándo se considera nueva una sesión. Origen: E01-HU01.

## Requirements

### Requirement: Inicio de sesión con correo y contraseña
La plataforma SHALL pedir el correo y la contraseña y SHALL dejar entrar a la persona cuya cuenta activa los acredite (R1, R2).

#### Scenario: CA1 Acceso correcto
- **WHEN** una persona con cuenta activa inicia sesión con su correo y su contraseña
- **THEN** entra en la plataforma

### Requirement: Rechazo sin revelar qué dato falla
Si el correo o la contraseña no son correctos, la plataforma SHALL NOT dejar entrar y SHALL mostrar el mismo mensaje de acceso
no válido, sin indicar cuál de los dos falla ni si el correo tiene cuenta, sea cual sea el estado de la cuenta (inactiva, pendiente de confirmar el correo o con bloqueo temporal) (R3). Las excepciones aceptadas de RN5 (cuenta inactiva y bloqueo temporal) solo se muestran con la contraseña correcta.

#### Scenario: CA2 Contraseña incorrecta
- **WHEN** una persona con cuenta activa inicia sesión con su correo y una contraseña incorrecta
- **THEN** no entra y ve el mensaje de acceso no válido, sin decir qué dato falla

#### Scenario: CA3 Correo sin cuenta
- **WHEN** se intenta iniciar sesión con un correo sin cuenta
- **THEN** no se entra y se ve el mismo mensaje que con una contraseña incorrecta

### Requirement: Sin opción de registro
La página de inicio de sesión SHALL NOT ofrecer ninguna opción para registrarse ni para crear una cuenta mientras el ajuste de autorregistro de la instalación esté desactivado, que es su valor por defecto (R4, RN1). La opción solo puede aparecer si una instalación activa ese ajuste.

#### Scenario: CA4 Sin opción de registro
- **WHEN** una persona sin sesión abre la página de inicio de sesión en una instalación con el autorregistro desactivado
- **THEN** no ve ninguna opción para registrarse ni para crear una cuenta

### Requirement: Cuenta inactiva
Una cuenta inactiva SHALL NOT entrar. Con la contraseña correcta SHALL ver un mensaje que indica que su cuenta está
inactiva; con una incorrecta SHALL ver el mensaje de acceso no válido (R5).

#### Scenario: CA5 Cuenta inactiva
- **WHEN** una persona con cuenta inactiva inicia sesión con su correo y su contraseña correcta
- **THEN** no entra y ve un mensaje que indica que su cuenta está inactiva

### Requirement: Cuenta con el correo sin confirmar
Si la instalación exige confirmar el correo, una cuenta que no lo ha confirmado SHALL NOT entrar y, con la contraseña
correcta, SHALL ser llevada a la página de cuenta pendiente de activación; con una incorrecta SHALL ver el acceso no válido (R8, E01-HU17).

#### Scenario: CA6 Correo sin confirmar
- **WHEN** la instalación exige confirmar el correo y una cuenta sin confirmar inicia sesión con su correo y contraseña correctos
- **THEN** no entra y llega a la página de cuenta pendiente de activación

### Requirement: Cierre de sesión
La persona SHALL poder cerrar la sesión desde cualquier pantalla (R6) y, tras cerrarla, SHALL tener que iniciar sesión de
nuevo para volver a usar la plataforma, incluso si intenta ver pantallas ya visitadas con el botón Atrás o desde otra pestaña (R7).

#### Scenario: CA7 Cerrar la sesión
- **WHEN** una persona con sesión la cierra y luego intenta abrir o volver a ver una pantalla de la plataforma
- **THEN** sale de la plataforma y se le pide iniciar sesión

### Requirement: Idioma
La página de inicio de sesión y sus mensajes SHALL verse en el idioma elegido, castellano o catalán (RN4).

#### Scenario: CA8 Idioma
- **WHEN** una persona que ha elegido el catalán abre la página de inicio de sesión o ve uno de sus mensajes
- **THEN** lo ve en catalán

### Requirement: Comparación del correo
El correo SHALL compararse sin espacios al principio ni al final y sin distinguir mayúsculas de minúsculas (R9).

#### Scenario: CA9 Correo con mayúsculas o espacios
- **WHEN** una persona con cuenta activa con el correo laura@centro.org inicia sesión escribiendo « Laura@Centro.org » con su contraseña correcta
- **THEN** entra en la plataforma

### Requirement: Sesión «recordarme»
Si la persona marca «recordarme», al volver a abrir la plataforma SHALL entrar sin escribir la contraseña, pero como una
sesión nueva: se vuelve a comprobar si la cuenta puede entrar y se leen de nuevo sus perfiles (R10).

#### Scenario: CA10 Volver a entrar con «recordarme»
- **WHEN** una persona que inició sesión con «recordarme» vuelve a abrir la plataforma después de que a su cuenta se le haya quitado un perfil
- **THEN** entra sin escribir la contraseña y solo tiene los perfiles que tiene ahora su cuenta

### Requirement: Orden de los mensajes de rechazo
Una situación que impide entrar (cuenta inactiva, pendiente de confirmar el correo o bloqueo temporal) SHALL mostrarse solo
cuando la contraseña es correcta; con una incorrecta SHALL mostrarse siempre el acceso no válido, sin detallar nada de la
cuenta. Con la contraseña correcta y varias situaciones a la vez, SHALL mostrarse solo la primera de esta lista: 1) cuenta
inactiva; 2) cuenta pendiente de confirmar el correo; 3) bloqueo temporal (RN6).

#### Scenario: CA11 Cuenta inactiva y bloqueada temporalmente
- **WHEN** una cuenta inactiva y bloqueada temporalmente inicia sesión con su contraseña correcta
- **THEN** ve el mensaje de cuenta inactiva, no el de bloqueo temporal

#### Scenario: CA12 Cuenta pendiente y bloqueada temporalmente
- **WHEN** la instalación exige confirmar el correo y una cuenta pendiente de confirmar y bloqueada temporalmente inicia sesión con su contraseña correcta
- **THEN** llega a la página de cuenta pendiente de activación, no al mensaje de bloqueo temporal

#### Scenario: CA13 Cuenta inactiva con contraseña incorrecta
- **WHEN** una persona con cuenta inactiva inicia sesión con su correo y una contraseña incorrecta
- **THEN** no entra y ve el mismo mensaje de acceso no válido, sin ninguna referencia a que la cuenta esté inactiva

#### Scenario: CA14 Cuenta pendiente o bloqueada con contraseña incorrecta
- **WHEN** una persona con cuenta pendiente de confirmar el correo, o bloqueada temporalmente, inicia sesión con su correo y una contraseña incorrecta
- **THEN** no entra y ve el mensaje de acceso no válido, sin ninguna referencia al estado de la cuenta
