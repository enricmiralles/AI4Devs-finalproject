# Documentación del proyecto

Este fichero describe qué documentación funcional y de decisiones mantiene el proyecto, dónde está y qué reglas sigue.
Las instrucciones para trabajar con el código están aparte: [AGENTS.md](../AGENTS.md), [backend.md](dev-standards/backend.md),
[autenticacion.md](dev-standards/autenticacion.md),
[api-cliente.md](dev-standards/api-cliente.md), [localizacion.md](dev-standards/localizacion.md), [frontend.md](dev-standards/frontend.md) y [tests.md](dev-standards/tests.md).

## Estructura

```
docs/
  documentacion.md            Este fichero
  registro-prompts/           Prompts de cada sesión con la IA, guardados por un hook (no se suben a git, ver más abajo)
  dev-standards/              Instrucciones de código y decisiones técnicas
    backend.md                Servidor: dominio, aplicación (CQRS), persistencia y configuración
    autenticacion.md          Autenticación y cuentas de usuario
    api-cliente.md            Comunicación entre el cliente y la API
    localizacion.md           Textos e idioma
    frontend.md               Cliente Blazor y estilos
    tests.md                  Proyectos de test y su ejecución
    adr-tecnico.md            Registro de decisiones técnicas y de arquitectura (MADR): índice, una sección por
                              decisión y plantilla
  funcional/                  Documentación funcional y de negocio (lenguaje no técnico)
    prd.md                    PRD: qué producto se construye y para quién
    adr-negocio.md            Registro de decisiones funcionales y de negocio (MADR): índice, una sección por
                              decisión y plantilla
    epicas/
      README.md               Índice de épicas
      E01-<nombre-epica>/
        epica.md              Descripción de la épica y lista de sus historias
        E01-HU01-<nombre>.md  Una historia de usuario por fichero
        E01-HU02-<nombre>.md
      E02-<nombre-epica>/
        ...
    plantillas/
      epica.md                Plantilla de épica
      historia-usuario.md     Plantilla de historia de usuario
```

## Documentos

| Documento | Para qué | Quién lo lee | Lenguaje | ¿Se modifica? |
|---|---|---|---|---|
| `documentacion.md` | Qué documentación mantiene el proyecto, dónde está y qué reglas sigue | Equipo, agentes IA | Técnico | Sí; se actualiza cuando cambia la estructura o las reglas de la documentación |
| `registro-prompts/` | Prompts de cada sesión con la IA, guardados por un hook (ver "Registro de prompts") | Equipo | Técnico | No se edita a mano; no se sube a git |
| `funcional/prd.md` | Visión del producto: problema, usuarios, objetivos, alcance y épicas | Negocio, producto, equipo | No técnico | Sí; es un documento vivo con historial de cambios |
| `funcional/adr-negocio.md` | Decisiones funcionales y de negocio tomadas durante la vida del producto | Negocio, producto, equipo | No técnico | Solo se añaden entradas (ver "Reglas de los ADR") |
| `dev-standards/adr-tecnico.md` | Decisiones técnicas y de arquitectura | Equipo técnico | Técnico | Solo se añaden entradas (ver "Reglas de los ADR") |
| `dev-standards/backend.md` | Instrucciones del servidor: dominio, aplicación (CQRS, autorización, eventos de dominio), persistencia y EF Core, configuración | Equipo técnico, agentes IA | Técnico | Sí; se actualiza con cada cambio de su ámbito |
| `dev-standards/autenticacion.md` | Autenticación y cuentas de usuario: cookie y JWT bearer, OpenIddict, sesiones, claims, configuración de las cuentas | Equipo técnico, agentes IA | Técnico | Sí; se actualiza con cada cambio de su ámbito |
| `dev-standards/api-cliente.md` | Comunicación entre el cliente y la API: servicios del cliente, DTO y validación, `RespuestaApi`, errores, versión del cliente | Equipo técnico, agentes IA | Técnico | Sí; se actualiza con cada cambio de su ámbito |
| `dev-standards/localizacion.md` | Textos e idioma: recursos `.resx`, claves con `nameof`, cultura del servidor y de WebAssembly, idioma de la API | Equipo técnico, agentes IA | Técnico | Sí; se actualiza con cada cambio de su ámbito |
| `dev-standards/frontend.md` | Cliente Blazor: modos de render, errores y navegación, estilos y componentes de interfaz, formularios, carga de datos y caché | Equipo técnico, agentes IA | Técnico | Sí; se actualiza con cada cambio de su ámbito |
| `dev-standards/tests.md` | Proyectos de test (unit, integración, E2E), entorno `Test` y comandos | Equipo técnico, agentes IA | Técnico | Sí; se actualiza con cada cambio de su ámbito |
| `funcional/epicas/README.md` | Índice de las épicas: objetivo, número de historias, estado y orden de dependencia | Negocio, producto, equipo | No técnico | Sí; se actualiza al añadir una épica o cambiar su estado |
| `funcional/epicas/<épica>/epica.md` | Objetivo y alcance de una épica e índice de sus historias | Negocio, producto, equipo | No técnico | Sí |
| `funcional/epicas/<épica>/<historia>.md` | Una historia de usuario: descripción, requerimientos y criterios de aceptación | Negocio (para validarla), equipo | No técnico | Sí, hasta que se valida (ver "Historias de usuario") |
| `funcional/plantillas/` | Repositorio de plantillas para crear épicas e historias de usuario | Negocio, producto, equipo | No técnico | Sí, cuando cambia el formato de las épicas o historias |

## Registro de prompts

El hook `.claude/hooks/registrar-prompt.cs` guarda en `docs/registro-prompts/` los prompts de cada sesión con la IA (un
fichero `.md` por sesión, con el modelo, el effort y el modo de permisos de cada petición). Esos ficheros **no se suben a
git** (`docs/registro-prompts/*.md` está en `.gitignore`: el repositorio es público) y no son documentación del producto.
Los prompts MUST NOT incluir información confidencial (ver "Reglas de proceso" en [AGENTS.md](../AGENTS.md)).

## PRD

`funcional/prd.md` describe el producto que se va a construir desde el punto de vista de negocio. MUST NOT contener detalles
técnicos (tecnologías, arquitectura, base de datos, API): esos van en `dev-standards/adr-tecnico.md` y en las instrucciones de código.
Es un documento vivo: se actualiza cuando cambia la visión o el alcance, y cada cambio se anota en su historial. Si el
cambio responde a una decisión que merece un ADR (ver "Cuándo se registra un ADR de negocio"), se registra también en
`funcional/adr-negocio.md` y el PRD la enlaza.

## Reglas de los ADR

Los ADR siguen el formato [MADR 4.0](https://adr.github.io/madr/) (Markdown Architectural Decision Records), con los
títulos de las secciones en español. Hay dos registros, cada uno en un único documento:
`funcional/adr-negocio.md` (negocio) y `dev-standards/adr-tecnico.md` (técnico). Cada documento tiene su índice, una sección por
decisión y, al final, la plantilla de una decisión.

**Cuándo se registra un ADR de negocio.** Solo cuando se han valorado de verdad alternativas distintas para el producto
y la decisión no está ya especificada en una historia. Las decisiones menores de funcionamiento y las reglas que se
derivan de una historia (mensajes, casos límite, cuándo se cierran las sesiones...) se escriben en la historia. En caso
de duda, se pregunta al usuario.

**Formato.**
- Cada decisión es una sección `## ADR-N-nnnn: <título>` (negocio) o `## ADR-T-nnnn: <título>` (técnico) de su documento,
  no un fichero aparte: se crea copiando la plantilla del final del documento y se añade al final de "Decisiones". El identificador es correlativo y no se reutiliza nunca,
  aunque la decisión se rechace.
- Los metadatos van en una lista al principio de la sección, con los campos de MADR: **Estado** (`status`), **Fecha**
  (`date`, `aaaa-mm-dd`) y **Decisores** (`decision-makers`). No se registran Consultados ni Informados.
- Apartados de cada decisión (subsecciones `###` de su sección), en este orden (los marcados como opcionales se pueden omitir):

  | Sección | Equivale en MADR a | Contenido |
  |---|---|---|
  | `## ADR-X-nnnn: <título>` | título | El problema y la solución elegida, en breve |
  | Contexto y planteamiento del problema | Context and Problem Statement | Qué obliga a decidir |
  | Opciones consideradas | Considered Options | Lista numerada de opciones |
  | Factores de decisión (opcional, solo técnicos) | Decision Drivers | Fuerzas o requisitos que pesan en la decisión; va después de las opciones |
  | Resultado de la decisión | Decision Outcome | `Opción elegida: «<opción>», porque <justificación>` |
  | → Consecuencias de la decisión | Consequences | Viñetas `Bueno, porque…`, `Malo, porque…` o `Neutral, porque…` |
  | Pros y contras de las opciones (opcional) | Pros and Cons of the Options | Una subsección por opción con `Bueno/Malo/Neutral, porque…` |
  | Más información | More Information | `Sustituye a`, `Componentes afectados` (técnico) o `Ámbito` (negocio), `Relacionadas` y, en los técnicos, dónde está documentado |
- Los ADR de negocio MUST NOT contener detalles técnicos (mismo criterio que el PRD).

**Brevedad y fidelidad.** Un ADR es un registro breve de lo que se decidió, no un análisis.
- Se escribe con la menor extensión que permita entenderlo: el título y el resumen en una o dos frases, el contexto en
  pocas líneas y las consecuencias en viñetas cortas. Los apartados opcionales (Factores de decisión, solo en los técnicos, y Pros y contras de las opciones) se omiten salvo que se
  hayan discutido; no se rellena por completar la plantilla.
- Un ADR MUST recoger solo lo que se ha tratado con el usuario en la conversación: las opciones que se discutieron, la
  decisión que se tomó y los motivos y consecuencias que se mencionaron. La IA MUST NOT inventar opciones descartadas,
  decisores, consultados, factores, consecuencias, motivos ni fechas. Si falta un dato necesario para completar un apartado
  obligatorio, lo pregunta al usuario; si el apartado es opcional, lo omite.

**Registro de solo añadir (*append-only*).**
- Un ADR aceptado MUST NOT modificarse ni borrarse: ni su contexto, ni sus opciones, ni su decisión, ni sus
  consecuencias.
- Si una decisión se sustituye, se añade un ADR nuevo con la nueva decisión (su "Sustituye a" indica el original) y en el
  original **solo** se cambia su **Estado** a `Sustituida por ADR-X-nnnn`. Es la única edición permitida sobre un ADR
  existente, junto con la fila correspondiente del índice.
- Si una decisión deja de aplicarse sin que otra la sustituya, se añade un ADR nuevo que lo decide y el original pasa a
  `Sustituida por` ese ADR.
- Valores del **Estado**: `Propuesta` (en discusión), `Aceptada`, `Rechazada` (se conserva para saber que se valoró) y
  `Sustituida por ADR-X-nnnn`.
- Todo ADR nuevo se registra en el índice de su documento, con enlace a su sección.
- Una decisión de negocio que tenga consecuencias técnicas se registra en `funcional/adr-negocio.md` y la decisión técnica
  que la implementa, en `dev-standards/adr-tecnico.md`, enlazándose entre sí ("Relacionadas", en "Más información").

**Saltos en la numeración de los ADR de negocio y ADR borrados.** El registro de `funcional/adr-negocio.md` no es
correlativo: faltan ADR-N-0004, ADR-N-0010, ADR-N-0011, ADR-N-0012 y ADR-N-0024. Se borraron el 2026-12-13 (commit
`247da61`) por este motivo:
- En las primeras versiones del *harness*, la IA proponía y registraba como ADR de negocio decisiones que eran propias de
  las historias de usuario (reglas, casos límite, mensajes, etc.). De ahí que se generaran ADR en exceso y sin
  justificación: no recogían alternativas valoradas de verdad o solo precisaban reglas que ya estaban en las historias.
- Como **excepción consciente a la regla de solo añadir**, se decidió hacer una limpieza y ajustar las reglas de los
  ADR (el criterio de "Cuándo se registra un ADR de negocio" y la brevedad y fidelidad de "Brevedad y fidelidad"), para
  que no vuelva a ocurrir.
- Los identificadores borrados no se reutilizan: después de la limpieza se siguió numerando desde el ADR-N-0025. Las filas de historial de
  algunas historias, y los artefactos ya archivados de OpenSpec, todavía citan esos identificadores: se conservan como
  registro de lo ocurrido en su momento.
- Esta excepción no cambia la regla: a partir de aquí, un ADR aceptado sigue sin poder modificarse ni borrarse.

## Épicas e historias de usuario

- Cada épica tiene una subcarpeta en `funcional/epicas/` con el nombre `E<nn>-<nombre-en-kebab-case>` (p. ej.
  `E01-gestion-clientes`), que contiene su `epica.md` y un fichero por historia de usuario. La épica se añade al índice
  `funcional/epicas/README.md` y a la lista de épicas del PRD.
- El orden de implementación de las épicas lo fijan la prioridad de la lista de épicas del PRD y el orden de
  dependencia del índice de épicas. Un cambio de ese orden o del alcance de una épica es una decisión de negocio: se
  refleja en el PRD, en el índice y en las épicas afectadas y, si se valoraron alternativas (ver "Cuándo se registra un
  ADR de negocio"), se registra en `funcional/adr-negocio.md`.
- Cada historia de usuario es un fichero `E<nn>-HU<nn>-<nombre-en-kebab-case>.md` (p. ej.
  `E01-HU01-alta-de-cliente.md`). Su identificador (`E01-HU01`) no se reutiliza aunque la historia se descarte.
- Las historias son documentos de **validación de negocio**: describen qué se necesita y cómo se comprueba que está
  bien hecho, desde el punto de vista funcional. MUST NOT contener especificación técnica (pantallas a nivel de
  componentes, endpoints, tablas, tecnologías, código).
- Los criterios de aceptación se escriben como escenarios `Dado / Cuando / Entonces`, comprobables por una persona de
  negocio.
- Estados de una historia: `Borrador` → `Pendiente de validar` → `Validada` (negocio la aprueba) → `Implementada`. También
  `Descartada` y `Pendiente de revisar`: la historia ha cambiado de contexto (p. ej. se ha movido a otra épica o ha
  cambiado el alcance del que depende) y hay que revisar su contenido antes de volver a `Pendiente de validar`. Una
  historia `Validada` solo se modifica con una nueva validación de negocio, anotada en su historial.
- **Mover una historia a otra épica.** Recibe el siguiente identificador libre de la épica de destino y su fichero se
  renombra y se mueve a la carpeta de esa épica (con `git mv`, para conservar su historia). Conserva su historial, en
  el que se anota el movimiento con el identificador anterior, y pasa a `Pendiente de revisar`. La épica de origen la
  quita de su tabla de historias e indica a qué historia se ha movido; el identificador anterior no se reutiliza.
- **Mover parte de una historia.** Si solo se mueven algunos requerimientos, reglas o criterios de aceptación, en la
  historia de origen cada uno conserva su identificador con una nota que indica adónde se ha movido (no se renumera,
  para no romper las referencias desde otras historias), y en la de destino cada uno indica de dónde procede. La
  historia de destino que los recibe pasa a `Pendiente de revisar`.
- Las decisiones que surjan al redactar o validar una historia se escriben en la propia historia (requerimientos, reglas
  o criterios de aceptación, con su entrada en el historial). Solo las que cumplen "Cuándo se registra un ADR de
  negocio" se registran además en `funcional/adr-negocio.md`, y la historia las enlaza.
- Las épicas y historias nuevas se crean a partir de las plantillas de `funcional/plantillas/`.
