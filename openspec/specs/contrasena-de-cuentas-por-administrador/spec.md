# contrasena-de-cuentas-por-administrador Specification

## Purpose

Define cómo el administrador restablece la contraseña de una cuenta, le fija una nueva o exige que la cambie, y qué efecto tiene
cada acción sobre las sesiones, el bloqueo temporal y los enlaces de recuperación. Origen: E01-HU15.

## Requirements

### Requirement: Restablecer la contraseña
El administrador SHALL poder restablecer la contraseña de una cuenta: la plataforma SHALL generar una contraseña temporal al
azar, enviarla al correo de la cuenta y poner la marca de cambio obligatorio; la contraseña anterior SHALL dejar de servir
(E01-HU15 R1). El administrador SHALL NOT ver la contraseña temporal (RN2). El correo SHALL enviarse en el idioma configurado en
la instalación (R4). Restablecer SHALL estar disponible solo si la plataforma tiene el envío de correo activado (RN1).

#### Scenario: CA1 Restablecer la contraseña
- **GIVEN** una cuenta
- **WHEN** el administrador restablece su contraseña
- **THEN** la persona recibe por correo una contraseña temporal, la anterior ya no sirve y, al entrar, se le pide cambiarla

#### Scenario: CA4 Sin envío de correo
- **GIVEN** que la plataforma no tiene el envío de correo activado
- **WHEN** el administrador abre las acciones de una cuenta
- **THEN** no se ofrece restablecer la contraseña, pero sí fijar una nueva y exigir su cambio

### Requirement: El fallo del envío no cambia la contraseña
Si el correo de restablecimiento no se puede enviar, la contraseña SHALL NOT cambiar y el administrador SHALL ver un mensaje de
error (E01-HU15 R9).

#### Scenario: CA10 Fallo al enviar el correo
- **GIVEN** que el correo de restablecimiento no se puede enviar
- **WHEN** el administrador restablece la contraseña de una cuenta
- **THEN** ve un mensaje de error y la contraseña de la cuenta no cambia

### Requirement: Exigir el cambio de la contraseña
El administrador SHALL poder exigir que una cuenta cambie su contraseña: la cuenta SHALL quedar con la marca de cambio
obligatorio sin cambiar la contraseña (E01-HU15 R2).

#### Scenario: CA2 Exigir el cambio
- **GIVEN** una cuenta
- **WHEN** el administrador exige que cambie la contraseña
- **THEN** la persona entra con su contraseña de siempre y se le pide una nueva antes de seguir

### Requirement: Fijar una contraseña nueva
El administrador SHALL poder fijar una contraseña nueva a una cuenta, escribiéndola dos veces y eligiendo si la persona tiene que
cambiarla en su siguiente acceso con contraseña (E01-HU15 R7). No SHALL enviarse ningún correo, la contraseña anterior SHALL dejar
de servir y la acción SHALL NOT depender de que el envío de correo esté activado (RN4).

#### Scenario: CA6 Fijar una contraseña nueva
- **GIVEN** una cuenta
- **WHEN** el administrador le fija una contraseña nueva válida, escrita dos veces, y elige que tenga que cambiarla
- **THEN** no se envía ningún correo, la anterior ya no sirve y, al entrar con la nueva, se le pide cambiarla

### Requirement: Requisitos de la contraseña fijada
La contraseña fijada SHALL tener al menos 6 caracteres y SHALL NOT exigirse nada más (E01-HU15 RN5). Si las dos escrituras no
coinciden o no se cumple la longitud mínima, la contraseña SHALL NOT cambiar.

#### Scenario: CA7 Contraseña fijada no válida
- **GIVEN** que el administrador está fijando una contraseña nueva
- **WHEN** las dos no coinciden o tienen menos de 6 caracteres
- **THEN** ve un mensaje que explica el problema y la contraseña no cambia

### Requirement: Cierre de las sesiones abiertas
Con cualquiera de las tres acciones, las sesiones que la cuenta tuviera abiertas SHALL cerrarse como mucho en el minuto
siguiente (E01-HU15 R3).

#### Scenario: CA3 Sesiones abiertas
- **GIVEN** que la persona tiene la sesión abierta
- **WHEN** el administrador restablece su contraseña, le fija una nueva o exige que la cambie
- **THEN** su sesión se cierra, como mucho en el minuto siguiente, y tiene que volver a entrar

### Requirement: Efecto sobre el bloqueo temporal
Restablecer la contraseña y fijar una nueva SHALL levantar el bloqueo temporal de la cuenta, si lo tuviera (E01-HU15 R8; E01-HU02
R8). Exigir el cambio SHALL NOT levantarlo: el bloqueo indica intentos con una contraseña incorrecta y la marca de cambio no
descarta un acceso fraudulento.

#### Scenario: CA9 Cuenta bloqueada temporalmente
- **GIVEN** una cuenta bloqueada temporalmente por intentos fallidos
- **WHEN** el administrador restablece su contraseña o le fija una nueva
- **THEN** la persona puede entrar enseguida con la contraseña nueva

#### Scenario: Exigir el cambio no levanta el bloqueo
- **GIVEN** una cuenta bloqueada temporalmente por intentos fallidos
- **WHEN** el administrador exige que cambie la contraseña
- **THEN** la cuenta sigue bloqueada hasta que termine el bloqueo, el administrador la desbloquee o se le fije o restablezca una contraseña

### Requirement: Enlaces de restablecimiento anteriores
Los enlaces de restablecimiento de contraseña enviados antes de cualquiera de las tres acciones SHALL dejar de ser válidos
(E01-HU15 R10; E01-HU04 R10).

#### Scenario: Enlace de recuperación anterior
- **GIVEN** que una cuenta tiene un enlace de recuperación de contraseña sin usar
- **WHEN** el administrador restablece su contraseña, le fija una nueva o exige que la cambie
- **THEN** abrir ese enlace da el mensaje de enlace no válido y la contraseña no cambia

### Requirement: La situación de la cuenta no cambia
Estas acciones SHALL NOT cambiar la situación de la cuenta: una cuenta inactiva SHALL seguir inactiva (E01-HU15 RN3). La única
excepción es la confirmación del correo al restablecer la contraseña (siguiente requisito).

#### Scenario: Cuenta inactiva
- **GIVEN** una cuenta inactiva
- **WHEN** el administrador restablece su contraseña, le fija una nueva o exige que la cambie
- **THEN** la cuenta sigue inactiva y la persona no puede entrar con ella

### Requirement: Restablecer confirma el correo
Restablecer la contraseña de una cuenta pendiente de confirmar el correo SHALL confirmárselo, porque la contraseña temporal solo
llega a ese buzón. Fijar una contraseña nueva y exigir el cambio SHALL NOT confirmarlo (E01-HU15 RN8).

#### Scenario: CA11 Restablecer la contraseña de una cuenta pendiente
- **GIVEN** que la instalación exige confirmar el correo y una cuenta pendiente de confirmarlo
- **WHEN** el administrador restablece su contraseña
- **THEN** la persona recibe la contraseña temporal, su correo queda confirmado y, al entrar con ella, no llega a la página de cuenta pendiente sino que se le pide cambiar la contraseña

#### Scenario: Fijar o exigir no confirman el correo
- **GIVEN** que la instalación exige confirmar el correo y una cuenta pendiente de confirmarlo
- **WHEN** el administrador le fija una contraseña nueva o exige que la cambie
- **THEN** la cuenta sigue pendiente de confirmar el correo

### Requirement: Mi propia cuenta
El administrador SHALL NOT poder restablecer, fijar ni exigir el cambio de su propia contraseña: la cambia desde «Mi cuenta»
(E01-HU15 RN6; E01-HU14 RN6). SHALL poder hacerlo con la cuenta de otro administrador.

#### Scenario: CA8 Mi propia cuenta
- **GIVEN** que el administrador está en el listado de usuarios
- **WHEN** busca las acciones de su propia cuenta
- **THEN** no puede restablecer ni fijar su contraseña ni exigir su cambio
