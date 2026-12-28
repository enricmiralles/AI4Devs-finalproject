# ADR — Decisiones técnicas y de arquitectura

Registro de decisiones técnicas en formato [MADR](https://adr.github.io/madr/). Todas las decisiones están en este
documento, cada una en su propia sección (`## ADR-T-nnnn: <título>`). Es de solo añadir: una decisión aceptada no se
modifica nunca; si se sustituye, se añade una nueva y en la original solo se cambia su **Estado** a
`Sustituida por ADR-T-nnnn`. Reglas completas en "Reglas de los ADR" de [documentacion.md](../documentacion.md).

## Índice

| ID | Título | Fecha | Estado |
|---|---|---|---|
| [ADR-T-0000](#adr-t-0000-plataforma-net-10-con-blazor-web-app-en-servidor-y-cliente) | Plataforma .NET 10 con Blazor Web App en servidor y cliente | 2026-10-01 | Aceptada |
| [ADR-T-0001](#adr-t-0001-despliegue-único-en-contenedor-de-frontend-backend-y-servidor-openid-connect) | Despliegue único en contenedor de frontend, backend y servidor OpenID Connect | 2026-10-01 | Aceptada |
| [ADR-T-0002](#adr-t-0002-router-interactivo-global-y-caché-persistida-de-datos-maestros) | Router interactivo global y caché persistida de datos maestros | 2026-12-02 | Aceptada |
| [ADR-T-0003](#adr-t-0003-invalidación-de-la-caché-del-cliente-coordinada-por-el-servidor-con-eventos-de-dominio-y-signalr) | Invalidación de la caché del cliente coordinada por el servidor con eventos de dominio y SignalR | 2026-12-02 | Aceptada |
| [ADR-T-0004](#adr-t-0004-alta-de-cuentas-sin-autorregistro-con-la-autenticación-existente) | Alta de cuentas sin autorregistro con la autenticación existente | 2026-12-04 | Aceptada |
| [ADR-T-0005](#adr-t-0005-estado-de-la-cuenta-activainactiva-separado-del-bloqueo-de-identity) | Estado de la cuenta (activa/inactiva) separado del bloqueo de Identity | 2026-12-13 | Aceptada |
| [ADR-T-0006](#adr-t-0006-los-enlaces-de-los-correos-se-construyen-con-serverbaseurl-no-con-el-host-de-la-petición) | Los enlaces de los correos se construyen con `Server:BaseURL`, no con el host de la petición | 2026-12-13 | Aceptada |
| [ADR-T-0007](#adr-t-0007-el-bloqueo-indefinido-del-administrador-se-sustituye-por-la-cuenta-inactiva) | El bloqueo indefinido del administrador se sustituye por la cuenta inactiva | 2026-12-13 | Aceptada |
| [ADR-T-0008](#adr-t-0008-tailwind-css-compilado-con-npm-en-lugar-de-bootstrap-con-los-estilos-en-tres-capas) | Tailwind CSS compilado con npm en lugar de Bootstrap, con los estilos en tres capas | 2026-12-21 | Aceptada |
| [ADR-T-0009](#adr-t-0009-los-días-de-las-rondas-se-calculan-en-una-zona-horaria-configurable-no-en-la-del-servidor) | Los días de las rondas se calculan en una zona horaria configurable, no en la del servidor | 2026-12-28 | Aceptada |

## Decisiones

<!-- Cada decisión nueva se añade aquí, al final de las anteriores, copiando la plantilla del final del documento. -->

## ADR-T-0000: Plataforma .NET 10 con Blazor Web App en servidor y cliente

- **Estado:** Aceptada
- **Fecha:** 2026-10-01
- **Decisores:** Responsable técnico del proyecto

### Contexto y planteamiento del problema

Es una decisión de empresa, no solo de este proyecto: la plataforma (lenguaje y framework de servidor y frontend web) se
elige valorando los proyectos que la empresa desarrolla habitualmente y las competencias de su equipo de desarrollo. Es
la decisión de partida: las demás decisiones técnicas se toman sobre ella. ¿Con qué plataforma se construye?

### Opciones consideradas

1. .NET 10 con Blazor Web App (C# en servidor y cliente).
2. SPA en JavaScript (React, Angular o Vue) con una API ASP.NET Core.
3. Frontend Blazor solo WebAssembly, desplegado por separado de la API y del servidor OpenID Connect.

### Factores de decisión

- Experiencia del equipo de desarrollo de la empresa.
- Un único lenguaje en servidor y cliente.
- Poder reaprovechar el conocimiento y los componentes en apps nativas.
- Experiencia previa en proyectos que despliegan por separado el backend y el frontend, e incluyen un servidor
  OpenID Connect propio: funcionan, pero cada pieza tiene su despliegue, su configuración y su ciclo de versiones.
- Voluntad de producto de un despliegue más rápido y unificado.

### Resultado de la decisión

Opción elegida: «.NET 10 con Blazor Web App», porque, aunque ninguno de los factores es determinante por sí solo, en
conjunto pesan a su favor: el equipo de la empresa ya domina .NET y C#; servidor y cliente comparten lenguaje, DTO y
reglas de validación; los componentes Razor se pueden reaprovechar en apps nativas con .NET MAUI (Blazor Hybrid), y
frontend, backend y servidor OpenID Connect se despliegan juntos, que es lo que pedía producto frente a la experiencia de
los despliegues por separado.

La opción 3 se descarta por el rendimiento de la carga con OpenID Connect, que es el factor determinante: un frontend solo
WebAssembly separado del servidor de autorización obliga a varias redirecciones para iniciar sesión (cargar la app,
redirigir al servidor OpenID Connect, iniciar sesión, volver al *callback* y volver a arrancar la app). Con el frontend en
el mismo despliegue, la sesión es la cookie del propio sitio y la primera carga llega ya prerenderizada.

#### Consecuencias de la decisión

- Bueno, porque un solo lenguaje y unas mismas clases para la API y los formularios evitan duplicar modelos y
  validaciones.
- Bueno, porque el equipo trabaja con herramientas que ya conoce, y el conocimiento y los componentes se pueden llevar a
  apps nativas con .NET MAUI.
- Malo, porque el ecosistema de componentes de Blazor es más pequeño que el de JavaScript, y WebAssembly tiene una
  primera descarga pesada (se compensa con el modo de render `InteractiveAuto`, ver ADR-T-0002).
- Neutral, porque la plataforma queda ligada al ecosistema .NET (Microsoft).

### Más información

- Sustituye a: —
- Componentes afectados: toda la solución (`IrregularVerbs.slnx`).
- Relacionadas: ADR-T-0001, ADR-T-0002.
- Documentado en: "Qué es esto" de `AGENTS.md`; "2.2. Descripción de componentes principales" de `readme.md`.

## ADR-T-0001: Despliegue único en contenedor de frontend, backend y servidor OpenID Connect

- **Estado:** Aceptada
- **Fecha:** 2026-10-01
- **Decisores:** Responsable técnico del proyecto

### Contexto y planteamiento del problema

La empresa despliega habitualmente sin contenedores. Se quiere pasar a contenedores y facilitar la renovación de los
certificados SSL. Sobre la plataforma elegida ([ADR-T-0000](#adr-t-0000-plataforma-net-10-con-blazor-web-app-en-servidor-y-cliente)),
hay que decidir cuántas unidades de despliegue tiene la aplicación: frontend, backend (API) y servidor OpenID Connect.

### Opciones consideradas

1. Un único contenedor: frontend Blazor, API, servidor OpenID Connect y hub SignalR en el mismo proceso.
2. Frontend y backend desplegados por separado, con el servidor de identidad integrado en el backend.
3. Frontend, backend y servidor de identidad, cada uno con su propio despliegue.

### Factores de decisión

- Tiempo de carga inicial (prioritario).
- Voluntad de producto de un despliegue más rápido y unificado.
- Piloto de baja carga: no se espera necesitar varias instancias.
- Una sola configuración y una única versión de cliente y API.
- Que sirva de arquitectura de transición a contenedores y se pueda separar más adelante con pocos cambios.

### Resultado de la decisión

Opción elegida: «un único contenedor», porque es la que da el mejor tiempo de carga inicial. En el mismo despliegue, las
páginas de login se sirven como HTML estático desde el servidor y la primera visita es interactiva en modo Server hasta
que WebAssembly está disponible, sin redirecciones entre aplicaciones. Además, es el paso a contenedores con un solo
despliegue y una sola configuración, y deja abierta la separación: la API ya acepta tokens Bearer, OpenIddict ya da de
alta un cliente WebAssembly con tokens (`irregularverbs-wasm`, con `Server:ClientBaseURL`) y el servidor distingue su
dirección pública, el emisor de los tokens y la dirección interna.

#### Consecuencias de la decisión

- Bueno, porque la carga inicial es rápida: login estático y modo Server mientras se descarga WebAssembly.
- Bueno, porque hay un único despliegue, una configuración y una versión de cliente y API.
- Malo, porque la aplicación queda limitada a una sola instancia: no hay *backplane* de SignalR y las claves de
  DataProtection se guardan en el volumen del contenedor.
- Malo, porque tras un despliegue las pestañas abiertas siguen ejecutando el WebAssembly anterior; se resuelve con la
  comprobación de la versión del cliente.
- Neutral, porque la decisión se revisa si hay que escalar (se separarían el servidor de identidad y el backend) o si
  otras aplicaciones de la empresa necesitan una autenticación única (se separaría el servidor de identidad).

### Más información

- Sustituye a: —
- Componentes afectados: `IrregularVerbsWeb` (host), `src/IrregularVerbsWeb/Dockerfile`, `docker-compose*.yml`,
  configuración `Server` (`BaseURL`, `Issuer`, `InternalURL`, `ClientBaseURL`).
- Relacionadas: ADR-T-0000, ADR-T-0002.
- Documentado en: "Entorno Docker" y "Direcciones del servidor" de `AGENTS.md`; "Versión del cliente" de
  `docs/dev-standards/api-cliente.md`; secciones 2.1, 2.2 y 2.4 de `readme.md`.

## ADR-T-0002: Router interactivo global y caché persistida de datos maestros

- **Estado:** Aceptada
- **Fecha:** 2026-12-02
- **Decisores:** Responsable técnico del proyecto

### Contexto y planteamiento del problema

Cada página declaraba `@rendermode InteractiveAuto` y el router y el layout eran estáticos. Así, cada navegación era una
navegación mejorada que pedía la página al servidor y repetía el prerender: la página volvía a llamar a la API en cada
visita, aunque el dato fuera el mismo en todas (datos generales o maestros, como el catálogo de verbos). `[PersistentState]`
solo evita la segunda llamada del render interactivo de esa misma carga, y una caché en memoria en los servicios del cliente
no evita la del prerender. ¿Cómo se cargan los datos iniciales sin repetir llamadas al navegar?

### Opciones consideradas

1. Interactividad por página y caché en el servidor (`IMemoryCache` en el host) para el prerender.
2. Interactividad por página, sin cargar los datos maestros en el prerender, y caché en el cliente.
3. Router interactivo global sin prerender y caché en memoria en los servicios del cliente.
4. Router interactivo global con prerender, `[PersistentState]` para los datos de la página y caché en los servicios del
   cliente persistida del prerender con `RegisterPersistentService`.

### Factores de decisión

- No repetir las llamadas de los datos maestros al navegar.
- Conservar el prerender (HTML inmediato en la carga completa) y la autenticación en WebAssembly
  (`AddAuthenticationStateSerialization`, que viaja en el estado persistido del prerender).
- Las páginas de Identity deben seguir siendo estáticas (la cookie necesita una petición HTTP real).
- Un patrón sencillo y uniforme para las páginas.

### Resultado de la decisión

Opción elegida: «4. Router interactivo global con prerender y caché persistida en los servicios», porque es la única que
evita a la vez la llamada repetida al navegar y la segunda llamada de la carga completa, sin renunciar al prerender ni a la
autenticación en WebAssembly. Se comprobó con una app de prueba y con la app real: los datos maestros se piden una vez por
carga completa, en Server y en WebAssembly, y ninguna al navegar.

- `App.razor` asigna `InteractiveAuto` (con prerender) a `<Routes>` y `<HeadOutlet>` cuando la página no está excluida
  (`AcceptsInteractiveRouting`); las páginas de Identity y `Error` llevan `[ExcludeFromInteractiveRouting]`.
- Datos de la página: `[PersistentState]` en la página, como hasta ahora.
- Datos maestros: caché en el servicio del cliente (`IServicioConCache`), en una propiedad pública con `[PersistentState]`
  que el host registra con `RegisterPersistentService`. Scoped en el host y singleton en WebAssembly (con scoped, la
  persistencia de servicios falla al arrancar WebAssembly). Se vacía tras las escrituras que la invalidan y al cerrar sesión.
- `ErrorBoundaryPlataforma` pasa al layout, y `AvisoNuevaVersion` y `RegistroNavegacion` heredan el modo del router y
  empiezan en `OnAfterRenderAsync`.

#### Consecuencias de la decisión

- Bueno, porque la navegación se hace en el navegador o en el circuito: sin prerender ni llamadas repetidas a los datos
  maestros.
- Bueno, porque un único `ErrorBoundaryPlataforma` en el layout captura los errores de todas las páginas, incluidos los de
  su ciclo de vida.
- Malo, porque la primera visita (sin WebAssembly descargado) se queda en Server, con un circuito por pestaña, hasta la
  siguiente carga completa.
- Malo, porque los servicios con caché se registran distinto en el host y en WebAssembly, y su caché puede quedar
  desactualizada ante cambios de otras personas hasta la siguiente carga completa.
- Neutral, porque `AvisoNuevaVersion` también se ejecuta en Server, donde el aviso nunca aparece (la versión es la desplegada).
- Neutral, porque los tests E2E que dependen de una llamada desde el navegador preparan antes WebAssembly
  (`PrepararWebAssemblyAsync`).

### Pros y contras de las opciones

#### 1. Interactividad por página y caché en el servidor

- Bueno, porque no cambia la arquitectura de las páginas.
- Malo, porque cada navegación sigue generando el prerender en el servidor; solo se ahorra la llamada a la API, y la
  caché del servidor debe distinguir cultura y usuario.

#### 2. Interactividad por página y caché en el cliente sin prerender de los maestros

- Bueno, porque WebAssembly no repite la llamada.
- Malo, porque esa parte de la página sale como "Cargando…" en el HTML y, en Server, la caché dura lo que el circuito de
  cada página.

#### 3. Router global sin prerender

- Bueno, porque el ciclo de vida se ejecuta una vez y bastaría una caché simple.
- Malo, porque la página llega vacía (más tiempo en blanco en WebAssembly, que debe arrancar el runtime) y la
  autenticación en WebAssembly depende del estado persistido del prerender.

#### 4. Router global con prerender y caché persistida

- Bueno, porque una llamada por carga completa y ninguna al navegar, con prerender.
- Malo, porque exige registrar los servicios con caché de forma distinta en cada lado y vaciar la caché al cerrar sesión.

### Más información

- Sustituye a: —
- Componentes afectados: `Components/App.razor`, `Components/Pages/Error.razor`, `IrregularVerbsWeb.Client/Layout`
  (`MainLayout`, `NavMenu`, `AvisoNuevaVersion`, `RegistroNavegacion`, `ErrorBoundaryPlataforma`), páginas del cliente,
  `Services/IServicioConCache`, `Services/RegistroServiciosCliente`, `ClientesService`, `TareasService`, `Program.cs` del host
  y del cliente, `E2ETestBase`.
- Relacionadas: —
- Documentado en: "Modos de render", "Errores y navegación del cliente" y "Carga de datos en el prerender" de
  `docs/dev-standards/frontend.md`; "Servicios del cliente" y "Versión del cliente" de `docs/dev-standards/api-cliente.md`;
  "Tests E2E" de `docs/dev-standards/tests.md`.

## ADR-T-0003: Invalidación de la caché del cliente coordinada por el servidor con eventos de dominio y SignalR

- **Estado:** Aceptada
- **Fecha:** 2026-12-02
- **Decisores:** Responsable técnico del proyecto

### Contexto y planteamiento del problema

Con [ADR-T-0002](#adr-t-0002-router-interactivo-global-y-caché-persistida-de-datos-maestros), los servicios del cliente
guardan en caché los datos maestros durante toda la pestaña (WebAssembly) o el circuito (Server), y solo la vacían tras
sus propias escrituras y al cerrar sesión. Un cambio de otra persona no se ve hasta la siguiente carga completa: la
pestaña puede mostrar, durante horas, un catálogo que ya cambió. ¿Cómo se entera cada cliente de que un dato que tiene en
caché ha cambiado en el servidor?

### Opciones consideradas

1. Caducidad por tiempo en la caché de cada servicio del cliente.
2. Consulta periódica de una versión o marca de tiempo de cada entidad (*polling*).
3. Aviso del servidor por SignalR desde el controller tras cada escritura.
4. Aviso del servidor a partir de un evento de dominio del agregado, tratado en `Application` y enviado por `Infrastructure`
   después del commit, por SignalR (WebAssembly) y por un canal en memoria (circuitos de Server).

### Factores de decisión

- Que el cambio de otra persona se vea al navegar, sin recargar.
- Que lo decida el servidor, donde está la regla de negocio que cambia el dato (también los cambios indirectos, como la
  tarea que activa su cliente), y no cada página.
- Que solo se avise de cambios confirmados (después del commit).
- Que sea opcional por entidad: solo las que se guardan en caché.
- Que funcione en los dos modos interactivos (Server y WebAssembly) y respete las capas (`Domain` ← `Application` ←
  `Infrastructure`).

### Resultado de la decisión

Opción elegida: «4. Evento de dominio, aviso post-commit y SignalR», porque es la única que avisa al momento de todos los
cambios del agregado, también los indirectos, solo cuando se confirman y sin repartir la lógica por los controllers.

- El agregado lanza un evento de dominio de cambio en cada alta, modificación o baja (en el ejemplo, `ClienteCambiadoEvent`,
  con `TipoCambioEntidad`). En la baja se registra junto al evento de borrado y se publica antes del `DELETE`.
- Un handler de `Application` (`ClienteCambiadoEventHandler`) lo convierte en un `CambioEntidadDto` (entidad, id y tipo) y
  encola el aviso como acción post-commit (`IAccionesPostCommit`): si la transacción no se confirma, no se avisa.
- `Infrastructure` implementa `INotificadorCambiosEntidades` (`NotificadorCambiosEntidades`): lo envía con el hub
  (`IrregularVerbsHub`, método `EntidadCambiada`) a los clientes WebAssembly y con `CanalCambiosEntidadesLocal` a los
  circuitos de Server del proceso. En los dos excluye la conexión que hizo la petición (cabecera
  `X-Conexion-Sincronizacion`, que envía `ApiServiceBase`), que ya vació su caché al recibir la respuesta.
- En el cliente, el componente `SincronizacionCache` del layout arranca, con sesión, el receptor del modo en que se ejecuta
  (`ReceptorCambiosEntidadesSignalR` en WebAssembly, `ReceptorCambiosEntidadesServidor` en el host). El receptor vacía la
  caché de los servicios cuya `IServicioConCache.EntidadesSincronizadas` contiene la entidad del aviso.
- Se activa por entidad: un valor en `EntidadSincronizada`, el evento de cambio en el agregado, su handler en `Application` y
  la entidad en `EntidadesSincronizadas` del servicio del cliente. Una entidad sin esas piezas no se sincroniza.

#### Consecuencias de la decisión

- Bueno, porque los cambios de otras personas se ven en la siguiente consulta del dato (al navegar), sin recargar.
- Bueno, porque el aviso sale del dominio: cubre cualquier command que cambie el agregado, también los cambios hechos por
  un evento de otro agregado.
- Bueno, porque el aviso es post-commit: un cambio rechazado o deshecho no invalida nada.
- Malo, porque solo invalida: una página que ya está mostrando el dato no se actualiza hasta que vuelve a pedirlo.
- Malo, porque sin backplane de SignalR (p. ej. Redis), con varias instancias del servidor cada una solo avisa a sus propias
  conexiones; el canal en memoria tampoco cruza instancias.
- Malo, porque se pierden los avisos mientras la conexión está cortada: al reconectar se vacían todas las cachés
  sincronizadas, y si el cliente WebAssembly no consigue conectar (SignalR desactivado, `SignalR:Enabled = false`) la caché
  vuelve a funcionar como en ADR-T-0002.
- Neutral, porque el aviso solo lleva la entidad, el id y el tipo de cambio, y se envía a todas las conexiones con sesión
  (no se filtra por permisos).
- Neutral, porque el hub pasa a autenticar con la cookie y el token Bearer (antes, con el esquema de validación de
  OpenIddict, que no está registrado).

### Pros y contras de las opciones

#### 1. Caducidad por tiempo

- Bueno, porque es trivial y no necesita servidor.
- Malo, porque el dato sigue desactualizado hasta que caduca, y una caducidad corta vuelve a repetir llamadas.

#### 2. Consulta periódica de versiones

- Bueno, porque no necesita conexión permanente.
- Malo, porque añade llamadas periódicas por pestaña y un endpoint y una marca de versión por entidad; el aviso llega con
  retraso.

#### 3. Aviso desde el controller

- Bueno, porque es sencillo.
- Malo, porque cada controller debe acordarse de avisar, no cubre los cambios indirectos (eventos de otros agregados) y
  avisaría antes de saber si el commit se confirma, o habría que repetirlo fuera del pipeline.

#### 4. Evento de dominio, aviso post-commit y SignalR

- Bueno, porque el aviso sale del agregado, después del commit, y respeta las capas.
- Malo, porque cada entidad sincronizada necesita sus piezas (enum, evento, handler y servicio) y una conexión SignalR por
  pestaña de WebAssembly.

### Más información

- Sustituye a: —
- Componentes afectados: `IrregularVerbs.Shared` (`EntidadSincronizada`, `TipoCambioEntidad`), `IrregularVerbs.DTO/SignalR`
  (`CambioEntidadDto`, `ContratoSincronizacionCache`), `Cliente` y `ClienteCambiadoEvent`, `ClienteCambiadoEventHandler`,
  `Application/SincronizacionCache`, `Infrastructure/SincronizacionCache`, `IrregularVerbsHub`, `ApiServiceBase` y los
  servicios del cliente, `Services/Sincronizacion`, `Layout/SincronizacionCache`, `Program.cs` del host y del cliente.
- Relacionadas: ADR-T-0002 (caché de datos maestros que esta decisión mantiene al día).
- Documentado en: "Sincronización de la caché entre clientes" de `docs/dev-standards/frontend.md`; "Eventos de dominio entre
  agregados" y "Feature toggles" de `docs/dev-standards/backend.md`; "Servicios del cliente" de
  `docs/dev-standards/api-cliente.md`.

## ADR-T-0004: Alta de cuentas sin autorregistro con la autenticación existente

- **Estado:** Aceptada
- **Fecha:** 2026-12-04
- **Decisores:** Responsable técnico del proyecto

### Contexto y planteamiento del problema

[ADR-N-0003](../funcional/adr-negocio.md#adr-n-0003-alta-de-cuentas-sin-autorregistro) decide que no hay
autorregistro: el administrador da de alta a los profesores y el profesor a sus alumnos, con una contraseña provisional
y sin validar el correo, y el acceso con Google solo vale para cuentas existentes. ¿Cómo se implementa con lo que ya
trae la base?

### Opciones consideradas

1. Configurar la autenticación existente. No se plantearon alternativas.

### Resultado de la decisión

Opción elegida: «configurar la autenticación existente»:

- `Autenticacion:UserRegistration = false` (sin registro, tampoco con un proveedor externo),
  `Autenticacion:RequiereConfirmarEmail = false` y `Autenticacion:LocalUsers = true` (contraseña provisional).
- Login externo con Google: sección `Google:Authentication` (`ClientId`, `ClientSecret`) en User Secrets o en las
  variables de entorno.
- Las altas se hacen con `CrearUsuarioCommand` con envío de credenciales por correo, que genera la contraseña y marca
  `DebeCambiarPassword`.

#### Consecuencias de la decisión

- Bueno, porque el registro, el login con Google, la contraseña provisional y el cambio obligatorio ya existen.
- Neutral, porque enviar las credenciales exige un proveedor de correo real (`EmailProvider:Provider` distinto de
  `None`).
- Neutral, porque quien entra con Google sin cuenta ve `AltaExternaNoDisponible`, que hoy remite al administrador; hay
  que cambiar el texto para que remita al profesor.
- Neutral, porque `CrearUsuarioCommand` exige `Rol.Administrador`: el alta de alumnos por parte del profesor necesita
  una autorización nueva.
- Neutral, porque Google solo entra en la cuenta creada por el profesor si da el correo como verificado
  (`ProveedoresLoginExterno.CorreoVerificado`).

### Más información

- Sustituye a: —
- Componentes afectados: configuración (`Autenticacion`, `Google:Authentication`, `EmailProvider`),
  `CrearUsuarioCommand`, `ExternalLogin.razor`, `Textos.resx`/`Textos.ca.resx` (`AltaExternaNoDisponible`).
- Relacionadas: [ADR-N-0003](../funcional/adr-negocio.md#adr-n-0003-alta-de-cuentas-sin-autorregistro).
- Documentado en: "Configuración de la autenticación" y "Correo verificado del proveedor externo" de
  `docs/dev-standards/autenticacion.md`.

## ADR-T-0005: Estado de la cuenta (activa/inactiva) separado del bloqueo de Identity

- **Estado:** Aceptada
- **Fecha:** 2026-12-13
- **Decisores:** Responsable técnico del proyecto

### Contexto y planteamiento del problema

[E01-HU01](../funcional/epicas/E01-acceso-y-cuentas/E01-HU01-iniciar-y-cerrar-sesion.md) distingue una cuenta inactiva de una con
bloqueo temporal (RN6, CA11): con la contraseña correcta cada una muestra su mensaje y, si coinciden, gana la inactiva. La base
no tiene estado «inactiva»: `BloquearUsuarioCommand` fija `LockoutEnd = MaxValue`, que se ve como un bloqueo temporal.
¿Cómo se representa el estado inactiva?

### Opciones consideradas

1. Propiedad propia `Usuario.Activa` (por defecto `true`), con migración.
2. Reutilizar `LockoutEnd = MaxValue` de Identity.

### Resultado de la decisión

Opción elegida: «propiedad propia `Usuario.Activa`», porque la opción 2 no se distingue de un bloqueo temporal y rompe RN6 y
CA11.

#### Consecuencias de la decisión

- Bueno, porque el estado inactiva se distingue del bloqueo temporal y cada uno tiene su mensaje y su prioridad.
- Neutral, porque la migración `AnadirCuentaActiva` usa `defaultValue: true`: las cuentas existentes siguen entrando.
- Neutral, porque se registra un `SignInManager` propio (`SignInManagerPlataforma`) que rechaza las cuentas inactivas en el
  login, en la revalidación de la cookie y en los refresh tokens.
- Neutral, porque `BloquearUsuarioCommand` no cambia: conviene reconciliarlo con el estado inactiva en E01-HU13, que también
  gestiona desactivar y reactivar. Queda como pregunta abierta.

### Más información

- Sustituye a: —
- Componentes afectados: `Usuario`, `UsuarioEntityConfiguration`, migración `AnadirCuentaActiva`, `LoginHandler`,
  `SignInManagerPlataforma`, `IdentityRevalidatingAuthenticationStateProvider`, `Login.razor`.
- Relacionadas: [E01-HU01](../funcional/epicas/E01-acceso-y-cuentas/E01-HU01-iniciar-y-cerrar-sesion.md) (RN6).
- Documentado en: "Cuenta inactiva y orden de los mensajes de acceso" de `docs/dev-standards/autenticacion.md`.

## ADR-T-0006: Los enlaces de los correos se construyen con `Server:BaseURL`, no con el host de la petición

- **Estado:** Aceptada
- **Fecha:** 2026-12-13
- **Decisores:** Responsable técnico del proyecto

### Contexto y planteamiento del problema

El enlace del correo de recuperación de contraseña se construía con el host de la petición y `AllowedHosts` es `*`: un tercero
podía falsear la cabecera `Host` al pedir el enlace de otra cuenta y hacer que su token llegara a un dominio ajeno
([E01-HU04](../funcional/epicas/E01-acceso-y-cuentas/E01-HU04-recuperar-contrasena-olvidada.md)). ¿Con qué dirección se construyen
los enlaces de los correos?

### Opciones consideradas

1. La dirección pública configurada (`Server:BaseURL`), a través de una interfaz `IDireccionPublica` de `Application`.
2. Leer `Server:BaseURL` de `IConfiguration` directamente en el handler.
3. Mantener el host de la petición.

### Resultado de la decisión

Opción elegida: «`IDireccionPublica`, implementada en el host con `Server:BaseURL`», porque el host de la petición lo controla
quien la hace y la clave de configuración es del host: la interfaz deja esa decisión fuera de `Application` y es sustituible en
los tests.

#### Consecuencias de la decisión

- Bueno, porque el enlace de recuperación apunta siempre a la dirección pública, con cualquier cabecera `Host`.
- Neutral, porque por ahora solo lo aplica el flujo de recuperación de contraseña: los correos de confirmación y de cambio de
  correo siguen usando el host de la petición y `AllowedHosts` sigue en `*`.

### Más información

- Sustituye a: —
- Componentes afectados: `IDireccionPublica`, `DireccionPublica`, `ForgotPasswordHandler`.
- Relacionadas: —
- Documentado en: "Recuperación de la contraseña olvidada" de `docs/dev-standards/autenticacion.md`.

## ADR-T-0007: El bloqueo indefinido del administrador se sustituye por la cuenta inactiva

- **Estado:** Aceptada
- **Fecha:** 2026-12-13
- **Decisores:** Responsable técnico del proyecto

### Contexto y planteamiento del problema

El listado de usuarios ofrecía «Bloquear», un bloqueo de Identity sin fecha de fin, que se confunde con el bloqueo temporal
por intentos fallidos. [E01-HU13](../funcional/epicas/E01-acceso-y-cuentas/E01-HU13-desactivar-reactivar-y-desbloquear-cuentas.md)
añade desactivar y reactivar (la cuenta inactiva de ADR-T-0005) y separa las dos situaciones. ¿Qué pasa con el bloqueo
indefinido?

### Opciones consideradas

1. Sustituirlo por la cuenta inactiva: se retira «Bloquear» y las cuentas bloqueadas así pasan a inactivas con una migración.
2. Conservar «Bloquear» junto a «Desactivar».

### Resultado de la decisión

Opción elegida: «Sustituirlo por la cuenta inactiva», porque serían dos acciones casi iguales, contrario a que bloqueo temporal y
cuenta inactiva sean situaciones distintas (RN2), y el listado de la historia no contempla esa situación (R5).

#### Consecuencias de la decisión

- Bueno, porque el bloqueo de Identity queda solo para el bloqueo temporal por intentos fallidos.
- Neutral, porque las cuentas con el bloqueo indefinido pasan a inactivas al aplicar la migración, sin recuperar el acceso.

### Más información

- Sustituye a: —
- Componentes afectados: `BloquearUsuarioCommand` (se retira), `DesactivarUsuarioCommand`, `ReactivarUsuarioCommand`,
  `UsuariosController`, migración `BloqueoIndefinidoAInactiva`.
- Relacionadas: [ADR-T-0005](#adr-t-0005-estado-de-la-cuenta-activainactiva-separado-del-bloqueo-de-identity).
- Documentado en: "Administración de usuarios y roles" de `docs/dev-standards/backend.md`.

## ADR-T-0008: Tailwind CSS compilado con npm en lugar de Bootstrap, con los estilos en tres capas

- **Estado:** Aceptada
- **Fecha:** 2026-12-21
- **Decisores:** Responsable técnico del proyecto

### Contexto y planteamiento del problema

La interfaz usaba Bootstrap (CSS y JS). El prototipo de Stitch («Irregular Verbs - Propuesta UI (Tailwind)») está hecho con
Tailwind CSS y se quiere adaptar a él el layout (menú lateral), las páginas de cuenta y «Mi cuenta», y quitar Bootstrap del
proyecto web. Tailwind genera el CSS a partir de las clases que encuentra en el código, así que hay que decidir cómo se compila:
el script del CDN que usa Stitch no sirve para producción.

### Opciones consideradas

1. npm y la CLI de Tailwind (v4), que generan el CSS al compilar el proyecto.
2. El ejecutable standalone de Tailwind, sin Node, descargado con una versión fija al compilar.
3. El CSS generado a mano con la CLI y subido al repositorio.

### Resultado de la decisión

Opción elegida: «npm y la CLI de Tailwind», porque la versión queda fijada en `package.json` y el CSS se genera en cada
compilación; el ejecutable standalone obliga a gestionar la descarga para cada sistema operativo, y con el CSS subido al
repositorio se puede olvidar regenerarlo.

#### Consecuencias de la decisión

- Bueno, porque los estilos se organizan en tres capas (primitivos, semánticos y componentes) y cada una solo lee la anterior.
- Malo, porque Node.js pasa a ser necesario para compilar, también en la fase de compilación del Dockerfile.
- Neutral, porque se usa una sola fuente, Inter.
- Neutral, porque los modales son un componente propio (`Modal`, sustituye a `ModalBootstrap`) y no el diálogo de twblazor,
  que exigía un `Theme.cs` generado con su herramienta y con sus propias clases para un solo componente.

### Más información

- Sustituye a: —
- Componentes afectados: `IrregularVerbsWeb` (`Estilos/`, `package.json`, target `CompilarCssTailwind` del `.csproj`,
  `Dockerfile`, `wwwroot/fuentes`, `wwwroot/menu-lateral.js`), componentes de `IrregularVerbsWeb.Client/Componentes`, layouts y
  páginas de cuenta.
- Relacionadas: [ADR-T-0000](#adr-t-0000-plataforma-net-10-con-blazor-web-app-en-servidor-y-cliente).
- Documentado en: "Estilos y componentes de la interfaz" de `docs/dev-standards/frontend.md` y "Comandos" de `AGENTS.md`.

## ADR-T-0009: Los días de las rondas se calculan en una zona horaria configurable, no en la del servidor

- **Estado:** Aceptada
- **Fecha:** 2026-12-28
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

Las fechas de las rondas son días completos, pero no estaba fijado en qué zona horaria se decide qué día es «hoy». Con un
servidor en UTC, una ronda empezaría y acabaría una o dos horas tarde.

### Opciones consideradas

1. `Europe/Madrid`, configurable por instalación en `appsettings.json`.
2. La zona horaria del servidor.

### Resultado de la decisión

Opción elegida: «`Europe/Madrid`, configurable por instalación», porque el día de una ronda no debe depender de la zona
horaria del servidor donde se despliegue.

#### Consecuencias de la decisión

- Neutral, porque la zona se indica en `Plataforma:ZonaHoraria` y, si no existe, la aplicación no arranca.

### Más información

- Sustituye a: —
- Componentes afectados: `IFechaPlataforma` (`IrregularVerbs.Application`), `FechaPlataforma` (`IrregularVerbs.Infrastructure`),
  `Program.cs` y `appsettings.json` de `IrregularVerbsWeb`.
- Relacionadas: [ADR-N-0018](../funcional/adr-negocio.md#adr-n-0018-rondas-edición-borrado-y-rondas-sin-verbos).
- Documentado en: "Configuración e integraciones" de `docs/dev-standards/backend.md`.

## Plantilla de una decisión

Se copia el bloque siguiente al final de "Decisiones", se sustituye `nnnn` por el siguiente número libre y se rellenan
solo los apartados sobre los que se ha hablado con el usuario: nada se inventa. Los títulos de la plantilla ya tienen
el nivel que deben tener en el documento.

````markdown
## ADR-T-nnnn: <Título breve: el problema resuelto y la solución elegida>

- **Estado:** Propuesta <!-- Propuesta | Aceptada | Rechazada | Sustituida por ADR-T-nnnn -->
- **Fecha:** <aaaa-mm-dd>
- **Decisores:** <personas o rol que deciden>

### Contexto y planteamiento del problema

<!-- Qué situación técnica obliga a decidir, en pocas líneas. -->

### Opciones consideradas

1. <opción 1>
2. <opción 2>

### Factores de decisión

<!-- Opcional: solo si se discutieron. Fuerzas o requisitos que pesan en la decisión. -->

- <factor 1>

### Resultado de la decisión

Opción elegida: «<opción>», porque <justificación>.

#### Consecuencias de la decisión

<!-- Qué se gana y qué se acepta, en viñetas cortas. -->

- Bueno, porque <consecuencia positiva>.
- Malo, porque <consecuencia negativa que se acepta>.

### Pros y contras de las opciones

<!-- Opcional: solo si se discutieron. Una subsección por opción. -->

#### <opción 1>

- Bueno, porque <ventaja>.
- Malo, porque <inconveniente>.

### Más información

- Sustituye a: — / ADR-T-nnnn
- Componentes afectados: <proyectos, clases, ficheros de configuración>
- Relacionadas: <ADR-T-nnnn, ADR-N-nnnn>
- Documentado en: <secciones de AGENTS.md o docs/dev-standards/*.md>
````
