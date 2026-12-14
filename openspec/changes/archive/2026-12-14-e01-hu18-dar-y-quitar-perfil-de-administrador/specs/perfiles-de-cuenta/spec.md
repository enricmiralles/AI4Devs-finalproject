# Spec Delta

## ADDED Requirements

### Requirement: Dar el perfil de administrador
Desde la ventana de perfiles de una cuenta en el listado de usuarios, el administrador SHALL poder dar el perfil de
administrador a cualquier cuenta que ya exista y no lo tenga, sea de un profesor, de un alumno o de ninguno de los dos
(E01-HU18 R1). Darlo SHALL NOT cambiar el perfil de profesor ni los cursos como alumno de la cuenta (RN4) y SHALL cerrar sus
sesiones abiertas como mucho en el minuto siguiente (R4). No SHALL avisarse a la persona (R6). Se SHALL poder dar a una cuenta
inactiva o pendiente de confirmar el correo, que no podrá entrar hasta reactivarla o confirmarlo (RN6).

#### Scenario: CA1 Dar el perfil
- **GIVEN** una cuenta sin el perfil de administrador
- **WHEN** el administrador le da el perfil de administrador
- **THEN** el listado la muestra como administradora

#### Scenario: CA2 El perfil se aplica en el siguiente acceso
- **GIVEN** una cuenta con la sesión abierta, sin el perfil de administrador y con el de profesor
- **WHEN** un administrador le da el perfil de administrador
- **THEN** su sesión se cierra como mucho en el minuto siguiente y, al volver a entrar, tiene las opciones de administrador y conserva su perfil de profesor y sus cursos como alumno

#### Scenario: Cuenta inactiva o pendiente
- **GIVEN** una cuenta inactiva, o pendiente de confirmar el correo, sin el perfil de administrador
- **WHEN** el administrador le da el perfil de administrador
- **THEN** el listado la muestra como administradora y la persona no puede entrar hasta que se reactive la cuenta o confirme el correo

### Requirement: Quitar el perfil de administrador a otro administrador
Desde la misma ventana, el administrador SHALL poder quitar el perfil de administrador a cualquier otra cuenta que lo tenga
(E01-HU18 R2). La cuenta SHALL conservar sus datos, su contraseña, su perfil de profesor y sus cursos como alumno, y sus
sesiones abiertas SHALL cerrarse como mucho en el minuto siguiente (R5). No SHALL avisarse a la persona (R6).

#### Scenario: CA3 Quitar el perfil a otro administrador
- **GIVEN** otra cuenta con el perfil de administrador que tiene la sesión abierta
- **WHEN** el administrador le quita el perfil
- **THEN** el listado ya no la muestra como administradora, su sesión se cierra como mucho en el minuto siguiente y, al volver a entrar, ya no tiene las opciones de administrador

### Requirement: El administrador inicial no tiene protección especial
El administrador inicial SHALL ser un administrador como los demás una vez instalada la plataforma: otro administrador SHALL poder
quitarle el perfil y la plataforma SHALL NOT volver a dárselo al reiniciar (E01-HU18 R2, RN3).

#### Scenario: CA6 Administrador inicial
- **GIVEN** que soy administrador y no soy el administrador inicial
- **WHEN** le quito el perfil de administrador al administrador inicial
- **THEN** deja de ser administrador, como cualquier otra cuenta, también tras reiniciar la plataforma

### Requirement: Siempre queda un administrador
Un administrador SHALL NOT poder quitarse a sí mismo el perfil de administrador ni desactivar su propia cuenta; el resto de
acciones sobre su propia cuenta SHALL seguir las reglas de `datos-de-cuentas`: solo cambia su contraseña desde «Mi cuenta» y
SHALL poder darse o quitarse el perfil de profesor (E01-HU18 RN1, RN2). Así, quien actúa siempre sigue siendo administrador.

#### Scenario: CA4 Mi propio perfil
- **GIVEN** que soy administrador y estoy en el listado de usuarios
- **WHEN** busco las acciones de mi propia cuenta o abro mis perfiles
- **THEN** no puedo quitarme el perfil de administrador ni desactivar mi cuenta

#### Scenario: El servidor también lo rechaza
- **GIVEN** un administrador que llama a la API para quitarse el perfil de administrador
- **WHEN** guarda sus perfiles sin él
- **THEN** la petición se rechaza y conserva el perfil

### Requirement: Gestionar a otro administrador
Un administrador SHALL poder aplicar a la cuenta de otro administrador todas las acciones de gestión, como a cualquier otra
cuenta: quitarle el perfil de profesor, desactivarla, reactivarla y desbloquearla, editar sus datos y su correo, reenviar la
confirmación, y restablecer o fijar su contraseña o exigir su cambio (E01-HU18 R7).

#### Scenario: CA5 Desactivar a otro administrador
- **GIVEN** otra cuenta con el perfil de administrador
- **WHEN** el administrador la desactiva
- **THEN** la cuenta queda inactiva, sus sesiones se cierran y no puede entrar hasta que la reactive un administrador

#### Scenario: CA7 Gestionar a otro administrador
- **GIVEN** otra cuenta con el perfil de administrador
- **WHEN** el administrador busca sus acciones en el listado de usuarios
- **THEN** puede editar sus datos y su correo, restablecer o fijar su contraseña, exigir su cambio y quitarle el perfil de profesor, como en cualquier otra cuenta

### Requirement: Listado y filtro de administradores
El listado de usuarios SHALL mostrar qué cuentas tienen el perfil de administrador y SHALL poder filtrarse por él (E01-HU18 R3).

#### Scenario: CA8 Filtrar por administradores
- **GIVEN** que hay cuentas con y sin el perfil de administrador
- **WHEN** el administrador filtra el listado por el perfil de administrador
- **THEN** solo ve las cuentas que lo tienen

### Requirement: Solo un administrador da y quita el perfil
Solo un administrador SHALL poder dar y quitar el perfil de administrador (E01-HU18 RN5).

#### Scenario: Sin el rol de administrador
- **GIVEN** una persona con sesión que no es administradora
- **WHEN** intenta cambiar los perfiles de una cuenta, incluida la suya
- **THEN** no puede hacerlo
