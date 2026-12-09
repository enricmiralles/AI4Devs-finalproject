# Instrucciones de frontend

Instrucciones para trabajar en el cliente Blazor: `IrregularVerbsWeb.Client` (páginas, layout y servicios), los componentes
Razor del host y `IrregularVerbs.Idioma`. Las indicaciones generales (comandos, estructura y capas) están en
[AGENTS.md](../../AGENTS.md); la comunicación con la API (DTO, validación, `RespuestaApi`, versión del cliente), en
[api-cliente.md](api-cliente.md); los textos y el idioma, en [localizacion.md](localizacion.md); el servidor, en
[backend.md](backend.md); la autenticación y las
cuentas de usuario, en [autenticacion.md](autenticacion.md), y los tests, en [tests.md](tests.md).

## Renderizado y ciclo de vida

**Modos de render.** El router es interactivo de forma global (ver [ADR-T-0002](adr-tecnico.md#adr-t-0002-router-interactivo-global-y-caché-persistida-de-datos-maestros)):
`Components/App.razor` asigna `InteractiveAuto`, con prerender, a `<Routes>` y `<HeadOutlet>` (`PageRenderMode`). Las páginas,
el layout (`MainLayout`, `NavMenu`) y sus componentes heredan ese modo: una página nueva MUST NOT declarar `@rendermode`, y
un componente hijo no puede cambiarlo. Con `InteractiveAuto`:
- Una **carga completa** (entrada, recarga, vuelta desde una página de Identity) pasa primero por el **prerender** en el
  servidor (HTML inmediato, sin interactividad) y después se vuelve interactiva.
- Si el runtime de WebAssembly aún no está descargado (primera visita, o tras un despliegue), la app es interactiva en
  **Server** (circuito SignalR) mientras se descarga en segundo plano, y sigue en Server hasta la siguiente carga completa.
- Cuando ya está en caché, la carga completa es interactiva en **WebAssembly**, en el navegador.
- La **navegación** entre páginas se hace en el navegador (WebAssembly) o en el circuito (Server), sin volver a pedir la página
  al servidor: no hay prerender.
- Por tanto, el mismo componente se ejecuta en el servidor (prerender y Server) y en el navegador (WebAssembly): vive en
  `IrregularVerbsWeb.Client` y accede a los datos solo a través de los servicios del cliente (ver
  [api-cliente.md](api-cliente.md)), nunca con MediatR ni `DbContext`, y en una carga completa su ciclo de vida se ejecuta
  dos veces (ver "Carga de datos en el prerender").

Las páginas de Identity (`Components/Account/Pages`, `[ExcludeFromInteractiveRouting]` en su `_Imports.razor`) y la página
`Error` quedan fuera del router interactivo y se renderizan en estático en el servidor: el sign-in/sign-out por cookie de
ASP.NET Core Identity necesita una request/response HTTP real, que no existe en un circuito interactivo, y `Error` lee el
`HttpContext`. Pasar de una de ellas a una página interactiva es una carga completa. Una página nueva que necesite el
`HttpContext` MUST llevar `[ExcludeFromInteractiveRouting]`.

Los componentes del layout que trabajan sin pintar nada en el prerender (`AvisoNuevaVersion`, `RegistroNavegacion`) empiezan
en `OnAfterRenderAsync(firstRender)`, que solo se ejecuta en el render interactivo, y no en `OnInitialized`, que también se
ejecuta en el prerender. No usan campos estáticos: en Server se compartirían entre todos los circuitos.

`HeaderRenderInfo` (`IrregularVerbsWeb.Client/Layout`) es una ayuda de desarrollo: un punto de color que indica en qué modo se
está renderizando el componente que lo contiene (gris: estático; azul: interactivo en Server; verde: interactivo en
WebAssembly; naranja: otro), con el detalle (modo asignado, interactividad y si pasó por el prerender) en el tooltip. Está
en `NavMenu` y en las páginas; los tests E2E lo usan para saber si la pestaña ya se ejecuta en WebAssembly
(`E2ETestBase.PrepararWebAssemblyAsync`). En un proyecto real se puede mostrar solo en desarrollo, ajustando antes esos tests.

**Errores y navegación del cliente.** Lo que ocurre en el navegador se registra en el servidor a través de
`ClientLogsController` (`/api/logs-cliente`, servicio `IClientLogsService`):
- `POST /api/logs-cliente/errores` (`RegistrarErrorClienteCommand`) guarda un error no controlado en `LogMensajes`
  (`MensajeLog`, tipo `Error`, con el prefijo `[Cliente]`, la ruta, el mensaje y la traza). Lo envía
  `ErrorBoundaryPlataforma` (`IrregularVerbsWeb.Client/Layout`, hereda de `ErrorBoundary`), que además deja el error en la
  consola y muestra un aviso con el `requestId` del registro y un botón "Reintentar" (`Recover`).
- `POST /api/logs-cliente/navegaciones` (`RegistrarNavegacionClienteCommand`) guarda cada navegación en `EstadisticaUso`.
  La envía `RegistroNavegacion`, componente de `MainLayout` (como `AvisoNuevaVersion`) que registra la página inicial y
  cada `NavigationManager.LocationChanged`, en Server y en WebAssembly. No cubre las páginas con `AuthLayout`.
- `ErrorBoundaryPlataforma` está en `MainLayout`, alrededor de `@Body`: como el layout es interactivo, captura los errores de
  todas las páginas (incluido su `OnInitializedAsync`) y de sus componentes hijos. Se recupera al navegar
  (`MainLayout.OnParametersSet` llama a `Recover`), para que el aviso de una página no se quede en la siguiente. Las páginas
  no lo repiten. No cubre las páginas estáticas (Identity, `Error`).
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

**Carga de datos en el prerender (`PersistentState`, caché de los servicios y `StreamRendering`).** En una carga completa
el ciclo de vida de la página se ejecuta dos veces (prerender en el servidor y render interactivo), así que una carga de la
API repetiría la llamada; al navegar, en cambio, no hay prerender. Cada dato que una página pide al inicializarse MUST
clasificarse en uno de estos dos tipos:
- **Datos de la página** (consultas puntuales o específicas de esa página): se persisten en la página con
  `[PersistentState]`, con las reglas de abajo. Se vuelven a pedir cada vez que se navega a la página.
- **Datos generales o maestros** (los que se reutilizan en varias páginas: catálogos, listas para desplegables...): los
  guarda en caché el servicio del cliente y la página no los persiste (ni `[PersistentState]` ni guarda): los pide siempre
  al servicio, que llama a la API solo la primera vez. Hoy ningún servicio de `main` lo hace; el ejemplo completo es el
  listado de clientes (`IClientesService.ListarAsync`, que usan las páginas `Clientes` y `Tareas`) de la rama [`Estructura-código-inicial---Carga-brownfield`](https://github.com/enricmiralles/AI4Devs-finalproject/tree/Estructura-c%C3%B3digo-inicial---Carga-brownfield)
  (ver "Rama de referencia con los agregados de demostración" en [backend.md](backend.md#rama-de-referencia-con-los-agregados-de-demostración)). Reglas del servicio:
  - Implementa `IServicioConCache` (`LimpiarCache`) y guarda el dato en una propiedad pública con `[PersistentState]`,
    serializable con `System.Text.Json`. El host lo registra con `RegisterPersistentService<IServicio>(RenderMode.InteractiveAuto)`
    (`AddRazorComponents` en `Program.cs`): lo que el prerender deja en esa propiedad llega a la instancia interactiva, así
    que una carga completa solo llama una vez a la API.
  - Se registra en `RegistroServiciosCliente.AddServiciosCliente`: scoped en el host (una instancia por petición o por
    circuito) y **singleton en WebAssembly** (la persistencia de servicios los resuelve desde el contenedor raíz y, con scoped,
    WebAssembly no arranca: `DirectScopedResolvedFromRootException`), y también como `IServicioConCache`.
  - Guarda la llamada en curso (`Task`), para que dos componentes que piden el dato a la vez no hagan dos llamadas, y no
    guarda los errores (la siguiente consulta lo reintenta).
  - Vacía la caché tras sus escrituras correctas y tras las de otros servicios que la dejen desactualizada (p. ej.
    `TareasService.CrearAsync` en la rama de referencia, porque crear una tarea puede activar su cliente). Los cambios de otras personas solo se ven
    tras una carga completa, salvo que la entidad esté sincronizada (ver "Sincronización de la caché entre clientes").
  - El cierre de sesión (`NavMenu`) llama a `LimpiarCache` de todos los `IServicioConCache`: en WebAssembly son singleton y
    conservarían los datos de la persona que sale.

Reglas de los datos de la página:
- Todo dato de la página que una página pida al servidor al inicializarse MUST guardarse en una propiedad pública con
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
  el HTML cuando llega el dato, en vez de bloquear la respuesta. Solo actúa en el prerender de una carga completa. Se combina
  con `[PersistentState]` o con la caché del servicio y MUST llevar encima un comentario `@* ... *@` con el motivo. Aplicado
  en `Usuarios` (y en `Clientes` y `Tareas` de la rama de referencia); `Home` (un dato pequeño) no lo necesita.
- Las páginas de Identity (`Components/Account`) son de renderizado estático y no se ven afectadas.

**Sincronización de la caché entre clientes.** El servidor avisa a los clientes conectados de los cambios de las entidades que
guardan en caché, para que la vacíen y los cambios de otras personas se vean al navegar, sin recargar (ver
[ADR-T-0003](adr-tecnico.md#adr-t-0003-invalidación-de-la-caché-del-cliente-coordinada-por-el-servidor-con-eventos-de-dominio-y-signalr)).
Es opcional por entidad y hoy no está activada para ninguna: `main` conserva toda la infraestructura (pasos 3 y 4, con
`EntidadSincronizada` vacío) y el ejemplo completo, con la entidad `Clientes`, está en la rama [`Estructura-código-inicial---Carga-brownfield`](https://github.com/enricmiralles/AI4Devs-finalproject/tree/Estructura-c%C3%B3digo-inicial---Carga-brownfield)
(ver "Rama de referencia con los agregados de demostración" en [backend.md](backend.md#rama-de-referencia-con-los-agregados-de-demostración); los nombres de los pasos 1 y 2 son los de esa rama). Recorrido del aviso:
1. **Dominio.** El agregado registra un evento de cambio en cada alta, modificación o baja, con `TipoCambioEntidad`
   (`ClienteCambiadoEvent`, en el constructor, `Editar`, `ActivarSiEsPotencial` y `PrepararBorrado`). Si el id se asigna al
   guardar, el evento lo lee del agregado al tratarse (se publica después de `SaveChanges`).
2. **Aplicación.** Un handler (`ClienteCambiadoEventHandler`) crea el `CambioEntidadDto` (`EntidadSincronizada`, id y tipo) y
   lo encola con `IAccionesPostCommit` para enviarlo con `INotificadorCambiosEntidades`. MUST NOT enviarlo directamente:
   solo se avisa si la transacción se confirma (una baja rechazada no avisa).
3. **Infraestructura.** `NotificadorCambiosEntidades` lo envía a los clientes WebAssembly por el hub `IrregularVerbsHub`
   (método `EntidadCambiada`, solo con `SignalR:Enabled`) y a los circuitos de Server del proceso por
   `CanalCambiosEntidadesLocal` (un circuito ya está en el servidor y no se conecta al hub). En los dos excluye la conexión
   que hizo la petición, identificada por la cabecera `X-Conexion-Sincronizacion` (`ContratoSincronizacionCache`).
4. **Cliente.** El componente `SincronizacionCache` de `MainLayout` arranca, tras el primer render interactivo y solo con
   sesión, el `IReceptorCambiosEntidades` del modo en que se ejecuta: `ReceptorCambiosEntidadesSignalR` (WebAssembly,
   singleton) o `ReceptorCambiosEntidadesServidor` (host, scoped por circuito). Al recibir un aviso, `InvalidadorCaches` llama a
   `LimpiarCache` de los servicios cuya `EntidadesSincronizadas` contiene la entidad. El id de la conexión lo guarda
   `ConexionSincronizacion` y lo añade `ApiServiceBase` a cada llamada.

Reglas:
- Solo invalida: la página que ya muestra el dato no se repinta; lo verá al volver a pedirlo al servicio (al navegar).
- Quien hace el cambio no recibe su aviso: el servicio MUST seguir vaciando su caché tras sus propias escrituras y tras las
  de otros servicios que la afecten.
- En WebAssembly, si no consigue conectar al hub lo reintenta tres veces y desiste (la caché funciona sin avisos hasta la
  siguiente carga completa). Al reconectar tras un corte vacía todas las cachés sincronizadas, porque ha podido perder avisos.
- Sin backplane de SignalR, con varias instancias del servidor cada una solo avisa a sus conexiones.
- Para sincronizar otra entidad: un valor en `EntidadSincronizada` (`IrregularVerbs.Shared`), el evento de cambio en su
  agregado, su handler en `Application/<Agregado>/EventHandlers` (como `ClienteCambiadoEventHandler`) y la entidad en
  `EntidadesSincronizadas` del servicio del cliente que la guarda. Un servicio con caché que no se sincroniza devuelve una
  colección vacía.
