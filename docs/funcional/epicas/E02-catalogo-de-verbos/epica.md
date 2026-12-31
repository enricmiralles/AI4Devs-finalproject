# E02 — Catálogo de verbos

| Campo | Valor |
|---|---|
| Estado | Completada |
| Prioridad | Alta |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-31 |

## Objetivo de negocio

Disponer de un único catálogo de verbos irregulares, común a toda la plataforma, con lo necesario para practicar y
corregir: las tres formas de cada verbo, sus traducciones válidas y, si la tiene, una imagen que ayude a recordarlo.

En esta primera fase el catálogo es fijo y llega precargado: la plataforma solo ofrece lo que necesitan las demás
épicas para usarlo. La consulta y la edición del catálogo (con la gestión de las imágenes) son la épica
[E12](../E12-mantenimiento-del-catalogo/epica.md), que se implementa después de E09
([ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)).

## Perfiles implicados

- Profesor (usa el catálogo para preparar las rondas)
- Alumno (practica y hace pruebas con sus verbos)

## Alcance

### Incluido

- Cada verbo tiene su infinitivo, su pasado simple, su participio, una o varias traducciones válidas y, opcionalmente,
  una imagen de uso libre. Un verbo sin imagen se puede usar en las rondas.
- Cada verbo tiene una sola traducción principal, que es la que se muestra como respuesta correcta; se acepta cualquiera
  de ellas. El orden de las demás no importa y no se indica a qué idioma pertenece cada una.
- Una forma puede tener dos palabras que hay que dar las dos (p. ej. *was / were*), o dos alternativas de las que vale
  cualquiera (p. ej. *learnt / learned*), marcadas como opcionales. Como máximo, dos.
- No puede haber dos verbos con el mismo infinitivo.
- Una instalación nueva trae el catálogo precargado con las formas y las traducciones en castellano y catalán (como
  principal, la primera del listado) y las imágenes de los verbos que la tienen, que trae la propia versión asociadas a cada verbo.
  Todos sus verbos están activos.
- Las demás épicas usan el catálogo: los profesores eligen los verbos de las rondas (E04), la corrección los compara con
  las respuestas (E05) y los alumnos los ven en la práctica, en la prueba y en el historial (E06 a E08).
- El catálogo no se puede cambiar desde la plataforma: para corregir un verbo, el cambio lo hace el equipo de desarrollo
  y llega con una nueva versión de la plataforma. Solo se prevén cambios menores, que no vuelven a corregir las pruebas
  ya hechas; si hiciera falta un cambio más importante, el equipo de desarrollo decide qué hacer con ellas (E02-HU09).

### Fuera de alcance

- Consultar el catálogo, dar de alta, modificar, desactivar, reactivar y borrar verbos, y gestionar sus imágenes:
  épica [E12](../E12-mantenimiento-del-catalogo/epica.md).
- Que cada profesor tenga su propio catálogo.
- Distinguir las traducciones por idioma.
- Vocabulario que no sean verbos irregulares.
- Formas con más de dos palabras o más de dos alternativas.
- Importar verbos desde un fichero o volver a cargar el catálogo precargado en una instalación en uso.

## Historias de usuario

| Historia | Título | Prioridad | Estado |
|---|---|---|---|
| [E02-HU09](E02-HU09-catalogo-precargado.md) | Catálogo inicial precargado | Alta | Implementada |

E02-HU01 a E02-HU08 se han movido a la épica [E12](../E12-mantenimiento-del-catalogo/epica.md) como E12-HU01 a
E12-HU08; sus identificadores no se reutilizan. Parte de E02-HU09 (R5, R6, CA3, CA4 y CA5) ha pasado a E12-HU01.

E02-HU09 se comprueba del todo con las épicas que usan el catálogo: al elegir los verbos de una ronda (E04) y al verlos
en la práctica (E06).

## Decisiones relacionadas

- [ADR-N-0001: Traducción válida en cualquier idioma de la plataforma](../../adr-negocio.md#adr-n-0001-traducción-válida-en-cualquier-idioma-de-la-plataforma)
- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)
- [ADR-N-0025: El mantenimiento del catálogo se aplaza: primera fase con un catálogo fijo precargado](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)

## Dudas abiertas

Las dudas pendientes están en la historia, en su apartado «Dudas abiertas».
