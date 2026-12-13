# bloqueo-temporal-de-acceso Specification

## Purpose
Define cuándo y por cuánto tiempo no se puede entrar con contraseña tras varios intentos fallidos, qué ve la persona y
qué acciones levantan el bloqueo antes de tiempo. Origen: E01-HU02.

## Requirements

### Requirement: Bloqueo tras intentos fallidos configurable
Tras un número de intentos seguidos con una contraseña incorrecta, la plataforma SHALL no permitir entrar con contraseña
durante un tiempo. El número de intentos y la duración SHALL ser ajustes de cada instalación; en el piloto, 5 intentos y 15
minutos (R1, R2). Solo cuentan los intentos con contraseña (RN2). El funcionamiento del recuento y del bloqueo no define
reglas nuevas (ventana de tiempo, prórroga...) (RN4).

#### Scenario: CA1 Se alcanza el límite de intentos
- **WHEN** una persona que ha escrito una contraseña incorrecta tantas veces seguidas como el límite menos una vuelve a escribir una contraseña incorrecta
- **THEN** su cuenta queda bloqueada temporalmente, pero ve el mensaje de acceso no válido, como con cualquier contraseña incorrecta
- **AND** si inmediatamente después escribe la contraseña correcta, ve el mensaje de bloqueo temporal

#### Scenario: R2 Límite y duración de la instalación
- **WHEN** una instalación configura otro número de intentos o otra duración del bloqueo
- **THEN** el bloqueo se activa con ese número de intentos y dura ese tiempo

### Requirement: Mensajes durante el bloqueo
Mientras dura el bloqueo, la persona SHALL NOT entrar con contraseña aunque escriba la correcta, y con la correcta SHALL
ver un mensaje que indica que la cuenta está bloqueada temporalmente y que lo intente más tarde. Con una contraseña
incorrecta SHALL ver siempre el mensaje de acceso no válido, sin referencia al bloqueo (R3, RN3; E01-HU01 RN6).

#### Scenario: CA2 Contraseña correcta durante el bloqueo
- **WHEN** una persona con la cuenta bloqueada temporalmente inicia sesión con la contraseña correcta
- **THEN** no entra y ve el mensaje de bloqueo temporal

#### Scenario: CA2b Contraseña incorrecta durante el bloqueo
- **WHEN** una persona con la cuenta bloqueada temporalmente inicia sesión con una contraseña incorrecta
- **THEN** no entra y ve el mensaje de acceso no válido, sin ninguna referencia al bloqueo

### Requirement: Fin del bloqueo por el paso del tiempo
Pasado el tiempo del bloqueo, la persona SHALL poder volver a entrar sin que nadie intervenga (R4).

#### Scenario: CA3 Fin del bloqueo
- **WHEN** una persona cuya cuenta estaba bloqueada temporalmente inicia sesión con la contraseña correcta una vez pasado el tiempo del bloqueo
- **THEN** entra en la plataforma

### Requirement: Un acceso correcto reinicia el recuento
Un acceso correcto antes de llegar al límite SHALL volver a contar los intentos desde cero (R5).

#### Scenario: CA4 Los intentos vuelven a contar desde cero
- **WHEN** una persona que ha escrito una contraseña incorrecta menos veces que el límite inicia sesión con la contraseña correcta
- **THEN** entra, y un intento fallido posterior cuenta como el primero

### Requirement: Levantamiento del bloqueo antes de tiempo
El bloqueo temporal SHALL poder levantarse antes de tiempo por el administrador (R6), al fijar una contraseña nueva con el
enlace de recuperación (E01-HU04) y cuando el administrador restablece o fija la contraseña de la cuenta (E01-HU15); también
al reactivar la cuenta (E01-HU13, fuera de este cambio) (R8). Tras levantarlo, la persona SHALL poder entrar enseguida.

#### Scenario: CA5 Desbloqueo por el administrador
- **WHEN** el administrador desbloquea una cuenta bloqueada temporalmente antes de que pase el tiempo
- **THEN** la persona puede entrar enseguida con su contraseña correcta

#### Scenario: CA7 Recuperar la contraseña levanta el bloqueo
- **WHEN** una persona con la cuenta bloqueada temporalmente que ha pedido restablecer la contraseña fija una contraseña nueva con el enlace del correo
- **THEN** puede entrar enseguida con la contraseña nueva

#### Scenario: CA8 Restablecer o fijar la contraseña levanta el bloqueo
- **WHEN** el administrador restablece o fija la contraseña de una cuenta bloqueada temporalmente
- **THEN** la persona puede entrar enseguida con la contraseña nueva
