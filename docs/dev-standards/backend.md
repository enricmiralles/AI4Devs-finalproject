# Instrucciones de backend

Instrucciones para trabajar en el servidor: `IrregularVerbs.Domain`, `IrregularVerbs.Application`, `IrregularVerbs.Infrastructure`,
`IrregularVerbs.DTO`, `IrregularVerbs.Shared` y el host `IrregularVerbsWeb` (controllers, Identity, OpenIddict,
configuración). Las indicaciones generales (comandos, estructura y capas) están en [AGENTS.md](../../AGENTS.md); la
comunicación con el cliente (DTO, validación, `RespuestaApi`, errores), en [api-cliente.md](api-cliente.md); los textos y
el idioma, en [localizacion.md](localizacion.md); la autenticación y las cuentas de usuario (Identity, OpenIddict, sesiones y configuración de las cuentas), en
[autenticacion.md](autenticacion.md); el cliente Blazor, en [frontend.md](frontend.md), y los tests, en [tests.md](tests.md).

## EF Core
Hay **dos contextos** independientes, cada uno con su cadena de conexión y sus migraciones (hay que indicar siempre `--context`):

| Contexto | Contenido | Connection string | Migraciones |
|---|---|---|---|
| `DbContext` | Identity, OpenIddict, dominio (`Usuario`) | `DefaultConnection` | `Persistence/DBContext/Migrations` |
| `LogDbContext` | `MensajeLog`, `EstadisticaUso`, `LogPerformanceEntity` | `LogConnection` (si no existe, usa `DefaultConnection`) | `Persistence/LogDBContext/Migrations` |

`LogConnection` puede apuntar a la misma base de datos que `DefaultConnection` o a otra. Cada contexto tiene su propia tabla de
historial de migraciones (`__EFMigrationsHistory` y `__EFMigrationsHistory_Log`), así que pueden convivir en la misma BD.

Crear migraciones de EF Core (PostgreSQL) — ejecutar desde `src/` (`--output-dir` con `/`, que funciona en Windows y en
Linux; con `\` en Linux se crearía una carpeta con ese nombre literal):
```powershell
dotnet ef migrations add "<Name>" --project IrregularVerbs.Infrastructure --startup-project IrregularVerbsWeb --output-dir Persistence/DBContext/Migrations --context DbContext
dotnet ef migrations add "<Name>" --project IrregularVerbs.Infrastructure --startup-project IrregularVerbsWeb --output-dir Persistence/LogDBContext/Migrations --context LogDbContext
```

Aplicar migraciones de EF Core (PostgreSQL) — ejecutar desde `src/`:
```powershell
dotnet ef database update --project IrregularVerbs.Infrastructure --startup-project IrregularVerbsWeb --context DbContext
dotnet ef database update --project IrregularVerbs.Infrastructure --startup-project IrregularVerbsWeb --context LogDbContext
```

Borrar la última migración de EF Core (PostgreSQL) — ejecutar desde `src/`:
```powershell
dotnet ef migrations remove --project IrregularVerbs.Infrastructure --startup-project IrregularVerbsWeb --context DbContext
dotnet ef migrations remove --project IrregularVerbs.Infrastructure --startup-project IrregularVerbsWeb --context LogDbContext
```



**Proveedor (PostgreSQL).** Ambos contextos usan Npgsql (`UseNpgsql`), configurado en un único sitio,
`ConfiguracionPostgreSql.UsarPostgreSql` (`IrregularVerbs.Infrastructure/Persistence`), que usan el registro en DI y las
factorías de diseño. Se necesita PostgreSQL con la extensión pgvector (imagen `pgvector/pgvector`, PostgreSQL 19, ver
"Entorno Docker" en `AGENTS.md`). Las tablas van en el esquema `public` y los nombres de tablas y columnas se conservan
tal cual (EF los entrecomilla: en SQL a mano hay que escribirlos entre comillas dobles, p. ej. `"Usuarios"`).
- **pgvector.** Los dos modelos declaran la extensión `vector` (`HasPostgresExtension`, `CREATE EXTENSION IF NOT EXISTS`) y
  Npgsql tiene activado el tipo (`UseVector`, paquete `Pgvector.EntityFrameworkCore`): una propiedad `Pgvector.Vector`
  se mapea a `vector(n)` con `HasColumnType("vector(<dimensiones>)")`.
- **Fechas.** Npgsql guarda `DateTime` como `timestamp with time zone` y solo admite fechas UTC. Las fechas locales del
  dominio y de los logs (`Usuario.CreationDate` y todas las de `LogDbContext`, que se toman con
  `TimeProvider.GetLocalNow().DateTime`) se guardan en `timestamp without time zone` con `ConversorFechaSinZona`, que las guarda tal
  cual (como el `datetime` de SQL Server). Una fecha nueva MUST decidir una de las dos opciones: UTC
  (`timestamp with time zone`, por defecto) o local (`ConfiguracionPostgreSql.TipoFechaSinZona` + `ConversorFechaSinZona`).
- **Errores de la BD.** Se reconocen por el `SqlState` de `PostgresException` (`PostgresErrorCodes`), nunca por el texto
  del mensaje (p. ej. `ForeignKeyViolation` en `RepositoryTarea`, en la [rama de referencia](#rama-de-referencia-con-los-agregados-de-demostración)).

**Collation y búsquedas por texto.** Las columnas de texto no declaran collation: usan la de la base de datos, la que
crea la imagen por defecto (`en_US.utf8`, proveedor libc). Es determinista, así que las comparaciones y los índices únicos
distinguen mayúsculas, acentos y la ñ (`'José' <> 'jose'`, `'JOSE' <> 'jose'`). Reglas:
- Una búsqueda por texto que no deba distinguir mayúsculas (email, nombre de usuario, nombre...) MUST aplicar `lower()` a
  ambos lados (`u.UserName.ToLower() == userName.ToLower()` en LINQ, que Npgsql traduce a `lower()`) o usar `ILIKE`
  (`EF.Functions.ILike(c.Nombre, $"%{texto}%")`) para búsquedas parciales. Ejemplo: `RepositoryUsuario.Get`.
- Identity no lo necesita: busca por sus columnas normalizadas (`NormalizedEmail`, `NormalizedUserName`, en mayúsculas),
  así que el login y la unicidad del email no distinguen mayúsculas.
- Los acentos sí se distinguen. En los emails no hay ambigüedad, porque el nombre de usuario (el email) no admite acentos
  (ver "Restricción del nombre de usuario" en [autenticacion.md](autenticacion.md)).
- Si una búsqueda con `lower()` se hace sobre una tabla grande, se añade un índice de expresión en la migración
  (`CREATE INDEX ... ON "Tabla" (lower("Columna"))`), porque el índice normal de la columna no sirve.

**Migraciones.** Cada contexto parte de una migración `EstructuraInicial`: la de `DbContext` crea
las tablas de Identity, OpenIddict (`OpenIddictApplications`, `OpenIddictAuthorizations`, `OpenIddictScopes`,
`OpenIddictTokens`), `Usuarios` y las de demostración `Clientes` y `Tareas`, que borra la siguiente,
`EliminarAgregadosDemostracion` (ver "Rama de referencia con los agregados de demostración"). Sin ella la app arranca, pero falla con `relation "OpenIddictScopes" does not exist`
al hacer el seed de OpenIddict. **Las BD de desarrollo creadas antes de esta migración hay que recrearlas** (borrar la BD
local, o `docker compose down` y `docker volume rm irregularverbs-postgresql-pgdata`). Las migraciones de la época de SQL Server se
eliminaron al pasar a PostgreSQL: una BD de SQL Server no se migra, se crea de nuevo.

Normalmente `dotnet ef database update` no hace falta: `DatabaseInitializer` aplica las migraciones pendientes de ambos contextos
(primero `DbContext`, después `LogDbContext`) al arrancar la app (ver `Program.cs` → `InitializeDatabasesAsync`). El seed de
los datos (scope `api`, clientes de OpenIddict, roles y cuenta administradora) no lo hace `DatabaseInitializer`, sino el
servicio hospedado `OpenIddctWorker`.

## Arquitectura del servidor

**CQRS con MediatR.** Cada caso de uso es un par `IRequest`/`IRequestHandler` de MediatR (ver
`IrregularVerbs.Application/AdministracionUsuarios/Commands`, `AdministracionUsuarios/Queries`, `Usuario/Auth/*`). Normalmente el command/query vive en
el mismo fichero que su handler. Un command o una query puede declararse con las interfaces marcadoras `ICommand`/`ICommand<T>`
o `IQuery<T>` (`IrregularVerbs.Application/Interfaces`), que solo heredan de `IRequest`/`IRequest<T>`: no cambian el
comportamiento de MediatR ni el de los `pipeline behaviours`. Las páginas Blazor y los controllers no acceden directamente a `DbContext` ni a
`UserManager`: solo inyectan `IMediator` (el constructor de los controllers `/api/*` pide únicamente `IMediator`; ver "Errores entre la
API y el cliente"). Las únicas excepciones son `AuthorizationController` (los endpoints propios de
OpenIddict authorize/token/userinfo) y `AuthenticationController` (el callback del login externo, que usa
`UserManager`/`SignInManager` para vincular la cuenta y guardar los tokens del proveedor): son infraestructura de
protocolo y usan `UserManager`/`SignInManager` directamente, igual que todos los ejemplos oficiales de OpenIddict.

**Pipeline behaviours** (registrados en `IrregularVerbs.Application.DependencyInjection.AddApplication`, en
`IrregularVerbs.Application/Behaviours`), aplicados a toda request en este orden:
1. `LogPerformanceBehaviour` (`Behaviours/LogPerformance`) — registra en el log el tiempo de ejecución de cada request.
2. `TransactionPipeline` (`Behaviours/Transaction`) — envuelve el handler en una transacción de BD mediante
   `IGenericApplicationDbContext.BeginTransactionAsync`; el nivel de aislamiento viene de un atributo opcional
   `[TransactionLevel]` en la request. Solo la request más externa (raíz) hace commit/rollback y ejecuta las
   acciones post-commit encoladas (`IAccionesPostCommit`): las llamadas anidadas a MediatR dentro de un handler se
   unen a la transacción existente en lugar de abrir una nueva. Dos requests raíz del mismo scope (el `DbContext` es
   scoped: una petición HTTP o un circuito de Blazor Server) nunca se ejecutan a la vez: `CoordinadorTransacciones`
   (scoped) da el turno al primero y el segundo espera a que termine (ver "Requests concurrentes").
3. `AuthorizationBehaviour` (`IrregularVerbs.Application`) — comprueba las reglas de acceso que declara la request (ver
   "Autorización de commands y queries").

Para usar un nivel de aislamiento de transacción distinto del predeterminado, usar `[TransactionLevel(...)]`.

**Requests concurrentes.** En el render estático, los componentes de una misma página (la página y su layout, como
`ManageNavMenu`) ejecutan su `OnInitializedAsync` a la vez, y en un circuito de Blazor Server varios eventos pueden
solaparse; todos comparten el `DbContext` scoped. Antes, el segundo request veía la transacción del primero, se unía a
ella y consultaba después de su commit (Npgsql: `Transaction is already completed`), o usaba el `DbContext` a la vez que
el primero. `TransactionPipeline` lo impide con `CoordinadorTransacciones` (`Behaviours/Transaction`):
- Un request raíz espera su turno (`SemaphoreSlim` por scope) y marca su flujo asíncrono (`AsyncLocal`). Los requests que
  envía su handler, sus eventos de dominio o sus behaviours heredan la marca: son anidados, no esperan y se unen a su
  transacción.
- El turno se cede antes de ejecutar las acciones post-commit, así que una acción que envía un request abre una
  transacción nueva sin bloquearse. Una tarea lanzada sin esperarla que siga viva cuando termina el raíz ya no se
  considera anidada.
- Un handler MUST NOT esperar a un request que se ejecute en otro flujo asíncrono sin la marca (p. ej. lanzado con
  `ExecutionContext.SuppressFlow` o desde un hilo sin contexto): esperaría su propio turno y se bloquearía.
- Consecuencia: los requests de un mismo scope se ejecutan de uno en uno; un request lento retrasa a los demás del mismo
  circuito. Entre peticiones HTTP distintas no hay espera (cada una tiene su scope).
- Un request que no accede a `DbContext` (solo lee configuración, llama a un servicio externo...) SHOULD llevar
  `[TransactionLevel(Level = TransactionLevel.None)]` (p. ej. `GetExternalLoginProvidersQuery`) para no abrir una
  transacción inútil.

**Autorización de commands y queries.** Todo `IRequest` de `IrregularVerbs.Application` MUST declarar una de estas marcas
(las comprueba `AuthorizationBehaviour` a través de `ICurrentUser`; un unit test por reflexión,
`CoberturaAutorizacionTests`, falla e indica el tipo si falta alguna):
- `[AuthorizeActions(Rol.X)]` (atajo: la política del rol) o `[AuthorizeActions(Politicas.X)]` (política con nombre).
  Varios atributos sobre el mismo request se combinan con AND; un OR se expresa dentro de la política. Sin sesión
  responde 401 y si una política no se cumple, 403 (incluido un token de `client_credentials`, que no tiene
  roles ni datos de persona).
- `[RequiereUsuario]`: sin rol ni política, pero la sesión debe identificar a una persona con cuenta (cookie o token de
  un flujo con persona). Sin sesión responde 401 y con la de una aplicación (token de `client_credentials`), 403. Es la
  marca de cualquier request que lea la cuenta actual (`ICurrentUser.GetUserId`) o sus datos. Ejemplos:
  `ObtenerMiCuentaQuery` (y, en la [rama de referencia](#rama-de-referencia-con-los-agregados-de-demostración), las queries de clientes y tareas y los commands de tareas).
- `[RequiereSesion]`: basta con una sesión, sea de una persona o de una aplicación (401 sin ella). Para operaciones que
  también puede llamar un cliente de servicio y que no dependen de la cuenta. Hoy ningún request la usa.
- `[SinReglasAcceso("motivo")]`: no se comprueba nada y el motivo es obligatorio (flujos de cuenta de `Usuario/Auth`,
  que llaman las páginas de Identity, commands de log, que se lanzan desde procesos internos, y `ObtenerVersionQuery`, la
  consulta pública de la versión del cliente). No se combina con las otras marcas.

`ICurrentUser.EstaAutenticado` indica que hay una sesión (persona o aplicación) y `ICurrentUser.EsUsuario`, que es de una
persona. `CurrentUser` la distingue por el id de la cuenta: la cookie lo lleva en `NameIdentifier` y un token con persona,
en `sub`; un token de `client_credentials` lleva en `sub` el `client_id` de la aplicación, igual que su claim `client_id`.
`GetUserId` lanza 401 sin sesión y 403 con la de una aplicación (si no, buscaría una cuenta con el nombre de la
aplicación).

Las políticas se definen una sola vez, en `IrregularVerbsWeb.Client/Autorizacion/PoliticasPlataforma.cs`
(`AddPoliticasPlataforma`), y la usan los `Program.cs` del host y del cliente WebAssembly, así que se comportan igual en
el servidor, en el prerender y en el navegador. Cada valor de `Rol` genera su política con el nombre del rol
(`nameof(Rol.X)`); las políticas basadas en claims (`RequireClaim`, `RequireAssertion`) las escribe cada proyecto en el
bloque marcado de esa clase y sus nombres son constantes de `IrregularVerbs.Shared.Politicas`. Un nombre de `Politicas` no
puede coincidir con el de un rol (lo comprueba `ConvencionesAutorizacionTests`, que también exige que toda política
nombrada en un `[AuthorizeActions]` esté registrada). En el cliente se usan con `[Authorize(Policy = nameof(Rol.X))]` y
`<AuthorizeView Policy="...">`, nunca con cadenas de rol (`Roles="..."`).

**Comunicación con el cliente.** El envoltorio de las respuestas de `/api/*` (`RespuestaApi<T>`/`RespuestaApi`), las
reglas de los controllers (`BaseAPIController`, `FiltroErroresApi`), el tratamiento de los errores (`ValidationException`
con clave de recurso, `<Entidad>NoEncontrada`, códigos HTTP) y la comprobación de la versión del cliente están en
[api-cliente.md](api-cliente.md) ("Errores entre la API y el cliente"). El idioma de las respuestas de la API y los
errores de Identity traducidos, en [localizacion.md](localizacion.md).

**Persistencia.** Dos contextos independientes sobre PostgreSQL (`UseNpgsql`, ver "Proveedor (PostgreSQL)"):
- `DbContext` (`IrregularVerbs.Infrastructure/Persistence/DBContext`) aloja juntos Identity, OpenIddict y las entidades de dominio
  (connection string `DefaultConnection`). Sus configuraciones de entidades están en `Persistence/DBContext/EntitiesConfiguration`.
- `LogDbContext` (`Persistence/LogDBContext`) aloja `MensajeLog`, `EstadisticaUso` y `LogPerformanceEntity` (connection string
  `LogConnection`, con `DefaultConnection` como valor por defecto). Sus configuraciones están en
  `Persistence/LogDBContext/EntitiesConfiguration`: cada contexto solo aplica las de su namespace, así que una entidad nueva de
  log se configura ahí y se añade como `DbSet` en `LogDbContext`.

Los repositorios están en `Persistence/Repositories/<Aggregate>` y se llaman `Repository<Agregado>`: implementan las
interfaces `IRepository<Agregado>` (p. ej. `IRepositoryUsuario`, `IRepositoryMensajeLog`) declaradas en
`IrregularVerbs.Application/<Aggregate>/IRepositories`. `IUnitOfWork` e `IGenericApplicationDbContext` resuelven a la misma instancia
de `DbContext`. `LogDbContext` **no** participa en `TransactionPipeline`: los logs se escriben con su propia
conexión y sobreviven a un rollback de la operación de negocio; los commands que solo escriben en él (`MensajeLogAdd`,
`EstadisticaUsoAdd`, `LogPerformanceAdd`...) llevan `[TransactionLevel(Level = TransactionLevel.None)]` para no abrir una
transacción inútil sobre la BD principal.

**Trazabilidad de usuario.** Una entidad que guarda quién hizo algo con ella (quién la creó, quién la
modificó por última vez...) MUST guardarlo como el `UserName` de la cuenta (el email), en una columna de texto sin
clave foránea a `Usuarios` (p. ej. `CreadoPor`, `ModificadoPor`), y MUST NOT guardar el identificador de la cuenta ni
una navegación a `Usuario`. Así una cuenta se puede eliminar y lo que hizo conserva el nombre de quien lo hizo. El valor
se toma de `ICurrentUser.GetUserName()` en el handler. Solo una relación real con la cuenta (que forme parte de las
reglas de negocio, no de la trazabilidad) lleva FK; en ese caso el agregado decide si la cuenta puede borrarse
atendiendo `UsuarioEliminadoEvent` (ver "Administración de usuarios").

**Eventos de dominio entre agregados.** En la implementación actual de DDD, una acción sobre un `IAggregateRoot` que
deba afectar a otras entidades que no sean hijas de ese mismo agregado (otra raíz de agregado y sus hijas) MUST
hacerse siempre mediante eventos de dominio: el handler del command no carga ni modifica el otro agregado ni recibe su
repositorio.
- **Excepción:** un borrado en cascada sin reglas de negocio (los dependientes se borran siempre, sin comprobar nada)
  se resuelve con una FK `OnDelete(DeleteBehavior.Cascade)` en la BD, sin evento.
  Si hay que comprobar algo o decidir qué se borra, se usa un evento.
- La entidad que lanza la acción implementa `IHasDomainEvents` (`IrregularVerbs.Domain.Common.Events`, con `Usuario` como
  ejemplo, y `Cliente` y `Tarea` en la [rama de referencia](#rama-de-referencia-con-los-agregados-de-demostración): lista privada, `Events`, `AddDomainEvent`, `ClearEvents`) y su
  configuración de EF ignora `Events`. Un método de dominio registra el evento (p. ej. un método de preborrado antes de
  `Remove`, como `Usuario.PrepararBorrado` o `Cliente.PrepararBorrado`).
- El evento hereda de `DomainEvent` y vive en el dominio de quien lo lanza (`IrregularVerbs.Domain/<Aggregate>/Events`).
- El `DbContext` publica los eventos al guardar (`SaveChanges`/`SaveChangesAsync`) a través de `IDomainEventService`,
  que los envuelve en `DomainEventNotification<T>` y los publica con MediatR. Orden de publicación al guardar:
  1. Los eventos de las entidades **borradas** se recogen con `GetEventsForDeletedEntries()` y se publican **antes** de
     `base.SaveChanges` (`PublishDeletedEntriesEvents`): la entidad todavía existe en la BD, así que su handler puede
     rechazar el borrado (no llega a ejecutarse ningún `DELETE`) o limpiar las referencias que lo impedirían (FK
     `Restrict`).
  2. Los eventos del resto de entidades se publican **después** de `base.SaveChanges` (`DispatchEvents`).
- El handler (`INotificationHandler<DomainEventNotification<T>>`) vive en la capa `Application` del agregado afectado
  (`IrregularVerbs.Application/<Aggregate>/EventHandlers`). Hace allí las comprobaciones; si la acción no se puede
  realizar, lanza `ValidationException` con su clave (mismas reglas que en "Errores entre la API y el cliente" de [api-cliente.md](api-cliente.md)): la
  excepción sale del `SaveChanges` en curso y `TransactionPipeline` hace rollback de toda la operación.
- El handler usa la misma instancia scoped de `DbContext` y la misma transacción que el command que originó el evento.
  En los eventos de borrado (paso 1) el handler MUST NOT llamar a `SaveChanges`: sus cambios los guarda la llamada en
  curso, en el mismo lote que el borrado. En los del paso 2 el handler sí guarda sus propios cambios con `SaveChanges`.
- Los agregados de demostración de la [rama de referencia](#rama-de-referencia-con-los-agregados-de-demostración) traen un ejemplo de cada caso:
  `ClienteEliminadoEvent` (paso 1: `ClienteEliminadoEventHandler`, en `Tareas/EventHandlers`, rechaza el borrado de un
  cliente con tareas con `ClienteConTareas`) y `TareaCreadaEvent` (paso 2: `TareaCreadaEventHandler`, en
  `Clientes/EventHandlers`, activa el cliente de la tarea si era potencial y guarda su cambio). `ClienteCambiadoEvent` es el
  ejemplo de evento tratado por la propia capa de aplicación del agregado para avisar a los clientes conectados de que
  invaliden su caché, con una acción post-commit (ver "Sincronización de la caché entre clientes" en
  [frontend.md](frontend.md) y ADR-T-0003).

**Autenticación.** La autenticación por cookie y JWT bearer, el login externo, OpenIddict (clientes, scopes, PKCE y
consentimiento), los claims de la persona, la revocación de sesiones y la configuración de las cuentas están en
[autenticacion.md](autenticacion.md).

**CORS.** `Program.cs` registra una política (`_myAllowSpecificOrigins`) que admite cualquier origen, cabecera y método
(`AllowAnyOrigin`/`AllowAnyHeader`/`AllowAnyMethod`) y la aplica a todo con `app.UseCors`. Es cómodo para probar la API
desde otros orígenes, pero un proyecto real SHOULD restringirla a los orígenes que la necesitan (`WithOrigins(...)`).

**Swagger.** En `Development`, `/swagger` muestra el documento `api` con todos los endpoints. Fuera de desarrollo,
`/swagger-info` solo muestra el documento `public`: los endpoints de un controller o acción marcados con
`[ApiExplorerSettings(GroupName = "public")]`. Hoy ninguno lo está, así que en producción ese documento sale vacío. Para
publicar toda la API en producción hay que ajustar `Program.cs` (servir también el documento `api` en `UseSwaggerUI` o
cambiar el filtro `DocInclusionPredicate`). El botón "Authorize" usa el flujo `authorization_code` con el cliente
`irregularverbs` del seed, PKCE y el scope `api` (`ConfigurarOAuthSwagger` en `Program.cs`).

## Rama de referencia con los agregados de demostración

La base de código traía dos agregados de demostración, `Cliente` y `Tarea`: un CRUD de ejemplo con el recorrido completo de
dos agregados relacionados. No eran dominio de la plataforma y se han eliminado del código, pero se conservan como
referencia en la rama
[`Estructura-código-inicial---Carga-brownfield`](https://github.com/enricmiralles/AI4Devs-finalproject/tree/Estructura-c%C3%B3digo-inicial---Carga-brownfield)
(la carga *brownfield* inicial, sin dominio de verbos). Esa rama MUST NOT borrarse ni reescribirse: la documentación remite a
ella para ver un ejemplo de lo que ya no muestra el código de `main`. Se consulta sin cambiar de rama con
`git show "Estructura-código-inicial---Carga-brownfield:<ruta>"` o, para recorrerla, con un `git worktree add`.

Qué contiene (rutas de esa rama):
- Dominio: `IrregularVerbs.Domain/Clientes` (`Cliente`: nombre y `EstadoCliente` `Activo`/`Potencial`/`Obsoleto`) y
  `IrregularVerbs.Domain/Tareas` (`Tarea`: nombre, `EstadoTarea` `Pendiente`/`EnCurso`/`Completado` y el cliente asignado). Las
  reglas lanzan `ValidationException` con claves de `Textos` (`ClienteNombreObligatorio`, `TareaEstadoNoValido`...). La FK
  de `Tarea` a `Cliente` es `Restrict`.
- Aplicación: `IrregularVerbs.Application/Clientes` y `IrregularVerbs.Application/Tareas` (commands crear/actualizar/eliminar,
  queries listar/obtener, repositorios y mapeo a DTO). Los commands de clientes exigen `Rol.Administrador`; los de tareas y
  todas las queries, una persona con sesión (`[RequiereUsuario]`).
- Eventos de dominio entre agregados (ver "Eventos de dominio entre agregados"): un cliente con tareas no se puede borrar
  (`ClienteEliminadoEvent`, publicado antes del `DELETE`) y crear una tarea activa un cliente potencial (`TareaCreadaEvent`,
  publicado después de guardar).
- Sincronización de la caché entre clientes (ver ese apartado en [frontend.md](frontend.md)): cada alta, modificación o baja
  de un cliente lanza `ClienteCambiadoEvent`; `ClienteCambiadoEventHandler` encola el aviso como acción post-commit, el valor
  `Clientes` de `EntidadSincronizada` lo identifica e `IClientesService` vacía su caché al recibirlo.
- DTO y formularios (ver "DTO compartidos y validación" en [api-cliente.md](api-cliente.md)): `GuardarClienteRequest` y
  `GuardarTareaRequest` (`IrregularVerbs.DTO/Clientes` y `Tareas`, en los mismos ficheros que `ClienteDTO` y `TareaDTO`), con
  `[Display]` y validaciones de DataAnnotations con recursos, que son la entrada de `POST`/`PUT` y el modelo de los
  formularios en `ModalBootstrap`. `ClienteDTO` y `TareaDTO` son los DTO de salida y no llevan atributos.
- API: `ClientesController` (`/api/clientes`) y `TareasController` (`/api/tareas`), con `GET`, `GET {id}`, `POST`,
  `PUT {id}` y `DELETE {id}`.
- Cliente: páginas `/clientes` y `/tareas` (`[StreamRendering]` y formularios en `ModalBootstrap`),
  servicios `IClientesService` (caché del listado de clientes, ejemplo de dato maestro con `IServicioConCache` y
  `RegisterPersistentService`) e `ITareasService`, y entradas del menú en `NavMenu`. `/tareas` persiste sus tareas con
  `[PersistentState]` (`ListaTareas`); `/clientes` no persiste nada en la página, porque su listado es un dato maestro y lo
  persiste la caché de `ClientesService` (propiedad `Clientes` con `[PersistentState]`).
- Tests: `Tests.IrregularVerbs.UnitTests.Domain/{Clientes,Tareas}`, `Tests.IrregularVerbs.UnitTests.Application/{Clientes,Tareas}`,
  `Tests.IrregularVerbs.IntegrationTests/{Clientes,Tareas}` y el E2E `SincronizacionCacheTests`.

En `main` se conserva la infraestructura genérica que usaban (eventos de dominio, `IServicioConCache`, sincronización de la
caché por SignalR) y la migración `EliminarAgregadosDemostracion` borra sus tablas.

**Configuración de `appsettings.json`** (sin valores sensibles; los sensibles están en "Configuración sensible" (`AGENTS.md`)):

| Sección | Para qué | Valor por defecto |
|---|---|---|
| `Server` | `BaseURL`, `Issuer`, `InternalURL`, `InternalAllowUntrustedCertificate`, `ForwardedHeaders` (ver "Direcciones del servidor" (`AGENTS.md`)) y `ClientBaseURL` (ver "Clientes de OpenIddict" en `autenticacion.md`) | `https://localhost:7087`; `ClientBaseURL` `null` (la misma); `InternalAllowUntrustedCertificate` `false` (`true` en `appsettings.Development.json`) |
| `EmailProvider:Provider` | Proveedor de correo: `None` (no envía nada), `Microsoft` (Microsoft Graph) o `SMTP` (ver "Integraciones externas") | `None` |
| `Autenticacion` | Ver "Configuración de la autenticación" en `autenticacion.md` | usuarios locales, sin registro (solo el Administrador crea cuentas, ADR-T-0004) y sin confirmar email |
| `Microsoft:Authentication` | Login externo con Microsoft (`TenantID`, `ClientId`, `ClientSecret`, `RedirectURL`). Sin `ClientId` no se registra. Al activarlo hay que informar también `RedirectURL` (`https://<host>/callback/login/microsoft`) | vacío |
| `Google:Authentication` | Login externo con Google (`ClientId`, `ClientSecret`, `RedirectURL`). No está en `appsettings.json`: se añade (o se define en User Secrets/variables de entorno) para activarlo | sin definir |
| `Microsoft:MailSender` | Aplicación de Entra ID que envía el correo por Microsoft Graph (`Instance`, `TenantID`, `ClientId`, `ClientSecret`, `EmailFrom`). Al activarlo hay que informar también `Instance` (`https://login.microsoftonline.com/{0}`) y `EmailFrom` | vacío |
| `Smtp` | Servidor SMTP con el que se envía el correo si `EmailProvider:Provider` es `SMTP` (ver "Integraciones externas"). `Usuario` y `Password` son sensibles (vacíos en `appsettings.json`) | puerto `587` con `StartTls`, con autenticación |
| `LogPerformance` | `Success`/`Errors` → `Enabled` (registrar las requests correctas/con error en `LogPerformanceEntity`) y `SaveContent` (guardar también el contenido de la request) | correctas sin contenido; errores con contenido |
| `SignalR:Enabled` | Registra SignalR y el hub `/IrregularVerbsHub` | `true` |
| `LogsCliente:PeticionesPorMinuto` | Límite de `/api/logs-cliente` (ver "Errores y navegación del cliente" (`docs/dev-standards/frontend.md`)) | `60` |
| `Version` | Versiones admitidas del cliente WebAssembly (ver "Versión del cliente" en `api-cliente.md`) | `[ "20261202" ]` |

**Feature toggles.** Algunas funcionalidades (SignalR, proveedor de correo) se activan o desactivan con secciones de
`appsettings.json` (`SignalR:Enabled`, `EmailProvider:Provider`) y solo se registran en DI cuando están habilitadas. SignalR
(`IrregularVerbsHub`, `UserHubClientsService`, `INotificacionesRealtimeSender`) lo usa la sincronización de la caché entre
clientes WebAssembly (`NotificadorCambiosEntidades`, ver "Sincronización de la caché entre clientes" en
[frontend.md](frontend.md)) y se conserva para otras comunicaciones en tiempo real. El hub exige sesión con la cookie o el
token Bearer (`Identity.Application,Bearer`, como la API). Con `SignalR:Enabled = false` el hub no existe y solo se avisa a los
circuitos de Server.

**Fecha y hora.** El código que necesita la hora actual inyecta `TimeProvider` (registrado como `TimeProvider.System` en
`IrregularVerbs.Infrastructure`), nunca `DateTime.Now`/`UtcNow`. Los tests de integración lo sustituyen por `RelojDePrueba` y
los unit tests lo simulan con `Substitute.For<TimeProvider>()` (`GetUtcNow` y `LocalTimeZone`). Los registros de log
(`MensajeLog`, `EstadisticaUso`) y las altas de cuentas guardan la hora local (`GetLocalNow().DateTime`). El dominio y los
DTO no leen el reloj: quien los crea o publica informa la fecha (p. ej. `DomainEventService` la marca en el evento con
`DomainEvent.MarcarFecha`, y `IrregularVerbsHub` pasa la hora a `UserConnection`).

**Logging.** Se usa `ILogger<T>` de `Microsoft.Extensions.Logging`, configurado en la sección `Logging`. No hay otro
framework de logging.

**Administración de usuarios.** La pantalla `/usuarios` (solo Administrador) y `UsuariosController` (`/api/usuarios`) listan
todas las cuentas y permiten dar de alta (con contraseña inicial si hay usuarios locales; sin ella si no), editar los
datos personales (nombre, apellidos y teléfono: `EditarUsuarioCommand`, `PUT /api/usuarios/{id}`), bloquear,
desbloquear, eliminar (`EliminarUsuarioCommand`, `DELETE /api/usuarios/{id}`), exigir el cambio de contraseña
(`Usuario.DebeCambiarPassword`) y restablecerla. Bloquear y eliminar son independientes: bloquear conserva la cuenta y
eliminar la borra (con sus roles, claims, logins externos y tokens de Identity, en cascada); el Administrador no puede
bloquearse ni eliminarse a sí mismo. Antes de borrar una cuenta (también al borrar la propia desde "Datos personales"),
`Usuario.PrepararBorrado` registra `UsuarioEliminadoEvent`, que se publica antes del `DELETE` (ver "Eventos de dominio
entre agregados"): inicialmente no hay ningún handler y un agregado con una relación real con la cuenta lo atiende
para rechazar el borrado con su propia clave. El listado se filtra en la página por estado ("Activos", por defecto, son
las cuentas no bloqueadas; "Bloqueados"; "Todos"), por rol y por texto. `IRepositoryUsuario` solo tiene las consultas que
no ofrece `UserManager` (`Get` por nombre de usuario y `ListarParaAdministracion`): las altas, modificaciones y borrados
se hacen con `UserManager`. Las contraseñas que se
envían por correo (alta y restablecimiento) las genera siempre `GeneradorPassword` y las envía `ICorreoCredenciales`
(solo con proveedor de correo real; los tests usan `factory.Correo`, que captura la contraseña y la devuelve con
`UltimaPasswordEnviada`). Los commands están en
`IrregularVerbs.Application/AdministracionUsuarios` y usan `UserManager`. Las páginas de cuenta a las que se llega tras
demostrar ser titular de la cuenta ("Confirma tu correo electrónico", "Cambia tu contraseña") se identifican con un token
cifrado de 30 minutos que hereda de `TokenCuenta`, con un propósito distinto por página.

**Roles de las cuentas.** Los roles (el catálogo es el enum `IrregularVerbs.Shared.Rol`; hoy solo `Administrador`) se gestionan solo desde `/usuarios`: el
botón "Roles" de cada cuenta abre un modal (`RolesUsuarioModal`, sobre el componente compartido `ModalBootstrap`, que se
controla con el estado de Blazor y sin JS interop) con un switch por rol. Guarda el conjunto final con
`PUT /api/usuarios/{idUsuario}/roles` (`ActualizarRolesUsuarioCommand`): comprueba todas las reglas antes de escribir nada
y, si alguna rechaza, la cuenta conserva todos sus roles. Los cambios se aplican en el siguiente inicio de sesión o
renovación de token de la persona. Reglas: quien opera no puede retirarse el rol Administrador a sí mismo
(`RolAdministradorPropio`, y el switch aparece desactivado en la cuenta propia), con lo que siempre queda al menos un
administrador. Un rol desconocido rechaza todo el conjunto (`RolDesconocido`).

Para añadir un rol nuevo: un valor en el enum `Rol` (`IrregularVerbs.Shared`; su nombre es el del rol de Identity) y la clave
`Rol<Nombre>` en `Textos.resx`, `Textos.ca.resx` y `Textos.Designer.cs` (la lee `TextosRol`; `RecursoTextosTests` falla,
con el rol y el idioma, si falta). Nada más: el seed de roles (`OpenIddctWorker`), `RolesConocidos` de
`ActualizarRolesUsuarioCommand`, `RolesDisponibles` de `ListarUsuariosAdministracionQuery` y la política del rol salen de
`RolesPlataforma.Todos` y del enum. `Rol.Administrador` es obligatorio (la regla de no retirarse el propio rol y el
administrador inicial dependen de él). Quitar un valor del enum no borra el rol de la BD: ya no se ofrece ni se acepta en
la gestión de roles y se retira al guardar los roles de una cuenta que lo tenga. Si un rol no puede retirarse mientras la cuenta tenga
datos de otro agregado, la regla se comprueba en `ActualizarRolesUsuarioCommand` con una lectura directa del repositorio
de ese agregado (no hace falta un evento: no se modifica el otro agregado).

**Integraciones externas.** El envío de correo (`IEmailClient`, declarado en `IrregularVerbs.Application/Interfaces` e implementado en
`IrregularVerbs.Infrastructure/Mail`) depende de
`EmailProvider:Provider`; con `None` (por defecto) no se envía nada:
- `Microsoft`: Microsoft Graph (`MsGraphEmailSender`) con el flujo `client_credentials` de la aplicación registrada en
  `Microsoft:MailSender`.
- `SMTP`: cualquier servidor SMTP (`SmtpEmailSender`, con MailKit), configurado en la sección `Smtp` (`SmtpSettings`):
  `Host`, `Port`, `Seguridad` (`StartTls` por defecto, `SslOnConnect`, `StartTlsWhenAvailable`, `Auto` o `None`, este
  último solo para un servidor de pruebas local), `RequiereAutenticacion`, `EmailFrom`, `NombreFrom` y `TimeoutSegundos`.
  `Usuario` y `Password` son sensibles: en `appsettings.json` están vacíos y se definen en User Secrets o en el
  `.env` (`Smtp__Usuario`, `Smtp__Password`). Con `RequiereAutenticacion = false` se envía sin autenticarse (relay
  interno) y no se piden. Abre una conexión por correo. `ComprobarConfiguracionObligatoria` (`Program.cs`) no deja
  arrancar si falta `Host`, `EmailFrom`, el usuario o la contraseña (cuando hay autenticación) o `Seguridad` no es válida.

Los dos proveedores reales registran el mismo `IEmailSender<Usuario>` (`IdentityEmailSender`) y `ICorreoCredenciales`:
para las páginas de cuenta y la comprobación de arranque ambos cuentan como "proveedor de correo real". Un proveedor
nuevo implementa `IEmailClient` y se registra en la misma rama de `Program.cs`.
