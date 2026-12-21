# Instrucciones de comunicación entre el cliente y la API

Cómo se comunican el cliente Blazor (`IrregularVerbsWeb.Client`) y el servidor: servicios del cliente, DTO compartidos,
validación con DataAnnotations, envoltorio de las respuestas (`RespuestaApi<T>`/`RespuestaApi`), errores y versión del
cliente. Las indicaciones generales están en [AGENTS.md](../../AGENTS.md); el resto del servidor, en
[backend.md](backend.md); el resto del cliente, en [frontend.md](frontend.md); los textos y el idioma, en
[localizacion.md](localizacion.md), y los tests, en [tests.md](tests.md).

## Servicios del cliente

`IrregularVerbsWeb.Client` (WASM) referencia `IrregularVerbs.DTO` e `IrregularVerbs.Idioma` (los textos): nunca toca
Domain/Application/Infrastructure directamente. Todo el acceso a datos desde el cliente pasa por los servicios del cliente, que llaman a los controllers `/api/*`. Cada controller tiene
su propio servicio en `IrregularVerbsWeb.Client/Services` (interfaz `I<Nombre>Service` con todas las llamadas a los
endpoints de ese controller e implementación `<Nombre>Service`; p. ej. `IUsuariosService` para `UsuariosController`),
registrado en `RegistroServiciosCliente.AddServiciosCliente`, que usan los `Program.cs` del cliente y del host (los servicios
con caché de datos maestros se registran distinto en cada lado, ver "Carga de datos en el prerender" en
[frontend.md](frontend.md)). Todos heredan de `ApiServiceBase`, que centraliza el tratamiento de
errores y devuelve a la página el envoltorio de la API (`RespuestaApi<T>` / `RespuestaApi`, ver "Errores entre la API y
el cliente"). Si la pestaña o el circuito está conectado a la sincronización de la caché, `ApiServiceBase` añade a cada
llamada la cabecera `X-Conexion-Sincronizacion` (`ConexionSincronizacion`), con la que el servidor no le avisa de sus propios
cambios (ver "Sincronización de la caché entre clientes" en [frontend.md](frontend.md)).

## DTO compartidos y validación

**Formularios, DTO y validación.** Los formularios del cliente NO definen sus propias clases de modelo: usan como modelo
el DTO de `IrregularVerbs.DTO` que el controller recibe como entrada (`[FromBody]` o `[FromQuery]`), de modo que cliente y
servidor comparten las mismas clases y reglas. En `main` los ejemplos son los formularios de cuentas (`CrearUsuarioRequest`,
`RegisterInputModel`); el de un CRUD completo con DTO, DataAnnotations con recursos y formulario en un modal (`ModalBootstrap` en esa rama, el
equivalente de `Modal`) (`GuardarClienteRequest`, `GuardarTareaRequest` y las páginas `Clientes` y `Tareas`) está en la rama
[`Estructura-código-inicial---Carga-brownfield`](https://github.com/enricmiralles/AI4Devs-finalproject/tree/Estructura-c%C3%B3digo-inicial---Carga-brownfield) (ver
"Rama de referencia con los agregados de demostración" en [backend.md](backend.md#rama-de-referencia-con-los-agregados-de-demostración)).
- Cada propiedad del DTO declara `[Display(Name = nameof(<Recurso>.<Clave>), ResourceType = typeof(<Recurso>))]` con el
  recurso `IrregularVerbs.Idioma.Recursos.Textos` (etiqueta) y sus atributos de validación con
  `ErrorMessageResourceName = nameof(Errores.<Clave>)` y `ErrorMessageResourceType = typeof(Errores)`, siempre con
  referencias fuertemente tipadas (`nameof`, `typeof`), nunca con cadenas (ver `CrearUsuarioRequest`, `RegisterInputModel`).
- Los formularios usan `<EditForm Model=...>` con `<DataAnnotationsValidator />`, `OnValidSubmit` y un `<ValidationMessage>`
  por campo, que pintan los componentes `CampoTexto` y `CampoCasilla` (ver "Estilos y componentes de la interfaz" en
  [frontend.md](frontend.md) y el alta de cuenta en `Usuarios.razor`). Si el botón de enviar queda fuera del `EditForm` (pie de un modal,
  final de la página), se le da al `EditForm` un `id` y el botón lo envía con `form="<id>"`; si además hay que validar a
  mano, se usa `EditForm EditContext=...` y el botón llama a `contexto.Validate()` antes de enviar.
- Los servicios del cliente que envían un DTO por `POST`/`PUT` (y los que lo pasan como consulta por `GET`) reciben el DTO
  entero que viene del formulario, no los parámetros sueltos (`UsuariosService.CrearAsync(CrearUsuarioRequest)`).
- Toda regla de validación que DataAnnotations pueda expresar (obligatorio, longitud, formato de email, comparar campos) se
  declara en el DTO. Las reglas que dependen de datos del servidor o de la configuración (unicidad, "hoy" en la zona de
  negocio, orden de fechas, política de contraseña según `LocalUsers`) se siguen validando en el servidor con
  `ValidationException` (ver "Errores entre la API y el cliente"): el servidor MUST seguir validando también las que ya
  cubren los atributos, porque la API puede llamarse sin el cliente.
- Un atributo de DTO no debe rechazar lo que la especificación admite (p. ej. un campo de búsqueda que admite un valor
  parcial solo lleva `Required`, aunque sea un email).
- Un campo que solo existe para validar el formulario (`CrearUsuarioRequest.ConfirmarPassword`) lleva `[JsonIgnore]` y no
  viaja al servidor.

## Respuestas y errores

**Errores entre la API y el cliente.** Toda respuesta con cuerpo de `/api/*` es un envoltorio común
(`IrregularVerbs.DTO.Respuestas`): `RespuestaApi` (`success`, `requestId`, `error`) y `RespuestaApi<T>` (añade `data`). El
`requestId` es el identificador de la petición que `LogPerformanceBehaviour` guarda en el log
(`ILogPerformanceRequestIdentifier`), en toda respuesta y no solo en los errores, para poder cruzarla con su traza.
`error` es polimórfico con discriminador `type`: `peticionInvalida` (`RespuestaPeticionInvalida`: `codigoError`,
`mensaje`, `accion`) o `errorInesperado` (`RespuestaError`, sin detalle técnico).

Los controllers `/api/*` heredan de `BaseAPIController` (`IrregularVerbsWeb/Controllers`), cuyo constructor no pide nada (los
controllers solo inyectan `IMediator`). Reglas de las acciones:
- Declaran el tipo final: `Task<RespuestaApi<T>>` o `Task<RespuestaApi>` (sin datos), y lo construyen con los helpers
  `this.Respuesta(datos)` / `this.Respuesta()`, que informan `requestId`. Nada se envuelve de forma implícita.
- MUST NOT llevar `try`/`catch`: `FiltroErroresApi` (`IAsyncExceptionFilter`, aplicado a `BaseAPIController`) convierte
  cualquier excepción en la respuesta del contrato. No se devuelven errores de otra forma (ni `BadRequest(...)` a mano ni
  `StatusCode(...)`).
- Una operación sin datos responde 200 con `RespuestaApi` (`success = true`, sin `data`), nunca 204.
- Documentan con `[ProducesResponseType<RespuestaApi<T>>(200)]` (o `<RespuestaApi>`) y `[ProducesResponseType<RespuestaApi>]` en
  400/500: ApiExplorer ignora el tipo de la firma en cuanto hay algún `ProducesResponseType`.
- `ContratoApiConvencionTests` (en `Tests.IrregularVerbs.IntegrationTests`, corre con los unit tests) falla e indica
  controller y acción si una acción de un `BaseAPIController` sin `[SinContratoApi]` no devuelve el envoltorio.
- **Comprobación de la versión del cliente.** `BaseAPIController` aplica también `FiltroVersionCliente`: toda llamada a
  una acción de `/api/*` que lleve la cabecera `X-Version-Cliente` se rechaza, antes de ejecutar la acción, si esa versión
  no está en la entrada `Version` de la configuración. Un controller nuevo que herede de `BaseAPIController` la tiene sin
  hacer nada. Solo quedan fuera las llamadas sin la cabecera (tokens Bearer, prerender) y las acciones con
  `[SinComprobarVersion]` o `[SinContratoApi]`. Cualquier cambio de la API (DTO, rutas o reglas) MUST seguir el
  procedimiento de despliegue de "Versión del cliente".

`LogPerformanceBehaviour` registra cualquier excepción de una request y la envuelve en `RegisterdException`;
`FiltroErroresApi` la desenvuelve con `GetBaseException()` y responde así (todas con `success = false` y `requestId`, salvo
401 y 403, que no llevan cuerpo):

| Excepción de origen | Código HTTP | Cuerpo |
|---|---|---|
| `UnauthorizedAccessException` | 401 | ninguno |
| `IrregularVerbs.Shared.Exceptions.ForbidenException` (la lanza `AuthorizationBehaviour`) | 403 | ninguno |
| `IrregularVerbs.Shared.Exceptions.ValidationException` | 400 | `error.type = "peticionInvalida"`: `codigoError`, `mensaje`, `accion` (`Mensaje` o `Recargar`) |
| Timeout (de la conexión, del comando o `statement_timeout`) o interbloqueo de PostgreSQL | 400 | `error.type = "peticionInvalida"` con `codigoError = "SQL_Error_Timeout"` |
| Cliente WebAssembly de una versión no admitida (no es una excepción: lo responde `FiltroVersionCliente` antes de ejecutar la acción) | 400 | `error.type = "peticionInvalida"` con `codigoError = "VersionClienteObsoleta"` y `accion = "Recargar"` (ver "Versión del cliente") |
| Cualquier otra | 500 | `error.type = "errorInesperado"`; el `requestId` es el de la petición registrada (si no pasó por MediatR, el filtro la registra con `LogPerformanceAdd`) |

`[SinContratoApi]` (`IrregularVerbsWeb/Controllers`, en una acción o en un controller) excluye una operación del contrato: el filtro
no actúa sobre ella y responde con su propio formato. Solo para un consumidor que no puede leer el envoltorio (un fichero
servido a un `<img>` o un enlace de descarga; el webhook de un sistema externo con su propio formato, p. ej. la validación
de suscripciones de Microsoft Graph). La acción excluida MUST tratar sus propios errores y cada uso MUST documentarse
aquí. Los endpoints de OpenIddict, Identity, los callbacks de proveedores externos y
`/Culture/Set` no heredan de `BaseAPIController`, así que no cambian de formato.

Reglas:
- Las reglas de negocio, tanto en las entidades de dominio como en los handlers, MUST lanzar `ValidationException` con
  `Codigo` igual a la **clave del recurso a traducir** (no un texto) y `Mensaje` vacío, salvo que haga falta un texto
  alternativo para cuando la clave no exista o un detalle que no se puede expresar con una clave (los errores de Identity
  de `UsuarioNoCreado` y `UsuarioNoActualizado`): ese texto se genera ya traducido, en el idioma de la petición. La excepción MUST NOT llevar excepción interna: `GetBaseException()`
  devolvería la interna y se perdería la clave.
- Para un recurso que no existe o que no pertenece al usuario se lanza `ValidationException` con una clave del tipo
  `<Entidad>NoEncontrada` (400), igual en ambos casos para no revelar la existencia de datos ajenos (p. ej.
  `UsuarioNoEncontrado`). No se responde 404. Si algún día hace falta un endpoint público que sirva un fichero a un
  `<img>` (que no puede interpretar un cuerpo de error), se marca con `[SinContratoApi]`, se responde 404 con el cuerpo
  vacío usando `Response.StatusCode` y `EmptyResult` (ni `NotFound()` ni `StatusCode(404)`: `[ApiController]` los convierte
  en un `ProblemDetails` con cuerpo; por eso `FiltroErroresApi` responde así los 401 y 403) y se documenta aquí.
- El servidor no traduce las claves de error: **traduce el cliente**. Los servicios del cliente devuelven a la página el
  envoltorio (`RespuestaApi<T>` / `RespuestaApi`) y tratan las respuestas no correctas de forma común: 400 traduce
  `codigoError` con el localizer del recurso y le añade `mensaje` como detalle si llega (usa solo `mensaje` si la clave no
  existe o viene vacía; si `accion` es
  `Recargar`, recarga la página); 401 lleva al inicio de sesión; 403 muestra un mensaje de falta de permiso; 500 muestra un
  mensaje genérico con el `requestId`. `ApiServiceBase` informa `StatusCode` y `Mensaje` (ya traducido), dos propiedades
  de `RespuestaApi` con `[JsonIgnore]` que no viajan por la red, y construye la respuesta cuando el servidor no envía cuerpo
  (401, 403) o la llamada no llega (`StatusCode = null`). Las páginas leen `Success`, `Data` y `Mensaje`.
- Toda clave que pueda devolver la API (incluida `SQL_Error_Timeout`) MUST existir en el `.resx` por defecto y en el
  `.ca.resx` del recurso que use el cliente.
- `SuppressModelStateInvalidFilter` está activado: `[ApiController]` no responde por su cuenta a un modelo inválido, y
  la validación MUST hacerse con `ValidationException`.
- La cookie de Identity MUST NOT redirigir las peticiones a `/api/*`: sin sesión responde 401 y sin permiso 403, sin
  cabecera `Location` (eventos `OnRedirectToLogin` y `OnRedirectToAccessDenied` en `AddIdentityCookies`). Las páginas
  de cuenta y las páginas Blazor conservan la redirección a `/Account/Login` y `/Account/AccessDenied`.

## Versión del cliente

**Versión del cliente.** Quien ya tiene cargado el cliente WebAssembly (una pestaña abierta, o el runtime ya en marcha tras la
navegación mejorada) sigue ejecutando la versión anterior tras un despliegue. Para detectarlo y evitar que un cliente obsoleto
llame a una API que ya cambió:
- `VersionCliente.Actual` (`IrregularVerbsWeb.Client/VersionCliente.cs`, formato `yyyyMMdd`) es una constante compilada en el
  ensamblado que descarga el navegador: no cambia hasta que la persona recarga. **La sube a mano el desarrollador** en cada
  versión que lo justifique (típicamente, cuando cambia la API: DTO, rutas o reglas).
- El `"ApiClient"` del navegador (`VersionClienteHandler`) envía la versión en la cabecera `X-Version-Cliente` en cada llamada a
  `/api/*`. El `"ApiClient"` del host (prerender y circuito de Server) no la envía: lo que se ejecuta en el servidor es siempre lo
  desplegado.
- El servidor admite las versiones de la entrada `Version` de `appsettings.json` (p. ej. `"Version": [ "yyyyMMdd" ]`; en Docker y
  variables de entorno, `Version__0`, `Version__1`...). `VersionesCliente` (`IVersionesCliente`) la lee en cada comprobación: un
  cambio de `appsettings.json` se aplica sin reiniciar. La comparación es exacta.
- `FiltroVersionCliente` (en `BaseAPIController`) rechaza una llamada con una versión que no está en la lista: 400
  `peticionInvalida`, `codigoError = "VersionClienteObsoleta"`, `accion = Recargar` (la tabla de errores de "Errores entre la API y el cliente") y el cliente
  recarga la página con esa acción. No comprueba las llamadas **sin** la cabecera (tokens Bearer, prerender, clientes anteriores
  a esta comprobación), ni las acciones con `[SinComprobarVersion]` (`VersionController`) o `[SinContratoApi]`. Un 401 o 403
  de `[Authorize]` se produce antes que el rechazo por versión.
- `GET /api/version` (anónimo, nunca rechazado por versión) devuelve `VersionClienteDTO`: la versión del cliente que sirve el
  despliegue (`VersionActual`) y si la del llamante está admitida (`Admitida`).
- `AvisoNuevaVersion` (componente de `Layout/MainLayout.razor`, con el modo del router) consulta `GET /api/version` tras el
  primer render interactivo (no en el prerender) y cada `Version:IntervaloComprobacionMinutos` (`IrregularVerbsWeb.Client/wwwroot/appsettings.json`, 5 por defecto) y, si
  la versión del despliegue es distinta de la suya, muestra un aviso con un botón que recarga la página. No recarga por su
  cuenta, para no perder un formulario a medias. Si la llamada falla, no muestra nada y reintenta en el siguiente ciclo. En
  Server la versión del cliente es siempre la desplegada, así que el aviso solo puede aparecer en WebAssembly.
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

## Ejemplo del recorrido completo

**Página de inicio y endpoint autenticado de ejemplo.** `/` (`Home.razor`) muestra una bienvenida y, con sesión, los datos
de la cuenta (`GET /api/mi-cuenta`, `MiCuentaController` → `ObtenerMiCuentaQuery`, sin rol: basta con la sesión de una persona, `[RequiereUsuario]`). Es el
ejemplo mínimo del recorrido completo (controller que devuelve `RespuestaApi<T>`, query de MediatR, DTO, servicio del cliente y página con
`[PersistentState]`) y el endpoint que usan los tests para comprobar "cualquier usuario con sesión".
