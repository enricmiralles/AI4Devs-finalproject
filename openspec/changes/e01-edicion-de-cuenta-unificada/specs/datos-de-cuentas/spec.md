# Spec Delta

## ADDED Requirements

### Requirement: Datos y perfiles en una sola acción
La edición de una cuenta SHALL reunir el nombre, los apellidos, el correo y los perfiles, y SHALL guardarlos juntos, en una
sola acción: si algún dato no es válido o no se puede aplicar, SHALL NOT guardarse ninguno (E01-HU14 R13).

#### Scenario: CA18 Datos y perfiles en una sola acción
- **GIVEN** una cuenta cuya edición está abierta
- **WHEN** el administrador corrige el nombre, cambia un perfil y guarda
- **THEN** se guardan los dos cambios a la vez

#### Scenario: Un dato no válido no guarda nada
- **GIVEN** una cuenta cuya edición está abierta
- **WHEN** el administrador deja el nombre vacío, cambia un perfil y guarda
- **THEN** ve el mensaje junto al nombre y el perfil no cambia

## RENAMED Requirements

- FROM: `### Requirement: Sin gestión de los datos de la propia cuenta`
- TO: `### Requirement: Gestión limitada de la propia cuenta`

## MODIFIED Requirements

### Requirement: Gestión limitada de la propia cuenta
El administrador SHALL NOT poder cambiar su propio correo ni reenviarse la confirmación del correo; sí SHALL poder corregir
su nombre y sus apellidos desde la edición de su cuenta (RN6). En las cuentas de otros administradores SHALL poder hacer todo
ello (ADR-N-0015). El resto de acciones de RN6 las definen `estado-de-cuentas` y `perfiles-de-cuenta`, y las de la
contraseña, E01-HU15.

#### Scenario: CA11 Mi propia cuenta
- **GIVEN** que soy administrador y estoy en el listado de usuarios
- **WHEN** busco las acciones de mi propia cuenta
- **THEN** no puedo cambiar mi correo ni reenviar la confirmación, pero sí abrir su edición para corregir mi nombre y mis apellidos
