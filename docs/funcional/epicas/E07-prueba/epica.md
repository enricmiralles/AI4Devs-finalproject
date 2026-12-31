# E07 — Prueba

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Alta |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-31 |

## Objetivo de negocio

Que el alumno se autoevalúe en las mismas condiciones que la prueba del aula y sepa cómo va antes de hacerla, con una
nota orientativa sin valor académico.

## Perfiles implicados

- Alumno

## Alcance

### Incluido

- Solo se puede hacer en las rondas activas, sin límite de tiempo y tantas veces como se quiera.
- Verbos que entran:
  - si la ronda tiene tantos verbos como el máximo o menos, entran todos;
  - si tiene más, entran todos los verbos nuevos y el resto se completa con una selección aleatoria, distinta en
    cada prueba. Si los nuevos superan el máximo, se elige al azar entre ellos.
- De cada verbo se da una forma al azar como pista y el alumno completa las demás.
- La prueba se hace verbo a verbo, en la misma tarjeta que la práctica (E06-HU01), en orden aleatorio, pudiendo ir hacia
  delante y hacia atrás y cambiar las respuestas hasta enviarla. No hay corrección intermedia ni se ve
  la imagen del verbo.
- Solo cuenta una prueba que el alumno envía: una prueba abandonada o a medias se descarta y no se puede retomar.
- Al enviarla, se corrige con los criterios de E05 y el catálogo vigente en ese momento, y el alumno ve su nota en
  porcentaje (de 0 a 100) y el detalle de sus errores agrupados por verbo. Una prueba que se envía cuando su ronda ya
  no está activa, o el profesor ha cambiado sus verbos o la ha borrado, se descarta.
- Se guarda el resultado de cada prueba, con las respuestas del alumno.

### Fuera de alcance

- Pruebas en rondas que ya no están activas.
- Volver a corregir las pruebas ya hechas cuando el administrador modifica un verbo: queda para la épica
  [E12](../E12-mantenimiento-del-catalogo/epica.md) (E12-HU10).
- Avisar en tiempo real a los alumnos conectados de que una ronda deja de estar activa: queda para la épica
  [E11](../E11-avisos-en-tiempo-real/epica.md), fuera del MVP.
- Consultar más tarde el detalle de las pruebas ya hechas (solo se ve al terminar la prueba).
- Cualquier uso de la nota con valor académico.

## Historias de usuario

| Historia | Título | Prioridad | Estado |
|---|---|---|---|
| [E07-HU01](E07-HU01-empezar-una-prueba.md) | Empezar una prueba en una ronda activa | Alta | Pendiente de validar |
| [E07-HU02](E07-HU02-responder-la-prueba-verbo-a-verbo.md) | Responder la prueba verbo a verbo | Alta | Pendiente de validar |
| [E07-HU03](E07-HU03-enviar-la-prueba-y-ver-mi-nota.md) | Enviar la prueba y ver mi nota | Alta | Pendiente de validar |
| [E07-HU04](E07-HU04-detalle-de-errores-de-la-prueba.md) | Detalle de los errores de la prueba | Alta | Pendiente de validar |

Orden de implementación propuesto: E07-HU01, E07-HU02 y E07-HU03 (empezar, responder y enviar la prueba con su nota, lo
mínimo para el piloto) y, después, E07-HU04 (el detalle de errores). La nota máxima y el número de pruebas de cada
ronda se ven con E08.

E07-HU05 (aviso de ronda que deja de estar activa) se ha movido a [E11-HU01](../E11-avisos-en-tiempo-real/E11-HU01-aviso-de-ronda-que-deja-de-estar-activa.md),
fuera del MVP; su identificador no se reutiliza. E07-HU06 (volver a corregir las pruebas al modificar un verbo) se ha
movido a [E12-HU10](../E12-mantenimiento-del-catalogo/E12-HU10-volver-a-corregir-las-pruebas-al-modificar-un-verbo.md),
porque solo ocurre al modificar verbos del catálogo ([ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)); su identificador no se reutiliza.

## Decisiones relacionadas

- [ADR-N-0022: La prueba se responde verbo a verbo, con detalle de errores al terminar, y se descarta si no se envía a tiempo](../../adr-negocio.md#adr-n-0022-la-prueba-se-responde-verbo-a-verbo-con-detalle-de-errores-al-terminar-y-se-descarta-si-no-se-envía-a-tiempo)
- [ADR-N-0033: Práctica seguida que siempre continúa donde se dejó](../../adr-negocio.md#adr-n-0033-práctica-seguida-que-siempre-continúa-donde-se-dejó)
- [ADR-N-0002: Puntuación parcial de los errores leves de escritura](../../adr-negocio.md#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura)
- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)

## Dudas abiertas

Las dudas pendientes están en cada historia, en su apartado «Dudas abiertas». Al redactar las historias se ha decidido:

- Una prueba que el alumno deja a medias se descarta: solo cuenta la que envía (E07-HU02).
- La prueba se responde verbo a verbo, sin corrección intermedia; al enviarla se ve la nota y el detalle de los errores
  por verbo (E07-HU02 a E07-HU04).
- Una prueba que se está haciendo mientras el administrador modifica un verbo se corrige con el catálogo vigente al
  enviarla (E07-HU03).
- Los verbos salen en orden aleatorio y una prueba que se envía con la ronda ya no activa se descarta, sin aviso previo
  (E07-HU01 y E07-HU03). El aviso en tiempo real a los conectados es la épica E11, fuera del MVP.
- Todo ello está registrado en [ADR-N-0022](../../adr-negocio.md#adr-n-0022-la-prueba-se-responde-verbo-a-verbo-con-detalle-de-errores-al-terminar-y-se-descarta-si-no-se-envía-a-tiempo).
