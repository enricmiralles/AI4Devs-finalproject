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

Irregular Verbs (solución `IrregularVerbs.slnx`): plataforma web para que los alumnos de inglés practiquen y se
autoevalúen en la memorización de los verbos irregulares, sin fines evaluativos académicos. Se ofrece en español y
catalán. No hay autorregistro: el administrador da de alta las cuentas y a los profesores, y los profesores, a sus
alumnos. Los profesores crean sus cursos, les asignan alumnos y publican rondas (normalmente semanales) con un conjunto
de verbos, y ven los intentos y la puntuación máxima de cada alumno en cada ronda. Los alumnos practican libremente con
los verbos de cualquier ronda de sus cursos (activas o pasadas), hacen pruebas en las rondas activas que simulan la
evaluación del aula (se da una forma verbal o la traducción y se completan las demás) y consultan el historial de
rondas. La visión funcional está en
`docs/funcional/prd.md` y la ficha del proyecto, en `readme.md`.

Es un proyecto *brownfield*: parte de una base de código existente sin documentación funcional, que ya trae resuelto lo
transversal (cuentas de usuario, roles, administración de usuarios, idioma, contrato de errores de la API y validación
de formularios). Stack: Blazor Web App sobre .NET 10 (Server + WebAssembly, modo de render `InteractiveAuto`), ASP.NET
Core Identity (autenticación por cookie), OpenIddict (servidor de autorización OAuth2/OIDC, para exponer la API a
sistemas externos, + cliente para logins externos), MediatR (capa de aplicación CQRS), EF Core con PostgreSQL (imagen
con la extensión pgvector) y notificaciones en tiempo real opcionales con SignalR. Además de `Usuario`, el dominio solo
traía los agregados de demostración `Cliente` y `Tarea` (CRUD de ejemplo), ya eliminados; se conservan como referencia en
la rama `Estructura-código-inicial---Carga-brownfield`, que MUST NOT borrarse (ver "Rama de referencia con los agregados de
demostración" en `docs/dev-standards/backend.md`).


## Instrucciones específicas

Además de las indicaciones generales de este archivo, antes de trabajar en una parte del repositorio hay que leer su
fichero de instrucciones:

| Fichero | Ámbito |
|---|---|
| [docs/dev-standards/backend.md](docs/dev-standards/backend.md) | Dominio, aplicación (CQRS, autorización, eventos de dominio), persistencia y EF Core, administración de usuarios y roles, configuración de `appsettings.json`, CORS, Swagger, rama de referencia con los agregados de demostración |
| [docs/dev-standards/autenticacion.md](docs/dev-standards/autenticacion.md) | Autenticación y cuentas de usuario: cookie y JWT bearer, login externo, OpenIddict (clientes, scopes, PKCE, consentimiento), claims de la persona, revocación de sesiones, configuración de las cuentas (sección `Autenticacion`), 2FA, redirecciones de las páginas de cuenta y nombre de usuario |
| [docs/dev-standards/frontend.md](docs/dev-standards/frontend.md) | Cliente Blazor: modos de render, errores y navegación del cliente, modales y pestañas, `PersistentState`/`StreamRendering` |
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

### Configuración sensible (User Secrets)

`appsettings.json` NO contiene ningún valor sensible: las claves sensibles están vacías (`""`), con un comentario que indica
que se cargan de User Secrets o de variables de entorno. Estas claves se definen en **User Secrets** del proyecto
`IrregularVerbsWeb` (`UserSecretsId` en el `.csproj`) o, en Docker, tests y despliegues, como variables de entorno (`:` → `__`):

| Clave | Contenido |
|---|---|
| `ConnectionStrings:DefaultConnection` | Cadena de conexión de `DbContext` (obligatoria) |
| `ConnectionStrings:LogConnection` | Cadena de conexión de `LogDbContext` (opcional: sin ella se usa `DefaultConnection`) |
| `OpenIddict:SigningCertPassword` | Contraseña de `certs/signing.pfx` (solo en `Production`) |
| `OpenIddict:EncryptionCertPassword` | Contraseña de `certs/encryption.pfx` (solo en `Production`) |
| `Autenticacion:UsuarioAdmin` | Email de la cuenta administradora inicial |
| `Autenticacion:PasswordUsuarioAdmin` | Contraseña inicial de esa cuenta |
| `Smtp:Usuario` | Usuario del servidor SMTP (solo con `EmailProvider:Provider = SMTP` y `Smtp:RequiereAutenticacion = true`) |
| `Smtp:Password` | Contraseña de ese usuario (mismas condiciones) |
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

dotnet user-secrets list
```

- **Certificados de OpenIddict.** Solo el entorno `Production` usa los certificados `.pfx` de firma y cifrado y sus
  contraseñas. En cualquier otro entorno (`Development`, Docker, tests de integración, `Staging`...)
  OpenIddict usa sus certificados de desarrollo (`AddDevelopmentSigningCertificate`/`AddDevelopmentEncryptionCertificate`,
  en `ServerLoadSigningCerts` y `ClientLoadSigningCerts` de `Program.cs`): se generan la primera vez y se guardan en el
  almacén X509 del usuario (`CurrentUser/My`; en Linux, `~/.dotnet/corefx/cryptography/x509stores/my`), así que para
  depurar no hace falta ningún `.pfx` ni contraseña. Si ese almacén se pierde, se generan otros y los tokens, códigos y
  refresh tokens emitidos antes dejan de ser válidos (hay que volver a iniciar sesión).
- En `Production`, los certificados `.pfx` (ignorados por git) van en `src/IrregularVerbsWeb/certs`. Cada `.pfx` MUST contener el certificado una sola vez
  (sin `-certfile` con el mismo `.crt` al exportar): .NET en Linux rechaza un `.pfx` con el certificado duplicado
  (`A certificate referenced a private key which was already referenced`), aunque Windows lo admita.
- Los User Secrets solo se cargan en el entorno `Development`. `Program.cs` (`ComprobarConfiguracionObligatoria`) falla al
  arrancar, con un mensaje que lista lo que falta, si no hay `DefaultConnection` o la cuenta administradora y, solo en
  `Production`, si faltan las contraseñas de los certificados o los `.pfx`. Con `EmailProvider:Provider = SMTP`, también
  si faltan `Smtp:Host`, `Smtp:EmailFrom` o, con autenticación, `Smtp:Usuario`/`Smtp:Password`. No hay valores por defecto para la cuenta administradora (`OpenIddctWorker`).
- Un valor sensible nuevo MUST NOT añadirse a `appsettings*.json` ni a `launchSettings.json`: va a User Secrets y a `.env.example`.
- `dotnet ef` (`DbContextFactory`/`LogDbContextFactory`) lee `appsettings.json`, los User Secrets y las variables de entorno
  a través de `ConfiguracionTiempoDiseno`.

Ejecutar la app (al arrancar aplica las migraciones de EF Core automáticamente y hace el seed del scope `api` y los clientes
de OpenIddict, de los roles y de la cuenta administradora inicial, ver `OpenIddctWorker`):
```powershell
cd src/IrregularVerbsWeb
dotnet run
```
Navegar a `https://localhost:7087` (ver `src/IrregularVerbsWeb/Properties/launchSettings.json`).

### Entorno Docker (aplicación + PostgreSQL)

`docker-compose.yml` (raíz) define dos servicios: `db` (imagen `pgvector/pgvector:0.8.7-pg19`, PostgreSQL 19 con la
extensión pgvector, volumen `irregularverbs-postgresql-pgdata`, accesible desde psql o pgAdmin en `localhost:15432`, usuario `postgres`) y `web` (imagen construida con
`src/IrregularVerbsWeb/Dockerfile`, contexto = raíz del repo). La web queda en `https://localhost:7087`, igual que
`Server:BaseURL`. No se modifica `appsettings*.json`. Los valores sensibles salen del fichero `.env` de la raíz
(ignorado por git; se crea copiando `.env.example`): Compose lo usa para interpolar (`POSTGRES_PASSWORD`, sin valor por
defecto) y se lo pasa a la web con `env_file`; el perfil de Visual Studio lo pasa con `--env-file` (por eso el `.env` no
lleva comillas y repite la contraseña de `postgres` en las cadenas de conexión, host `db`). El contenedor se ejecuta en `Development`, así
que OpenIddict usa sus certificados de desarrollo (no se monta ningún `.pfx`); se guardan en el almacén X509 de
`/home/app`, que persiste el volumen `webhome` junto con las claves de DataProtection. La carpeta `certs` no se copia
a la imagen ni al contexto de build (`.dockerignore`).

```powershell
docker compose up -d --build --wait    # levanta db + web (requiere el certificado exportado, ver abajo)
docker compose down                    # conserva la BD; con --volumes la borra
```

- **VS Code**: configuración de depuración `Docker: IrregularVerbs PostgreSQL (web + db)` (`.vscode/launch.json`, F5). Su `preLaunchTask`
  (`docker: iniciar depuración`) ejecuta `docker: levantar` (exporta el certificado y hace `docker compose up -d --build --wait`:
  recompila la imagen con el código actual y recrea `irregularverbs-postgresql-web`) y abre el navegador; después engancha `vsdbg` al proceso
  de la app (PID 1 del contenedor `irregularverbs-postgresql-web`). `docker: parar` hace `docker compose down`. Las tareas están en
  `.vscode/tasks.json`. En este modo no hay hot reload: la imagen lleva la app ya compilada y un cambio exige volver a lanzarla.
- **Hot reload en Docker (VS Code)**: configuración `Docker: IrregularVerbs hot reload (dotnet watch)` (o, sin depurador, la
  tarea `docker: iniciar hot reload`). Combina `docker-compose.yml` con `docker-compose.watch.yml`, que recrea
  `irregularverbs-postgresql-web` con la fase `watch` del Dockerfile (SDK + `dotnet watch`) y monta `src/` en `/src` en solo lectura:
  los cambios de C#, Razor y CSS se aplican al guardar y un cambio no admitido reinicia la app sola. La salida de compilación
  va al volumen `irregularverbs-postgresql-artifacts` (`src/Directory.Build.props` y `src/Directory.Build.targets`, que solo
  actúan con `IRREGULARVERBS_WATCH=true`), así que no toca los `bin`/`obj` del host. El servidor de recarga del navegador de
  `dotnet watch` se publica en `localhost:5098` (dentro, `socat` lo reenvía desde el puerto 5099). La primera vez tarda
  (restore y compilación dentro del contenedor). La salida de `dotnet watch` se ve con la tarea `docker: logs web`. Usa el
  mismo contenedor y los mismos puertos que el modo normal: lanzar uno sustituye al otro.
- **Visual Studio**: perfil `Docker` de `src/IrregularVerbsWeb/Properties/launchSettings.json`. Antes de compilar, el target
  `IniciarEntornoDocker` de `IrregularVerbsWeb.csproj` (solo dentro de Visual Studio, en Debug) exporta el certificado y levanta
  el servicio `db`; la web se ejecuta con el mismo Dockerfile, en la red `irregularverbs-postgresql-net`.
- **Certificado HTTPS**: se exporta el certificado de desarrollo de ASP.NET a `%USERPROFILE%\.aspnet\https\IrregularVerbsWeb.pfx`
  (Windows) o `~/.aspnet/https/IrregularVerbsWeb.pfx` (Linux/macOS), con contraseña `IrregularVerbsDevCert` (solo desarrollo), y se
  monta en `/https`. Requiere `dotnet dev-certs https --trust` una vez. La tarea `docker: certificado HTTPS` lo hace en los
  tres sistemas; a mano, en Linux/macOS:
  ```bash
  mkdir -p ~/.aspnet/https
  dotnet dev-certs https -ep ~/.aspnet/https/IrregularVerbsWeb.pfx -p IrregularVerbsDevCert
  chmod a+r ~/.aspnet/https/IrregularVerbsWeb.pfx   # lo lee el usuario del contenedor
  ```
- **Direcciones del servidor.** Dentro del contenedor `localhost:7087` no existe (es solo el puerto publicado; Kestrel escucha en
  8080/8081), así que las llamadas del servidor a su propia API (`ApiClient` del prerender/SSR/circuito de Server y los metadatos
  OpenID Connect de JWT bearer) fallaban siempre con `Connection refused`. `UrlsServidor` (`IrregularVerbsWeb/Infrastructure`)
  separa tres direcciones: `Server:BaseURL` (pública, la del navegador: Swagger, enlaces de correo, clientes de
  OpenIddict), `Server:Issuer` (emisor de OpenIddict y `iss` de los tokens; por defecto `BaseURL`, se fija con `SetIssuer`
  porque si no OpenIddict lo deduce del host de cada petición) y `Server:InternalURL` (con la que el servidor se llama a
  sí mismo; por defecto `BaseURL`). El compose y el perfil `Docker` de Visual Studio fijan `InternalURL=https://localhost:8081` y
  `InternalAllowUntrustedCertificate=true` (el contenedor no confía en el certificado de desarrollo). Ese valor es `false` en
  `appsettings.json` y `true` solo en `appsettings.Development.json` y `appsettings.Test.json` (entorno de los tests, ver
  `docs/dev-standards/tests.md`): fuera de desarrollo y tests MUST quedarse en `false`.
- **`Server:ClientBaseURL`** es la base de las URI de redirección del cliente `irregularverbs-wasm` del seed, para un cliente
  WebAssembly con tokens desplegado aparte; sin valor (por defecto) es `Server:BaseURL`. El cliente de Swagger usa siempre
  `Server:BaseURL` (ver "Clientes de OpenIddict" en `docs/dev-standards/autenticacion.md`).
- **Detrás de un proxy o túnel**: `Server:BaseURL` y `Server:Issuer` con la URL pública y `Server:ForwardedHeaders = true`
  (por defecto `false`). Un proxy o túnel puede reenviar las peticiones con otro `Host` (p. ej. `localhost:7087`); sin
  `ForwardedHeaders`, OpenIddict anunciaría sus `endpoint` (`authorize`, `token`...) con ese host, inalcanzable desde fuera.
  Activado, `UseForwardedHeaders` (lo primero del `pipeline`) aplica `X-Forwarded-Host/-Proto/-For`, solo si el host
  reenviado es el de `Server:BaseURL` (`AllowedHosts` se compara sin el puerto); no se restringe la IP del proxy porque en
  Docker llega desde la red del contenedor. También da la IP real del cliente a los límites de peticiones por IP (el de
  "Errores y navegación del cliente" en `docs/dev-standards/frontend.md`).
- No pueden estar activos a la vez el entorno de VS Code y el de Visual Studio (mismos puertos y mismo nombre de contenedor).
- **Entorno de los tests E2E.** `docker-compose.tests.yml` levanta otro stack (`irregularverbs-tests`) con la app en el
  entorno `Test` y los valores de `.env.tests` (ver "Entorno `Test` y fichero `.env.tests`" en `docs/dev-standards/tests.md`).
  Publica la web en `https://localhost:7187` (y 5196), no en los puertos del de desarrollo: pueden estar en marcha a la vez.
- **Nombre del stack.** El proyecto de Compose se llama `irregularverbs-postgresql` y todos sus recursos llevan ese prefijo
  (contenedores, imagen, red y volúmenes).
- El Dockerfile compila en `Debug` por defecto (`ARG BUILD_CONFIGURATION`).
- Los ficheros `.cs` MUST estar en UTF-8: en Linux `csc` no usa la página de códigos de Windows.

## Ejecutar tests

Ver "Ejecutar tests" en [docs/dev-standards/tests.md](docs/dev-standards/tests.md).

## Estructura de la solución

```
IrregularVerbs.slnx
src/
  IrregularVerbs.Domain/            Entidades (Usuario, MensajesLog/EstadisticaUso) con sus eventos;
                               Common/ con los bloques de dominio base (Entities: IEntity, IAggregateRoot...; Events: DomainEvent, IHasDomainEvents)
  IrregularVerbs.Application/       Commands/queries de MediatR + handlers (CQRS), pipeline behaviours (Authorization, LogPerformance,
                               Transaction: unit-of-work + acciones post-commit), Configuration/*Settings, Interfaces
  IrregularVerbs.Infrastructure/    EF Core (DbContext + LogDbContext), repositorios, correo (Microsoft Graph), SignalR
  IrregularVerbs.DTO/               DTOs compartidos por servidor y cliente (Usuarios, Auth, MensajeLog, MSGraph, SignalR, Version),
                               envoltorio de la API (Respuestas, Errores) y atributos de validación (ValidationExtensions)
  IrregularVerbs.Idioma/            Localización basada en .resx (Textos, Auth, Errores) — recursos ca + por defecto (es)
  IrregularVerbs.Shared/            Enums/excepciones transversales sin otras dependencias (`Rol`, `Politicas`, TipoAviso,
                               EntidadSincronizada, *Exception)
  IrregularVerbsWeb/                 Host del servidor: Program.cs, componentes Razor de Identity, Controllers, wwwroot
  IrregularVerbsWeb.Client/          Cliente Blazor WebAssembly: Pages, Layout, Services (ApiServiceBase + un servicio por controller)
tests/                        Ver `docs/dev-standards/tests.md`
  UnitTests/Domain/Tests.IrregularVerbs.UnitTests.Domain/             xUnit + NSubstitute, referencia a IrregularVerbs.Domain
  UnitTests/Application/Tests.IrregularVerbs.UnitTests.Application/   xUnit + NSubstitute, referencia a IrregularVerbs.Application (y a Domain, Idioma e Infrastructure)
  IntegrationTests/Tests.IrregularVerbs.IntegrationTests/             xUnit + Testcontainers (PostgreSQL real, con pgvector) + WebApplicationFactory
  E2E/Tests.IrregularVerbs.E2E/                                       xUnit + Playwright (navegador real contra la app en marcha)
docs/                         Instrucciones específicas (dev-standards/: backend.md, autenticacion.md, api-cliente.md, localizacion.md, frontend.md, tests.md) y documentación del producto (documentacion.md, funcional/)
```

## Arquitectura

**Capas (sentido de las dependencias):** `Domain` ← `Application` ← `Infrastructure` ← `IrregularVerbsWeb` (host). `DTO`
y `Shared` no dependen de las anteriores y las referencian tanto el servidor como el cliente. `IrregularVerbsWeb.Client`
(WASM) referencia `IrregularVerbs.DTO` e `IrregularVerbs.Idioma` (los textos): nunca toca Domain/Application/Infrastructure directamente; todo el acceso a
datos desde el cliente pasa por los servicios del cliente, que llaman a los controllers `/api/*` (ver
`docs/dev-standards/api-cliente.md`).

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

- `Domain` MUST NOT depender de `Application`, `Infrastructure`, `DTO`, `Idioma`, `IrregularVerbsWeb` ni del cliente: no
  conoce DTO, textos traducidos ni detalles de persistencia o de presentación.
- `Application` MUST NOT referenciar `Infrastructure`, `IrregularVerbsWeb` ni `IrregularVerbsWeb.Client`: lo que necesita de fuera
  (repositorios, correo, hora, usuario actual...) lo declara como interfaz en `Application` y lo implementa
  `Infrastructure` o el host, registrándolo en DI.
- `Infrastructure` MUST NOT referenciar `IrregularVerbsWeb` ni `IrregularVerbsWeb.Client`, y nada MUST referenciar `Infrastructure`
  salvo el host.
- `IrregularVerbsWeb.Client` (WASM) MUST NOT referenciar `Domain`, `Application` ni `Infrastructure` (ver arriba): solo
  `DTO` e `Idioma`.
- `Shared` e `Idioma` MUST NOT referenciar ningún proyecto específico que no esté en la tabla.
- Si un proyecto necesita algo de una capa exterior, no se añade la referencia: se invierte la dependencia (interfaz en
  la capa interior, implementación en la exterior) o, si es un tipo compartido sin lógica, se mueve a `Shared`/`DTO`.
  Un `<ProjectReference>` que falte en la tabla se justifica y se añade aquí y en `ReferenciasProyectosTests` en el
  mismo cambio. Los paquetes NuGet de infraestructura (EF Core, `Microsoft.Graph`, SignalR...) tampoco se añaden a
  `Domain` ni a `Application`, salvo los que ya traen (`MediatR` en `Domain`, para `DomainEventNotification`, y EF Core en
  `Application`, para las transacciones de `TransactionPipeline`).
- `ReferenciasProyectosTests` (`Tests.IrregularVerbs.UnitTests.Application/Arquitectura`, corre con los unit tests) lee los
  `.csproj` de `src` y falla, indicando proyecto y referencia, si un proyecto referencia a otro que no tiene permitido o
  si hay un proyecto nuevo sin declarar en su tabla. No comprueba los paquetes NuGet.
- La tabla y las reglas solo afectan a los proyectos de `src`. Los proyectos de test pueden referenciar cualquier capa
  (`Tests.IrregularVerbs.UnitTests.Application` referencia también `Infrastructure` para probar sus servicios).

## Notas

- MediatR está en la v14 (doble licencia a partir de un umbral de facturación/tamaño de equipo); se usa directamente el
  patrón `IRequest`/`IRequestHandler`. Los commands y queries pueden declararse con las interfaces marcadoras
  `ICommand`/`ICommand<T>` e `IQuery<T>` (`IrregularVerbs.Application/Interfaces`), que solo heredan de
  `IRequest`/`IRequest<T>` y no cambian el comportamiento de MediatR ni de los `pipeline behaviours`.
- El fichero de solución es `IrregularVerbs.slnx` (nuevo formato de solución basado en XML), no `.sln`.


## Reglas de proceso

- La rama es por unidad de trabajo, no por petición. Antes de tocar código, mira en qué rama estás: si ya es una rama de trabajo —cualquiera que no sea `main`—, sigue en ella en vez de crear otra. Solo desde main crea una nueva: `docs/<slug>` si la unidad de trabajo es solo de documentación (PRD, épicas, historias, ADR, `docs/`) y `feat/<slug>` en el resto de casos (`git checkout -b <prefijo>/<slug>`). Nunca commitear directo en main.
- El commit sí es por petición: al cerrar cada una, usar la skill /commit.
- No des una unidad de trabajo por cerrada sin confirmación. Pregunta antes si la termina y lanza PR.
- Al cerrar la unidad de trabajo, solicita permiso para lanzar un PR y créalo (`gh pr create` con una descripción completa de los cambios). Después lanza el agente `adversarial-reviewer` con el número del PR y publica su resultado como comentario del PR (`gh pr comment <n> --body-file <fichero>`). Si hay hallazgos críticos o altos, indícalo en el chat junto a la URL. La revisión se repite cada vez que se suben commits nuevos a un PR ya abierto: se lanza de nuevo el agente sobre el estado actual del PR y se publica su resultado como un comentario nuevo (sin editar los anteriores).
- No repitas ese resumen en el chat: la sesión se va a perder, el PR no. Responde solo con la URL del PR y los hallazgos críticos.
- Los ADR (`docs/dev-standards/adr-tecnico.md` y `docs/funcional/adr-negocio.md`) solo se escriben con la confirmación del usuario. Cuando una decisión merezca un ADR, el agente propone registrarlo (identificador, título y resumen de la decisión) y espera: registrarlo o no lo decide el usuario. Esto incluye cambiar el **Estado** de un ADR existente. El ADR es breve y MUST NOT contener nada que no se haya tratado con el usuario (opciones, motivos, consecuencias, decisores, fechas): lo que falte se pregunta o se omite, nunca se inventa (ver "Reglas de los ADR" en `docs/documentacion.md`).
- Un hook (`.claude/hooks/registrar-prompt.cs`) registra todos los prompts de cada sesión en `docs/registro-prompts`. Los
  usuarios MUST NOT incluir información confidencial en los prompts (contraseñas, tokens, claves, cadenas de conexión,
  datos personales...). Cada petición lleva el modelo, el effort y el modo de permisos. El modelo y el effort son los
  últimos conocidos en el transcript de la sesión, con su fuente: `/model` (la selección actual), `petición anterior`
  (los de la última petición a la API: un cambio hecho sin `/model` se ve a partir del prompt siguiente) o `sin datos`
  (primer prompt de la sesión o tras `/clear`, en que el modelo y el effort salen `desconocido`).
- Lo mismo se aplica a la documentación: el agente MUST pedir confirmación antes de reescribir `AGENTS.md`, `CLAUDE.md` o cualquier documento de `docs/` (instrucciones de `dev-standards/`, `documentacion.md`, PRD, épicas e historias). Propone el cambio y lo aplica solo si el usuario lo aprueba, salvo que el usuario lo haya pedido de forma explícita.

