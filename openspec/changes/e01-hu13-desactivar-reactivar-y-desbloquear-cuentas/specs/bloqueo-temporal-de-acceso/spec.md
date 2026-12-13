# Spec Delta

## MODIFIED Requirements

### Requirement: Levantamiento del bloqueo antes de tiempo
El bloqueo temporal SHALL poder levantarse antes de tiempo por el administrador (R6), al fijar una contraseña nueva con el
enlace de recuperación (E01-HU04) y cuando el administrador restablece o fija la contraseña de la cuenta (E01-HU15); también
al reactivar la cuenta (E01-HU13 R3) (R8). Tras levantarlo, la persona SHALL poder entrar enseguida.

#### Scenario: CA5 Desbloqueo por el administrador
- **WHEN** el administrador desbloquea una cuenta bloqueada temporalmente antes de que pase el tiempo
- **THEN** la persona puede entrar enseguida con su contraseña correcta

#### Scenario: CA7 Recuperar la contraseña levanta el bloqueo
- **WHEN** una persona con la cuenta bloqueada temporalmente que ha pedido restablecer la contraseña fija una contraseña nueva con el enlace del correo
- **THEN** puede entrar enseguida con la contraseña nueva

#### Scenario: CA8 Restablecer o fijar la contraseña levanta el bloqueo
- **WHEN** el administrador restablece o fija la contraseña de una cuenta bloqueada temporalmente
- **THEN** la persona puede entrar enseguida con la contraseña nueva
