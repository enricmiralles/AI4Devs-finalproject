# Tasks

Historia: E01-HU17. Reglas: [autenticacion.md](../../../docs/dev-standards/autenticacion.md),
[backend.md](../../../docs/dev-standards/backend.md), [localizacion.md](../../../docs/dev-standards/localizacion.md),
[tests.md](../../../docs/dev-standards/tests.md). Los cambios en `docs/` se proponen y se aplican con la confirmación del
usuario (AGENTS.md). Las páginas de Identity son estáticas: no hay API ni cambios en el cliente, y no se sube
`VersionCliente.Actual`. Los commands y queries de `Usuario/Auth/Registration` llevan `[SinReglasAcceso("...")]`.

## 1. Configuración y host: sección `ConfirmarEmail` (autenticacion.md, backend.md "Configuración")

- [x] 1.1 Renombrar `Autenticacion:RequiereConfirmarEmail` a `Autenticacion:ConfirmarEmail:RequiereConfirmarEmail` y añadir `MinutosEnlace` (30) en `ConfirmarEmailSettings`, dentro de `AutenticacionSettings` (decisiones 1 y 2). Actualizar todos sus usos: `AutenticacionSettings`, `Program.cs` (lectura y mensajes de configuración), `appsettings.json`, `.env.example`/`.env.tests.example`, `docker-compose*.yml` si la citan, los comentarios de `RegisterUserCommand`, `AdministracionUsuariosDTO` e `IdentityNoOpEmailSender`, los tests de integración (`IrregularVerbsWebFactory`, `ConfiguracionConfirmacionCorreoTests`, `ProveedorCorreoTests`, `DatosCuentasApiTests`, `AltaCuentasApiTests`) y unit (`LoginHandlerTests`, `CrearUsuarioCommandTests`, `EditarUsuarioCommandTests`, `ReenviarConfirmacionCorreoUsuarioCommandTests`, `ListarUsuariosAdministracionQueryHandlerTests`). Comprobación al arrancar de `MinutosEnlace` > 0. Verificación: `grep -rn "Autenticacion:RequiereConfirmarEmail"` sin resultados en `src` ni `tests` (quedan las menciones de `docs/`, de la tarea 4.2, y las de `openspec/changes/archive`); arranque con 0 falla con el mensaje de `ComprobarConfiguracionObligatoria`; suites unit e integración en verde.
- [x] 1.2 Proveedor de token de confirmación con duración propia, extrayendo lo común de `ProveedorTokenRecuperacionPassword`, y `Tokens.EmailConfirmationTokenProvider` en `Program.cs` (decisión 1). Verificación: unit/integración — un token vale antes de la duración y no después (con `factory.Reloj`), y deja de valer al cambiar el sello. *Cubierto en `ConfirmacionCorreoTests` (enlace caducado, usado y reemplazado por otro) y en `Cuentas/*`; el proveedor es el mismo mecanismo que el de recuperación.*

## 2. Aplicación (autenticacion.md)

- [x] 2.1 `EnlaceConfirmacionVigente` (registrar, `EstaVigenteAsync`, borrar) en `Usuario/Auth/Registration` (decisión 2). Verificación: unit tests — vigente, caducado, sello distinto, sin registro. *Probado a través de los handlers (la clase es `internal`): `ConfirmacionCorreoHandlersTests`.*
- [x] 2.2 Registrar la vigencia tras enviar en `CorreoCuenta` (alta y cambio de correo) y en `RegisterUserCommand` (decisión 2). Verificación: los tests existentes de `CrearUsuarioCommandTests`, `EditarUsuarioCommandTests` y de registro siguen en verde; un envío fallido no registra nada.
- [x] 2.3 `ReenviarConfirmacionCorreoCommand` (decisión 3): enlace vigente → no envía; si no, renueva el sello, envía y registra; fallo del sender → resultado de error y log. Resultado con desenlace en lugar de `bool`. Verificación: unit tests en `ReenviarConfirmacionCorreoHandlerTests` — CA3, CA4, CA9, CA10, token no válido, cuenta ya confirmada, el enlace anterior deja de valer. *Hecho en `ConfirmacionCorreoHandlersTests`. Un fallo del envío se devuelve como `FalloEnvio` en el resultado (no como excepción: la página estática no recoge `ValidationException`), así que el sello renovado no se deshace; el enlace anterior ya no vale y la página sigue ofreciendo enviar otro (design, decisión 4).*
- [x] 2.4 `ObtenerCorreoSinConfirmarQuery`: `EnlaceVigente` en `CorreoSinConfirmarDto` (decisión 4). Verificación: unit test de la query.
- [x] 2.5 `ConfirmEmailHandler`: renueva el sello y borra el registro al confirmar (decisión 6); no toca `Activa`. Verificación: unit tests — CA5, CA8 (usado, caducado, sello cambiado, cambio de correo), confirmar una cuenta inactiva la deja inactiva.

## 3. Páginas de cuenta (autenticacion.md "Disponibilidad de las páginas de cuenta", localizacion.md)

- [x] 3.1 `ConfirmEmail.razor`: `GET` muestra el botón y no confirma; `POST` con token antifalsificación confirma (decisión 5); `returnUrl` por `DireccionLocal`. Verificación: integración — CA7 (abrir el enlace no confirma y no se puede entrar), CA5 (con el botón entra), CA8, redirecciones seguras (`RedireccionesSegurasTests` ajustado). *Los tests que abrían el enlace con un `GET` usan el helper `ConfirmarCorreoAsync` (abre y pulsa el botón).*
- [x] 3.2 `CorreoSinConfirmar.razor`: los dos textos y el botón según `EnlaceVigente`, y el mensaje de error del envío (decisión 4). Verificación: integración en `CorreoSinConfirmarTests` — CA1, CA3, CA4, CA9, CA10, contraseña incorrecta sin revelar la situación, instalación que no exige confirmar, cuenta inactiva (RN3). *Hecho en `CorreoSinConfirmarTests` y `ConfirmacionCorreoTests`. CA10 (fallo del envío) se prueba en unit: la página muestra `CorreoSinConfirmarErrorEnvio`, sin test de integración propio. La página muestra además el correo de la cuenta en una línea aparte.*
- [x] 3.3 Idioma: textos nuevos (pendiente de activación con enlace vigente, sin enlace vigente, botón «Enviar el correo de confirmación», botón de confirmar, error del envío) en `Textos.resx`, `Textos.ca.resx` y `Textos.Designer.cs`; se retiran las claves que sustituyen. Verificación: `RecursoTextosTests` en verde.

## 4. Pruebas de conjunto y documentación

- [x] 4.1 Integración (`Cuentas/ConfirmacionCorreoTests`): CA11 (administrador inicial entra sin pasar por la página), idioma del correo (R6: ya lo cubre `Idioma/IdiomaCorreosTests`, que prueba el correo de confirmación), el enlace de una cuenta cambiada de correo deja de valer (ya lo cubre `DatosCuentasApiTests`), `MinutosEnlace` a 0 impide arrancar. Verificación: `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests --filter "FullyQualifiedName~Cuentas"`.
- [x] 4.2 Docs: `autenticacion.md` ("Configuración de la autenticación": sección `ConfirmarEmail` con `RequiereConfirmarEmail` y `MinutosEnlace`; "Cuentas de usuario": enlace de confirmación con duración propia, un solo enlace vigente, botón de confirmar y registro de vigencia), `tests.md` (la clave renombrada, en la factoría) y `adr-tecnico.md` solo si cita la clave en vivo: un ADR aceptado no se modifica, así que su mención de la clave antigua se deja tal cual. Verificación: revisión del diff con el usuario. *Aplicado solo lo que es convención de implementación: la sección `ConfirmarEmail`, `ProveedorTokenConDuracion`, el registro de `EnlaceConfirmacionVigente` tras enviar y que un enlace de correo no actúa con `GET`; en `tests.md`, la clave renombrada.*
- [x] 4.3 Suites completas: `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"` y `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests` en verde.

## Workflow follow-up

- Validación humana: la historia pasa a `Implementada` a mano antes de archivar.
- Al cerrar la unidad de trabajo: `openspec-archive-change`, PR y `adversarial-reviewer` (AGENTS.md → Reglas de proceso).
