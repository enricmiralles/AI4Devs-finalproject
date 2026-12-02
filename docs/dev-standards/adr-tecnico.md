# ADR — Decisiones técnicas y de arquitectura

Registro de decisiones técnicas en formato [MADR](https://adr.github.io/madr/). Todas las decisiones están en este
documento, cada una en su propia sección (`## ADR-T-nnnn: <título>`). Es de solo añadir: una decisión aceptada no se
modifica nunca; si se sustituye, se añade una nueva y en la original solo se cambia su **Estado** a
`Sustituida por ADR-T-nnnn`. Reglas completas en "Reglas de los ADR" de [documentacion.md](../documentacion.md).

## Índice

| ID | Título | Fecha | Estado |
|---|---|---|---|
| [ADR-T-0001](#adr-t-0001-router-interactivo-global-y-caché-persistida-de-datos-maestros) | Router interactivo global y caché persistida de datos maestros | 2026-12-02 | Aceptada |

## Decisiones

<!-- Cada decisión nueva se añade aquí, al final de las anteriores, copiando la plantilla del final del documento. -->

## ADR-T-0001: Router interactivo global y caché persistida de datos maestros

- **Estado:** Aceptada
- **Fecha:** 2026-12-02
- **Decisores:** Responsable técnico del proyecto

### Contexto y planteamiento del problema

Cada página declaraba `@rendermode InteractiveAuto` y el router y el layout eran estáticos. Así, cada navegación era una
navegación mejorada que pedía la página al servidor y repetía el prerender: la página volvía a llamar a la API en cada
visita, aunque el dato fuera el mismo en todas (datos generales o maestros, como el catálogo de verbos). `[PersistentState]`
solo evita la segunda llamada del render interactivo de esa misma carga, y una caché en memoria en los servicios del cliente
no evita la del prerender. ¿Cómo se cargan los datos iniciales sin repetir llamadas al navegar?

### Factores de decisión

- No repetir las llamadas de los datos maestros al navegar.
- Conservar el prerender (HTML inmediato en la carga completa) y la autenticación en WebAssembly
  (`AddAuthenticationStateSerialization`, que viaja en el estado persistido del prerender).
- Las páginas de Identity deben seguir siendo estáticas (la cookie necesita una petición HTTP real).
- Un patrón sencillo y uniforme para las páginas.

### Opciones consideradas

1. Interactividad por página y caché en el servidor (`IMemoryCache` en el host) para el prerender.
2. Interactividad por página, sin cargar los datos maestros en el prerender, y caché en el cliente.
3. Router interactivo global sin prerender y caché en memoria en los servicios del cliente.
4. Router interactivo global con prerender, `[PersistentState]` para los datos de la página y caché en los servicios del
   cliente persistida del prerender con `RegisterPersistentService`.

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

#### Consecuencias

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

#### Confirmación

Tests de integración y E2E (`AvisoNuevaVersionTests` con `PrepararWebAssemblyAsync`). La caché se comprobó contando
`ListarClientesQuery` en el log de rendimiento al cargar `/tareas` y navegar a `/clientes`, en Server y en WebAssembly.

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

## Plantilla de una decisión

Se copia el bloque siguiente al final de "Decisiones", se sustituye `nnnn` por el siguiente número libre y se rellenan
los campos. Los títulos de la plantilla ya tienen el nivel que deben tener en el documento.

````markdown
## ADR-T-nnnn: <Título breve: el problema resuelto y la solución elegida>

- **Estado:** Propuesta <!-- Propuesta | Aceptada | Rechazada | Sustituida por ADR-T-nnnn -->
- **Fecha:** <aaaa-mm-dd>
- **Decisores:** <personas o rol que deciden>
- **Consultados:** <personas consultadas (comunicación en ambos sentidos); opcional>
- **Informados:** <personas informadas (comunicación en un sentido); opcional>

### Contexto y planteamiento del problema

<!-- Qué situación técnica obliga a decidir, en dos o tres frases o como pregunta. Se pueden enlazar incidencias o
hallazgos. -->

### Factores de decisión

<!-- Opcional. Fuerzas o requisitos que pesan en la decisión. -->

- <factor 1>
- <factor 2>

### Opciones consideradas

1. <opción 1>
2. <opción 2>
3. <opción 3>

### Resultado de la decisión

Opción elegida: «<opción>», porque <justificación: cumple el factor X, es la única que..., etc.>.

#### Consecuencias

- Bueno, porque <consecuencia positiva>.
- Malo, porque <consecuencia negativa o coste que se acepta>.
- Neutral, porque <consecuencia sin valoración clara>.

#### Confirmación

<!-- Opcional. Cómo se comprueba que la implementación cumple la decisión: un test de arquitectura, una comprobación de
arranque, una revisión de código... -->

### Pros y contras de las opciones

<!-- Opcional. Una subsección por opción. -->

#### <opción 1>

- Bueno, porque <argumento a favor>.
- Malo, porque <argumento en contra>.

#### <opción 2>

- Bueno, porque <argumento a favor>.
- Malo, porque <argumento en contra>.

### Más información

- Sustituye a: — / ADR-T-nnnn
- Componentes afectados: <proyectos, clases, ficheros de configuración>
- Relacionadas: <ADR-T-nnnn, ADR-N-nnnn>
- Documentado en: <secciones de AGENTS.md o docs/dev-standards/*.md>
````
