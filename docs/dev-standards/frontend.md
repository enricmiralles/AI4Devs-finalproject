# Instrucciones de frontend

Instrucciones para trabajar en el cliente Blazor: `IrregularVerbsWeb.Client` (páginas, layout y servicios), los componentes
Razor del host y `IrregularVerbs.Idioma`. Las indicaciones generales (comandos, estructura y capas) están en
[AGENTS.md](../../AGENTS.md); el servidor y el contrato de la API, en [backend.md](backend.md), y los tests, en
[tests.md](tests.md).

## Renderizado y ciclo de vida

**Modos de render.** La app usa `InteractiveAuto` en todas partes por defecto (`Components/App.razor`). Las páginas de
Identity bajo `Components/Account/Pages` se mantienen intencionadamente en renderizado estático del lado servidor (no
interactivo), porque el sign-in/sign-out por cookie de ASP.NET Core Identity necesita una request/response HTTP real,
que no existe en un circuito interactivo.

`HeaderRenderInfo` (`IrregularVerbsWeb.Client/Layout`) es una ayuda de desarrollo: un punto de color que indica en qué modo se
está renderizando el componente que lo contiene (gris: estático; azul: interactivo en Server; verde: interactivo en
WebAssembly; naranja: otro), con el detalle (modo asignado, interactividad y si pasó por el prerender) en el tooltip. Está
en `NavMenu` y en `Home`; en un proyecto real se puede quitar o mostrar solo en desarrollo.

**Versión del cliente.** Quien ya tiene cargado el cliente WebAssembly (una pestaña abierta, o el runtime ya en marcha tras la
navegación mejorada) sigue ejecutando la versión anterior tras un despliegue. Para detectarlo y evitar que un cliente obsoleto
llame a una API que ya cambió:
- `VersionCliente.Actual` (`IrregularVerbsWeb.Client/VersionCliente.cs`, formato `yyyyMMdd`) es una constante compilada en el
  ensamblado que descarga el navegador: no cambia hasta que la persona recarga. **La sube a mano el desarrollador** en cada
  versión que lo justifique (típicamente, cuando cambia la API: DTO, rutas o reglas).
- El `"ApiClient"` del navegador (`VersionClienteHandler`) envía la versión en la cabecera `X-Version-Cliente` en cada llamada a
  `/api/*`. El `"ApiClient"` del host (prerender y circuito de Server) no la envía: lo que se ejecuta en el servidor es siempre lo
  desplegado.
- El servidor admite las versiones de la entrada `Version` de `appsettings.json` (`"Version": [ "20261030" ]`; en Docker y
  variables de entorno, `Version__0`, `Version__1`...). `VersionesCliente` (`IVersionesCliente`) la lee en cada comprobación: un
  cambio de `appsettings.json` se aplica sin reiniciar. La comparación es exacta.
- `FiltroVersionCliente` (en `BaseAPIController`) rechaza una llamada con una versión que no está en la lista: 400
  `peticionInvalida`, `codigoError = "VersionClienteObsoleta"`, `accion = Recargar` (la tabla de errores de "Errores entre la API y el cliente" en `docs/dev-standards/backend.md`) y el cliente
  recarga la página con esa acción. No comprueba las llamadas **sin** la cabecera (tokens Bearer, prerender, clientes anteriores
  a esta comprobación), ni las acciones con `[SinComprobarVersion]` (`VersionController`) o `[SinContratoApi]`. Un 401 o 403
  de `[Authorize]` se produce antes que el rechazo por versión.
- `GET /api/version` (anónimo, nunca rechazado por versión) devuelve `VersionClienteDTO`: la versión del cliente que sirve el
  despliegue (`VersionActual`) y si la del llamante está admitida (`Admitida`).
- `AvisoNuevaVersion` (`Layout/MainLayout.razor`, isla `InteractiveWebAssembly` sin prerender) consulta `GET /api/version` al
  iniciar y cada `Version:IntervaloComprobacionMinutos` (`IrregularVerbsWeb.Client/wwwroot/appsettings.json`, 5 por defecto) y, si
  la versión del despliegue es distinta de la suya, muestra un aviso con un botón que recarga la página. No recarga por su
  cuenta, para no perder un formulario a medias. Si la llamada falla, no muestra nada y reintenta en el siguiente ciclo.
- La aplicación **no arranca** si `VersionCliente.Actual` no está en `Version` (`ComprobarVersionClienteAdmitida` en
  `Program.cs`): rechazaría a sus propios clientes.

Procedimiento de cada despliegue con cambios en la API:
1. Subir `VersionCliente.Actual` a la fecha del despliegue y **añadirla** a `Version` (si no, la app no arranca).
2. Si la API anterior ya no es compatible, quitar de `Version` la versión antigua: sus clientes reciben el rechazo y recargan.
   Si sigue siéndolo, dejarla un tiempo: esos clientes ven el aviso de versión nueva y actualizan cuando quieran, y se quita
   después (sin reiniciar).
3. Con varias instancias, todas comparten la misma lista y la versión nueva se añade antes de retirar la anterior; si no,
   habrá rechazos o avisos intermitentes durante el despliegue.
4. Rollback: volver a añadir a `Version` la versión retirada (sin reiniciar) o desplegar la versión anterior con su lista.

Una persona con un formulario a medias que recibe el rechazo pierde lo escrito (la página se recarga): se asume, porque la
operación ya no podía completarse con ese cliente.

**Errores y navegación del cliente.** Lo que ocurre en el navegador se registra en el servidor a través de
`ClientLogsController` (`/api/logs-cliente`, servicio `IClientLogsService`):
- `POST /api/logs-cliente/errores` (`RegistrarErrorClienteCommand`) guarda un error no controlado en `LogMensajes`
  (`MensajeLog`, tipo `Error`, con el prefijo `[Cliente]`, la ruta, el mensaje y la traza). Lo envía
  `ErrorBoundaryPlataforma` (`IrregularVerbsWeb.Client/Layout`, hereda de `ErrorBoundary`), que además deja el error en la
  consola y muestra un aviso con el `requestId` del registro y un botón "Reintentar" (`Recover`).
- `POST /api/logs-cliente/navegaciones` (`RegistrarNavegacionClienteCommand`) guarda cada navegación en `EstadisticaUso`.
  La envía `RegistroNavegacion`, isla `InteractiveWebAssembly` sin prerender de `MainLayout` (como `AvisoNuevaVersion`)
  que registra la página inicial y cada `NavigationManager.LocationChanged`. No cubre las páginas con `AuthLayout`.
- Las páginas son interactivas una a una y el layout es estático, así que un `ErrorBoundary` en el layout no captura nada:
  toda página interactiva nueva MUST envolver su contenido (después de `<PageTitle>`) con `<ErrorBoundaryPlataforma>`. No
  captura las excepciones del ciclo de vida de la propia página (su `OnInitializedAsync`), solo las de su marcado y sus
  componentes hijos.
- El endpoint es **anónimo** (`[Authorize]` + `[AllowAnonymous]`: autentica la cookie o el token si los hay sin exigirlos).
  El usuario se toma siempre de la sesión (`null` sin ella), nunca del cuerpo. Las rutas se guardan sin consulta ni
  fragmento (pueden llevar datos personales o códigos de un solo uso) y los textos largos se recortan en lugar de
  rechazarse. Tiene un límite de `LogsCliente:PeticionesPorMinuto` peticiones (60 por defecto, ventana fija de un minuto)
  por usuario o, sin sesión, por IP (`LimitePeticionesLogsCliente`, `app.UseRateLimiter()` después de `UseAuthorization`);
  pasado el límite responde 429 sin cuerpo.
- `MensajeLogAdd` y `EstadisticaUsoAdd` siguen siendo para procesos internos: aceptan el usuario en el DTO y no se exponen
  en la API.

**Página de inicio y endpoint autenticado de ejemplo.** `/` (`Home.razor`) muestra una bienvenida y, con sesión, los datos
de la cuenta (`GET /api/mi-cuenta`, `MiCuentaController` → `ObtenerMiCuentaQuery`, sin rol: basta con la sesión de una persona, `[RequiereUsuario]`). Es el
ejemplo mínimo del recorrido completo (controller que devuelve `RespuestaApi<T>`, query de MediatR, DTO, servicio del cliente y página con
`[PersistentState]`) y el endpoint que usan los tests para comprobar "cualquier usuario con sesión".

## Textos, formularios e idioma

**Localización.** `IrregularVerbs.Idioma` ofrece localizers fuertemente tipados basados en `.resx` (`Textos`, `Auth`, `Errores`),
registrados como singletons en `Program.cs`. Los ficheros de recursos tienen una variante por defecto
(`.resx`, español) y otra `.ca.resx` (catalán): al añadir una clave de recurso hay que añadirla en ambos.

Todos los textos nuevos de la plataforma (pantallas, mensajes y claves de error que devuelve la API) van en el recurso
`Textos` (`Recursos/Textos.resx` y `Textos.ca.resx`).
`Errores` solo se usa para los mensajes de error de los atributos de DataAnnotations de los DTO (ver "Formularios, DTO y
validación"): una regla de validación nueva reutiliza una de sus claves o añade una nueva ahí (en `.resx`, `.ca.resx` y
`Errores.Designer.cs`).

Un test de `Tests.IrregularVerbs.UnitTests.Application` (`RecursoTextosTests`) comprueba que `Textos.resx` y `Textos.ca.resx`
tienen las mismas claves y ningún valor vacío. Fuera de `IrregularVerbs.Idioma` el recurso se referencia con el alias
`@using RecursosApp = IrregularVerbs.Idioma.Textos` (en C#: `using RecursosApp = ...;`) y se inyecta
`IStringLocalizer<RecursosApp>`; los `_Imports.razor` no importan el namespace `IrregularVerbs.Idioma` entero, sino sus tipos
con alias. (El recurso se llama `Textos` y no como el proyecto).

**Claves con `nameof`.** Desde Blazor (páginas, componentes, servicios del cliente) las claves de `IStringLocalizer` NO se
escriben como cadena: se usa `nameof(IrregularVerbs.Idioma.Recursos.Textos.<Clave>)` (o `...Recursos.Auth.<Clave>` en
los textos de Identity), para que una clave mal escrita o eliminada del recurso falle al compilar. Al añadir una clave
nueva hay que añadirla también a `Textos.Designer.cs` (se genera con Visual Studio; sin él, se edita a mano). Solo se admite la clave en
una variable cuando es dinámica por naturaleza (`codigoError` que devuelve la API en `ApiServiceBase`, o `Rol{nombre}`
en `TextosRol`); en ese caso los llamadores que la pasan usan `nameof` igualmente.

**Formularios, DTO y validación.** Los formularios del cliente NO definen sus propias clases de modelo: usan como modelo
el DTO de `IrregularVerbs.DTO` que el controller recibe como entrada (`[FromBody]` o `[FromQuery]`), de modo que cliente y
servidor comparten las mismas clases y reglas.
- Cada propiedad del DTO declara `[Display(Name = nameof(<Recurso>.<Clave>), ResourceType = typeof(<Recurso>))]` con el
  recurso `IrregularVerbs.Idioma.Recursos.Textos` (etiqueta) y sus atributos de validación con
  `ErrorMessageResourceName = nameof(Errores.<Clave>)` y `ErrorMessageResourceType = typeof(Errores)`, siempre con
  referencias fuertemente tipadas (`nameof`, `typeof`), nunca con cadenas (ver `CrearUsuarioRequest`, `RegisterInputModel`).
- Los formularios usan `<EditForm Model=...>` con `<DataAnnotationsValidator />`, `OnValidSubmit` y un `<ValidationMessage>`
  por campo (ver el alta de cuenta en `Usuarios.razor`). Si el botón de enviar queda fuera del `EditForm` (pie de un modal,
  final de la página), se le da al `EditForm` un `id` y el botón lo envía con `form="<id>"`; si además hay que validar a
  mano, se usa `EditForm EditContext=...` y el botón llama a `contexto.Validate()` antes de enviar.
- Los servicios del cliente que envían un DTO por `POST`/`PUT` (y los que lo pasan como consulta por `GET`) reciben el DTO
  entero que viene del formulario, no los parámetros sueltos (`UsuariosService.CrearAsync(CrearUsuarioRequest)`).
- Toda regla de validación que DataAnnotations pueda expresar (obligatorio, longitud, formato de email, comparar campos) se
  declara en el DTO. Las reglas que dependen de datos del servidor o de la configuración (unicidad, "hoy" en la zona de
  negocio, orden de fechas, política de contraseña según `LocalUsers`) se siguen validando en el servidor con
  `ValidationException` (ver "Errores entre la API y el cliente" (`docs/dev-standards/backend.md`)): el servidor MUST seguir validando también las que ya
  cubren los atributos, porque la API puede llamarse sin el cliente.
- Un atributo de DTO no debe rechazar lo que la especificación admite (p. ej. un campo de búsqueda que admite un valor
  parcial solo lleva `Required`, aunque sea un email).
- Un campo que solo existe para validar el formulario (`CrearUsuarioRequest.ConfirmarPassword`) lleva `[JsonIgnore]` y no
  viaja al servidor.

**Formularios en modal y pestañas.** Todos los formularios de alta o edición de un registro (crear usuario, roles y los
que se añadan) MUST abrirse en un
`ModalBootstrap`, no incrustados en la página ni en un acordeón: un botón de la página o de la fila abre el modal, los
botones Cancelar/Guardar van en su `Pie` y el de guardar envía el formulario con el atributo `form="<id>"` (o, con
`EditForm EditContext`, validando a mano). Los errores del servidor se muestran dentro del modal, que sigue abierto; al
guardar con éxito se cierra y el mensaje de éxito sale en la página. `ModalBootstrap` admite `Grande="true"` para
formularios largos (`modal-lg` con desplazamiento del cuerpo). Las excepciones son los formularios de búsqueda o filtro
(el filtro de `Usuarios`) y las páginas dedicadas por entero a editar un único registro. Las páginas con varios listados
los separan en pestañas de Bootstrap (`nav nav-tabs`, con `role="tablist"`/`tab`/`tabpanel`) controladas con el estado de
Blazor, sin JS interop, igual que el modal; solo se pinta el panel activo.

**Carga de datos en el prerender (`PersistentState` y `StreamRendering`).** Con `InteractiveAuto` el ciclo de vida de la
página se ejecuta dos veces (prerender en el servidor y render interactivo), así que una carga de la API repetía la llamada.
Criterio:
- Todo dato que una página interactiva pida al servidor al inicializarse MUST guardarse en una propiedad pública con
  `[PersistentState]` (no un campo privado). La propiedad y la guarda MUST llevar un comentario con el motivo (la
  propiedad, que se persiste porque la página se inicializa dos veces; la guarda, que evita repetir la llamada en el render
  interactivo), igual que en las páginas ya adaptadas.
- Si la carga está en `OnInitializedAsync`, la guarda es `if (Lista is null) await CargarAsync();`.
- Si la carga está en `OnParametersSetAsync` (página con parámetro de ruta), la guarda compara el dato persistido con el
  parámetro y no solo con `null` (p. ej. `if (Registro?.Id != RegistroId)`), porque al navegar entre dos rutas de la misma
  página el componente se reutiliza y `OnInitialized` no se repite. Si se persisten varias cosas se añade una clave de
  carga (p. ej. `ClaveCarga`) que solo se informa si todas las cargas han ido bien.
- La propiedad solo se asigna si la carga es correcta; el fallo se anota en un `bool` aparte (`cargaFallida`) y el mensaje en
  `mensajeError`, para que un error del prerender no se persista y el render interactivo lo reintente. Si el nombre natural
  coincide con el de la clase del componente (p. ej. una página `Pedidos.razor`) se usa otro (`ListaPedidos`). Los tipos persistidos MUST ser
  serializables con `System.Text.Json` y estar en `IrregularVerbs.DTO` (los lee el servidor y WebAssembly).
- `[StreamRendering]` (`@attribute [StreamRendering]`) se aplica a las páginas cuyo contenido principal es una tabla o
  rejilla que viene de la API, o cuya llamada puede tardar: el servidor envía enseguida la página con "Cargando…" y completa
  el HTML cuando llega el dato, en vez de bloquear la respuesta. Se combina con `[PersistentState]` y MUST llevar encima un
  comentario `@* ... *@` con el motivo. Aplicado en `Usuarios`; `Home` (un dato pequeño) no lo necesita.
- Las páginas de Identity (`Components/Account`) son de renderizado estático y no se ven afectadas.

**Idioma de la plataforma.** La plataforma se ofrece en español (`es`, por defecto) y catalán (`ca`). Las culturas
soportadas están en un único sitio, `CulturasPlataforma` (`IrregularVerbs.Idioma`), y son culturas neutras: `ca-ES` cae en
`ca` por `FallBackToParentCultures`. El host las resuelve con `UseRequestLocalization` (justo después de
`UseHttpsRedirection`) y solo dos proveedores, en este orden: cookie de cultura y `Accept-Language`; si ninguno encaja,
`es`. No hay proveedor de query string. La cookie **solo** la escribe `GET /Culture/Set` (anónimo, a un año, con
redirección únicamente local): ningún otro código la crea, para que sin elección del usuario mande el navegador. La
cultura de WebAssembly no se guarda en otro almacén: `App.razor` declara `<html lang>` con la cultura de la petición y
`IrregularVerbsWeb.Client/Program.cs` la lee de ahí antes de `RunAsync`, de modo que el prerender y la parte interactiva
usan siempre la misma.

La API (`/api/*`) no usa la cookie ni `Accept-Language`: responde en el idioma de la cabecera `X-Idioma` y, sin ella, en
`es` (ver "Idioma de la API" en `docs/dev-standards/backend.md`). `IdiomaClienteHandler` la añade a cada llamada del
`"ApiClient"` con `CultureInfo.CurrentUICulture`, tanto en WebAssembly como en el host (prerender y circuito de
Server).
