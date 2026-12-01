# Documentación del proyecto

Este fichero describe qué documentación funcional y de decisiones mantiene el proyecto, dónde está y qué reglas sigue.
Las instrucciones para trabajar con el código están aparte: [AGENTS.md](../AGENTS.md), [backend.md](dev-standards/backend.md),
[frontend.md](dev-standards/frontend.md) y [tests.md](dev-standards/tests.md).

## Estructura

```
docs/
  documentacion.md            Este fichero
  adr-tecnico/                Registro de decisiones técnicas y de arquitectura (MADR)
    README.md                 Índice de los ADR técnicos
    plantilla.md              Plantilla MADR de un ADR técnico
    ADR-T-0001-<titulo>.md    Un ADR por fichero
  funcional/                  Documentación funcional y de negocio (lenguaje no técnico)
    prd.md                    PRD: qué producto se construye y para quién
    adr-negocio/              Registro de decisiones funcionales y de negocio (MADR)
      README.md               Índice de los ADR de negocio
      plantilla.md            Plantilla MADR de un ADR de negocio
      ADR-N-0001-<titulo>.md  Un ADR por fichero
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
| `funcional/prd.md` | Visión del producto: problema, usuarios, objetivos, alcance y épicas | Negocio, producto, equipo | No técnico | Sí; es un documento vivo con historial de cambios |
| `funcional/adr-negocio/` | Decisiones funcionales y de negocio tomadas durante la vida del producto | Negocio, producto, equipo | No técnico | Solo se añaden entradas (ver "Reglas de los ADR") |
| `adr-tecnico/` | Decisiones técnicas y de arquitectura | Equipo técnico | Técnico | Solo se añaden entradas (ver "Reglas de los ADR") |
| `funcional/epicas/<épica>/epica.md` | Objetivo y alcance de una épica e índice de sus historias | Negocio, producto, equipo | No técnico | Sí |
| `funcional/epicas/<épica>/<historia>.md` | Una historia de usuario: descripción, requerimientos y criterios de aceptación | Negocio (para validarla), equipo | No técnico | Sí, hasta que se valida (ver "Historias de usuario") |

## PRD

`funcional/prd.md` describe el producto que se va a construir desde el punto de vista de negocio. MUST NOT contener detalles
técnicos (tecnologías, arquitectura, base de datos, API): esos van en `adr-tecnico/`,  y en las instrucciones de código.
Es un documento vivo: se actualiza cuando cambia la visión o el alcance, y cada cambio se anota en su historial. Si el
cambio responde a una decisión, se registra también en `funcional/adr-negocio/` y el PRD la enlaza.

## Reglas de los ADR

Los ADR siguen el formato [MADR 4.0](https://adr.github.io/madr/) (Markdown Architectural Decision Records), con los
títulos de las secciones en español. Hay dos registros, `funcional/adr-negocio/` y `adr-tecnico/`, cada uno
con su índice (`README.md`) y su plantilla (`plantilla.md`).

**Formato.**
- Cada decisión es un fichero `ADR-N-nnnn-<titulo-en-kebab-case>.md` (negocio) o `ADR-T-nnnn-<titulo-en-kebab-case>.md`
  (técnico), creado copiando la `plantilla.md` de su registro. El identificador es correlativo y no se reutiliza nunca,
  aunque la decisión se rechace.
- Los metadatos van en el front matter YAML, con las claves de MADR: `status`, `date` (`aaaa-mm-dd`), `decision-makers`
  y, opcionales, `consulted` e `informed`.
- Secciones, en este orden (las marcadas como opcionales se pueden omitir):

  | Sección | Equivale en MADR a | Contenido |
  |---|---|---|
  | `# ADR-X-nnnn: <título>` | título | El problema y la solución elegida, en breve |
  | Contexto y planteamiento del problema | Context and Problem Statement | Qué obliga a decidir |
  | Factores de decisión (opcional) | Decision Drivers | Fuerzas o requisitos que pesan en la decisión |
  | Opciones consideradas | Considered Options | Lista numerada de opciones |
  | Resultado de la decisión | Decision Outcome | `Opción elegida: «<opción>», porque <justificación>` |
  | → Consecuencias | Consequences | Viñetas `Bueno, porque…`, `Malo, porque…` o `Neutral, porque…` |
  | → Confirmación (opcional) | Confirmation | Cómo se comprueba que se cumple (test, comprobación de arranque, revisión...) |
  | Pros y contras de las opciones (opcional) | Pros and Cons of the Options | Una subsección por opción con `Bueno/Malo/Neutral, porque…` |
  | Más información | More Information | `Sustituye a`, `Componentes afectados` (técnico) o `Ámbito` (negocio), `Relacionadas` y, en los técnicos, dónde está documentado |
- Los ADR de negocio MUST NOT contener detalles técnicos (mismo criterio que el PRD).

**Registro de solo añadir (*append-only*).**
- Un ADR aceptado MUST NOT modificarse ni borrarse: ni su contexto, ni sus opciones, ni su decisión, ni sus
  consecuencias.
- Si una decisión se sustituye, se añade un ADR nuevo con la nueva decisión (su "Sustituye a" indica el original) y en el
  original **solo** se cambia `status` a `Sustituida por ADR-X-nnnn`. Es la única edición permitida sobre un ADR
  existente, junto con la fila correspondiente del índice.
- Si una decisión deja de aplicarse sin que otra la sustituya, se añade un ADR nuevo que lo decide y el original pasa a
  `Sustituida por` ese ADR.
- Valores de `status`: `Propuesta` (en discusión), `Aceptada`, `Rechazada` (se conserva para saber que se valoró) y
  `Sustituida por ADR-X-nnnn`.
- Todo ADR nuevo se registra en el índice (`README.md`) de su registro, con enlace al fichero.
- Una decisión de negocio que tenga consecuencias técnicas se registra en `funcional/adr-negocio/` y la decisión técnica
  que la implementa, en `adr-tecnico/`, enlazándose entre sí ("Relacionadas", en "Más información").

## Épicas e historias de usuario

- Cada épica tiene una subcarpeta en `funcional/epicas/` con el nombre `E<nn>-<nombre-en-kebab-case>` (p. ej.
  `E01-gestion-clientes`), que contiene su `epica.md` y un fichero por historia de usuario. La épica se añade al índice
  `funcional/epicas/README.md` y a la lista de épicas del PRD.
- Cada historia de usuario es un fichero `E<nn>-HU<nn>-<nombre-en-kebab-case>.md` (p. ej.
  `E01-HU01-alta-de-cliente.md`). Su identificador (`E01-HU01`) no se reutiliza aunque la historia se descarte.
- Las historias son documentos de **validación de negocio**: describen qué se necesita y cómo se comprueba que está
  bien hecho, desde el punto de vista funcional. MUST NOT contener especificación técnica (pantallas a nivel de
  componentes, endpoints, tablas, tecnologías, código).
- Los criterios de aceptación se escriben como escenarios `Dado / Cuando / Entonces`, comprobables por una persona de
  negocio.
- Estados de una historia: `Borrador` → `Pendiente de validar` → `Validada` (negocio la aprueba) → `Implementada`. También
  `Descartada`. Una historia `Validada` solo se modifica con una nueva validación de negocio, anotada en su historial.
- Las decisiones que surjan al redactar o validar una historia se registran en `funcional/adr-negocio/` y la historia las enlaza.
- Las épicas y historias nuevas se crean a partir de las plantillas de `funcional/plantillas/`.
