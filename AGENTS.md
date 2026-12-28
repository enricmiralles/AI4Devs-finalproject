# AGENTS.md

Este archivo da instrucciones a los agentes IA para trabajar con el código de este repositorio.

## Idioma de la documentación

Toda la documentación de este repositorio (este archivo, `docs/`, comentarios XML, README, mensajes de commit,
descripciones de PR y cualquier documento que genere la IA) se escribe **en español**. Se mantienen en su
idioma original (inglés) los términos técnicos de uso habitual en el sector y los identificadores de código:
`API`, `endpoint`, `token`, `handler`, `pipeline`, `middleware`, `claim`, `scope`, `callback`, `cache`, `mock`,
`fixture`, `seed`, `build`, `commit`, las palabras clave de RFC 2119 (`MUST`, `SHOULD`, `MAY`), nombres de
productos, librerías, comandos y atributos, etc. No se traducen nombres de clases, métodos, ficheros, rutas ni
claves de configuración.

Al añadir o modificar documentación, la IA debe seguir esta misma regla.

## Qué es esto

Irregular Verbs (solución `IrregularVerbs.slnx`): plataforma web, en español y catalán, para que los alumnos de inglés
practiquen y se autoevalúen con los verbos irregulares, sin fines evaluativos académicos. No hay autorregistro: el
administrador da de alta las cuentas y a los profesores, y los profesores, a sus alumnos, a los que asignan a sus cursos
y para los que publican rondas de verbos. La visión funcional está en `docs/funcional/prd.md` y la ficha del proyecto,
en `readme.md`.

Es un proyecto *brownfield*: parte de una base de código que ya trae resuelto lo transversal (cuentas, roles,
administración de usuarios, idioma, contrato de errores de la API y validación de formularios). Stack: Blazor Web App
sobre .NET 10 (Server + WebAssembly, modo de render `InteractiveAuto`), ASP.NET Core Identity (cookie), OpenIddict
(servidor de autorización OAuth2/OIDC para exponer la API a sistemas externos + cliente para logins externos), MediatR
(capa de aplicación CQRS), EF Core con PostgreSQL (imagen con la extensión pgvector) y SignalR opcional. Los agregados de
demostración `Cliente` y `Tarea` ya se eliminaron; se conservan en la rama `Estructura-código-inicial---Carga-brownfield`,
que MUST NOT borrarse (ver "Rama de referencia con los agregados de demostración" en `docs/dev-standards/backend.md`).

## Instrucciones específicas

Además de las indicaciones generales de este archivo, antes de trabajar en una parte del repositorio hay que leer su
fichero de instrucciones:

| Fichero | Ámbito |
|---|---|
| [docs/dev-standards/backend.md](docs/dev-standards/backend.md) | Dominio, aplicación (CQRS, autorización, eventos de dominio), persistencia y EF Core, administración de usuarios y roles, configuración de `appsettings.json`, CORS, Swagger, rama de referencia con los agregados de demostración |
| [docs/dev-standards/autenticacion.md](docs/dev-standards/autenticacion.md) | Autenticación y cuentas de usuario: cookie y JWT bearer, login externo, OpenIddict (clientes, scopes, PKCE, consentimiento), claims de la persona, revocación de sesiones, configuración de las cuentas (sección `Autenticacion`), 2FA, redirecciones de las páginas de cuenta y nombre de usuario |
| [docs/dev-standards/frontend.md](docs/dev-standards/frontend.md) | Cliente Blazor: modos de render, errores y navegación del cliente, estilos (Tailwind CSS en tres capas) y componentes de interfaz, modales y pestañas, `PersistentState`/`StreamRendering` |
| [docs/dev-standards/api-cliente.md](docs/dev-standards/api-cliente.md) | Comunicación entre el cliente y la API: servicios del cliente (`ApiServiceBase`), DTO compartidos como modelo de los formularios, validación con DataAnnotations, envoltorio `RespuestaApi<T>`/`RespuestaApi`, tratamiento de errores (`ValidationException`, `FiltroErroresApi`, códigos HTTP) y versión del cliente |
| [docs/dev-standards/localizacion.md](docs/dev-standards/localizacion.md) | Textos e idioma: recursos `.resx` (`Textos`, `Auth`, `Errores`) en español y catalán, claves con `nameof`, resolución de la cultura (servidor y WebAssembly), idioma de la API (`X-Idioma`) y errores de Identity traducidos |
| [docs/dev-standards/tests.md](docs/dev-standards/tests.md) | Proyectos de test (unit, integración, E2E), categorías, factoría de integración, Playwright y comandos |
| [docs/documentacion.md](docs/documentacion.md) | Documentación funcional y de decisiones: PRD, ADR de negocio y técnicos (solo se añaden entradas), épicas e historias de usuario y sus plantillas |

Un cambio que afecte a varias partes (p. ej. un endpoint nuevo con su página) sigue las instrucciones de cada fichero.
Al documentar algo nuevo, se añade al fichero de su ámbito, no a este.

## Comandos

Build / restore (desde la raíz del repo o desde `src/`):
```powershell
dotnet restore IrregularVerbs.slnx
dotnet build IrregularVerbs.slnx
```

Compilar `IrregularVerbsWeb` requiere **Node.js** (npm): el build genera el CSS con Tailwind (`Estilos/app.css` →
`wwwroot/app.css`, fichero generado e ignorado por git) y la primera vez instala sus dependencias (`npm ci`). Ver "Estilos y
componentes de la interfaz" en `docs/dev-standards/frontend.md`.

### Configuración sensible (User Secrets)

`appsettings.json` NO contiene ningún valor sensible: las claves sensibles están vacías (`""`), con un comentario que indica
que se cargan de User Secrets o de variables de entorno. Estas claves se definen en **User Secrets** del proyecto
`IrregularVerbsWeb` (`UserSecretsId` en el `.csproj`) o, en Docker, tests y despliegues, como variables de entorno (`:` → `__`).
En Docker (`docker compose`, perfil `Docker` de Visual Studio) salen del fichero `.env`, que se crea a partir de `.env.example`:

| Clave | Contenido |
|---|---|
| `ConnectionStrings:DefaultConnection` | Cadena de conexión de `DbContext` (obligatoria) |
| `ConnectionStrings:LogConnection` | Cadena de conexión de `LogDbContext` (opcional: sin ella se usa `DefaultConnection`) |
| `OpenIddict:SigningCertPassword` | Contraseña de `certs/signing.pfx` (solo en `Production`) |
| `OpenIddict:EncryptionCertPassword` | Contraseña de `certs/encryption.pfx` (solo en `Production`) |
| `Autenticacion:UsuarioAdmin` | Email de la cuenta administradora inicial |
| `Autenticacion:PasswordUsuarioAdmin` | Contraseña inicial de esa cuenta |
| `Autenticacion:AlumnosPruebas` | Lista JSON de los alumnos del curso de pruebas (`Email`, `Password`, `Nombre` y, opcional, `Apellidos`); obligatoria. En `.env`, en una línea, sin comillas alrededor y sin `$` en las contraseñas |
| `Smtp:Usuario` | Usuario del servidor SMTP (solo con `EmailProvider:Provider = SMTP` y `Smtp:RequiereAutenticacion = true`) |
| `Smtp:Password` | Contraseña de ese usuario (mismas condiciones) |
| `Smtp:Host` | Servidor SMTP (solo con `EmailProvider:Provider = SMTP`). No es sensible, pero es configuración de secretos: en `.env` (`Smtp__Host`) o, para `dotnet run`, en User Secrets o variable de entorno |
| `Smtp:EmailFrom` | Dirección remitente de los correos (mismas condiciones que `Smtp:Host`; en `.env` como `Smtp__EmailFrom`) |
| `Smtp:NombreFrom` | Nombre visible del remitente (opcional). No es sensible y se queda en `appsettings.json` |
| `Microsoft:Authentication:ClientSecret` | Secreto del login externo con Microsoft (solo si se activa: `Microsoft:Authentication:ClientId`) |
| `Microsoft:MailSender:ClientSecret` | Secreto de la aplicación de Entra ID que envía el correo (solo con `EmailProvider:Provider = Microsoft`) |
| `Google:Authentication:ClientId` | Identificador del login externo con Google (solo si se activa; no está en `appsettings.json`) |
| `Google:Authentication:ClientSecret` | Secreto del login externo con Google (mismas condiciones) |

```powershell
cd src/IrregularVerbsWeb
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=IrregularVerbsWeb;Username=<user>;Password=<password>"
dotnet user-secrets set "ConnectionStrings:LogConnection" "Host=localhost;Port=5432;Database=IrregularVerbsWebLogs;Username=<user>;Password=<password>"

dotnet user-secrets set "Autenticacion:UsuarioAdmin" "<email>"
dotnet user-secrets set "Autenticacion:PasswordUsuarioAdmin" "<password>"
dotnet user-secrets set "Autenticacion:AlumnosPruebas" '[{"Email":"alumno1@example.com","Password":"<password>","Nombre":"Alumno 1"}]'

# Solo con EmailProvider:Provider = SMTP (el proveedor por defecto)
dotnet user-secrets set "Smtp:Host" "<servidor>"
dotnet user-secrets set "Smtp:EmailFrom" "<remitente>"
dotnet user-secrets set "Smtp:Usuario" "<usuario>"
dotnet user-secrets set "Smtp:Password" "<password>"
# Opcional: nombre visible del remitente (por defecto, el de appsettings.json)
dotnet user-secrets set "Smtp:NombreFrom" "<nombre>"

dotnet user-secrets list
```

- **Certificados de OpenIddict.** Solo `Production` usa los `.pfx` de firma y cifrado y sus contraseñas. En cualquier otro
  entorno (`Development`, Docker, tests, `Staging`...) OpenIddict usa sus certificados de desarrollo, que se generan la
  primera vez y se guardan en el almacén X509 del usuario (`ServerLoadSigningCerts` y `ClientLoadSigningCerts` de
  `Program.cs`): no hace falta ningún `.pfx` ni contraseña. Si ese almacén se pierde, los tokens emitidos antes dejan de
  ser válidos.
- En `Production`, los `.pfx` (ignorados por git) van en `src/IrregularVerbsWeb/certs`. Cada `.pfx` MUST contener el
  certificado una sola vez (sin `-certfile` con el mismo `.crt` al exportar): .NET en Linux rechaza un `.pfx` con el
  certificado duplicado, aunque Windows lo admita.
- Los User Secrets solo se cargan en `Development`. `Program.cs` (`ComprobarConfiguracionObligatoria`) falla al arrancar,
  con un mensaje que lista lo que falta, si no hay `DefaultConnection` o la cuenta administradora (sin valores por defecto)
  y, solo en `Production`, si faltan las contraseñas de los certificados o los `.pfx`. Con `EmailProvider:Provider = SMTP`,
  también si faltan `Smtp:Host`, `Smtp:EmailFrom` o, con autenticación, `Smtp:Usuario`/`Smtp:Password`. En todos los entornos falla
  si la lista `Autenticacion:AlumnosPruebas` falta o no es válida.
- Un valor sensible nuevo MUST NOT añadirse a `appsettings*.json` ni a `launchSettings.json`: va a User Secrets y a `.env.example`.

Ejecutar la app (al arrancar aplica las migraciones de EF Core y hace el seed, ver `OpenIddctWorker`):
```powershell
cd src/IrregularVerbsWeb
dotnet run
```
Navegar a `https://localhost:7087` (ver `src/IrregularVerbsWeb/Properties/launchSettings.json`).

### Entorno Docker (aplicación + PostgreSQL)

`docker-compose.yml` (raíz) define dos servicios: `db` (imagen `pgvector/pgvector:0.8.7-pg19`, volumen
`irregularverbs-postgresql-pgdata`, accesible desde psql o pgAdmin en `localhost:15432`, usuario `postgres`) y `web` (imagen
construida con `src/IrregularVerbsWeb/Dockerfile`, contexto = raíz del repo, compilación en `Debug` por defecto). La web
queda en `https://localhost:7087`, igual que `Server:BaseURL`. No se modifica `appsettings*.json`. Los valores sensibles
salen del fichero `.env` de la raíz (ignorado por git; se crea copiando `.env.example`): Compose lo usa para interpolar
(`POSTGRES_PASSWORD`, sin valor por defecto) y se lo pasa a la web con `env_file`; el perfil de Visual Studio lo pasa con
`--env-file` (por eso el `.env` no lleva comillas y repite la contraseña de `postgres` en las cadenas de conexión, host
`db`). El contenedor se ejecuta en `Development`: OpenIddict usa sus certificados de desarrollo (no se monta ningún `.pfx`),
guardados en el almacén X509 de `/home/app`, que persiste el volumen `webhome` junto con las claves de DataProtection. La
carpeta `certs` no se copia a la imagen ni al contexto de build (`.dockerignore`). El proyecto de Compose se llama
`irregularverbs-postgresql` y todos sus recursos llevan ese prefijo.

```powershell
docker compose up -d --build --wait    # levanta db + web (requiere el certificado exportado, ver abajo)
docker compose down                    # conserva la BD; con --volumes la borra
```

- **VS Code**: configuración de depuración `Docker: IrregularVerbs PostgreSQL (web + db)` (F5): recompila la imagen con el
  código actual, recrea `irregularverbs-postgresql-web` y engancha `vsdbg`. Las tareas están en `.vscode/tasks.json`. No
  hay hot reload: un cambio exige volver a lanzarla.
- **Hot reload en Docker (VS Code)**: configuración `Docker: IrregularVerbs hot reload (dotnet watch)` (o la tarea
  `docker: iniciar hot reload`, sin depurador). Combina `docker-compose.yml` con `docker-compose.watch.yml`, que ejecuta la
  app con `dotnet watch` sobre `src/` montado en solo lectura; la recarga del navegador se publica en `localhost:5098`.
  Sustituye al modo normal (mismo contenedor y puertos). El contenedor no compila el CSS de Tailwind: usa el que se genera en
  el equipo al compilar o con `npm run css:watch` desde `src/IrregularVerbsWeb`, que lo regenera al guardar.
- **Visual Studio**: perfil `Docker` de `launchSettings.json`. Antes de compilar (solo en Visual Studio, en Debug), el target
  `IniciarEntornoDocker` de `IrregularVerbsWeb.csproj` exporta el certificado y levanta `db`.
- Los entornos de VS Code y de Visual Studio no pueden estar activos a la vez (mismos puertos y mismo nombre de contenedor).
- **Certificado HTTPS**: se exporta el certificado de desarrollo de ASP.NET a `~/.aspnet/https/IrregularVerbsWeb.pfx`
  (`%USERPROFILE%\.aspnet\https` en Windows), con contraseña `IrregularVerbsDevCert` (solo desarrollo), y se monta en
  `/https`. Requiere `dotnet dev-certs https --trust` una vez. La tarea `docker: certificado HTTPS` lo hace; a mano, en
  Linux/macOS:
  ```bash
  mkdir -p ~/.aspnet/https
  dotnet dev-certs https -ep ~/.aspnet/https/IrregularVerbsWeb.pfx -p IrregularVerbsDevCert
  chmod a+r ~/.aspnet/https/IrregularVerbsWeb.pfx   # lo lee el usuario del contenedor
  ```
- **Direcciones del servidor.** Dentro del contenedor `localhost:7087` no existe (Kestrel escucha en 8080/8081), así que
  `UrlsServidor` (`IrregularVerbsWeb/Infrastructure`) separa tres direcciones: `Server:BaseURL` (pública, la del navegador:
  Swagger, enlaces de correo, clientes de OpenIddict), `Server:Issuer` (emisor de OpenIddict y `iss` de los tokens; por
  defecto `BaseURL`, se fija con `SetIssuer` porque si no OpenIddict lo deduce del host de cada petición) y
  `Server:InternalURL` (con la que el servidor se llama a sí mismo, para el `ApiClient` del prerender/SSR/circuito de
  Server y los metadatos OpenID Connect de JWT bearer; por defecto `BaseURL`). El compose y el perfil `Docker` fijan
  `InternalURL=https://localhost:8081` e `InternalAllowUntrustedCertificate=true` (el contenedor no confía en el
  certificado de desarrollo). Ese valor es `false` en `appsettings.json` y `true` solo en `appsettings.Development.json` y
  `appsettings.Test.json`: fuera de desarrollo y tests MUST quedarse en `false`.
- **`Server:ClientBaseURL`** es la base de las URI de redirección del cliente `irregularverbs-wasm` del seed, para un cliente
  WebAssembly con tokens desplegado aparte; sin valor es `Server:BaseURL`. El cliente de Swagger usa siempre
  `Server:BaseURL` (ver "Clientes de OpenIddict" en `docs/dev-standards/autenticacion.md`).
- **Detrás de un proxy o túnel**: `Server:BaseURL` y `Server:Issuer` con la URL pública y `Server:ForwardedHeaders = true`
  (por defecto `false`); si no, OpenIddict anunciaría sus `endpoint` con el `Host` con que el proxy reenvía la petición.
  `UseForwardedHeaders` (lo primero del `pipeline`) aplica `X-Forwarded-Host/-Proto/-For` solo si el host reenviado es el
  de `Server:BaseURL` (`AllowedHosts` se compara sin el puerto); no se restringe la IP del proxy porque en Docker llega
  desde la red del contenedor. También da la IP real a los límites de peticiones por IP (ver "Errores y navegación del
  cliente" en `docs/dev-standards/frontend.md`).
- **Entorno de los tests E2E.** `docker-compose.tests.yml` levanta otro stack (`irregularverbs-tests`) con la app en el
  entorno `Test` y los valores de `.env.tests` (ver "Entorno `Test` y fichero `.env.tests`" en `docs/dev-standards/tests.md`),
  en `https://localhost:7187` (y 5196): puede estar en marcha a la vez que el de desarrollo.
- Los ficheros `.cs` MUST estar en UTF-8: en Linux `csc` no usa la página de códigos de Windows.

## Ejecutar tests

Ver "Ejecutar tests" en [docs/dev-standards/tests.md](docs/dev-standards/tests.md).

## Estructura de la solución

```
IrregularVerbs.slnx
src/
  IrregularVerbs.Domain/            Entidades propias del dominio de la aplicación, con sus eventos;
                               Common/ con los bloques de dominio base (Entities, Events)
  IrregularVerbs.Application/       Commands/queries de MediatR + handlers (CQRS), pipeline behaviours (Authorization, LogPerformance,
                               Transaction), Configuration/*Settings, Interfaces
  IrregularVerbs.Infrastructure/    EF Core (DbContext + LogDbContext), repositorios, correo (Microsoft Graph, SMTP), SignalR
  IrregularVerbs.DTO/               DTOs compartidos por servidor y cliente, envoltorio de la API (Respuestas, Errores) y
                               atributos de validación (ValidationExtensions)
  IrregularVerbs.Idioma/            Localización basada en .resx (Textos, Auth, Errores) — recursos ca + por defecto (es)
  IrregularVerbs.Shared/            Enums/excepciones transversales sin otras dependencias (`Rol`, `Politicas`, TipoAviso,
                               EntidadSincronizada, *Exception)
  IrregularVerbsWeb/                 Host del servidor: Program.cs, componentes Razor de Identity, Controllers, wwwroot,
                               Estilos (CSS con Tailwind en tres capas)
  IrregularVerbsWeb.Client/          Cliente Blazor WebAssembly: Pages, Layout, Componentes (interfaz reutilizable), Services
                               (ApiServiceBase + un servicio por controller)
tests/                        Ver `docs/dev-standards/tests.md`
  UnitTests/Domain/Tests.IrregularVerbs.UnitTests.Domain/
  UnitTests/Application/Tests.IrregularVerbs.UnitTests.Application/   (referencia también Domain, Idioma e Infrastructure)
  IntegrationTests/Tests.IrregularVerbs.IntegrationTests/             Testcontainers (PostgreSQL con pgvector) + WebApplicationFactory
  E2E/Tests.IrregularVerbs.E2E/                                       Playwright contra la app en marcha
docs/                         Instrucciones específicas (dev-standards/) y documentación del producto (documentacion.md, funcional/)
```

## Arquitectura

**Capas (sentido de las dependencias):** `Domain` ← `Application` ← `Infrastructure` ← `IrregularVerbsWeb` (host). `DTO`
y `Shared` no dependen de las anteriores y las referencian tanto el servidor como el cliente. `IrregularVerbsWeb.Client`
(WASM) referencia solo `IrregularVerbs.DTO` e `IrregularVerbs.Idioma`: todo el acceso a datos pasa por los servicios del
cliente, que llaman a los controllers `/api/*` (ver `docs/dev-standards/api-cliente.md`).

**Referencias entre proyectos (inversión de dependencias).** Las dependencias apuntan siempre hacia el interior (hacia
el dominio): una capa interior MUST NOT referenciar a una exterior, ni directa ni transitivamente, y una
`<ProjectReference>` nueva MUST respetar esta tabla (las referencias actuales son exactamente las permitidas):

| Proyecto | Puede referenciar |
|---|---|
| `IrregularVerbs.Shared`, `IrregularVerbs.Idioma` | nada de la solución |
| `IrregularVerbs.Domain` | `IrregularVerbs.Shared` |
| `IrregularVerbs.DTO` | `IrregularVerbs.Idioma`, `IrregularVerbs.Shared` |
| `IrregularVerbs.Application` | `IrregularVerbs.Domain`, `IrregularVerbs.DTO` |
| `IrregularVerbs.Infrastructure` | `IrregularVerbs.Application` |
| `IrregularVerbsWeb.Client` | `IrregularVerbs.DTO`, `IrregularVerbs.Idioma` |
| `IrregularVerbsWeb` (host) | `IrregularVerbs.Infrastructure`, `IrregularVerbsWeb.Client` |

- Nada MUST referenciar `Infrastructure` salvo el host, y `Domain` no conoce DTO, textos traducidos ni detalles de
  persistencia o presentación. Lo que `Application` necesita de fuera (repositorios, correo, hora, usuario actual...) lo
  declara como interfaz y lo implementa `Infrastructure` o el host, registrándolo en DI.
- Si un proyecto necesita algo de una capa exterior, no se añade la referencia: se invierte la dependencia o, si es un tipo
  compartido sin lógica, se mueve a `Shared`/`DTO`. Un `<ProjectReference>` que falte en la tabla se justifica y se añade
  aquí y en `ReferenciasProyectosTests` en el mismo cambio.
- Los paquetes NuGet de infraestructura (EF Core, `Microsoft.Graph`, SignalR...) tampoco se añaden a `Domain` ni a
  `Application`, salvo los que ya traen (`MediatR` en `Domain`, para `DomainEventNotification`, y EF Core en `Application`,
  para `TransactionPipeline`).
- `ReferenciasProyectosTests` (`Tests.IrregularVerbs.UnitTests.Application/Arquitectura`) falla, indicando proyecto y
  referencia, si un `.csproj` de `src` referencia a otro no permitido o hay un proyecto sin declarar. No comprueba los
  paquetes NuGet.
- La tabla solo afecta a `src`: los proyectos de test pueden referenciar cualquier capa.

## Notas

- MediatR está en la v14 (doble licencia a partir de un umbral de facturación/tamaño de equipo); se usa directamente el
  patrón `IRequest`/`IRequestHandler`.
- El fichero de solución es `IrregularVerbs.slnx` (nuevo formato de solución basado en XML), no `.sln`.

## OpenSpec

El proyecto usa [OpenSpec](https://github.com/Fission-AI/OpenSpec) (versión **2.4.1**, esquema `spec-driven`) para la
fase técnica del trabajo. Sus skills están instaladas **dentro del proyecto** (`.claude/skills/openspec*`, `.agents/skills`;
`skillsScope: project` en `openspec/config.yaml`) y el almacén de especificaciones, cambios y configuración es la carpeta
`openspec/` de la raíz.

**Flujo de trabajo previsto:**
1. **Definición funcional, manual.** El PRD, las épicas, las historias de usuario y sus criterios de aceptación se
   redactan y validan a mano (asistidos por IA si hace falta), según `docs/documentacion.md`, **sin involucrar a
   OpenSpec**. La fuente de verdad funcional sigue siendo `docs/funcional/`.
2. **Descomposición técnica, con OpenSpec.** A partir de una historia de usuario `Validada`, OpenSpec se usa para
   descomponerla en tickets, tareas y criterio técnico: cada cambio (`openspec/changes/<cambio>/`) parte de una historia y
   genera sus artefactos (`proposal`, `design`, `specs` y `tasks`) antes de implementar.
3. **Validación humana, manual.** Implementado el cambio, una persona revisa el resultado y pasa la historia a
   `Implementada` (con su entrada en el historial). Solo entonces se archiva el cambio y se lanza el PR.

**Reglas:**
- OpenSpec MUST NOT usarse para crear ni modificar el PRD, las épicas, las historias de usuario ni sus criterios de
  aceptación. Si al descomponer una historia se detecta un hueco o una contradicción funcional, se corrige en
  `docs/funcional/` y después se actualiza el cambio de OpenSpec.
- Del trabajo con OpenSpec pueden derivarse ADR, funcionales y técnicos. Se tratan como cualquier otro (ver "Reglas de
  proceso"): se proponen y solo se incorporan, a mano, con la aceptación del usuario. Las decisiones del `design` de un
  cambio no sustituyen al ADR ni se registran en él automáticamente.
- Un cambio de OpenSpec MUST referenciar el identificador de la historia de la que parte (p. ej. `E01-HU01`) y no
  duplicar su contenido funcional: lo enlaza.
- `readme.md` define el modelo de datos completo de la herramienta (sección 3, "Modelo de Datos") y los endpoints principales
  de la API (sección 4.2, "Endpoints principales"). Antes de redactar la `proposal` y el `design` de un cambio que afecte a
  datos o a la API hay que leer las dos, y el cambio MUST seguir esas definiciones: entidades, tablas, columnas,
  restricciones, relaciones, convenciones, rutas y métodos. Si el cambio necesita apartarse de ellas o ampliarlas, el
  `design` lo indica con su motivo y se propone al usuario actualizar `readme.md`; no se diverge sin avisar.
- Se usan las skills del proyecto (`openspec-propose`, `openspec-new-change`, `openspec-continue-change`,
  `openspec-ff-change`, `openspec-update-change`, `openspec-apply-change`, `openspec-verify-change`,
  `openspec-archive-change`, `openspec-explore`...); `openspec` es el punto de partida si no está claro cuál usar y por
  ella pasa cualquier edición de `openspec/config.yaml`.
- Los artefactos de OpenSpec se escriben en español (ver "Idioma de la documentación"); los identificadores y las
  palabras clave del formato (p. ej. `Requirement`, `Scenario`, `SHALL`) se mantienen en inglés. OpenSpec decide qué
  tareas hay, no cómo se programa: las reglas de código son las de `docs/dev-standards/`.
- La spec viva de `openspec/specs/` es la que contrasta el agente `adversarial-reviewer` al revisar un PR. Un cambio se
  archiva (`openspec-archive-change`) al cerrar su unidad de trabajo, antes de lanzar el PR.
- El paso de la historia a `Implementada` es manual: lo hace una persona como validación antes de archivar y del PR. El
  agente MUST NOT cambiar ese estado; al archivar, solo comprueba que la historia ya está en `Implementada` (ver
  `operations.archive` en `openspec/config.yaml`) y, si no lo está, no archiva y avisa.

## Reglas de proceso

- La rama es por unidad de trabajo, no por petición. Antes de tocar código, mira en qué rama estás: si ya es una rama de trabajo —cualquiera que no sea `main`—, sigue en ella en vez de crear otra. Solo desde main crea una nueva: `docs/<slug>` si la unidad de trabajo es solo de documentación (PRD, épicas, historias, ADR, `docs/`) y `feat/<slug>` en el resto de casos (`git checkout -b <prefijo>/<slug>`). Nunca commitear directo en main.
- El commit sí es por petición: al cerrar cada una, usar la skill /commit.
- No des una unidad de trabajo por cerrada sin confirmación. Pregunta antes si la termina y lanza PR.
- Al cerrar la unidad de trabajo, solicita permiso para lanzar un PR y créalo (`gh pr create` con una descripción completa de los cambios). Después sugiere lanzar el agente `adversarial-reviewer` y espera la confirmación del usuario: no se lanza por defecto, porque hay cambios que no merecen revisión (p. ej. solo documentación o ajustes menores) y consume tokens. Si el usuario confirma, se lanza con el número del PR y se publica su resultado como comentario del PR (`gh pr comment <n> --body-file <fichero>`); si hay hallazgos críticos o altos, indícalo en el chat junto a la URL. Cuando se suben commits nuevos a un PR ya abierto, se vuelve a sugerir la revisión con la misma confirmación; si se lanza, su resultado se publica como un comentario nuevo (sin editar los anteriores).
- No repitas ese resumen en el chat: la sesión se va a perder, el PR no. Responde solo con la URL del PR, la sugerencia de revisión y, si se hizo, los hallazgos críticos.
- Los ADR (`docs/dev-standards/adr-tecnico.md` y `docs/funcional/adr-negocio.md`) solo se escriben con la confirmación del usuario. Cuando una decisión merezca un ADR, el agente propone registrarlo (identificador, título y resumen de la decisión) y espera: registrarlo o no lo decide el usuario. Esto incluye cambiar el **Estado** de un ADR existente. El ADR es breve y MUST NOT contener nada que no se haya tratado con el usuario (opciones, motivos, consecuencias, decisores, fechas): lo que falte se pregunta o se omite, nunca se inventa (ver "Reglas de los ADR" en `docs/documentacion.md`).
- `docs/dev-standards/` son normas y guías de desarrollo, no un reflejo del estado del proyecto. MUST NOT contener el comportamiento
  de una historia de usuario (eso va en `openspec/specs/` y en `docs/funcional/`), identificadores de historia (`E01-HU01`), valores
  que cambian con cada despliegue (p. ej. la versión del cliente) ni texto de estado («hoy», «pendiente», «todavía»). Un cambio de
  código solo lo toca si cambia una convención transversal.
- Un hook (`.claude/hooks/registrar-prompt.cs`) registra los prompts de cada sesión en `docs/registro-prompts` (con el modelo, el effort y el modo de permisos de cada petición). Los usuarios MUST NOT incluir información confidencial en los prompts (contraseñas, tokens, claves, cadenas de conexión, datos personales...).
- Lo mismo se aplica a la documentación: el agente MUST pedir confirmación antes de reescribir `AGENTS.md`, `CLAUDE.md` o cualquier documento de `docs/` (instrucciones de `dev-standards/`, `documentacion.md`, PRD, épicas e historias). Propone el cambio y lo aplica solo si el usuario lo aprueba, salvo que el usuario lo haya pedido de forma explícita.
