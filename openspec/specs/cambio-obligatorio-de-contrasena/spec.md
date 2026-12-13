# cambio-obligatorio-de-contrasena Specification

## Purpose
Define qué ocurre al entrar con contraseña con una cuenta que tiene la marca de cambio obligatorio de contraseña: cuándo se
pide una contraseña nueva, qué se le exige y qué pasa al cambiarla. Origen: E01-HU03.

## Requirements

### Requirement: Se pide una contraseña nueva a las cuentas con la marca
Al entrar con contraseña con una cuenta que tiene la marca de cambio obligatorio, la plataforma SHALL pedir una contraseña
nueva, escrita dos veces, antes de dejar usar la plataforma (R1). Solo se mira si la cuenta tiene la marca, no cómo se creó.
Si la cuenta no tiene la marca, SHALL NOT pedir nada (R5).

#### Scenario: CA1 Se pide el cambio
- **WHEN** una persona cuya cuenta tiene la marca de cambio obligatorio inicia sesión con su contraseña
- **THEN** se le pide una contraseña nueva antes de poder usar la plataforma

#### Scenario: CA5 Cuenta sin la marca
- **WHEN** una persona cuya cuenta no tiene la marca de cambio obligatorio inicia sesión
- **THEN** entra directamente, sin que se le pida cambiar la contraseña

### Requirement: No se puede usar la plataforma sin cambiarla
Hasta que cambie la contraseña, la persona SHALL NOT poder usar ninguna otra pantalla de la plataforma; si sale y vuelve a
entrar con contraseña, SHALL pedírsele de nuevo (R2). Mientras se le pide, no tiene la sesión iniciada: una pantalla de la
plataforma que exige sesión la lleva a iniciar sesión, y al volver a entrar con su contraseña llega otra vez a la petición de
contraseña nueva.

#### Scenario: CA2 No se puede saltar el cambio
- **WHEN** a una persona se le está pidiendo una contraseña nueva e intenta ir a otra pantalla de la plataforma
- **THEN** no puede usarla y, al volver a entrar con su contraseña, vuelve a la pantalla de cambio de contraseña

### Requirement: Requisitos de la contraseña nueva
La contraseña nueva SHALL tener al menos 6 caracteres y SHALL escribirse dos veces igual. No se exige nada más (mayúsculas,
números, símbolos, ni que sea distinta de la anterior o de la temporal) (R3). Si no se cumple, la persona SHALL ver un
mensaje que explica el problema y la cuenta SHALL conservar la marca.

#### Scenario: CA3 Contraseña que no cumple los requisitos
- **WHEN** a una persona se le está pidiendo una contraseña nueva y escribe una de menos de 6 caracteres, o las dos veces no coinciden
- **THEN** ve un mensaje que explica el problema y su cuenta conserva la marca

### Requirement: Cambio correcto
Al cambiar la contraseña, la plataforma SHALL quitar la marca y la persona SHALL seguir a la plataforma (R4). En los
siguientes accesos ya no se le pide el cambio.

#### Scenario: CA4 Cambio correcto
- **WHEN** a una persona se le está pidiendo una contraseña nueva y escribe dos veces una contraseña válida
- **THEN** entra en la plataforma y, en sus siguientes accesos, ya no se le pide cambiarla

### Requirement: Cierre de las demás sesiones
Al cambiar la contraseña, la plataforma SHALL cerrar las demás sesiones que la cuenta tuviera abiertas (R8). Una sesión
abierta en otro dispositivo deja de valer como mucho en el minuto siguiente, sin esperar a que caduque.

#### Scenario: CA8 Otras sesiones abiertas
- **WHEN** una persona cuya cuenta tiene la marca y tiene una sesión abierta en otro dispositivo cambia la contraseña al entrar con contraseña
- **THEN** la sesión del otro dispositivo se cierra
