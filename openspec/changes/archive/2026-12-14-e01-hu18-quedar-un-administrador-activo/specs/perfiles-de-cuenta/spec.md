# Spec Delta

## MODIFIED Requirements

### Requirement: Siempre queda un administrador
Un administrador SHALL NOT poder quitarse a sí mismo el perfil de administrador ni desactivar su propia cuenta; el resto de
acciones sobre su propia cuenta SHALL seguir las reglas de `datos-de-cuentas`: solo cambia su contraseña desde «Mi cuenta» y
SHALL poder darse o quitarse el perfil de profesor (E01-HU18 RN1, RN2). Además, al quitar el perfil de administrador a una cuenta
SHALL quedar al menos otra cuenta administradora activa (no desactivada); si no, la plataforma SHALL rechazar el cambio de
perfiles y la cuenta SHALL conservar los suyos (RN7). La comprobación SHALL hacerse con los datos del momento y no con la sesión
de quien actúa, y SHALL ser segura ante peticiones simultáneas.

#### Scenario: CA4 Mi propio perfil
- **GIVEN** que soy administrador y estoy en el listado de usuarios
- **WHEN** busco las acciones de mi propia cuenta o abro mis perfiles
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
