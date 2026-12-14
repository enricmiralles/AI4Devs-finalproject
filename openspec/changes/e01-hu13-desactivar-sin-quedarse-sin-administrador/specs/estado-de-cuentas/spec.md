# Spec Delta

## ADDED Requirements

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
