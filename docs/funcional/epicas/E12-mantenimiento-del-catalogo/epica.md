# E12 — Mantenimiento del catálogo

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Media |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-21 |

## Objetivo de negocio

Que el administrador mantenga el catálogo de verbos desde la plataforma (lo consulte, lo complete, lo corrija y añada
imágenes que ayuden a recordar cada verbo) y que los profesores puedan consultarlo. Hasta esta épica el catálogo es fijo
y llega precargado, con las imágenes de algunos verbos (E02). Se implementa después de E09 y antes de E10
([ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)).

## Perfiles implicados

- Administrador (lo mantiene)
- Profesor (lo consulta, sin modificarlo)
- Alumno (sus rondas y sus notas reflejan los cambios del catálogo)

## Alcance

### Incluido

- El catálogo que hasta ahora era fijo (E02) pasa a mantenerlo el administrador, con los mismos verbos. Desde entonces,
  la precarga no vuelve a hacerse ni sobrescribe los cambios del administrador.
- Cada verbo puede tener, opcionalmente, una imagen de uso libre. Un verbo sin imagen se puede usar en las rondas.
- El administrador consulta el catálogo, da de alta, modifica, desactiva, reactiva y borra verbos, y gestiona sus
  imágenes:
  - **Modificar** un verbo se aplica en todas las rondas que lo incluyen, también las pasadas. Si cambian sus formas o
    sus traducciones, las notas de las pruebas ya hechas con él se recalculan (E12-HU10) y pueden subir o bajar.
  - **Desactivar** un verbo impide añadirlo a las rondas. Las rondas que ya han empezado (activas o pasadas) lo
    conservan sin cambios; las que todavía no han empezado lo pierden y, si se quedan sin verbos, se marcan como tales
    (E12-HU09). Antes de desactivarlo se muestran al administrador los cursos y las rondas que lo incluyen.
  - **Borrar** un verbo solo es posible si no está en ninguna ronda; si lo está, solo se puede desactivar.
- El profesor consulta el catálogo en solo lectura y solo ve los verbos activos.

### Fuera de alcance

- Guardar el autor o la fuente de las imágenes: el administrador es responsable de que sean de uso libre.
- Importar verbos desde un fichero o volver a cargar el catálogo precargado en una instalación en uso.
- Lo que ya está fuera del alcance de E02 (catálogos por profesor, traducciones por idioma, otro vocabulario, formas
  con más de dos palabras).

## Historias de usuario

| Historia | Título | Prioridad | Estado |
|---|---|---|---|
| [E12-HU01](E12-HU01-consultar-el-catalogo.md) | Consultar el catálogo | Alta | Pendiente de revisar |
| [E12-HU02](E12-HU02-dar-de-alta-un-verbo.md) | Dar de alta un verbo | Alta | Pendiente de revisar |
| [E12-HU03](E12-HU03-formas-con-dos-palabras-o-alternativas.md) | Formas con dos palabras o dos alternativas | Alta | Pendiente de revisar |
| [E12-HU04](E12-HU04-imagen-del-verbo.md) | Imagen del verbo | Media | Pendiente de revisar |
| [E12-HU05](E12-HU05-modificar-un-verbo.md) | Modificar un verbo | Alta | Pendiente de revisar |
| [E12-HU06](E12-HU06-desactivar-y-reactivar-un-verbo.md) | Desactivar y reactivar un verbo | Media | Pendiente de revisar |
| [E12-HU07](E12-HU07-borrar-un-verbo-sin-uso.md) | Borrar un verbo que no se ha usado | Media | Pendiente de revisar |
| [E12-HU08](E12-HU08-consultar-el-catalogo-como-profesor.md) | Consultar el catálogo como profesor | Media | Pendiente de revisar |
| [E12-HU09](E12-HU09-ronda-que-se-queda-sin-verbos.md) | Ronda que se queda sin verbos | Media | Pendiente de revisar |
| [E12-HU10](E12-HU10-volver-a-corregir-las-pruebas-al-modificar-un-verbo.md) | Volver a corregir las pruebas al modificar un verbo | Media | Pendiente de revisar |

Procedencia: E12-HU01 a E12-HU08 eran E02-HU01 a E02-HU08; E12-HU09 era E04-HU07, y E12-HU10, E07-HU06. E12-HU01
recibe además parte de E02-HU09 (R10, R11, CA10 a CA12). Están pendientes de revisar: antes de volver a validarlas hay
que comprobar que siguen siendo coherentes con E02 a E09 tal como se hayan implementado.

Orden de implementación propuesto: E12-HU01 a E12-HU03 (consultar y completar el catálogo), después E12-HU05 con
E12-HU10 y E12-HU04 y, por último, E12-HU06 con E12-HU09, E12-HU07 y E12-HU08.

## Decisiones relacionadas

- [ADR-N-0001: Traducción válida en cualquier idioma de la plataforma](../../adr-negocio.md#adr-n-0001-traducción-válida-en-cualquier-idioma-de-la-plataforma)
- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)
- [ADR-N-0028: Rondas: edición, borrado con actividad, verbos desactivados y rondas sin verbos](../../adr-negocio.md#adr-n-0028-rondas-edición-borrado-con-actividad-verbos-desactivados-y-rondas-sin-verbos)
- [ADR-N-0025: El mantenimiento del catálogo se aplaza: primera fase con un catálogo fijo precargado](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)

## Dudas abiertas

- Revisar las diez historias (estado «Pendiente de revisar») antes de validarlas de nuevo.
- Las dudas pendientes de cada historia están en su apartado «Dudas abiertas».
