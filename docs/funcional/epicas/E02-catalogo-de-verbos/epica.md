# E02 — Catálogo de verbos

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Alta |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-10 |

## Objetivo de negocio

Disponer de un único catálogo de verbos irregulares, común a toda la plataforma, con lo necesario para practicar y
corregir: las tres formas de cada verbo, sus traducciones válidas y una imagen que ayude a recordarlo.

## Perfiles implicados

- Administrador (lo mantiene)
- Profesor (lo consulta y lo usa para preparar las rondas, sin modificarlo)

## Alcance

### Incluido

- Cada verbo tiene su infinitivo, su pasado simple, su participio, una o varias traducciones válidas y, opcionalmente,
  una imagen de uso libre. Un verbo sin imagen se puede usar en las rondas.
- La primera traducción es la que se muestra como respuesta correcta; se acepta cualquiera de ellas. No se indica a
  qué idioma pertenece cada una.
- Una forma puede tener dos palabras que hay que dar las dos (p. ej. *was / were*), o dos alternativas de las que vale
  cualquiera (p. ej. *learnt / learned*), marcadas como opcionales. Como máximo, dos.
- No puede haber dos verbos con el mismo infinitivo.
- Una instalación nueva trae el catálogo precargado con las formas y las traducciones en castellano y catalán (la
  castellana primero; el administrador puede cambiar el orden), sin imágenes. La precarga no vuelve a hacerse ni sobrescribe los cambios del administrador.
- El administrador consulta el catálogo, da de alta, modifica, desactiva, reactiva y borra verbos, y gestiona sus
  imágenes:
  - **Modificar** un verbo se aplica en todas las rondas que lo incluyen, también las pasadas. Si cambian sus formas o
    sus traducciones, las notas de las pruebas ya hechas con él se recalculan (E07) y pueden subir o bajar.
  - **Desactivar** un verbo impide añadirlo a las rondas. Las rondas que ya han empezado (activas o pasadas) lo
    conservan sin cambios; las que todavía no han empezado lo pierden. Antes de desactivarlo se muestran al
    administrador las clases y las rondas que lo incluyen.
  - **Borrar** un verbo solo es posible si no está en ninguna ronda; si lo está, solo se puede desactivar.
- El profesor consulta el catálogo en solo lectura y solo ve los verbos activos.

### Fuera de alcance

- Que cada profesor tenga su propio catálogo.
- Distinguir las traducciones por idioma.
- Vocabulario que no sean verbos irregulares.
- Guardar el autor o la fuente de las imágenes: el administrador es responsable de que sean de uso libre.
- Formas con más de dos palabras o más de dos alternativas.
- Importar verbos desde un fichero o volver a cargar el catálogo precargado en una instalación en uso.
- Cómo se recalculan las notas al modificar un verbo (E07) y qué pasa con una ronda que se queda sin verbos (E04).

## Historias de usuario

| Historia | Título | Prioridad | Estado |
|---|---|---|---|
| [E02-HU01](E02-HU01-consultar-el-catalogo.md) | Consultar el catálogo | Alta | Pendiente de validar |
| [E02-HU02](E02-HU02-dar-de-alta-un-verbo.md) | Dar de alta un verbo | Alta | Pendiente de validar |
| [E02-HU03](E02-HU03-formas-con-dos-palabras-o-alternativas.md) | Formas con dos palabras o dos alternativas | Alta | Pendiente de validar |
| [E02-HU04](E02-HU04-imagen-del-verbo.md) | Imagen del verbo | Media | Pendiente de validar |
| [E02-HU05](E02-HU05-modificar-un-verbo.md) | Modificar un verbo | Alta | Pendiente de validar |
| [E02-HU06](E02-HU06-desactivar-y-reactivar-un-verbo.md) | Desactivar y reactivar un verbo | Media | Pendiente de validar |
| [E02-HU07](E02-HU07-borrar-un-verbo-sin-uso.md) | Borrar un verbo que no se ha usado | Media | Pendiente de validar |
| [E02-HU08](E02-HU08-consultar-el-catalogo-como-profesor.md) | Consultar el catálogo como profesor | Media | Pendiente de validar |
| [E02-HU09](E02-HU09-catalogo-precargado.md) | Catálogo inicial precargado | Alta | Pendiente de validar |

Orden de implementación propuesto: E02-HU01 a E02-HU03 y E02-HU09 (el catálogo listo para la primera ronda), después
E02-HU05 y E02-HU04 y, por último, E02-HU06 a E02-HU08. Las comprobaciones de uso en rondas de E02-HU06 y E02-HU07 se
pueden validar del todo cuando estén las rondas (E04).

## Decisiones relacionadas

- [ADR-N-0001: Traducción válida en cualquier idioma de la plataforma](../../adr-negocio.md#adr-n-0001-traducción-válida-en-cualquier-idioma-de-la-plataforma)
- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)

## Dudas abiertas

Las dudas pendientes están en cada historia, en su apartado «Dudas abiertas». La duda de qué pasa con las rondas que ya
incluyen un verbo cuando el administrador lo retira del catálogo se resolvió en
[ADR-N-0014](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos) (E02-HU06 y E02-HU07).
