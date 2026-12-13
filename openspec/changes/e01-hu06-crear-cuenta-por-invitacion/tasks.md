# Tasks

Historia: E01-HU06. Reglas: [backend.md](../../../docs/dev-standards/backend.md),
[autenticacion.md](../../../docs/dev-standards/autenticacion.md), [api-cliente.md](../../../docs/dev-standards/api-cliente.md),
[frontend.md](../../../docs/dev-standards/frontend.md), [localizacion.md](../../../docs/dev-standards/localizacion.md),
[tests.md](../../../docs/dev-standards/tests.md). Los cambios en `docs/` se proponen y se aplican con la confirmación del
usuario (AGENTS.md). El `CrearUsuarioCommand` mantiene `[AuthorizeActions(Rol.Administrador)]`.

## 1. Datos y correo de la cuenta nueva (api-cliente.md, backend.md, localizacion.md)

- [ ] 1.1 DTO: `CrearUsuarioRequest` con `Nombre` y `Apellidos` `[Required]` + `MaxLength(200)` y `Email` con `MaxLength(200)`, con recursos de `Errores` por `nameof` (design, decisión 2). Verificación: compila; los mensajes salen en es y ca (claves ya existentes de `Errores` o nuevas en `.resx`, `.ca.resx` y `Errores.Designer.cs`).
- [ ] 1.2 Aplicación: `CrearUsuarioCommand` valida en el servidor nombre y apellidos obligatorios y longitudes (claves `UsuarioNombreObligatorio`, `UsuarioApellidosObligatorios`, `UsuarioDatoDemasiadoLargo` en `Textos.resx`, `Textos.ca.resx` y `Textos.Designer.cs`) y guarda el correo recortado y en minúsculas como `Email` y `UserName` (design, decisiones 2 y 3). Verificación: unit tests nuevos en `Tests.IrregularVerbs.UnitTests.Application/AdministracionUsuarios/Commands/CrearUsuarioCommandTests.cs` — sin nombre, sin apellidos o con 201 caracteres → `ValidationException` con su clave y sin llamar a `CreateAsync`; « Marta@Centro.org » se crea como `marta@centro.org`; correo existente (también inactivo) → `UsuarioEmailEnUso` sin crear ni enviar nada; `RecursoTextosTests` en verde.
- [ ] 1.3 Integración (`Usuarios/AltaCuentasApiTests`, nuevo, o ampliando `UsuariosApiTests`): CA4 (datos vacíos, correo no válido y 201 caracteres → 400 con su clave, sin cuenta), CA10 (« LAURA@centro.org » con laura@centro.org existente → `UsuarioEmailEnUso`; « Marta@Centro.org » → cuenta `marta@centro.org`), RN8 (alias con «+» se crea), CA3/RN1 (correo existente, también inactivo: la cuenta no cambia y `factory.Correo` no recibe nada). Verificación: `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests --filter "FullyQualifiedName~AltaCuentasApiTests"`.

## 2. Alta por invitación (backend.md, autenticacion.md)

- [ ] 2.1 Aplicación e infraestructura: utilidad `EnlaceConfirmacionCorreo` en `Application/Usuario` (token + enlace con `IDireccionPublica`); `CrearUsuarioCommand` deja la cuenta invitada sin confirmar y envía la confirmación si `ExigeConfirmarEmail`, y conserva `EmailConfirmed = true` si no; `CorreoCredenciales` construye el enlace al inicio de sesión con `IDireccionPublica` (design, decisiones 4 y 6). Verificación: unit tests en `CrearUsuarioCommandTests` — con `ExigeConfirmarEmail` la cuenta queda sin confirmar y se llama a `SendConfirmationLinkAsync` con un enlace que empieza por la dirección pública; sin él, confirmada y sin correo de confirmación; la invitación genera la contraseña, marca el cambio obligatorio y no asigna roles.
- [ ] 2.2 Aplicación: error de envío — cada envío en `try`/`catch` que registra la excepción y lanza `ValidationException("UsuarioCorreoNoEnviado")` sin excepción interna (clave en `Textos` es/ca/`Designer.cs`) (design, decisión 5). Verificación: unit test — si `EnviarCuentaCreadaAsync` lanza, el command lanza `UsuarioCorreoNoEnviado`; integración en `AltaCuentasApiTests` (CA9) con un modo de fallo por destinatario en `CorreoDePrueba` (p. ej. `FallarEnviosA(email)`, para no afectar a los demás tests de la colección): 400 con la clave y la cuenta no existe.
- [ ] 2.3 Integración en `AltaCuentasApiTests` y `CredencialesPorCorreoTests`: CA1 (la cuenta aparece en `GET /api/usuarios` sin roles y `factory.Correo` recibe la contraseña, que no viaja en la respuesta), CA2 (entrar con la contraseña temporal lleva a `CambioPasswordObligatorio`), CA8 (con `RequiereConfirmarEmail`, de la factoría: llegan la invitación y la confirmación; entrar con la contraseña temporal lleva a `CorreoSinConfirmar`; tras abrir el enlace de confirmación, a `CambioPasswordObligatorio`), R5 (con la cultura `ca` en la petición, el correo sale en el idioma por defecto), enlaces del correo con `Server:BaseURL` aunque la petición llegue con otra cabecera `Host`. Verificación: el filtro de 1.3 y `CredencialesPorCorreoTests` en verde.

## 3. Forma de alta en el modal (frontend.md, localizacion.md)

- [ ] 3.1 Cliente: en el modal «Nuevo usuario» de `Usuarios.razor`, la casilla pasa a un grupo de opciones «Por invitación» (por defecto) / «Con contraseña permanente»; sin envío de correo no se muestra la invitación (design, decisión 1). Textos nuevos en `Textos` (es, ca, `Designer.cs`). Verificación: `RecursoTextosTests` en verde; test de integración o E2E de CA5 — con `EmailProvider:Provider = None`, `GET /api/usuarios` devuelve `EnvioCorreoDisponible = false` y la página no ofrece la invitación.
- [ ] 3.2 Versión del cliente: subir `VersionCliente.Actual` a la fecha del despliegue y añadirla a `Version` si no lo ha hecho ya otra tarea de esta rama (E01-HU05, tarea 3.4) (api-cliente.md; design, decisión 8). Verificación: la app arranca y `GET /api/version` devuelve la versión nueva.
- [ ] 3.3 Docs: en `docs/dev-standards/backend.md` ("Administración de usuarios y roles"), alta por invitación (datos obligatorios, correo en minúsculas, confirmación del correo, error de envío atómico) y en `autenticacion.md` los enlaces de los correos de alta con `Server:BaseURL`. Verificación: revisión del diff con el usuario.

## 4. Comprobación de conjunto

- [ ] 4.1 Suites completas: `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"` y `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests` en verde (incluidos `UsuariosApiTests`, `CorreoConAcentosTests`, `ConfiguracionConfirmacionCorreoTests`).

## Workflow follow-up

- Confirmar con el usuario el hueco señalado en design (decisión 5): si falla el correo de confirmación de una invitación, la cuenta tampoco se crea. Si lo acepta, se anota en la historia (`docs/funcional/`), no en OpenSpec.
- Archivar este cambio antes que el de E01-HU07, que añade requisitos a la misma capacidad `alta-de-cuentas`.
- Al cerrar la unidad de trabajo: `openspec-archive-change`, PR y `adversarial-reviewer` (AGENTS.md → Reglas de proceso).
