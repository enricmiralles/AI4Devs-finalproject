## Índice

0. [Ficha del proyecto](#0-ficha-del-proyecto)
1. [Descripción general del producto](#1-descripción-general-del-producto)
2. [Arquitectura del sistema](#2-arquitectura-del-sistema)
3. [Modelo de datos](#3-modelo-de-datos)
4. [Especificación de la API](#4-especificación-de-la-api)
5. [Historias de usuario](#5-historias-de-usuario)
6. [Tickets de trabajo](#6-tickets-de-trabajo)
7. [Pull requests](#7-pull-requests)

---

## 0. Ficha del proyecto

### **0.1. Tu nombre completo:**

Enric Miralles Andreu

### **0.2. Nombre del proyecto:**

Irregular Verbs

### **0.3. Descripción breve del proyecto:**

Plataforma web que permite a los estudiantes de la asignatura de inglés, practicar y autoevaluarse en la memorización de los verbos irregulares.

No pretende ser una herramienta de evaluación con resultados utilizables a nivel académico. Se trata únicamente de un sistema pensado para facilitar el aprendizaje incremental y que el propio alumno pueda evaluar su evolución y grado de asimilación. Inicialmente se contempla solo para alumnos cuya lengua habitual sea el español o el catalán.

#### Proyecto montado sobre una base de código ya existente:

Se parte de un proyecto base que ya incluye la arquitectura inicial, y las funcionalidades de autenticación. 

**Se usa el proyecto base como punto de partida para simular un proyecto brownfield no documentado**, de forma que el código se importa sin documentación funcional,  (sí contiene instrucciones y reglas de implementación).

Este proyecto base del cual se parte se ha ido generando de forma paralela a la realización de las primeras sesiones del curso AI4Devs de LIDR. Se realizó en paralelo como proyecto de pruebas. Su finalidad era servir como  plantilla reutilizable para otros proyectos basados en la misma arquitectura, stack tecnológico.

El proyecto base del cual se parte implementa un sistema de autenticación completo (basado en cookies de sesión). Además reaprovecha la autenticación ya existente como mecanismo para autenticación en un servidor OpenID Connect (implementado mediante OpenIddict). Esto permite que las apis definidas en el proyecto actual puedan ser expuestas y reaprovechadas por sistemas externos que precisen autenticarse con otros sistemas.
Dado que se pensó la plantilla o carga inicial como proyecto reaprovechable para varios proyectos, ofrece opciones de configuración según necesidades del proyecto (como permitir cuentas locales o no, poder integrarse contra proveedores de identidad externos, requerir validación de email o no, posibilidad de usar 2FA...)




### **0.4. URL del proyecto:**

***TBD***


### 0.5. URL o archivo comprimido del repositorio

> [Github - Fork del curso: https://github.com/enricmiralles/AI4Devs-finalproject](https://github.com/enricmiralles/AI4Devs-finalproject)


---

## 1. Descripción general del producto


### **1.1. Objetivo:**

El propósito del proyecto es facilitar a los alumnos el aprendizaje y memorización incremental de verbos irregulares.

Aporta a los alumnos la capacidad de realizar una autoevaluación (no académica), previa a la realización de las pruebas reales en el aula.

Sigue la metodología de aprendizaje incremental: Hay un conjunto de verbos sobre los que se les evaluará. En este conjunto de verbos cada semana se introducen nuevos verbos en el conjunto a memorizar. 

En clase se les evalúa de forma que se les da alguna forma verbal de cada verbo (Infinitivo, Past Simple, Past Participle, o la traducción), y los alumnos deben completar el resto de formas y/o traducción. 

> A los alumnos les aporta una herramienta para facilitar la autoevaluación y conocer su nivel de aprendizaje.

> A los profesores les aporta la posibilidad de ver la dedicación que cada alumno ha dedicado en casa (más allá del resultado de las pruebas que realicen en clase).

Como punto diferencial respecto otras herramientas de aprendizaje en línea, se quiere estudiar los fallos antes de marcar una opción como incorrecta en caso de que la respuesta del alumno no coincida al 100% con la esperada. A tal efecto se prevé la posibilidad de dejar varios resultados posibles como válidos ya configurados. En caso contrario, se plantea el análisis de la distancia de tecleo, la omisión, adición o transposición de caracteres. En última instancia, en caso de error y solo para las traducciones, se plantea el uso de herramientas de IA para determinar si la palabra introducida es un sinónimo de la esperada o bien si está escrita en otro idioma distinto al previsto (confusión de alumnos bilingües, por ejemplo español-catalán).


### **1.2. Características y funcionalidades principales:**

Los usuarios no se registran por su cuenta: el administrador da de alta las cuentas y decide quién es profesor, y los profesores dan de alta a sus alumnos. Ser alumno no es un perfil: es alumno cualquier usuario que tenga un curso asignado.

Los profesores serán responsables de crear y gestionar sus cursos.

En cada curso su profesor podrá:

    - Definir los alumnos que forman parte de ese curso. 

    - Crear rondas semanales (normalmente serán semanales, aunque no tiene por qué ser así). En cada ronda incluirá un conjunto de verbos (podrán ser verbos nuevos, o ya usados en rondas anteriores).

    - Ver el número de intentos y resultado máximo de cada alumno / ronda.

Los alumnos podrán: 

    - Acceder a las rondas de los cursos en los que estén, activas o pasadas, y de los cursos de años anteriores:

        - Practicar de forma libre con los verbos de cualquier ronda (ellos eligen la forma verbal que se les da como ejemplo, y rellenan el resto).

        - Solo en las rondas activas, realizar una autoevaluación o prueba, simulando el sistema de evaluación que repiten en el aula (El sistema escogerá al azar un número máximo de verbos de cada ronda, y para cada verbo una forma verbal que se usará como pregunta o pista. Con esta forma verbal ya dada, los alumnos deberán completar el resto de formas verbales). Al finalizar la ronda obtendrán una puntuación.

    - Acceder al historial de rondas pasadas, y consultar el contenido, número de prácticas, nº de pruebas realizadas y puntuación máxima obtenida.



### **1.3. Diseño y experiencia de usuario:**

Inicialmente únicamente se plantea que cada verbo aparezca como una tarjeta, donde constarán las 3 formas verbales, la traducción y una imagen asociada a cada verbo para facilitar la memorización.

El diseño de referencia es el prototipo de Stitch «Irregular Verbs - Propuesta UI (Tailwind)»: panel del alumno, práctica, prueba y resultados, páginas de cuenta (inicio de sesión, contraseña olvidada, cuenta pendiente de activación) y «Mi cuenta». La aplicación tiene un menú lateral, que en móvil se abre desde la barra superior, y las páginas de cuenta sin sesión son una tarjeta centrada. Los estilos se escriben con Tailwind CSS en tres capas (valores primitivos, uso semántico y componentes), con una sola fuente (Inter) y sin Bootstrap ([ADR-T-0008](docs/dev-standards/adr-tecnico.md#adr-t-0008-tailwind-css-compilado-con-npm-en-lugar-de-bootstrap-con-los-estilos-en-tres-capas)).

### **1.4. Instrucciones de instalación:**

Los comandos se lanzan desde la raíz del repositorio. En Windows, usar PowerShell 7.

#### 1. Requisitos (Linux, Windows y macOS)

- Git, **SDK de .NET 10** y **Docker** con Compose (Docker Desktop en Windows y macOS).
- **Node.js** con npm, para compilar la web fuera de Docker: el build genera el CSS con Tailwind (la imagen de Docker usa Node 22).
- VS Code con la extensión C#, o Visual Studio 2026 (Windows) con la carga de trabajo de ASP.NET.

#### 2. Certificado HTTPS (una vez)

```bash
dotnet dev-certs https --trust
```

Para ejecutar la web en Docker, además hay que exportarlo. Las configuraciones Docker de VS Code y Visual Studio ya lo hacen.

```bash
# Linux / macOS
mkdir -p ~/.aspnet/https
dotnet dev-certs https -ep ~/.aspnet/https/IrregularVerbsWeb.pfx -p IrregularVerbsDevCert
chmod a+r ~/.aspnet/https/IrregularVerbsWeb.pfx
```

```powershell
# Windows
dotnet dev-certs https -ep "$env:USERPROFILE\.aspnet\https\IrregularVerbsWeb.pfx" -p IrregularVerbsDevCert
```

#### 3. Configuración

| Origen | Contenido | Se usa en |
|---|---|---|
| `appsettings.json` y `appsettings.Development.json` | Valores no sensibles; normalmente no se tocan | Siempre |
| `.env` (raíz, ignorado por git) | Valores sensibles; claves con `__` y **sin comillas** | Docker (web y BD) y hot reload local de VS Code |
| User Secrets | Valores sensibles; claves con `:` | `dotnet run` y perfil `https` de Visual Studio |

**`.env`** (necesario también si solo la BD está en Docker):

```bash
cp .env.example .env
```

Hay que rellenar:

- `POSTGRES_PASSWORD`, con la misma contraseña en las dos cadenas de conexión.
- `Autenticacion__UsuarioAdmin` (un email) y `Autenticacion__PasswordUsuarioAdmin`.
- `Autenticacion__AlumnosPruebas`: lista JSON con al menos un alumno de pruebas, con contraseñas propias (el formato está en `.env.example`).
- El correo (ver más abajo).

**User Secrets** (solo para ejecutar con el SDK):

```bash
cd src/IrregularVerbsWeb
dotnet user-secrets set 'ConnectionStrings:DefaultConnection' 'Host=localhost;Port=15432;Database=IrregularVerbsWeb;Username=postgres;Password=<password>'
dotnet user-secrets set 'ConnectionStrings:LogConnection' 'Host=localhost;Port=15432;Database=IrregularVerbsWebLogs;Username=postgres;Password=<password>'
dotnet user-secrets set 'Autenticacion:UsuarioAdmin' '<email>'
dotnet user-secrets set 'Autenticacion:PasswordUsuarioAdmin' '<password>'
dotnet user-secrets set 'Autenticacion:AlumnosPruebas' '[{"Email":"alumno1@example.com","Password":"<password>","Nombre":"Alumno 1"}]'
# Solo con EmailProvider:Provider = SMTP (el proveedor por defecto)
dotnet user-secrets set 'Smtp:Host' '<servidor>'
dotnet user-secrets set 'Smtp:EmailFrom' '<remitente>'
dotnet user-secrets set 'Smtp:Usuario' '<usuario>'
dotnet user-secrets set 'Smtp:Password' '<password>'
# Opcional: nombre visible del remitente (por defecto, el de appsettings.json)
dotnet user-secrets set 'Smtp:NombreFrom' '<nombre>'
```

**Correo (obligatorio elegir una opción).** El proveedor por defecto es SMTP y la aplicación no arranca si le faltan datos:

| Opción | Claves (formato `.env`; en User Secrets, `:` en lugar de `__`) |
|---|---|
| Con SMTP | `Smtp__Host`, `Smtp__EmailFrom`, `Smtp__Usuario`, `Smtp__Password` |
| Sin correo | `EmailProvider__Provider=None` y `Autenticacion__ConfirmarEmail__RequiereConfirmarEmail=false` |

El resto de claves (login externo, Microsoft Graph, certificados de `Production`) está en "Configuración sensible" de `AGENTS.md`.

#### 4. Ejecución

La aplicación queda en **https://localhost:7087**. Al arrancar crea las bases de datos, aplica las migraciones y da de alta la cuenta administradora. Solo puede estar en marcha un modo a la vez, porque comparten puertos.

**Terminal**

```bash
# Todo en Docker
docker compose up -d --build --wait
```

```bash
# Web con el SDK y BD en Docker
docker compose up -d --wait db
cd src/IrregularVerbsWeb
dotnet watch run --launch-profile https   # o `dotnet run`, sin hot reload
```

Para parar los contenedores: `docker compose down` (conserva la BD; con `--volumes` la borra).

**VS Code** (*Run and Debug*, F5)

| Configuración | Web | Hot reload |
|---|---|---|
| `Local: IrregularVerbs hot reload (dotnet watch) + BD Docker` | SDK local, lee `.env` | Sí |
| `Docker: IrregularVerbs hot reload (dotnet watch)` | Contenedor | Sí |
| `Docker: IrregularVerbs PostgreSQL (web + db)` | Contenedor | No |

> La configuración `Local` usa un script `bash`. En Windows, lanzar `dotnet watch` desde la terminal (con User Secrets) o usar la de Docker.

**Visual Studio (Windows).** Abrir `IrregularVerbs.slnx`, con `IrregularVerbsWeb` como proyecto de inicio. Al compilar en Debug se levanta la BD automáticamente.

- Perfil **`https`**: web local, con User Secrets.
- Perfil **`Docker`**: web en contenedor, con `.env`.

#### 5. Comprobación

Entrar con la cuenta administradora. Si la aplicación no arranca, el log indica qué clave de configuración falta.

## 2. Arquitectura del Sistema

### **2.1. Diagrama de arquitectura:**

Diagrama de componentes basado en el modelo C4. Por decisión expresa (ver la nota de 2.2), backend y frontend se agrupan en un único contenedor de despliegue, la aplicación web ASP.NET Core: un solo proceso, con un mismo hostname y una misma configuración. Dentro de él están el frontend Blazor (que se entrega al navegador y se ejecuta allí como WebAssembly), la API, la identidad (páginas de cuenta y servidor OpenID Connect) y el hub de SignalR. El otro contenedor es PostgreSQL, con dos bases de datos. Los sistemas externos son el inicio de sesión con Google, el correo con el que se envían las credenciales y, como último recurso para corregir traducciones, un servicio de IA (previsto).

```mermaid
C4Component
    title Diagrama de componentes - Irregular Verbs

    Person(alumno, "Alumno", "Practica los verbos de las rondas activas, hace pruebas y consulta su historial")
    Person(profesor, "Profesor", "Gestiona sus cursos y alumnos, publica rondas y sigue la actividad")
    Person(admin, "Administrador", "Mantiene el catálogo de verbos y da de alta a los profesores")
    System_Ext(sistemaExterno, "Sistema externo", "Aplicación de terceros que consume la API")

    System_Boundary(plataforma, "Irregular Verbs") {
        Container_Boundary(app, "Aplicación web ASP.NET Core - contenedor único: backend + frontend (decisión expresa)") {
            Component(frontend, "Frontend Blazor", "Blazor, render InteractiveAuto", "Páginas de la plataforma. Prerender y modo Server en el servidor; WebAssembly en el navegador. Accede a los datos solo por la API")
            Component(identidad, "Identidad", "ASP.NET Core Identity, OpenIddict", "Páginas de cuenta (HTML estático), cookie de sesión y servidor OAuth2 / OpenID Connect")
            Component(api, "API REST", "Controllers /api/*, MediatR, EF Core", "Casos de uso (CQRS), reglas de negocio y acceso a datos")
            Component(hub, "Hub SignalR", "ASP.NET Core SignalR", "Avisos en tiempo real a los clientes conectados")
        }
        Container_Boundary(postgres, "PostgreSQL 19 + pgvector - contenedor de base de datos") {
            ComponentDb(db, "Base de datos principal", "PostgreSQL", "Cuentas y roles, aplicaciones y tokens de OpenIddict y datos del dominio")
            ComponentDb(logs, "Base de datos de logs", "PostgreSQL", "Errores, estadísticas de uso y tiempos de las peticiones")
        }
    }

    System_Ext(google, "Google", "Inicio de sesión con la cuenta del centro (OpenID Connect)")
    System_Ext(correo, "Servidor de correo", "SMTP o Microsoft Graph")
    System_Ext(ia, "Servicio de IA", "Comprueba sinónimos y traducciones a otro idioma (previsto)")

    Rel(alumno, frontend, "Practica y hace pruebas", "HTTPS")
    Rel(profesor, frontend, "Gestiona cursos y rondas", "HTTPS")
    Rel(admin, frontend, "Administra catálogo y cuentas", "HTTPS")
    Rel(frontend, identidad, "Inicia y cierra sesión", "HTTPS, cookie")
    Rel(frontend, api, "Llama a la API", "HTTPS, JSON, cookie de sesión")
    Rel(hub, frontend, "Avisa de cambios para invalidar la caché", "SignalR, WebSocket")
    Rel(sistemaExterno, identidad, "Obtiene un token", "OAuth2")
    Rel(sistemaExterno, api, "Llama a la API", "HTTPS, token Bearer")
    Rel(api, hub, "Publica los cambios tras el commit")
    Rel(identidad, db, "Cuentas y tokens", "EF Core, Npgsql")
    Rel(api, db, "Lee y escribe", "EF Core, Npgsql")
    Rel(api, logs, "Escribe", "EF Core, Npgsql")
    Rel(identidad, google, "Autentica a la persona", "OpenID Connect")
    Rel(api, correo, "Envía las credenciales de las cuentas nuevas", "SMTP o HTTPS")
    Rel(api, ia, "Corrige traducciones dudosas", "HTTPS")

    UpdateLayoutConfig($c4ShapeInRow="4", $c4BoundaryInRow="2")
```

### **2.2. Descripción de componentes principales:**

**Stack tecnológico**

- .NET 10 y C# en servidor y cliente. Solución `IrregularVerbs.slnx`.
- Blazor Web App con modo de render `InteractiveAuto`: prerender en el servidor, interactividad en el servidor (circuito SignalR) mientras se descarga WebAssembly y, después, en el navegador.
- Tailwind CSS (v4, compilado con su CLI de npm) para los estilos, organizados en tres capas: primitivos, semánticos y componentes.
- ASP.NET Core Identity (cookie de sesión) y OpenIddict (servidor OAuth2/OpenID Connect y cliente para el login externo).
- MediatR (CQRS) y EF Core con PostgreSQL 19 y la extensión pgvector (Npgsql).
- SignalR para los avisos en tiempo real del servidor a los clientes.
- Recursos `.resx` para los textos, en español y catalán.
- xUnit v3, NSubstitute, Testcontainers y Playwright para los tests. Docker Compose para el entorno local y el de los tests E2E.

**Componentes** (los del diagrama 2.1)

Frontend, identidad, API y hub de SignalR forman un único contenedor de despliegue, la aplicación web `IrregularVerbsWeb`. Las dos bases de datos viven en el contenedor de PostgreSQL.

| Componente | Responsabilidad |
|---|---|
| Frontend Blazor (`IrregularVerbsWeb.Client`) | Páginas de la plataforma (práctica, pruebas, gestión de cursos y rondas). La aplicación web las prerenderiza y las ejecuta en modo Server en la primera visita; después se ejecutan en el navegador como WebAssembly. No accede nunca a la base de datos: usa un servicio por controller de la API. |
| Identidad | Páginas de cuenta (login, recuperación y cambio de contraseña) en HTML estático, cookie de sesión de ASP.NET Core Identity y servidor OAuth2/OpenID Connect de OpenIddict, que emite los tokens para sistemas externos y gestiona el login con Google. |
| API REST (`/api/*`) | Casos de uso de la plataforma como commands y queries de MediatR, con las reglas de negocio, la autorización y el acceso a datos con EF Core. Todas las respuestas usan el mismo envoltorio. |
| Hub SignalR | Avisa a los clientes conectados de los cambios de los datos que guardan en caché, para que la invaliden. |
| Base de datos principal (PostgreSQL) | Cuentas y roles (Identity), aplicaciones y tokens de OpenIddict y datos del dominio. |
| Base de datos de logs (PostgreSQL) | Errores (también los del navegador), estadísticas de navegación y tiempos de las peticiones. Tiene su propia conexión: los logs se conservan aunque la operación de negocio haga rollback. Puede apuntar a la misma base de datos que la principal. |

Al arrancar, la aplicación web aplica las migraciones de las dos bases de datos y crea los datos iniciales (roles, cuenta administradora y clientes OAuth).

**Aspectos transversales**

- **Autenticación:** cookie de Identity para el navegador y token Bearer (OAuth2, flujo `authorization_code` con PKCE o `client_credentials`) para sistemas externos. El login externo con Google vincula la cuenta existente por correo verificado. No hay autorregistro: las cuentas las crea quien tiene permiso.
- **Contrato de la API:** toda respuesta usa el mismo envoltorio con `success`, `data` y un error tipado. El cliente traduce los códigos de error al idioma de la persona y se comprueba la versión del cliente WebAssembly tras cada despliegue.
- **Tiempo real:** el servidor avisa por SignalR a los clientes conectados para que invaliden su caché de datos maestros.
- **Idioma:** español y catalán, elegidos por la persona o tomados del navegador.

*Esta arquitectura (backend y frontend desplegados como un único servicio conjunto, bajo un mismo hostname, configuración y proceso) responde a la necesidad de desplegar aplicaciones de la forma más rápida y fácil posible. Está indicada para proyectos de baja carga o prototipos. En proyectos donde la escalabilidad sea un requisito esta arquitectura no es la indicada: en su lugar se separaría el frontend del backend (separado por responsabilidades o controladores), y el servidor de autenticación OpenID conservaría los componentes de interfaz de autenticación.*


### **2.3. Descripción de alto nivel del proyecto y estructura de ficheros**

El servidor sigue una arquitectura limpia (hexagonal) en capas, con CQRS sobre MediatR. Las dependencias apuntan siempre hacia el dominio: las capas interiores no conocen a las exteriores, y lo que una capa interior necesita de fuera (repositorios, correo, hora, usuario actual) lo declara como interfaz y lo implementa una capa exterior. Un test de arquitectura (`ReferenciasProyectosTests`) falla si un proyecto referencia a otro que no tiene permitido.

```
IrregularVerbs.slnx
src/
  IrregularVerbs.Domain/          Entidades, agregados, reglas de negocio y eventos de dominio
  IrregularVerbs.Application/     Casos de uso: commands y queries de MediatR con sus handlers, pipeline behaviours,
                                  configuración e interfaces que implementa Infrastructure
  IrregularVerbs.Infrastructure/  EF Core (contexto principal y de logs, migraciones, repositorios), correo, SignalR
  IrregularVerbs.DTO/             Contratos compartidos por servidor y cliente: DTO con sus validaciones y envoltorio de la API
  IrregularVerbs.Idioma/          Textos traducidos (.resx en español y catalán)
  IrregularVerbs.Shared/          Tipos comunes sin dependencias: roles, políticas, excepciones
  IrregularVerbsWeb/              Host: Program.cs, controllers /api/*, páginas de cuenta (Identity), OpenIddict, Dockerfile,
                                  Estilos (CSS con Tailwind) y package.json (compilación del CSS)
  IrregularVerbsWeb.Client/       Frontend Blazor: páginas, layout, componentes de interfaz y servicios que llaman a la API
tests/
  UnitTests/                      Unit tests del dominio y de la aplicación (xUnit, NSubstitute)
  IntegrationTests/               La app completa sobre un PostgreSQL real (Testcontainers)
  E2E/                            Flujos de usuario en un navegador real (Playwright)
docs/
  dev-standards/                  Instrucciones de código y ADR técnicos
  funcional/                      PRD, ADR de negocio, épicas e historias de usuario
docker-compose*.yml               Entorno local, hot reload y entorno de los tests E2E
AGENTS.md, CLAUDE.md              Instrucciones para los agentes de IA
```

**Capas del servidor**

| Capa | Proyecto | Contenido | Depende de |
|---|---|---|---|
| Dominio | `IrregularVerbs.Domain` | Entidades y agregados con sus reglas; los cambios entre agregados se coordinan con eventos de dominio | `Shared` |
| Aplicación | `IrregularVerbs.Application` | Un command o query por caso de uso. Cada petición pasa por un pipeline común: registro de tiempos, transacción (con acciones que solo se ejecutan tras el commit) y autorización (cada command o query declara quién puede ejecutarlo) | `Domain`, `DTO` |
| Infraestructura | `IrregularVerbs.Infrastructure` | Persistencia con EF Core sobre PostgreSQL, repositorios, envío de correo (SMTP o Microsoft Graph), SignalR y publicación de los eventos de dominio | `Application` |
| Presentación (host) | `IrregularVerbsWeb` | Arranque y configuración, controllers de la API (solo envían commands y queries a MediatR), Identity y OpenIddict | `Infrastructure`, `IrregularVerbsWeb.Client` |
| Frontend | `IrregularVerbsWeb.Client` | Páginas Blazor y servicios de cliente que llaman a la API; nunca accede al dominio ni a la base de datos | `DTO`, `Idioma` |

`DTO`, `Idioma` y `Shared` no dependen de ninguna capa: los comparten el servidor y el cliente, de modo que los formularios y la API usan las mismas clases y reglas de validación.

### **2.4. Infraestructura y despliegue**

**Infraestructura**

La aplicación se ejecuta en contenedores Docker y solo necesita dos: la aplicación web y PostgreSQL. `docker-compose.yml` define el entorno local con esa estructura:

```mermaid
flowchart LR
    navegador["Navegador"]

    subgraph host["Equipo anfitrión"]
        cert[("Certificado HTTPS de desarrollo<br/>~/.aspnet/https")]
        subgraph red["Red Docker irregularverbs-postgresql-net"]
            web["Contenedor web<br/>ASP.NET Core (.NET 10)<br/>Kestrel 8080 / 8081"]
            db[("Contenedor db<br/>PostgreSQL 19 + pgvector<br/>5432")]
        end
        vweb[("Volumen webhome<br/>claves DataProtection y<br/>certificados de OpenIddict")]
        vdb[("Volumen pgdata<br/>datos de PostgreSQL")]
    end

    navegador -- "https://localhost:7087" --> web
    navegador -. "localhost:15432 (psql, pgAdmin)" .-> db
    web -- "Npgsql" --> db
    cert -. "solo lectura" .-> web
    vweb --- web
    vdb --- db
```

- **Contenedor `web`.** Imagen construida con `src/IrregularVerbsWeb/Dockerfile` sobre `mcr.microsoft.com/dotnet/aspnet:10.0`. Kestrel escucha en 8080 (HTTP) y 8081 (HTTPS), publicados en el anfitrión como 5096 y 7087. Arranca cuando PostgreSQL está sano (`healthcheck`) y, al iniciarse, aplica las migraciones y crea los datos iniciales.
- **Contenedor `db`.** Imagen `pgvector/pgvector:0.8.7-pg19`. Aloja las dos bases de datos (principal y de logs) en el volumen `pgdata`.
- **Volúmenes.** `pgdata` conserva los datos. `webhome` conserva las claves de DataProtection (cookies y tokens cifrados) y los certificados de firma y cifrado de OpenIddict, para que las sesiones sobrevivan a un reinicio del contenedor.
- **Configuración y secretos.** `appsettings.json` no contiene ningún valor sensible. En Docker los secretos (cadenas de conexión, cuenta administradora inicial, credenciales de correo y de los proveedores externos) llegan como variables de entorno desde el fichero `.env`, que no se versiona (`.env.example` es la plantilla). Fuera de Docker, en desarrollo, van en User Secrets.
- **Certificados.** En desarrollo se usan el certificado HTTPS de desarrollo de ASP.NET (montado en solo lectura) y los certificados de desarrollo de OpenIddict. En producción OpenIddict usa sus propios certificados `.pfx` de firma y cifrado, con las contraseñas como secretos.
- **Direcciones.** La aplicación distingue su dirección pública (`Server:BaseURL`), el emisor de los tokens (`Server:Issuer`) y la dirección con la que se llama a sí misma desde dentro del contenedor (`Server:InternalURL`). Detrás de un proxy o túnel se activa `Server:ForwardedHeaders` para que respete el host y el protocolo públicos.
- **Otros entornos Docker.** `docker-compose.watch.yml` sustituye el contenedor `web` por uno con `dotnet watch` (hot reload) que monta el código fuente. `docker-compose.tests.yml` levanta un stack aparte para los tests E2E (puertos 7187, 5196 y 15433, entorno `Test`), con la base de datos en memoria (`tmpfs`), de modo que pueden convivir con el entorno de desarrollo.
- **Limitaciones.** La arquitectura está pensada para una sola instancia: no hay *backplane* de SignalR y las claves de DataProtection se guardan en el disco del contenedor. Escalar a varias instancias exigiría compartir ambas cosas.

**Proceso de despliegue**

***TBD***

### **2.5. Seguridad**

**Autenticación y sesiones**

- **Dos mecanismos de autenticación.** El navegador usa la cookie de ASP.NET Core Identity. Los sistemas externos usan un token Bearer emitido por el servidor OAuth2/OpenID Connect propio (OpenIddict), con los flujos `authorization_code` (con PKCE en los clientes del sistema) y `client_credentials`.
- **Validación estricta del token.** La API solo acepta access tokens (cabecera `typ` = `at+jwt`, RFC 9068) que incluyan el scope `api`. Un ID token del mismo emisor, aunque esté firmado con la misma clave, no autentica:

  ```csharp
  // Program.cs (ConfigurarJwtBearer)
  options.MapInboundClaims = false;
  // Solo access tokens: OpenIddict los emite con la cabecera typ "at+jwt" (RFC 9068), y los ID tokens con "JWT".
  options.TokenValidationParameters.ValidTypes = [OpenIddictConstants.JsonWebTokenTypes.AccessToken];
  ```
- **Revocación de sesiones.** Bloquear una cuenta, cambiar o restablecer la contraseña, o cualquier otra acción que renueve el sello de seguridad, cierra las sesiones de esa cuenta. Los refresh tokens se rechazan al instante y la cookie, en la siguiente revalidación (como mucho, 1 minuto). Los access tokens ya emitidos son válidos hasta que caducan.
- **Protección de las cuentas.** Hay bloqueo temporal tras 5 intentos fallidos (15 minutos, configurable) y cambio de contraseña obligatorio tras un alta con contraseña provisional o tras un restablecimiento. No hay autorregistro: las cuentas las crea quien tiene permiso, y la contraseña provisional la genera el sistema y se envía por correo.
- **Login externo seguro.** Una identidad de Google solo se vincula a una cuenta existente si Google indica que el correo está verificado (`email_verified`). Si no, quien registrara en Google el correo de otra persona podría entrar en su cuenta.
- **Redirecciones solo locales.** Las direcciones de vuelta (`ReturnUrl`) de las páginas de cuenta se resuelven contra la dirección base y se descartan si no son del propio sitio. Esto evita el *open redirect*, también con trucos como `//otro.com` o `/\otro.com`:

  ```csharp
  // Components/Account/DireccionLocal.cs
  bool mismoOrigen = Uri.Compare(raiz, destino, UriComponents.SchemeAndServer,
      UriFormat.SafeUnescaped, StringComparison.OrdinalIgnoreCase) == 0;
  bool dentroDeLaBase = destino.AbsolutePath.StartsWith(raiz.AbsolutePath, StringComparison.OrdinalIgnoreCase);
  return mismoOrigen && dentroDeLaBase ? destino : raiz;
  ```

**Autorización**

- **Cada caso de uso declara quién puede ejecutarlo.** Todo command o query de MediatR lleva una marca: un rol o política (`[AuthorizeActions]`), una sesión de persona (`[RequiereUsuario]`), cualquier sesión (`[RequiereSesion]`) o la exención explícita y con un motivo obligatorio (`[SinReglasAcceso("motivo")]`). Un *pipeline behaviour* la comprueba antes de ejecutar el handler. Un unit test recorre todos los commands y queries por reflexión y falla si alguno no lleva marca, así que olvidarla rompe la batería de tests:

  ```csharp
  [AuthorizeActions(Rol.Administrador)]
  public class CrearUsuarioCommand : IRequest<CrearUsuarioResultadoDTO> { ... }
  ```
- **Mismas políticas en todas partes.** Las políticas se definen una sola vez y se aplican igual en el servidor, en el prerender y en el navegador. En el cliente se ocultan las opciones sin permiso, pero quien decide siempre es el servidor.
- **No se revela la existencia de datos ajenos.** Un recurso que no existe y uno que pertenece a otra persona devuelven el mismo error (`<Entidad>NoEncontrada`). La API responde 401 o 403 sin cuerpo y sin redirigir al login.

**Protección de la API y de las páginas**

- **Errores sin detalle técnico.** Cualquier excepción no controlada se registra en el log y la API devuelve un error genérico con el identificador de la petición (`requestId`), sin trazas ni mensajes internos.
- **Validación en el servidor.** Las reglas de validación se declaran en los DTO compartidos, pero el servidor vuelve a validar siempre, porque la API puede llamarse sin el cliente.
- **Defensas web.** HTTPS obligatorio con HSTS fuera de desarrollo y antiforgery en los formularios. La página de consentimiento OAuth no se puede enmarcar (`X-Frame-Options: DENY`, `frame-ancestors 'none'`) ni guardar en caché.
- **Límite de peticiones.** El endpoint anónimo que registra los errores y la navegación del navegador admite como máximo 60 peticiones por minuto por usuario o IP. Además, guarda las rutas sin la consulta ni el fragmento, que podrían contener datos personales o códigos de un solo uso.
- **Versión del cliente.** El servidor rechaza las llamadas de un cliente WebAssembly de una versión que ya no admite, para que un cliente obsoleto no use una API que ha cambiado.

**Secretos y dependencias**

- **Sin secretos en el repositorio.** `appsettings.json` tiene las claves sensibles vacías. Los valores reales van en User Secrets (desarrollo) o en variables de entorno (Docker, tests y despliegue), y la aplicación no arranca si falta alguno obligatorio. En producción, los certificados de firma y cifrado de OpenIddict son ficheros `.pfx` no versionados.
- **Dependencias vulnerables fijadas.** Los paquetes transitivos con vulnerabilidades conocidas se fijan a una versión corregida, con el identificador del aviso (GHSA) en un comentario del `.csproj`.
- **Datos de menores.** Los alumnos son menores de edad: el PRD exige guardar solo lo necesario y que el profesor vea únicamente los datos de uso y las notas. El registro de prompts de desarrollo no se sube al repositorio, que es público.

### **2.6. Tests**

El proyecto tiene tres niveles de tests. Para cada uno se indica si necesita configuración en `.env.tests` y si hay que arrancar un entorno de Docker.

| Tipo | Proyecto | ¿Necesita `.env.tests`? | ¿Necesita Docker? |
|---|---|---|---|
| Unitarios | `tests/UnitTests/Domain` y `tests/UnitTests/Application` | No | No |
| Integración | `tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests` | Opcional | Sí (salvo que se use un PostgreSQL existente) |
| E2E | `tests/E2E/Tests.IrregularVerbs.E2E` | Sí | Sí: hay que levantar el entorno `docker-compose.tests.yml` antes |

Todos los comandos se lanzan desde la raíz del repositorio y requieren el SDK de .NET 10. El fichero `.env.tests` se crea una sola vez copiando `.env.tests.example` y sustituyendo las contraseñas (ver `docs/dev-standards/tests.md`).

**Tests unitarios.** No necesitan configuración ni Docker.

```bash
dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"
```

Para un solo proyecto: `dotnet test tests/UnitTests/Domain/Tests.IrregularVerbs.UnitTests.Domain` (o el de `Application`).

**Tests de integración.** Levantan solos un PostgreSQL (con pgvector) mediante Testcontainers, así que no hay que arrancar ningún entorno a mano. Solo requieren Docker en ejecución. Como alternativa, sin Docker, se puede indicar un PostgreSQL existente en `.env.tests` con la variable `IRREGULARVERBS_TESTS_POSTGRESQL=Host=localhost;Username=postgres;Password=<password>` (con pgvector instalado; el test crea y borra una base de datos temporal).

```bash
dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests
```

**Tests E2E.** Prueban la aplicación completa en un navegador real (Playwright), así que la aplicación tiene que estar en marcha antes. Requieren:

1. **`.env.tests`** configurado (las cadenas de conexión, la cuenta administradora y `POSTGRES_PASSWORD` se leen de ahí, y `docker-compose.tests.yml` también).
2. **Certificado HTTPS de desarrollo**, exportado una vez a `~/.aspnet/https/IrregularVerbsWeb.pfx` (ver "Entorno Docker" en `AGENTS.md`):
   ```bash
   dotnet dev-certs https --trust
   mkdir -p ~/.aspnet/https
   dotnet dev-certs https -ep ~/.aspnet/https/IrregularVerbsWeb.pfx -p IrregularVerbsDevCert
   chmod a+r ~/.aspnet/https/IrregularVerbsWeb.pfx
   ```
3. **Navegadores de Playwright**, instalados una vez (y tras actualizar el paquete de Playwright):
   ```bash
   dotnet build tests/E2E/Tests.IrregularVerbs.E2E
   pwsh tests/E2E/Tests.IrregularVerbs.E2E/bin/Debug/net10.0/playwright.ps1 install
   ```
   Sin PowerShell (Linux), con el Node que trae el paquete:
   `tests/E2E/Tests.IrregularVerbs.E2E/bin/Debug/net10.0/.playwright/node/linux-x64/node tests/E2E/Tests.IrregularVerbs.E2E/bin/Debug/net10.0/.playwright/package/cli.js install`

Levantar el entorno (aplicación y PostgreSQL, en `https://localhost:7187`, con una base de datos vacía en memoria):

```bash
docker compose -f docker-compose.tests.yml up -d --build --wait
```

Ejecutar los tests:

```bash
dotnet test tests/E2E/Tests.IrregularVerbs.E2E
```

Parar el entorno (se descartan sus datos, porque la base de datos vive en `tmpfs`):

```bash
docker compose -f docker-compose.tests.yml down
```

Este entorno es independiente del de desarrollo (`docker-compose.yml`) y puede estar en marcha a la vez. Más detalle en `docs/dev-standards/tests.md`.

> Describe brevemente algunos de los tests realizados

---

## 3. Modelo de Datos

### **3.1. Diagrama del modelo de datos:**

Modelo completo de la herramienta, incluidas las épicas aplazadas (mantenimiento del catálogo, E12, y gestión de
cursos, E13): en la primera fase las mismas tablas se llenan con la precarga (catálogo fijo y curso de pruebas). La
base de datos es PostgreSQL con dos contextos de EF Core: `DbContext` (seguridad y dominio) y `LogDbContext` (logs).
El diagrama solo muestra el dominio y, de la seguridad, la cuenta (`Usuario`) y su relación con los perfiles
(`UsuarioRol`). El resto de tablas de Identity y OpenIddict (roles, claims, logins externos, tokens, clientes OAuth) y
las de logs (`LogDbContext`) no se representan: se describen en la sección 3.2.

```mermaid
erDiagram
    %% ---------- Cuentas (Identity), detalle mínimo ----------
    Usuario {
        int Id PK
        string UserName UK "correo en minúsculas"
        string Email
        string Nombre "max 200"
        string Apellidos "max 200, nullable"
        timestamp CreationDate "hora local"
        bool Activa "false = cuenta inactiva"
        bool DebeCambiarPassword
        string PasswordHash
        string SecurityStamp
        timestamptz LockoutEnd "bloqueo temporal"
        int AccessFailedCount
        bool EmailConfirmed
    }
    UsuarioRol {
        int UserId PK, FK
        int RoleId PK, FK "AspNetRoles: Administrador, Profesor"
    }

    %% ---------- Catálogo de verbos (E02, E12) ----------
    Verbo {
        int Id PK
        bool Activo "default true"
        string Imagen "nullable, fichero en el servidor web"
        timestamptz FechaModificacion
        string ModificadoPor "UserName, sin FK"
    }
    FormaVerbo {
        int VerboId PK, FK
        smallint Forma PK "Infinitivo, PasadoSimple, Participio"
        string Palabra1 "max 50"
        string Palabra2 "max 50, nullable"
        smallint Combinacion "Una, Ambas, Alternativas"
    }
    TraduccionVerbo {
        int Id PK
        int VerboId FK
        string Texto "max 100; UK lower con VerboId"
        bool EsPrincipal "una por verbo; la que se muestra"
    }

    %% ---------- Cursos (E03, E13) ----------
    Curso {
        int Id PK
        int ProfesorId FK
        string Nombre "max 100"
        string NombreNormalizado "UK con ProfesorId"
        bool Finalizado
        timestamptz FechaCreacion
    }
    CursoAlumno {
        int Id PK
        int CursoId FK "UK con AlumnoId"
        int AlumnoId FK
        timestamptz FechaAlta
        timestamptz FechaBaja "nullable; null = en el curso"
    }

    %% ---------- Rondas (E04) ----------
    Ronda {
        int Id PK
        int CursoId FK
        string Nombre "max 100"
        string NombreNormalizado "UK con CursoId"
        date FechaInicio
        date FechaFin "CHECK >= FechaInicio"
        int MaximoVerbosPrueba "nullable, CHECK >= 1"
        int VersionVerbos "sube al cambiar la lista"
    }
    RondaVerbo {
        int RondaId PK, FK
        int VerboId PK, FK
    }

    %% ---------- Práctica (E06) ----------
    Practica {
        bigint Id PK
        int AlumnoId FK
        int RondaId FK
        int VerboId FK "nullable"
        timestamptz Fecha
    }

    %% ---------- Prueba y corrección (E05, E07, E09) ----------
    Prueba {
        bigint Id PK
        int AlumnoId FK
        int RondaId FK
        int VersionVerbosRonda
        timestamptz FechaInicio
        timestamptz FechaEnvio "nullable; null = en curso"
        decimal PuntosObtenidos "nullable"
        int PuntosPosibles "nullable"
        decimal Nota "nullable, 0-100 sin redondear"
    }
    PruebaVerbo {
        bigint Id PK
        bigint PruebaId FK
        int VerboId FK "UK con PruebaId"
        smallint Orden "UK con PruebaId"
        smallint Pista "Infinitivo, PasadoSimple, Participio, Traduccion"
    }
    RespuestaPrueba {
        bigint Id PK
        bigint PruebaVerboId FK
        smallint Campo "UK con PruebaVerboId; distinto de la pista"
        string Texto "max 200, nullable = en blanco"
        decimal Puntos "0 a 1"
        smallint Resultado "Correcta, ErrorLeve, Parcial, OtraForma..."
        smallint FormaEscrita "nullable; si Resultado = OtraForma"
    }

    %% ---------- Relaciones ----------
    Usuario ||--o{ UsuarioRol : "tiene"

    Verbo ||--|{ FormaVerbo : "tiene 3"
    Verbo ||--|{ TraduccionVerbo : "tiene 1..n"

    Usuario ||--o{ Curso : "es profesor de"
    Curso ||--o{ CursoAlumno : "matricula"
    Usuario ||--o{ CursoAlumno : "es alumno en"

    Curso ||--o{ Ronda : "organiza"
    Ronda ||--o{ RondaVerbo : "incluye"
    Verbo ||--o{ RondaVerbo : "está en"

    Usuario ||--o{ Practica : "practica"
    Ronda ||--o{ Practica : "cuenta"
    Verbo |o--o{ Practica : "practicado"

    Usuario ||--o{ Prueba : "hace"
    Ronda ||--o{ Prueba : "tiene"
    Prueba ||--|{ PruebaVerbo : "contiene"
    Verbo ||--o{ PruebaVerbo : "preguntado en"
    PruebaVerbo ||--o{ RespuestaPrueba : "se responde con"
```

### **3.2. Descripción de entidades principales:**

**Convenciones comunes**
- Nombres de tablas y columnas tal cual, en el esquema `public`. Las claves `int` y `bigint` son identidades generadas
  por la BD.
- Todas las columnas son `NOT NULL` salvo las marcadas como *nullable*.
- Fechas con hora: `timestamptz` en UTC, salvo las heredadas de la base de código (alta de cuentas y logs), que guardan
  la hora local (`timestamp without time zone`). Las fechas de las rondas son días completos (`date`), interpretados en
  la zona horaria de la plataforma.
- `*Normalizado`: el texto recortado, en minúsculas y sin acentos, para las reglas de unicidad que no distinguen
  mayúsculas ni acentos (la collation de la BD sí los distingue).
- Las cuentas no se borran (se desactivan): todas las FK hacia `Usuarios` son `Restrict`.
- Enumeraciones guardadas como `smallint`:
  - `CampoVerbo`: `Infinitivo = 1`, `PasadoSimple = 2`, `Participio = 3`, `Traduccion = 4` (las formas son los tres
    primeros; la pista y la respuesta pueden ser cualquiera de los cuatro).
  - `CombinacionPalabras`: `Una = 1` (una palabra), `Ambas = 2` (dos palabras obligatorias, *was / were*),
    `Alternativas = 3` (vale cualquiera, *learnt / learned*).
  - `ResultadoRespuesta`: `Correcta = 1`, `ErrorLeve = 2` (error leve de escritura), `Parcial = 3` (faltan o sobran
    palabras), `OtraForma = 4`, `Incorrecta = 5`, `SinResponder = 6`, `AceptadaPorIA = 7` (E09).

#### Seguridad (Identity y OpenIddict)

Tablas de ASP.NET Core Identity y OpenIddict que ya trae la base de código. Solo se resumen; el detalle es el de cada
librería.

| Entidad (tabla) | Clave primaria | Claves foráneas | Contenido relevante |
|---|---|---|---|
| `Usuario` (`Usuarios`) | `Id` (`int`) | — | Hereda de `IdentityUser<int>`. `UserName` (= correo, en minúsculas, único), `Email`, `Nombre`, `Apellidos` (*nullable*), `CreationDate`, `Activa` (cuenta inactiva, distinto del bloqueo), `DebeCambiarPassword`, y las columnas de Identity: `PasswordHash`, `SecurityStamp`, `LockoutEnd`/`AccessFailedCount` (bloqueo temporal), `EmailConfirmed`. Es a la vez administrador, profesor y alumno: el alumno no es un rol, sino una cuenta con un curso (`CursoAlumno`). |
| `Rol` (`AspNetRoles`) | `Id` (`int`) | — | `Name` único: `Administrador` y `Profesor` (enum `Rol`). |
| `UsuarioRol` (`AspNetUserRoles`) | (`UserId`, `RoleId`) | `UserId` → `Usuarios.Id`, `RoleId` → `AspNetRoles.Id` | Relación N:M entre cuentas y perfiles. |
| `UsuarioClaim` / `RolClaim` (`AspNetUserClaims` / `AspNetRoleClaims`) | `Id` | `UserId` / `RoleId` | Claims guardados de la cuenta o del rol. |
| `UsuarioLoginExterno` (`AspNetUserLogins`) | (`LoginProvider`, `ProviderKey`) | `UserId` → `Usuarios.Id` | Vinculación con la cuenta de Google (E10). |
| `UsuarioToken` (`AspNetUserTokens`) | (`UserId`, `LoginProvider`, `Name`) | `UserId` → `Usuarios.Id` | Datos auxiliares de la cuenta, p. ej. `EnlaceRecuperacionVigente` y `EnlaceConfirmacionVigente` (fecha del envío y sello). |
| `OpenIddictApplications` | `Id` | — | Clientes OAuth2 (`ClientId` único): `irregularverbs-wasm` e `irregularverbs`. |
| `OpenIddictScopes` | `Id` | — | Scopes (`Name` único): `api`. |
| `OpenIddictAuthorizations` | `Id` | `ApplicationId` → `OpenIddictApplications` | Autorizaciones permanentes (persona + cliente + scopes). `Subject` = id de la cuenta, sin FK. |
| `OpenIddictTokens` | `Id` | `ApplicationId`, `AuthorizationId` | Códigos de autorización y refresh tokens (`ReferenceId` único). `Subject` = id de la cuenta, sin FK. |

#### Catálogo de verbos (E02, E12)

Un único catálogo para toda la plataforma. En la primera fase lo llena la precarga y no cambia desde la plataforma; con
E12 lo mantiene el administrador.

**`Verbo` (`Verbos`)** — un verbo irregular del catálogo (agregado raíz).

| Atributo | Tipo | Restricciones | Descripción |
|---|---|---|---|
| `Id` | `int` | PK | |
| `Activo` | `bool` | default `true` | Un verbo desactivado no se puede añadir a las rondas; las ya empezadas lo conservan (E12-HU06). |
| `Imagen` | `varchar(200)` | *nullable* | Nombre del fichero de la imagen opcional (como máximo una por verbo); `null` si no tiene. Ver «Imágenes de los verbos». |
| `FechaModificacion` | `timestamptz` | | Último cambio (precarga o E12). |
| `ModificadoPor` | `varchar(256)` | *nullable* | `UserName` de quien lo cambió, sin FK (trazabilidad de usuario); `null` en la precarga. |

- Relaciones: 1:3 con `FormaVerbo`, 1:N (al menos una) con `TraduccionVerbo` (las dos en cascada al
  borrar el verbo), y N:M con `Ronda` a través de `RondaVerbo`.
- El infinitivo es único: índice único de expresión sobre `FormasVerbo` (`lower("Palabra1")`) filtrado por
  `Forma = Infinitivo`. La segunda palabra no cuenta (E12-HU03, RN5).
- Solo se borra un verbo que no está en ninguna ronda (FK `Restrict` desde `RondaVerbo`).

**`FormaVerbo` (`FormasVerbo`)** — cada una de las tres formas (entidad dependiente de `Verbo`).

| Atributo | Tipo | Restricciones | Descripción |
|---|---|---|---|
| `VerboId` | `int` | PK, FK → `Verbos.Id` (cascada) | |
| `Forma` | `smallint` | PK, `CampoVerbo` 1-3 | Infinitivo, pasado simple o participio. |
| `Palabra1` | `varchar(50)` | | Primera (o única) palabra, recortada. |
| `Palabra2` | `varchar(50)` | *nullable* | Segunda palabra, si la forma tiene dos. |
| `Combinacion` | `smallint` | `CombinacionPalabras`; `CHECK`: `Una` ⇔ `Palabra2` es `null` | Cómo se combinan las dos palabras: ambas obligatorias o alternativas. |

**`TraduccionVerbo` (`TraduccionesVerbo`)** — traducciones válidas, en castellano o catalán, sin indicar el idioma.

| Atributo | Tipo | Restricciones | Descripción |
|---|---|---|---|
| `Id` | `int` | PK | |
| `VerboId` | `int` | FK → `Verbos.Id` (cascada) | |
| `Texto` | `varchar(100)` | único (`VerboId`, `lower("Texto")`) | Sin traducciones repetidas en el mismo verbo. |
| `EsPrincipal` | `bool` | default `false`; índice único filtrado (`VerboId`) `WHERE "EsPrincipal"` | La traducción principal, que se muestra como respuesta correcta y como pista: una sola por verbo y, por defecto, la primera que se añade. Si ninguna está marcada, se toma la de menor `Id`; si por error hubiera varias, la de menor `Id` de las marcadas. |

**Imágenes de los verbos** — no se guardan en la base de datos.
- Son ficheros que se almacenan en el servidor web (el frontal) y que los clientes descargan con llamadas
  independientes, fuera de las respuestas de la API. La base de datos solo guarda su nombre en `Verbos.Imagen`.
- Las imágenes del catálogo precargado llegan con la propia versión de la plataforma; con E12, las que sube el
  administrador se guardan en la misma ubicación (formatos habituales y tamaño máximo, validados al subirla).
- El nombre del fichero es un identificador al azar, para que la URL de la imagen no revele el verbo.
- Cada cambio de imagen usa un nombre de fichero nuevo, para que el navegador no muestre una copia antigua de su caché, y
  al cambiarla o quitarla se borra el fichero anterior.

#### Cursos (E03, E13)

En la primera fase solo existe el curso de pruebas de la precarga, con la cuenta administradora inicial como profesora y también alumna; los demás alumnos salen de la configuración.

**`Curso` (`Cursos`)**

| Atributo | Tipo | Restricciones | Descripción |
|---|---|---|---|
| `Id` | `int` | PK | |
| `ProfesorId` | `int` | FK → `Usuarios.Id` (`Restrict`) | Profesor del curso; el administrador puede pasarlo a otro (E13-HU12). |
| `Nombre` | `varchar(100)` | | |
| `NombreNormalizado` | `varchar(100)` | único (`ProfesorId`, `NombreNormalizado`) | Un profesor no repite el nombre entre sus cursos. |
| `Finalizado` | `bool` | default `false` | Un curso finalizado no admite pruebas ni cambios en sus rondas y deja libres a sus alumnos; se puede reabrir. |
| `FechaCreacion` | `timestamptz` | | |

- Relaciones: N:1 con `Usuario` (profesor), 1:N con `CursoAlumno` y con `Ronda` (ambas `Restrict`: solo se borra un curso
  que nunca ha tenido alumnos y no tiene rondas).

**`CursoAlumno` (`CursoAlumnos`)** — pertenencia de un alumno a un curso (N:M entre `Curso` y `Usuario`).

| Atributo | Tipo | Restricciones | Descripción |
|---|---|---|---|
| `Id` | `int` | PK | |
| `CursoId` | `int` | FK → `Cursos.Id` (`Restrict`); único (`CursoId`, `AlumnoId`) | Si se vuelve a añadir a un alumno dado de baja, se reactiva la misma fila y recupera lo que tenía. |
| `AlumnoId` | `int` | FK → `Usuarios.Id` (`Restrict`) | |
| `FechaAlta` | `timestamptz` | | |
| `FechaBaja` | `timestamptz` | *nullable* | `null`: el alumno está en el curso. La baja no borra nada. |

- Regla «un solo curso activo por alumno» (`FechaBaja` nula y curso no finalizado): la comprueba el dominio, porque
  depende de `Cursos.Finalizado`; índice sobre `AlumnoId` filtrado por `FechaBaja IS NULL` para consultarla.

#### Rondas (E04)

**`Ronda` (`Rondas`)** — unidad de estudio de un curso.

| Atributo | Tipo | Restricciones | Descripción |
|---|---|---|---|
| `Id` | `int` | PK | |
| `CursoId` | `int` | FK → `Cursos.Id` (`Restrict`) | |
| `Nombre` | `varchar(100)` | | |
| `NombreNormalizado` | `varchar(100)` | único (`CursoId`, `NombreNormalizado`) | No se repite en el curso, sin distinguir mayúsculas ni acentos. |
| `FechaInicio` | `date` | | Activa desde el primer instante de este día... |
| `FechaFin` | `date` | `CHECK (FechaFin >= FechaInicio)` | ...hasta el último de este, ambos incluidos. |
| `MaximoVerbosPrueba` | `int` | *nullable*, `CHECK (> 0)` | Sin valor, entran todos los verbos en la prueba. |
| `VersionVerbos` | `int` | default `1` | Sube cada vez que cambia la lista de verbos; una prueba en curso con otra versión no se puede enviar. |

- Relaciones: N:1 con `Curso`; N:M con `Verbo` (`RondaVerbo`); 1:N con `Practica` y `Prueba` (`Restrict`: al borrar
  una ronda, la aplicación borra antes sus prácticas y pruebas).
- Datos calculados, no guardados: si está activa, pasada o sin empezar (fechas frente a hoy), si está sin verbos (ninguna
  fila en `RondaVerbo`) y qué verbos son nuevos (los que no estaban en ninguna ronda anterior del curso, por
  `FechaInicio`).

**`RondaVerbo` (`RondaVerbos`)** — verbos de una ronda (lista completa, no acumulativa).

| Atributo | Tipo | Restricciones | Descripción |
|---|---|---|---|
| `RondaId` | `int` | PK, FK → `Rondas.Id` (cascada) | |
| `VerboId` | `int` | PK, FK → `Verbos.Id` (`Restrict`) | Impide borrar un verbo que está en alguna ronda. |

#### Práctica (E06)

**`Practica` (`Practicas`)** — cada verbo corregido en la práctica con al menos una forma respondida. No se guardan las
respuestas ni el resultado (los alumnos son menores).

| Atributo | Tipo | Restricciones | Descripción |
|---|---|---|---|
| `Id` | `bigint` | PK | |
| `AlumnoId` | `int` | FK → `Usuarios.Id` (`Restrict`) | |
| `RondaId` | `int` | FK → `Rondas.Id` (`Restrict`) | La práctica solo cuenta en su ronda. |
| `VerboId` | `int` | FK → `Verbos.Id` (`SetNull`), *nullable* | Verbo practicado. Se conserva aunque el verbo salga de la ronda; si el verbo se borra del catálogo, la práctica sigue contando sin él. |
| `Fecha` | `timestamptz` | | |

- Índice (`RondaId`, `AlumnoId`, `Fecha DESC`): recuento de prácticas y punto de continuación (el verbo de la última
  práctica del alumno en la ronda; E06-HU04). No hace falta otra tabla para recordarlo.

#### Prueba y corrección (E05, E07, E09)

**`Prueba` (`Pruebas`)** — una prueba de un alumno en una ronda.

| Atributo | Tipo | Restricciones | Descripción |
|---|---|---|---|
| `Id` | `bigint` | PK | |
| `AlumnoId` | `int` | FK → `Usuarios.Id` (`Restrict`) | |
| `RondaId` | `int` | FK → `Rondas.Id` (`Restrict`) | |
| `VersionVerbosRonda` | `int` | | `Rondas.VersionVerbos` al empezarla. |
| `FechaInicio` | `timestamptz` | | |
| `FechaEnvio` | `timestamptz` | *nullable* | `null`: en curso. Índice único sobre `AlumnoId` filtrado por `FechaEnvio IS NULL`: empezar otra descarta (borra) la anterior. |
| `PuntosObtenidos` | `numeric(8,4)` | *nullable* (solo enviada) | Suma de `RespuestasPrueba.Puntos`. |
| `PuntosPosibles` | `int` | *nullable* (solo enviada) | Formas que había que completar (un punto cada una). |
| `Nota` | `numeric(9,6)` | *nullable*, 0-100 | Nota exacta sin redondear; se redondea solo al mostrarla. Base de la nota máxima (E08). |

- Una prueba en curso guarda solo los verbos y las pistas (`PruebaVerbo`), no las respuestas: estas se envían todas al
  enviar la prueba. Una prueba descartada (abandonada, o enviada con la ronda inactiva o con otra `VersionVerbos`) se
  borra y no deja rastro.
- Cambiar los verbos de una ronda borra explícitamente todas sus pruebas (y, en cascada, sus `PruebaVerbo` y
  `RespuestaPrueba`) y sube `Rondas.VersionVerbos`.
- Índice (`RondaId`, `AlumnoId`) para el seguimiento: número de pruebas enviadas y nota máxima.

**`PruebaVerbo` (`PruebaVerbos`)** — verbos que entran en la prueba, con su pista y su orden aleatorio.

| Atributo | Tipo | Restricciones | Descripción |
|---|---|---|---|
| `Id` | `bigint` | PK | |
| `PruebaId` | `bigint` | FK → `Pruebas.Id` (cascada) | |
| `VerboId` | `int` | FK → `Verbos.Id` (`Restrict`); único (`PruebaId`, `VerboId`) | |
| `Orden` | `smallint` | único (`PruebaId`, `Orden`) | Orden aleatorio de presentación. |
| `Pista` | `smallint` | `CampoVerbo` 1-4 | Forma que se da, elegida al azar. |

**`RespuestaPrueba` (`RespuestasPrueba`)** — respuesta del alumno a cada campo que había que completar y su corrección.

| Atributo | Tipo | Restricciones | Descripción |
|---|---|---|---|
| `Id` | `bigint` | PK | |
| `PruebaVerboId` | `bigint` | FK → `PruebaVerbos.Id` (cascada) | |
| `Campo` | `smallint` | `CampoVerbo` 1-4, distinto de la pista; único (`PruebaVerboId`, `Campo`) | Forma o traducción respondida. |
| `Texto` | `varchar(200)` | *nullable* | Lo que escribió el alumno; `null` si lo dejó en blanco. |
| `Puntos` | `numeric(5,4)` | `CHECK (0 <= Puntos <= 1)` | Puntuación del campo (mitad por error leve, proporción por palabras que faltan o sobran). |
| `Resultado` | `smallint` | `ResultadoRespuesta` | Tipo de resultado que se muestra al alumno. |
| `FormaEscrita` | `smallint` | *nullable*, `CampoVerbo` | Qué otra forma del verbo escribió, si `Resultado = OtraForma`. |

- Se guardan las respuestas para volver a corregir las pruebas cuando el administrador modifica las formas o las
  traducciones de un verbo (E12-HU10): se recalculan `Puntos`, `Resultado`, `FormaEscrita` y los totales de `Prueba`.
- No se guarda ninguna decisión de la IA aparte de `Resultado = AceptadaPorIA` (la corrección con IA no recuerda sus
  decisiones).

#### Logs (`LogDbContext`)

Tablas de la base de código, en un contexto aparte que no participa en las transacciones del dominio. Guardan el
usuario como `UserName` (texto, sin FK).

| Entidad (tabla) | Clave primaria | Contenido relevante |
|---|---|---|
| `MensajeLog` (`LogMensajes`) | `Id` (`bigint`) | Errores y avisos del servidor y del cliente (`Fecha`, `Tipo`, `Mensaje`, `Usuario`). |
| `EstadisticaUso` (`EstadisticaUso`) | `Id` (`bigint`) | Navegación del cliente (`Fecha`, `Path`, `Usuario`). |
| `LogPerformanceEntity` (`LogAcciones`) | `Id` (`bigint`) | Tiempo de cada command o query (`RequestID`, `Accion`, `Date`, `Miliseconds`, `User`) y, si falla, `Error` y el contenido de la petición. |

#### Lo que no se guarda

- Configuración de cada instalación (dominios de Google habilitados, confirmación del correo, idioma de los correos):
  en `appsettings.json` / variables de entorno, no en la BD.
- Solicitudes de acceso de quien entra con Google sin cuenta, respuestas de la práctica y detalle de errores para
  consultarlo más tarde: fuera de alcance o excluidos por ser menores los alumnos.

---

## 4. Especificación de la API

### **4.1. Uso de la API con Swagger**

En desarrollo, la documentación interactiva de la API está en **https://localhost:7087/swagger**. Desde ella se puede iniciar sesión con una cuenta de la plataforma y probar los endpoints.

**Iniciar sesión**

1. Abrir https://localhost:7087/swagger y pulsar **Authorize**.
2. Dejar los valores que ya vienen puestos (`client_id` = `irregularverbs`, `client_secret` vacío y el scope `api` marcado) y pulsar **Authorize**.
3. Se abre una ventana con el inicio de sesión de la plataforma. Entrar con una cuenta, por ejemplo la administradora (`Autenticacion__UsuarioAdmin` del `.env`). Si el navegador ya tiene la sesión iniciada, este paso se omite.
4. La ventana se cierra sola y Swagger queda autorizado (**Authorized**). Pulsar **Close**.

**Probar un endpoint**

Desplegarlo y pulsar **Try it out** y **Execute**. Para comprobar la sesión, `GET /api/mi-cuenta` devuelve los datos de la cuenta con la que se ha entrado:

| Respuesta | Significado |
|---|---|
| 200 | Correcta |
| 401 | No hay sesión: repetir **Authorize** |
| 403 | La cuenta no tiene el perfil necesario (p. ej. `/api/usuarios` exige Administrador) |

**A tener en cuenta**

- Hay que entrar por la dirección HTTPS. Desde `http://localhost:5096/swagger`, **Authorize** falla porque esa dirección de retorno no está registrada.
- Al recargar la página, Swagger olvida el token. Al pulsar **Authorize** de nuevo no se vuelve a pedir la contraseña si la sesión del navegador sigue abierta.
- El **Logout** de Swagger solo descarta su token: la sesión de la plataforma sigue abierta en el navegador y la API la acepta también. Para probar sin sesión o con otra cuenta, cerrar antes la sesión en la plataforma.

**Cómo funciona.** Swagger usa la aplicación cliente `irregularverbs`, que la plataforma registra al arrancar. Es un cliente público de OpenIddict con el flujo `authorization_code` y PKCE, por lo que no necesita secreto, y tiene registrada como retorno `/swagger/oauth2-redirect.html`. Con el token que recibe, Swagger añade la cabecera `Authorization: Bearer` a cada llamada.

### **4.2. Endpoints principales**

Propuesta esquemática de la API que necesitan las épicas, agrupada por entidad: cada grupo corresponde a un controller
`/api/*`. El contrato detallado (OpenAPI) se genera con Swagger durante la implementación. Convenciones comunes:

- Todas las respuestas usan el envoltorio `RespuestaApi<T>` / `RespuestaApi` (`success`, `requestId`, `error`, `data`).
  Una regla de negocio incumplida responde 400 con su clave de error; un recurso inexistente o ajeno, 400
  `<Entidad>NoEncontrada` (nunca 404).
- Cada endpoint exige sesión (cookie o token con el scope `api`) y el perfil que se indica: **Adm** (Administrador),
  **Prof** (Profesor del curso o de la ronda) o **Alum** (alumno del curso). El profesor solo ve sus cursos y el alumno,
  los suyos.
- Las acciones sobre el estado de un recurso se modelan como subrecursos (`POST .../desactivacion` activa el estado,
  `DELETE` lo quita), igual que en `UsuariosController`.
- No tienen endpoint propio: el inicio y cierre de sesión, la recuperación y el cambio de contraseña (páginas de
  Identity y OpenIddict), el acceso con Google (E10, `/callback/login/google`), la corrección (E05 y E09, que se aplica
  dentro de la práctica y la prueba) y el aviso en tiempo real (E11, hub de SignalR). Las imágenes de los verbos son
  ficheros estáticos que el cliente descarga por su URL, fuera de la API.

| Entidad / controller | Endpoint | Método | Recibe | Devuelve |
|---|---|---|---|---|
| **Usuarios** (`UsuariosController`, ya existe; E01, E13-HU13) — Adm | `/api/usuarios` | GET | — (el filtro por estado, perfil y texto se aplica en la página) | Lista de cuentas: id, correo, nombre, apellidos, perfiles, estado (activa, bloqueada, pendiente de confirmar), marca de cambio obligatorio |
| | `/api/usuarios` | POST | Correo, nombre, apellidos, forma de alta (invitación o contraseña permanente), contraseña (si es permanente), perfiles | Id de la cuenta creada (o perfil de profesor añadido a la que ya existía) |
| | `/api/usuarios/{id}` | PUT | Nombre, apellidos, correo, conjunto final de perfiles | — |
| | `/api/usuarios/{id}/confirmacion-correo` | POST | — | — (reenvía el correo de confirmación) |
| | `/api/usuarios/{id}/desactivacion` | POST / DELETE | — | — (desactiva / reactiva la cuenta) |
| | `/api/usuarios/{id}/bloqueo` | DELETE | — | — (desbloquea) |
| | `/api/usuarios/{id}/restablecimiento-password` | POST | — | — (contraseña temporal por correo y cambio obligatorio) |
| | `/api/usuarios/{id}/password` | POST | Contraseña nueva | — (fija la contraseña) |
| | `/api/usuarios/{id}/cambio-password` | POST | — | — (exige el cambio en el siguiente acceso) |
| **Mi cuenta** (`MiCuentaController`, ya existe; E01-HU05, E08-HU01) — sesión de persona | `/api/mi-cuenta` | GET | — | Datos de la cuenta: nombre, correo, perfiles y curso activo como alumno (id y nombre, o ninguno), para llevarlo directamente a su curso |
| **Verbos** (`VerbosController`; E02, E12) | `/api/verbos` | GET | Texto de búsqueda (formas y traducciones, sin acentos), situación (activos, desactivados, todos), solo sin imagen. Prof: solo activos | Lista ordenada por infinitivo: id, tres formas, traducción principal, si tiene imagen, situación; y el total |
| | `/api/verbos/{id}` | GET — Adm, Prof | — | Ficha del verbo: tres formas (palabras y combinación), traducciones con la principal indicada, URL de la imagen, situación |
| | `/api/verbos` | POST — Adm | Tres formas (una o dos palabras y combinación), traducciones con la principal indicada | Id del verbo creado |
| | `/api/verbos/{id}` | PUT — Adm | Mismos datos que el alta | — (si cambian formas o traducciones, recalcula las notas de las pruebas, E12-HU10) |
| | `/api/verbos/{id}/imagen` | PUT / DELETE — Adm | Fichero de imagen (multipart) / — | URL de la imagen nueva / — |
| | `/api/verbos/{id}/uso` | GET — Adm | — | Cursos y rondas que incluyen el verbo (aviso antes de desactivarlo) |
| | `/api/verbos/{id}/desactivacion` | POST / DELETE — Adm | — | — (desactiva / reactiva; lo quita de las rondas no empezadas) |
| | `/api/verbos/{id}` | DELETE — Adm | — | — (solo si no está en ninguna ronda) |
| **Cursos** (`CursosController`; E03, E13) | `/api/cursos` | GET — Prof, Adm | Prof: sus cursos; Adm: todos, con filtro por profesor y situación | Lista de cursos: id, nombre, profesor, finalizado, número de alumnos y de rondas |
| | `/api/cursos/mios` | GET — sesión de persona | — | Cursos propios (como profesor y como alumno en activo), con el número de alumnos y de rondas en los que es profesor, y el curso al que saltar directamente, si procede (E04-HU09) |
| | `/api/cursos/{id}` | GET — Prof, Adm, Alum (solo sus cursos) | — | Datos del curso y si quien consulta es su profesor |
| | `/api/cursos` | POST — Prof | Nombre | Id del curso creado |
| | `/api/cursos/{id}` | PUT — Prof | Nombre | — |
| | `/api/cursos/{id}` | DELETE — Prof | — | — (solo si nunca ha tenido alumnos y no tiene rondas) |
| | `/api/cursos/{id}/finalizacion` | POST / DELETE — Prof | — | — (finaliza / reabre el curso) |
| | `/api/cursos/{id}/profesor` | PUT — Adm | Id del nuevo profesor | — (pasa el curso a otro profesor) |
| **Alumnos del curso** (`AlumnosCursoController`; E13-HU02 a HU07) — Prof | `/api/cursos/{id}/alumnos` | GET | Incluir los dados de baja | Lista de alumnos: id, nombre, apellidos, correo, situación de la cuenta, fecha de alta y baja |
| | `/api/cursos/{id}/alumnos` | POST | Correo y, si no tiene cuenta, nombre y apellidos | Alumno añadido (cuenta creada por invitación o reutilizada) y avisos (p. ej. cuenta inactiva) |
| | `/api/cursos/{id}/alumnos/{alumnoId}` | PUT | Nombre y apellidos | — |
| | `/api/cursos/{id}/alumnos/{alumnoId}` | DELETE | — | — (da de baja al alumno, sin borrar nada) |
| | `/api/cursos/{id}/alumnos/{alumnoId}/desactivacion` | POST / DELETE | — | — (desactiva / reactiva la cuenta del alumno) |
| | `/api/cursos/{id}/alumnos/{alumnoId}/bloqueo` | DELETE | — | — (desbloquea la cuenta del alumno) |
| **Rondas** (`RondasController`; E04, E12-HU09) | `/api/cursos/{id}/rondas` | GET — Prof, Alum | — | Rondas del curso: id, nombre, fechas, situación (activa, pasada, sin empezar, sin verbos), número de verbos y máximo de la prueba. Alum: solo las empezadas, con sus prácticas, pruebas y nota máxima (E08-HU02) |
| | `/api/cursos/{id}/rondas` | POST — Prof | Nombre, fechas de inicio y fin, máximo de verbos de la prueba, ids de los verbos | Id de la ronda creada |
| | `/api/rondas/{id}` | GET — Prof | — | Datos de la ronda, sus verbos (marcando los nuevos) número total de prácticas y pruebas (para la advertencia al borrarla) y si el curso está finalizado. Sirve también como punto de partida de una ronda nueva (E04-HU02), que marca los verbos desactivados para no copiarlos |
| | `/api/rondas/{id}` | PUT — Prof | Nombre, fechas, máximo de verbos de la prueba, lista completa de ids de verbos y confirmación (todo en un solo guardado) | Si se ha guardado y, si no, lo que se perdería (verbos desactivados que se quitan, prácticas, pruebas y alumnos con pruebas). Al cambiar los verbos sube su versión y borra las pruebas; las prácticas solo se borran si la ronda se queda sin verbos |
| | `/api/rondas/{id}` | DELETE — Prof | Confirmación (`?confirmado=`) | Si se ha borrado, con sus prácticas y pruebas, y, si tiene actividad y no va confirmado, lo que se perdería |
| | `/api/rondas/{id}/tarjetas` | GET — Prof, Alum | — | Datos de la ronda (id, nombre, fechas, situación y los de la lista) y de su curso (id y nombre), y sus verbos en orden alfabético, con las tres formas, la traducción principal y la URL de la imagen (E04-HU08, E06-HU01). Alum: solo las rondas empezadas y con verbos de su curso activo |
| **Práctica** (`PracticasController`; E06, con la corrección de E05 y E09) — Alum | `/api/rondas/{id}/practica/siguiente` | GET | Pista elegida (forma, traducción o al azar) | Verbo siguiente al último practicado (vuelve al primero tras el último): id, campo de la pista y su texto, campos a completar, URL de la imagen, posición del verbo en la ronda y total de verbos de la ronda (para «Verbo 3 de 10») |
| | `/api/rondas/{id}/practica` | POST | Id del verbo, campo de la pista, respuestas por campo | Corrección por campo (resultado, tipo de error, respuesta correcta) y número de prácticas del alumno en la ronda. Cuenta como práctica si hay alguna forma respondida |
| **Prueba** (`PruebasController`; E07, con la corrección de E05 y E09) — Alum | `/api/rondas/{id}/pruebas` | POST | — | Prueba nueva (descarta la que hubiera en curso): id y verbos en orden aleatorio, con la pista de cada uno, los campos a completar y la URL de la imagen (si el verbo la tiene) |
| | `/api/pruebas/{id}` | DELETE | — | — (abandona la prueba: se descarta) |
| | `/api/pruebas/{id}/envio` | POST | Respuestas de todos los verbos, por campo (en blanco si no se responden) | Nota (0-100, redondeada), puntos obtenidos y posibles, número de verbos con errores y detalle de errores: un bloque por verbo con algún error, en orden alfabético del infinitivo, con el infinitivo, el campo de la pista y su texto y, de cada forma completada (infinitivo, pasado simple, participio y traducción), la respuesta del alumno, la respuesta correcta, el resultado (correcta, parcialmente correcta, incorrecta o sin responder) y el tipo de error. Si la ronda ya no está activa o cambiaron sus verbos, error y la prueba se descarta |
| **Seguimiento** (`SeguimientoController`; E08) — Prof | `/api/rondas/{id}/resultados` | GET | Incluir los alumnos dados de baja | Por alumno: prácticas, pruebas y nota máxima; totales y resumen «X de Y han practicado» |
| | `/api/cursos/{id}/alumnos/{alumnoId}/resultados` | GET | — | Por ronda del curso: prácticas, pruebas y nota máxima del alumno, con totales |
| **Mis cursos** (`MisCursosController`; E13-HU14 y HU15) — Alum | `/api/mis-cursos` | GET | — | Curso activo y cursos pasados (finalizados o de baja): id, nombre, profesor, situación |
| | `/api/mis-cursos/{id}/rondas` | GET | — | Rondas empezadas del curso pasado, en solo lectura, con prácticas, pruebas y nota máxima |

---

## 5. Historias de Usuario

> Documenta 3 de las historias de usuario principales utilizadas durante el desarrollo, teniendo en cuenta las buenas prácticas de producto al respecto.

**Historia de Usuario 1**

**Historia de Usuario 2**

**Historia de Usuario 3**

---

## 6. Tickets de Trabajo

> Documenta 3 de los tickets de trabajo principales del desarrollo, uno de backend, uno de frontend, y uno de bases de datos. Da todo el detalle requerido para desarrollar la tarea de inicio a fin teniendo en cuenta las buenas prácticas al respecto. 

**Ticket 1**

**Ticket 2**

**Ticket 3**

---

## 7. Pull Requests

> Documenta 3 de las Pull Requests realizadas durante la ejecución del proyecto

**Pull Request 1**

**Pull Request 2**

**Pull Request 3**

