# Instrucciones de frontend

Instrucciones para trabajar en el cliente Blazor: `IrregularVerbsWeb.Client` (páginas, layout y servicios), los componentes
Razor del host y `IrregularVerbs.Idioma`. Las indicaciones generales (comandos, estructura y capas) están en
[AGENTS.md](../../AGENTS.md); la comunicación con la API (DTO, validación, `RespuestaApi`, versión del cliente), en
[api-cliente.md](api-cliente.md); los textos y el idioma, en [localizacion.md](localizacion.md); el servidor, en
[backend.md](backend.md); la autenticación y las
cuentas de usuario, en [autenticacion.md](autenticacion.md), y los tests, en [tests.md](tests.md).

## Renderizado y ciclo de vida

**Modos de render.** La interactividad es por página: el router y el layout (`Components/App.razor`, `MainLayout`) se
renderizan en estático y cada página interactiva declara `@rendermode InteractiveAuto` (p. ej. `Home`, `Usuarios`). Una
página nueva interactiva MUST declararlo. Con `InteractiveAuto`:
- Toda página pasa primero por el **prerender** en el servidor (HTML inmediato, sin interactividad).
- Si el runtime de WebAssembly aún no está descargado (primera visita, o tras un despliegue), la página se vuelve
  interactiva en **Server** (circuito SignalR) mientras se descarga en segundo plano.
- Cuando ya está en caché, las páginas siguientes son interactivas en **WebAssembly**, en el navegador. Una página ya
  interactiva no cambia de modo: el cambio se nota en la siguiente que se cargue.
- Por tanto, el mismo componente se ejecuta en el servidor (prerender y Server) y en el navegador (WebAssembly): vive en
  `IrregularVerbsWeb.Client` y accede a los datos solo a través de los servicios del cliente (ver
  [api-cliente.md](api-cliente.md)), nunca con MediatR ni `DbContext`, y su ciclo de vida se ejecuta dos veces (ver
  "Carga de datos en el prerender").

Las páginas de Identity bajo `Components/Account/Pages` se mantienen intencionadamente en renderizado estático del lado
servidor (no interactivo), porque el sign-in/sign-out por cookie de ASP.NET Core Identity necesita una request/response
HTTP real, que no existe en un circuito interactivo. Las islas que solo tienen sentido en el navegador
(`AvisoNuevaVersion`, `RegistroNavegacion`) usan `InteractiveWebAssembly` sin prerender.

`HeaderRenderInfo` (`IrregularVerbsWeb.Client/Layout`) es una ayuda de desarrollo: un punto de color que indica en qué modo se
está renderizando el componente que lo contiene (gris: estático; azul: interactivo en Server; verde: interactivo en
WebAssembly; naranja: otro), con el detalle (modo asignado, interactividad y si pasó por el prerender) en el tooltip. Está
en `NavMenu` y en `Home`; en un proyecto real se puede quitar o mostrar solo en desarrollo.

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

## Formularios y carga de datos

**Comunicación con la API, textos e idioma.** Los servicios del cliente, los DTO compartidos como modelo de los
formularios, la validación con DataAnnotations, el envoltorio `RespuestaApi<T>`/`RespuestaApi` y la versión del cliente
están en [api-cliente.md](api-cliente.md). Los recursos de textos, las claves con `nameof` y el idioma de la plataforma,
en [localizacion.md](localizacion.md).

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
