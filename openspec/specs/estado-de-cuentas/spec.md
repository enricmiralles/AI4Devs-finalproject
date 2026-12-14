# estado-de-cuentas Specification

## Purpose

Define las situaciones de una cuenta para la administración (activa, inactiva, bloqueada temporalmente, pendiente de confirmar el
correo), cómo el administrador desactiva, reactiva y desbloquea cuentas, cómo las muestra y filtra el listado y que las cuentas
no se eliminan. Origen: E01-HU13.

## Requirements

### Requirement: Desactivar una cuenta
El administrador SHALL poder desactivar una cuenta. Desde ese momento SHALL NOT poderse entrar con ella: con la contraseña
correcta se ve el mensaje de cuenta inactiva y con una incorrecta, el de acceso no válido, sin referencia al estado de la
cuenta (E01-HU13 R1; E01-HU01 RN6). Desactivar SHALL NOT borrar ningún dato (R6) y SHALL NOT avisar a la persona (RN3).

#### Scenario: CA1 Desactivar una cuenta
- **GIVEN** una cuenta activa
- **WHEN** el administrador la desactiva
- **THEN** el listado la muestra como inactiva y la persona no puede entrar con ninguna contraseña; con la correcta ve el mensaje de cuenta inactiva y con una incorrecta, el de acceso no válido

### Requirement: Cierre de la sesión al desactivar
Si la persona tenía sesiones abiertas, SHALL cerrarse como mucho en el minuto siguiente a la desactivación, y SHALL NOT poder
volver a entrar mientras la cuenta siga inactiva (E01-HU13 R2).

#### Scenario: CA2 Sesión abierta
- **GIVEN** que la persona tiene la sesión abierta
- **WHEN** el administrador desactiva su cuenta
- **THEN** su sesión se cierra como mucho en el minuto siguiente y ya no puede volver a entrar

### Requirement: Quién se puede desactivar
El administrador SHALL NOT poder desactivar su propia cuenta y SHALL poder desactivar la de otro administrador (E01-HU13 RN1).

#### Scenario: CA5 No puedo desactivarme
- **GIVEN** que el administrador está en el listado de usuarios
- **WHEN** busca la opción de desactivar en su propia cuenta
- **THEN** no la tiene disponible

### Requirement: Reactivar una cuenta
El administrador SHALL poder reactivar una cuenta inactiva. La persona SHALL volver a entrar con su contraseña y conservar sus
datos, sus cursos y sus resultados. Reactivar SHALL levantar también el bloqueo temporal que hubiera (E01-HU13 R3). Reactivar
y desbloquear SHALL ser acciones distintas (RN2).

#### Scenario: CA3 Reactivar una cuenta
- **GIVEN** una cuenta inactiva
- **WHEN** el administrador la reactiva
- **THEN** la persona puede volver a entrar con su contraseña y conserva sus datos y sus resultados

#### Scenario: CA9 Reactivar levanta el bloqueo temporal
- **GIVEN** una cuenta inactiva que además está bloqueada temporalmente
- **WHEN** el administrador la reactiva
- **THEN** la persona puede entrar enseguida con su contraseña correcta

### Requirement: Desbloquear una cuenta
El administrador SHALL poder desbloquear una cuenta bloqueada temporalmente sin esperar a que pase el tiempo (E01-HU13 R4).

#### Scenario: CA4 Desbloquear una cuenta bloqueada temporalmente
- **GIVEN** una cuenta bloqueada temporalmente por intentos fallidos
- **WHEN** el administrador la desbloquea
- **THEN** la persona puede entrar enseguida con su contraseña correcta

### Requirement: Situación de la cuenta en el listado
El listado de usuarios SHALL indicar si cada cuenta está activa, inactiva, bloqueada temporalmente o pendiente de confirmar el
correo, y SHALL permitir filtrar por esa situación; por defecto SHALL mostrar todas las cuentas (E01-HU13 R5). Una cuenta
inactiva que además esté bloqueada temporalmente o pendiente de confirmar el correo SHALL mostrarse como inactiva (R7).

#### Scenario: CA6 Filtrar por situación
- **GIVEN** que hay cuentas activas, inactivas y bloqueadas temporalmente
- **WHEN** el administrador filtra el listado por una situación
- **THEN** solo ve las cuentas que están en esa situación

#### Scenario: CA7 Listado por defecto
- **GIVEN** que hay cuentas activas, inactivas y bloqueadas temporalmente
- **WHEN** el administrador abre la gestión de usuarios
- **THEN** ve todas las cuentas, sin ningún filtro por situación

#### Scenario: CA8 Varias situaciones a la vez
- **GIVEN** una cuenta inactiva que además está bloqueada temporalmente
- **WHEN** el administrador abre el listado de usuarios
- **THEN** la cuenta aparece como inactiva

### Requirement: Las cuentas no se eliminan
La gestión de usuarios SHALL NOT ofrecer la opción de eliminar una cuenta; la forma de dar de baja a alguien SHALL ser
desactivar su cuenta (E01-HU13 R9).

#### Scenario: CA11 No se pueden eliminar cuentas
- **GIVEN** que el administrador está en la gestión de usuarios
- **WHEN** busca la opción de eliminar una cuenta
- **THEN** no existe; solo puede desactivarla

### Requirement: Desactivar a un administrador exige que quede otro activo
Al desactivar una cuenta administradora activa tiene que quedar al menos otra cuenta administradora activa (no desactivada); si
no, la plataforma SHALL rechazar la desactivación y la cuenta SHALL seguir activa (E01-HU13 RN5; E01-HU18 RN7). La comprobación
SHALL hacerse con los datos del momento y no con la sesión de quien actúa, y SHALL ser segura ante peticiones simultáneas,
también frente a quitar el perfil de administrador (`perfiles-de-cuenta`).

#### Scenario: CA12 Desactivar al último administrador activo
- **GIVEN** dos cuentas administradoras A y B, y que A ha desactivado a B mientras B tenía la sesión abierta
- **WHEN** B, sin haber vuelto a entrar, intenta desactivar a A
- **THEN** se rechaza, A sigue activa y la plataforma sigue teniendo un administrador activo

#### Scenario: Desactivar a un administrador cuando hay otro activo
- **GIVEN** dos cuentas administradoras activas A y B
- **WHEN** A desactiva a B
- **THEN** B queda inactiva

#### Scenario: Desactivaciones y retiradas del perfil simultáneas
- **GIVEN** dos cuentas administradoras A y B que son las únicas activas
- **WHEN** A desactiva a B y B le quita el perfil de administrador a A a la vez
- **THEN** al menos una de las dos sigue siendo administradora activa
