## Why

El alumno entra en su curso y el apartado «Rondas» está vacío: no sabe qué tiene que estudiar ni qué puede repasar.
Parte de la historia
[E04-HU08](../../../docs/funcional/epicas/E04-rondas/E04-HU08-consultar-las-rondas-como-alumno.md) (Validada).

## What Changes

- En su curso, el alumno ve sus rondas empezadas, separadas en activas y pasadas, con las fechas, la situación y los
  campos de prácticas, pruebas y nota máxima todavía sin valor.
- Puede abrir una ronda y ver sus verbos.
- La vista sigue el prototipo de Stitch «Panel del alumno - Verbos Irregulares».

## Capabilities

### New Capabilities
- `consulta-de-rondas-alumno`: qué rondas y qué verbos ve el alumno de su curso activo.

### Modified Capabilities
- `mis-cursos`: el apartado «Rondas» del alumno deja de estar vacío. La capacidad la crea el cambio
  `e04-hu09-mis-cursos`, que hay que archivar antes que este.

## Impact

- API: `GET /api/cursos/{id}/rondas` admite también al alumno; nuevo `GET /api/rondas/{id}/tarjetas`. Sube la versión del
  cliente.
- Cliente: vista de alumno de la página del curso y página nueva con los verbos de una ronda.
- Sin cambios de base de datos.

## Fuera de alcance de la historia

- Rellenar las prácticas, las pruebas y la nota máxima, y las rondas de cursos anteriores (E08).
- Practicar y hacer la prueba (E06, E07): los botones «Practicar» y «Hacer prueba» del prototipo no se muestran.
- El enlace «Cursos pasados» del menú del prototipo (E13-HU14).
- CA8 no se puede cumplir desde esta consulta: sin curso activo manda R7 y el curso finalizado se verá en el historial
  (E08), según lo decidido al preparar este cambio. Aquí solo queda cubierto que una ronda de un curso finalizado se
  calcula como pasada.
