# Spec Delta

## MODIFIED Requirements

### Requirement: Cambio de perfiles de una cuenta existente
Desde el listado de usuarios, el administrador SHALL abrir la edición de una cuenta y, en ella, darle o quitarle el perfil
de profesor (E01-HU09 R1); los perfiles SHALL guardarse junto con los datos de la cuenta, en una sola acción. El listado SHALL NOT ofrecer otra forma de cambiar los perfiles. La cuenta SHALL conservar sus
datos, su contraseña, su marca de cambio obligatorio y sus cursos como alumno (R2), SHALL NOT avisarse a la persona (R4) y el
listado SHALL mostrar al momento los perfiles nuevos (R5).

#### Scenario: CA1 Quitar el perfil
- **GIVEN** una cuenta con el perfil de profesor
- **WHEN** el administrador le quita el perfil
- **THEN** el listado ya no la muestra como profesor y la cuenta sigue existiendo

#### Scenario: CA5 Dar el perfil a una cuenta existente
- **GIVEN** una cuenta sin el perfil de profesor que tiene la sesión abierta
- **WHEN** el administrador le da el perfil de profesor
- **THEN** el listado la muestra como profesor, su sesión se cierra como mucho en el minuto siguiente y, al volver a entrar, tiene las opciones de profesor y conserva su nombre, su contraseña y sus cursos como alumno

### Requirement: Cierre de sesiones al cambiar los perfiles
Si al guardar los perfiles de una cuenta cambia alguno, la plataforma SHALL cerrar las sesiones que la cuenta tuviera
abiertas como mucho en el minuto siguiente, y al volver a iniciar sesión la persona SHALL tener los perfiles nuevos (E01-HU09
R3). Si se guarda sin ningún cambio, SHALL NOT cerrarse ninguna sesión.

#### Scenario: CA2 Efecto en la persona
- **GIVEN** una cuenta a la que le han quitado el perfil de profesor
- **WHEN** la persona vuelve a iniciar sesión
- **THEN** entra con su contraseña, ya no tiene las opciones de profesor y conserva sus cursos como alumno

#### Scenario: CA4 Sesión abierta
- **GIVEN** una persona con la sesión abierta y el perfil de profesor
- **WHEN** el administrador le quita el perfil
- **THEN** su sesión se cierra como mucho en el minuto siguiente y, al volver a entrar, ya no tiene las opciones de profesor

#### Scenario: CA7 Guardar sin cambios
- **GIVEN** una cuenta con la sesión abierta
- **WHEN** el administrador abre su edición y guarda sin cambiar ninguno de sus perfiles
- **THEN** no cambia nada y su sesión sigue abierta

### Requirement: Perfil de profesor del propio administrador
El administrador SHALL poder darse y quitarse a sí mismo el perfil de profesor desde la edición de su propia cuenta, y como cualquier cambio de perfiles SHALL
cerrar su propia sesión (E01-HU09 RN4). Dar o quitar el perfil de profesor SHALL NOT afectar al perfil de administrador (RN3).

#### Scenario: CA3 Administrador que también es profesor
- **GIVEN** un administrador con el perfil de profesor
- **WHEN** se quita el perfil de profesor
- **THEN** sigue siendo administrador, aunque su sesión se cierra como mucho en el minuto siguiente y tiene que volver a iniciarla

#### Scenario: CA6 El administrador se da el perfil de profesor
- **GIVEN** un administrador sin el perfil de profesor
- **WHEN** se da el perfil de profesor desde la edición de su cuenta
- **THEN** su sesión se cierra como mucho en el minuto siguiente y, al volver a entrar, tiene las opciones de profesor

### Requirement: Dar el perfil de administrador
Desde la edición de una cuenta en el listado de usuarios, el administrador SHALL poder dar el perfil de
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
Desde esa misma edición, el administrador SHALL poder quitar el perfil de administrador a cualquier otra cuenta que lo tenga
(E01-HU18 R2). La cuenta SHALL conservar sus datos, su contraseña, su perfil de profesor y sus cursos como alumno, y sus
sesiones abiertas SHALL cerrarse como mucho en el minuto siguiente (R5). No SHALL avisarse a la persona (R6).

#### Scenario: CA3 Quitar el perfil a otro administrador
- **GIVEN** otra cuenta con el perfil de administrador que tiene la sesión abierta
- **WHEN** el administrador le quita el perfil
- **THEN** el listado ya no la muestra como administradora, su sesión se cierra como mucho en el minuto siguiente y, al volver a entrar, ya no tiene las opciones de administrador

### Requirement: Siempre queda un administrador
Un administrador SHALL NOT poder quitarse a sí mismo el perfil de administrador ni desactivar su propia cuenta; el resto de
acciones sobre su propia cuenta SHALL seguir las reglas de `datos-de-cuentas`: solo cambia su contraseña desde «Mi cuenta» y
SHALL poder darse o quitarse el perfil de profesor (E01-HU18 RN1, RN2). Además, al quitar el perfil de administrador a una cuenta
SHALL quedar al menos otra cuenta administradora activa (no desactivada); si no, la plataforma SHALL rechazar el cambio de
perfiles y la cuenta SHALL conservar los suyos (RN7). La comprobación SHALL hacerse con los datos del momento y no con la sesión
de quien actúa, y SHALL ser segura ante peticiones simultáneas.

#### Scenario: CA4 Mi propio perfil
- **GIVEN** que soy administrador y estoy en el listado de usuarios
- **WHEN** busco las acciones de mi propia cuenta o abro su edición y miro mis perfiles
- **THEN** no puedo quitarme el perfil de administrador ni desactivar mi cuenta

#### Scenario: El servidor también lo rechaza
- **GIVEN** un administrador que llama a la API para quitarse el perfil de administrador
- **WHEN** guarda sus perfiles sin él
- **THEN** la petición se rechaza y conserva el perfil

#### Scenario: CA9 Quitar el perfil al último administrador activo
- **GIVEN** que la única otra cuenta administradora está inactiva, o que no hay ninguna otra
- **WHEN** le quito el perfil de administrador a una cuenta
- **THEN** veo un mensaje que explica que tiene que quedar al menos un administrador activo y la cuenta conserva el perfil

#### Scenario: CA10 Administrador al que ya le han quitado el perfil
- **GIVEN** dos cuentas administradoras A y B, y que A le ha quitado el perfil a B mientras B tenía la sesión abierta
- **WHEN** B, sin haber vuelto a entrar, intenta quitarle el perfil a A
- **THEN** se rechaza, A conserva el perfil y la plataforma sigue teniendo un administrador activo

#### Scenario: Retiradas simultáneas
- **GIVEN** dos cuentas administradoras A y B que son las únicas
- **WHEN** A le quita el perfil a B y B se lo quita a A a la vez
- **THEN** al menos una de las dos conserva el perfil de administrador
