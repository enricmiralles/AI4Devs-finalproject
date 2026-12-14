# Instrucciones de tests

Instrucciones para los proyectos de `tests/`. Las indicaciones generales están en [AGENTS.md](../../AGENTS.md); el
servidor, en [backend.md](backend.md); la autenticación, en [autenticacion.md](autenticacion.md); la comunicación
entre el cliente y la API, en [api-cliente.md](api-cliente.md); los textos y el idioma, en [localizacion.md](localizacion.md),
y el cliente, en [frontend.md](frontend.md).

## Proyectos de test

Cuatro proyectos de test, uno por nivel de la pirámide de tests (los unit tests, uno por capa). Todos usan xUnit v3 (`xunit.v3`, con
`Microsoft.Playwright.Xunit.v3` en E2E; no mezclar con xUnit v2, que está obsoleto), son ejecutables (`<OutputType>Exe</OutputType>`),
apuntan a `net10.0` y se llaman `Tests.IrregularVerbs.<Tipo>[.<Capa>]`. Se ejecutan con VSTest (`xunit.runner.visualstudio`), no
con Microsoft.Testing.Platform: `tests/Directory.Build.props` lo fija (`IsTestingPlatformApplication = false`) porque con el
SDK de .NET 10 `dotnet test` fallaría al mezclarlos y así se mantienen los filtros `--filter "Category..."` y
`coverlet.collector`. En `Tests.IrregularVerbs.IntegrationTests` se desactiva el aviso `xUnit1051` (pasar
`TestContext.Current.CancellationToken` a cada llamada). En xUnit v3, `IAsyncLifetime` devuelve `ValueTask` y hereda de
`IAsyncDisposable`.
Cada uno incluye una plantilla `SmokeTests.cs`: hay que sustituirla o ampliarla con tests reales.
El cliente WASM (`IrregularVerbsWeb.Client`: servicios y páginas) no tiene proyecto de unit tests: el contrato entre la API y el cliente se cubre con los tests de integración HTTP.

| Proyecto | Ubicación | Alcance | Herramientas | Requiere |
|---|---|---|---|---|
| `Tests.IrregularVerbs.UnitTests.Domain` | `tests/UnitTests/Domain` | Entidades, value objects, reglas de dominio | xUnit, NSubstitute | nada |
| `Tests.IrregularVerbs.UnitTests.Application` | `tests/UnitTests/Application` | Handlers de MediatR, validators, pipeline behaviours — con `IRepository`/`ICurrentUser`/`IUnitOfWork`, etc. simulados (mock) | xUnit, NSubstitute | nada |
| `Tests.IrregularVerbs.IntegrationTests` | `tests/IntegrationTests` | La app completa (`IrregularVerbsWeb`) sobre un PostgreSQL real: migraciones, repositorios, handlers, controllers `/api/*` | xUnit, Testcontainers.PostgreSql, `Microsoft.AspNetCore.Mvc.Testing` | Docker en ejecución |
| `Tests.IrregularVerbs.E2E` | `tests/E2E` | Flujos de usuario completos en un navegador real | xUnit, `Microsoft.Playwright.Xunit.v3` | Docker (`docker-compose.tests.yml` en marcha) + navegadores de Playwright instalados |

`NSubstitute` y `Xunit` son global usings en los proyectos de unit tests. Si hace falta probar lógica pura de
`IrregularVerbs.Shared`, se añade un proyecto `Tests.IrregularVerbs.UnitTests.Shared` en `tests/UnitTests/Shared` (ver "Añadir un
nuevo proyecto de test"). Se crea una clase/fichero de test por clase
de producción (p. ej. `IrregularVerbs.Application/AdministracionUsuarios/Commands/Foo.cs` → `Tests.IrregularVerbs.UnitTests.Application/AdministracionUsuarios/Commands/FooTests.cs`),
replicando la estructura de carpetas del código fuente.

**Categorías de test.** Los tests de integración y E2E llevan `[Trait("Category", "Integration")]` /
`[Trait("Category", "E2E")]` (el de E2E, a través de la clase base `E2ETestBase`). Los unit tests no llevan trait. Esto
permite ejecutar solo los tests rápidos y sin dependencias externas:
`dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"`. Un `dotnet test IrregularVerbs.slnx` sin filtro
ejecuta todo y fallará en máquinas sin Docker o sin la app en marcha.

## Entorno `Test` y fichero `.env.tests`

Los tests de integración y los E2E ejecutan la app en el entorno de ASP.NET **`Test`** y toman sus valores del fichero
**`.env.tests`** de la raíz del repositorio.
- **Entorno `Test`.** La app carga `appsettings.json` + `src/IrregularVerbsWeb/appsettings.Test.json` (con la `T` mayúscula:
  en Linux el nombre distingue mayúsculas). No carga los User Secrets (solo se cargan en `Development`), así que la
  configuración local de cada persona no afecta a los tests. Como no es `Production`, OpenIddict usa sus certificados de
  desarrollo. Al no ser `Development`, la Swagger UI es la de fuera de desarrollo (`/swagger-info`) y no hay
  `UseWebAssemblyDebugging` ni `UseMigrationsEndPoint`.
- **`.env.tests`.** Se crea copiando `.env.tests.example` (`.env.tests` está ignorado por git y por el contexto de Docker).
  Formato de `docker compose`: `CLAVE=valor` por línea, sin comillas; las claves de configuración de la app llevan `__` en
  lugar de `:`. Lo leen dos consumidores:
  - Los proyectos de test, con `FicheroEnvTests` (`tests/Shared/FicheroEnvTests.cs`, enlazado desde los dos `.csproj`): busca
    el fichero subiendo desde la carpeta de salida hasta la de `IrregularVerbs.slnx` y carga cada línea como variable de
    entorno del proceso de test. Una variable que ya existe en el entorno (CI, terminal, Visual Studio) tiene prioridad y
    no se sobrescribe. Si el fichero no existe no hace nada. Admite CRLF y LF.
  - `docker-compose.tests.yml`, que se lo pasa con `env_file` a la app de los E2E y a su PostgreSQL.
- Un valor sensible nuevo que necesiten los tests MUST añadirse a `.env.tests.example` (sin el valor real) y MUST NOT
  añadirse a `appsettings.Test.json`.

## Tests de integración

- `IrregularVerbsWebFactory` (`WebApplicationFactory<Program>` + `IAsyncLifetime`) arranca un `PostgreSqlContainer` (imagen
  `pgvector/pgvector:0.8.7-pg19`, la misma que el servicio `db` de `docker-compose.yml`), inyecta su
  connection string como `ConnectionStrings:DefaultConnection` mediante `UseSetting` y levanta la app real. Al
  arrancar, la app aplica las migraciones de EF y hace el seed de datos por sí misma (migraciones: `DatabaseInitializer`; seed: `OpenIddctWorker`), así que
  la BD del contenedor queda lista para usar.
- Sin Docker se puede usar un PostgreSQL ya existente (con la extensión pgvector instalada): definir en `.env.tests` (o
  como variable de entorno) `IRREGULARVERBS_TESTS_POSTGRESQL` con una cadena de conexión sin base de datos concreta (p. ej.
  `Host=localhost;Username=postgres;Password=...`). La factoría crea una base temporal con nombre único
  (`irregularverbsweb_it_<guid>`) y la elimina al terminar (`DROP DATABASE ... WITH (FORCE)`).
- Las claves sensibles de la app (ver "Configuración sensible" en `AGENTS.md`) no se fijan en la factoría, salvo las que dependen del
  test: `ConnectionStrings:*`, `Autenticacion:UsuarioAdmin` y `PasswordUsuarioAdmin` se fijan con `UseSetting`, que tiene
  prioridad sobre las variables de entorno (también las de `.env.tests`, que son para la app de los E2E). La factoría
  arranca la app en el entorno `Test` (`builder.UseEnvironment(IrregularVerbsWebFactory.EntornoTests)`), sin User Secrets.
  Al no ser `Production`, OpenIddict usa sus certificados de desarrollo: no hacen falta los `.pfx` ni sus contraseñas.
- La factoría fuerza `EmailProvider:Provider = None` (no se envían correos reales por Graph),
  `Autenticacion:ConfirmarEmail:RequiereConfirmarEmail = true`, `Autenticacion:UserRegistration = true` (la app lo trae a `false`, pero así se
  prueba el registro) y `UsuarioAdmin` (administrador inicial). Sustituye el emisor de correos
  de cuenta por `factory.Correo` (`CorreoDePrueba`), que los captura: así la configuración es coherente (la app no arranca
  si se exige confirmar el email con el emisor que no envía nada) y los tests obtienen el enlace con
  `factory.Correo.UltimoEnlaceDeConfirmacion(email)` y lo confirman con `cliente.ConfirmarCorreoAsync(enlace)` (abrirlo con `GET` no
  confirma). Los tests crean sus cuentas con `UserManager`, ya confirmadas salvo
  que indiquen lo contrario, e inician sesión por el formulario real con `TestApp.IniciarSesionAsync`. OpenIddict solo
  acepta HTTPS: usar `factory.CrearCliente()` (cliente HTTPS con cookies y sin seguir redirecciones).
- Para probar otra configuración de arranque se usa `factory.WithWebHostBuilder(...)` (otra instancia de la app sobre la
  misma base de datos), como en `Cuentas/ConfiguracionConfirmacionCorreoTests`.
- La factoría sustituye el `TimeProvider` de la app por `factory.Reloj` (`RelojDePrueba`), único para toda la colección:
  arranca en la hora real y no avanza solo. Los tests que dependan del día de hoy lo fijan al empezar
  (`factory.Reloj.SetUtcNow(...)`) y usan fechas relativas a ese día. `RelojDePrueba` admite retroceder en el tiempo, a
  diferencia de `FakeTimeProvider.SetUtcNow`.
- Una única instancia de contenedor/app se comparte entre todos los tests mediante la collection fixture de xUnit
  `IntegrationCollection`: decorar las clases de test con `[Collection(IntegrationCollection.Name)]` y recibir
  `IrregularVerbsWebFactory` en el constructor. Consecuencia: los tests comparten la misma base de datos, por lo que cada test
  debe crear sus propios datos (claves únicas) en lugar de asumir una BD limpia, o restablecer el estado explícitamente.
- Usar `factory.CreateClient()` para tests a nivel HTTP y `factory.Services.CreateScope()` para resolver `IMediator`,
  `DbContext`, etc. en tests a nivel de handler/repositorio.
- `Program` se expone al proyecto de test mediante `public partial class Program { }` al final de
  `src/IrregularVerbsWeb/Program.cs`: no eliminarlo.
- Los tests se ejecutan en el entorno `Test` (ver "Entorno `Test` y fichero `.env.tests`"). Los feature toggles que
  llaman a servicios externos (MS Graph, correo, SignalR) se controlan con
  `appsettings.json`/`appsettings.Test.json`; si un test necesita activarlos o desactivarlos, sobrescribirlos con `builder.UseSetting(...)` en
  `IrregularVerbsWebFactory.ConfigureWebHost`.

## Tests E2E

- Los tests **no** arrancan la app: hay que levantarla antes con Docker, en el entorno `Test` y con una BD vacía:
  ```powershell
  docker compose -f docker-compose.tests.yml up -d --build --wait   # db + web (entorno Test), valores de .env.tests
  dotnet test tests/E2E/Tests.IrregularVerbs.E2E
  docker compose -f docker-compose.tests.yml down                   # la BD está en memoria (tmpfs): se descarta
  ```
  `docker-compose.tests.yml` es un stack aparte del de desarrollo (proyecto `irregularverbs-tests`, contenedores
  `irregularverbs-tests-db`/`-web`, sin volúmenes de datos: la BD vive en `tmpfs`; la web monta en solo lectura el
  certificado HTTPS de desarrollo, `~/.aspnet/https` → `/https`; su PostgreSQL se publica en `localhost:15433`), así que los E2E no tocan
  la BD de desarrollo. Publica la web en otros puertos (`https://localhost:7187` y `5196`, con `Server__BaseURL` a juego) que
  `docker-compose.yml` y `dotnet run` (7087 y 5096), así que pueden estar en marcha a la vez. Tampoco interfiere con los tests
  de integración: `IrregularVerbsWebFactory` arranca su app con `Server:InternalURL = https://localhost:7287` (la dirección con
  la que el servidor se llama a sí mismo desde el prerender, ver "Direcciones del servidor" en `AGENTS.md`), distinta de la
  de la app de los E2E (7187) y de la de desarrollo (7087): si ahí respondiera otra app, la cookie de la sesión no valdría y
  las páginas redirigirían al login. Necesita el certificado HTTPS de desarrollo exportado (ver "Entorno Docker" en
  `AGENTS.md`). Cada `up` después de un `down` parte de una BD nueva con la cuenta administradora del seed.
- La URL base se toma de `E2E_BASE_URL` (entorno o `.env.tests`), con `https://localhost:7187` por defecto (la de `docker-compose.tests.yml`).
  `E2ETestBase` ignora los errores de certificado HTTPS (certificado de desarrollo) y establece `BaseURL`, por lo que
  los tests usan URLs relativas: `await Page.GotoAsync("/")`.
- Las clases de test deben heredar de `E2ETestBase` (que extiende el `PageTest` de Playwright: cada test recibe una
  `Page` nueva y aislada).
- Instalación de los navegadores (una sola vez y tras cada actualización del paquete de Playwright), después de compilar
  el proyecto E2E:
  ```powershell
  dotnet build tests/E2E/Tests.IrregularVerbs.E2E
  pwsh tests/E2E/Tests.IrregularVerbs.E2E/bin/Debug/net10.0/playwright.ps1 install
  ```
  Sin PowerShell (Linux), con el Node que trae el paquete:
  `tests/E2E/Tests.IrregularVerbs.E2E/bin/Debug/net10.0/.playwright/node/linux-x64/node tests/E2E/Tests.IrregularVerbs.E2E/bin/Debug/net10.0/.playwright/package/cli.js install`.
- Ejecución con navegador visible / depuración: `$env:HEADED=1; dotnet test tests/E2E/Tests.IrregularVerbs.E2E` (variable `HEADED` de Playwright).
- Los tests que necesitan sesión (`SelectorIdiomaTests`) entran con la cuenta administradora inicial y, si tienen que
  preparar datos, lo hacen con la API desde la sesión del navegador (`Page.Context.APIRequest`):
  `CuentaAdministradora` toma `E2E_ADMIN_EMAIL`/`E2E_ADMIN_PASSWORD` y, si no están, `Autenticacion__UsuarioAdmin`/
  `Autenticacion__PasswordUsuarioAdmin`, las mismas variables de `.env.tests` con las que la app de
  `docker-compose.tests.yml` crea esa cuenta; sin ninguna de las dos, el test falla indicando la variable. `E2E_ADMIN_*`
  solo hacen falta si los E2E se lanzan contra otra app. Necesitan una BD en la que esa cuenta conserve la contraseña del
  seed (la de `docker-compose.tests.yml` es nueva en cada `up`). El servidor
  resuelve la cultura con la cookie de cultura y `Accept-Language` (el Chromium de Playwright envía inglés, así que sin
  elección sale `es`), pero los selectores siguen sin depender del texto de los recursos: se apoyan en `html[lang]`, en las
  direcciones de los enlaces (`Culture/Set`) o en comparar textos entre idiomas (`SelectorIdiomaTests`).
- Con el router en `InteractiveAuto`, un contexto nuevo se ejecuta en Server (mientras se descarga WebAssembly) hasta la
  siguiente carga completa. Para probar algo que solo ocurre en el navegador (p. ej. una llamada a la API que el test
  intercepta), llamar antes a `PrepararWebAssemblyAsync` (`E2ETestBase`), que recarga hasta que la página se ejecuta en
  WebAssembly; la siguiente `GotoAsync` también lo hará.

## Añadir un nuevo proyecto de test

Ubicarlo en la carpeta `tests/<Tipo>/...` que corresponda, añadirlo a `IrregularVerbs.slnx` en la carpeta de solución
`/tests/<Tipo>/` equivalente, reutilizar las versiones de paquetes indicadas arriba y añadir el trait `Category` si
tiene dependencias externas.

## Ejecutar tests

Comandos:
```powershell
dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"   # solo unit tests (no requiere Docker ni la app en marcha)
dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests                # requiere Docker (o IRREGULARVERBS_TESTS_POSTGRESQL)
docker compose -f docker-compose.tests.yml up -d --build --wait                         # app de los E2E (entorno Test)
dotnet test tests/E2E/Tests.IrregularVerbs.E2E                                          # requiere esa app + navegadores de Playwright
docker compose -f docker-compose.tests.yml down
```
Un solo test: añadir `--filter "FullyQualifiedName~Namespace.ClassName.MethodName"`.
