# IrregularVerbs

Blazor Web App sobre .NET 10 (`InteractiveAuto`) con la parte transversal ya resuelta:

- Cuentas de usuario con ASP.NET Core Identity (usuarios locales, registro, confirmación de email, bloqueo, doble factor
  con app de autenticación y código QR, e inicio de sesión con Microsoft y Google si se configuran).
- Servidor de autorización OAuth2/OpenID Connect con OpenIddict (cookie + JWT bearer).
- Administración de usuarios y roles (`/usuarios`, rol Administrador).
- Idioma español/catalán, contrato de respuestas y errores de la API (`RespuestaApi`) y validación de formularios con DTO compartidos.
- Detección de clientes WebAssembly obsoletos tras un despliegue: aviso de versión nueva y rechazo de las versiones no admitidas (entrada `Version`).
- CQRS con MediatR, EF Core con PostgreSQL (con la extensión pgvector), Docker y tests unitarios, de integración y E2E.
- Agregados de demostración `Cliente` y `Tarea` (`/clientes`, `/tareas`): un CRUD de ejemplo con eventos de dominio entre
  agregados. No forman parte de la plataforma y se eliminan al empezar un proyecto real (ver "Agregados de demostración"
  en `docs/dev-standards/backend.md`).

La documentación para trabajar con el código está en [AGENTS.md](AGENTS.md) (indicaciones generales) y en `docs/`
([backend](docs/dev-standards/backend.md), [frontend](docs/dev-standards/frontend.md) y [tests](docs/dev-standards/tests.md)).

## Requisitos previos

- SDK de .NET 10.
- PostgreSQL con la extensión pgvector accesible (la imagen de Docker usa PostgreSQL 19), o Docker para levantarlo con `docker compose`.
- Docker para los tests de integración y E2E (ver "Tests").
- Certificado HTTPS de desarrollo de confianza: `dotnet dev-certs https --trust` (una vez).
- Solo para el entorno `Production`: certificados `.pfx` de firma y cifrado de OpenIddict en `src/IrregularVerbsWeb/certs`.
  En desarrollo y en Docker se usan los certificados de desarrollo de
  OpenIddict, que se generan solos.

## Arranque rápido

Con `dotnet run`:

1. Definir los User Secrets de `src/IrregularVerbsWeb` (cadena de conexión y cuenta administradora inicial; ver
   "Configuración sensible" en AGENTS.md).
2. `cd src/IrregularVerbsWeb && dotnet run` y abrir `https://localhost:7087`. Al arrancar se aplican las migraciones y se crea
   la cuenta administradora.

Con Docker (aplicación + PostgreSQL):

1. Copiar `.env.example` a `.env` y rellenar los valores.
2. Exportar el certificado HTTPS de desarrollo (ver "Entorno Docker" en AGENTS.md).
3. `docker compose up -d --build --wait` y abrir `https://localhost:7087`.

## Tests

Los tests de integración y E2E **requieren Docker** en ejecución; los unit tests no necesitan nada.

```bash
cp .env.tests.example .env.tests        # una vez; rellenar los valores (está ignorado por git)

dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"   # unit tests

dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests         # integración

docker compose -f docker-compose.tests.yml up -d --build --wait                  # E2E: levantar la app de tests
dotnet test tests/E2E/Tests.IrregularVerbs.E2E
docker compose -f docker-compose.tests.yml down
```

**Entorno.** Las dos suites ejecutan la app en el entorno de ASP.NET `Test`: carga `appsettings.json` +
`src/IrregularVerbsWeb/appsettings.Test.json` y **no** usa los User Secrets, así que la configuración local no les afecta.

**Cómo se cargan los datos.** Los valores de los tests están en `.env.tests` (raíz del repositorio, formato
`CLAVE=valor` de `docker compose`, copia de `.env.tests.example`):
- Los proyectos de test lo leen al empezar (`tests/Shared/FicheroEnvTests.cs`) y cargan cada línea como variable de
  entorno. Una variable ya definida en el entorno (CI, terminal, Visual Studio) tiene prioridad sobre el fichero.
- `docker-compose.tests.yml` se lo pasa a la app de los E2E y a su PostgreSQL: contraseña de `postgres`, cadenas de
  conexión y cuenta administradora inicial. Los E2E inician sesión con esa misma cuenta (o con `E2E_ADMIN_EMAIL`/
  `E2E_ADMIN_PASSWORD` si se definen) contra `E2E_BASE_URL` (por defecto `https://localhost:7087`).

**Bases de datos.** Ninguna suite usa la BD de desarrollo:
- Integración: Testcontainers levanta un PostgreSQL (pgvector) propio y lo descarta al terminar. Sin Docker, se puede
  indicar en `.env.tests` un PostgreSQL existente con `IRREGULARVERBS_TESTS_POSTGRESQL`, donde se crea y se borra una BD
  temporal.
- E2E: el PostgreSQL de `docker-compose.tests.yml`, en memoria (cada `up` tras un `down` empieza vacío; se puede consultar en
  `localhost:15433`).

Requisitos de los E2E: el certificado HTTPS de desarrollo exportado (ver "Entorno Docker" en AGENTS.md), los navegadores de
Playwright instalados y no tener en marcha a la vez el entorno de desarrollo (`docker compose` o `dotnet run`), porque
usan los mismos puertos. Más detalle en [docs/dev-standards/tests.md](docs/dev-standards/tests.md).

## Empezar un proyecto nuevo

1. Renombrar el prefijo `Plantilla` (carpetas, proyectos, namespaces, solución, nombres de BD y de Docker, ClientId de
   OpenIddict) por el del proyecto.
2. Generar un `UserSecretsId` nuevo en `src/IrregularVerbsWeb/IrregularVerbsWeb.csproj` y configurar los User Secrets (ver
   "Configuración sensible" en AGENTS.md).
3. Regenerar los certificados de OpenIddict.
4. La migración inicial de cada contexto (`EstructuraInicial`) ya existe y sigue siendo válida tras renombrar. Solo hay
   que regenerarla si se quiere partir de cero (por ejemplo, tras eliminar los agregados de demostración): borrar las
   migraciones del contexto y crearla de nuevo (ver "Migraciones de la plantilla" en `docs/dev-standards/backend.md`).

## Despliegues

Cada despliegue que cambie la API sube `VersionCliente.Actual` (`src/IrregularVerbsWeb.Client/VersionCliente.cs`) y añade esa
versión a la entrada `Version` de `appsettings.json` (en Docker, `Version__0`, `Version__1`...); la versión anterior se
quita cuando deja de ser compatible. Ver "Versión del cliente" en `docs/dev-standards/api-cliente.md`.
