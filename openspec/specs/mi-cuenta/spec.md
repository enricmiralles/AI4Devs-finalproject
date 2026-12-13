# mi-cuenta Specification

## Purpose

Define qué puede hacer una persona con sesión sobre su propia cuenta desde «Mi cuenta» (solo cambiar la contraseña), cómo la
cambia y qué efectos tiene el cambio, y que la plataforma no guarda el teléfono de nadie. Origen: E01-HU05.

## Requirements

### Requirement: «Mi cuenta» solo ofrece cambiar la contraseña
«Mi cuenta» SHALL ofrecer a cualquier persona con sesión, también al administrador, solo el cambio de su contraseña (R1,
RN7). SHALL NOT ofrecer editar el nombre, los apellidos ni el teléfono, cambiar el correo, la verificación en dos pasos ni
descargar o eliminar los propios datos o la cuenta (R5), ni siquiera abriendo directamente la dirección de esas opciones.

#### Scenario: CA1 Opciones disponibles
- **GIVEN** una persona que ha iniciado sesión
- **WHEN** abre «Mi cuenta»
- **THEN** solo ve la opción de cambiar la contraseña

#### Scenario: R5 Opciones retiradas
- **GIVEN** una persona que ha iniciado sesión
- **WHEN** intenta abrir directamente la dirección de una opción retirada (datos personales, correo, verificación en dos pasos, descargar o eliminar los datos)
- **THEN** la opción no existe y no puede usarla

### Requirement: Cambio de la contraseña con la actual
Para cambiar la contraseña, «Mi cuenta» SHALL pedir la contraseña actual y la nueva escrita dos veces (R2). La nueva SHALL
tener al menos 6 caracteres; no se exige nada más (RN3). Si la actual no es correcta, la nueva no cumple o las dos no
coinciden, SHALL mostrar un mensaje que explica el problema y la contraseña SHALL NOT cambiar.

#### Scenario: CA2 Cambio de contraseña correcto
- **GIVEN** una persona que está en «Mi cuenta»
- **WHEN** escribe su contraseña actual y dos veces una contraseña nueva válida
- **THEN** ve un mensaje de confirmación y, a partir de ese momento, entra con la contraseña nueva y no con la anterior

#### Scenario: CA3 Contraseña actual incorrecta
- **GIVEN** una persona que está en «Mi cuenta»
- **WHEN** intenta cambiar la contraseña con una contraseña actual incorrecta
- **THEN** ve un mensaje de error y la contraseña no cambia

#### Scenario: RN3 Contraseña nueva demasiado corta
- **GIVEN** una persona que está en «Mi cuenta»
- **WHEN** escribe su contraseña actual y dos veces una contraseña nueva de menos de 6 caracteres
- **THEN** ve un mensaje que explica el problema y la contraseña no cambia

#### Scenario: RN7 El administrador cambia su contraseña
- **GIVEN** el administrador, que ha iniciado sesión
- **WHEN** cambia su contraseña en «Mi cuenta»
- **THEN** a partir de ese momento entra con la contraseña nueva

### Requirement: El cambio quita la marca de cambio obligatorio
Al cambiar la contraseña desde «Mi cuenta», la plataforma SHALL quitar la marca de cambio obligatorio si la cuenta la tenía
(RN5): en los siguientes accesos no se le pide cambiarla.

#### Scenario: RN5 Cuenta con la marca
- **GIVEN** una persona con sesión cuya cuenta tiene la marca de cambio obligatorio
- **WHEN** cambia la contraseña en «Mi cuenta» y después vuelve a entrar con la nueva
- **THEN** entra sin que se le pida cambiarla

### Requirement: Cierre de las demás sesiones
Al cambiar la contraseña, la plataforma SHALL cerrar las demás sesiones abiertas de la cuenta y SHALL mantener abierta la
sesión desde la que se cambia (R8). Una sesión abierta en otro dispositivo deja de valer como mucho en el minuto siguiente,
sin esperar a que caduque.

#### Scenario: CA11 Otras sesiones abiertas
- **GIVEN** una persona que tiene una sesión abierta en otro dispositivo
- **WHEN** cambia la contraseña en «Mi cuenta»
- **THEN** la sesión del otro dispositivo se cierra y la sesión actual sigue abierta

### Requirement: Sin teléfono
La plataforma SHALL NOT pedir ni guardar el teléfono de ninguna cuenta (R6): ni en «Mi cuenta» ni en la gestión de cuentas.
Los teléfonos guardados antes de este cambio SHALL dejar de guardarse.

#### Scenario: R6 Sin teléfono en las cuentas
- **GIVEN** cuentas que tenían un teléfono guardado
- **WHEN** se consulta o se edita cualquier cuenta, desde «Mi cuenta» o desde la gestión de usuarios
- **THEN** no se pide ni se muestra ningún teléfono y la plataforma no guarda el de nadie
