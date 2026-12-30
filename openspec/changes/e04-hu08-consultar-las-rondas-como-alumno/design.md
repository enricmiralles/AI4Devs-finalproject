## Context

Las rondas, `Ronda.Situacion(hoy, cursoFinalizado)` y la consulta del profesor existen. `Curso.razor` deja vacío el
apartado «Rondas» del alumno. Prototipo de Stitch (proyecto «Irregular Verbs - Propuesta UI (Tailwind)»), pantalla «Panel
del alumno - Verbos Irregulares». Ver `docs/dev-standards/` (`backend.md`, `api-cliente.md`, `frontend.md`,
`localizacion.md`, `tests.md`).

## Goals / Non-Goals

**Goals:** consulta del alumno de sus rondas y de los verbos de cada una.
**Non-Goals:** práctica, prueba, resultados e historial (ver `proposal.md`).

## Decisions

### API y aplicación

- **`ListarRondasCursoQuery` pasa a `[RequiereUsuario]`** y decide por la persona, como `ObtenerCursoQuery`: la profesora
  del curso (con el perfil) recibe lo de siempre; una alumna en activo, solo las rondas con `Situacion` `Activa` o
  `Pasada` (excluye no empezadas y sin verbos); cualquier otra persona, `CursoNoEncontrado`. Un profesor sin acceso deja
  de recibir 403 y recibe 400 si no tiene el perfil ni es alumno: se ajustan los tests.
- **`RondaResumenDTO` suma `NumeroPracticas`, `NumeroPruebas` y `NotaMaxima`**, anulables y sin rellenar hasta E08.
  Alternativa descartada: un DTO propio del alumno, que duplica la lista.
- **Verbos con `GET /api/rondas/{id}/tarjetas`** (`ObtenerTarjetasRondaQuery`, `[RequiereUsuario]`), la ruta que
  `readme.md` (4.2) da a profesor y alumno. `GET /api/rondas/{id}` sigue siendo solo del profesor (lleva verbos nuevos y
  activos). Para quien no puede verla (ajena, no empezada o sin verbos, siendo alumno): `RondaNoEncontrada`.
  **Ampliación de `readme.md`:** la respuesta lleva, además de las tarjetas, los datos de la ronda y del curso, para pintar
  la cabecera sin otra llamada; la URL de la imagen queda para E06-HU01. Se propone al usuario actualizar `readme.md`.

### Cliente

- **Panel en `/mis-cursos/{CursoId:int}`**, en un componente propio para el alumno:
  - Saludo «¡Hola, {nombre}!» y «Curso: {nombre}» en lugar del título del curso. El nombre sale de `IMiCuentaService`
    (`MiCuentaDTO.Nombre`, que incluye los apellidos; el prototipo muestra solo el nombre de pila, y partir el texto no es
    fiable: se muestra completo).
  - Se conserva la pestaña «Rondas» (spec `mis-cursos`), que el prototipo no dibuja.
  - «Rondas activas»: una tarjeta por ronda con insignia «Ronda activa», insignia del curso, nombre y las casillas de
    fecha de inicio, fecha de cierre, número de verbos, prácticas, pruebas y puntuación máxima. El prototipo tiene una sola
    casilla «Intentos»; la historia pide prácticas y pruebas por separado y manda la historia. Sin valor se muestra «—».
  - «Rondas pasadas»: una tarjeta con filas (nombre, fechas, prácticas, pruebas y puntuación) y el subtítulo del
    prototipo. Sin alguna de las dos clases de rondas, su sección no se pinta; sin ninguna, el mensaje de R6.
  - En cada ronda, un botón «Ver verbos» (el prototipo no lo tiene y R3 lo necesita), donde E06 y E07 añadirán los suyos.
- **Verbos en `/mis-cursos/{CursoId:int}/rondas/{RondaId:int}`**, con la misma tabla que `DetalleRonda` (extraída a un
  componente compartido), sin la marca de verbo nuevo ni el máximo de la prueba.
- Estilos con las clases existentes y los tokens de `Estilos/`; los colores y la fuente del prototipo no se copian
  (`frontend.md` fija Inter y los semánticos). Los iconos que falten se añaden a `Icono`.
- Datos con `[PersistentState]` y `[StreamRendering]`, sin caché de servicio.

## Risks / Trade-offs

- [Abrir el listado a cualquier sesión] → el filtro por persona está en el handler, con tests de ajenos.
- [La cuenta profesora y alumna del mismo curso ve la vista de profesora] → es RN2 de E04-HU09; el panel se prueba con un
  alumno del seed.
- [El E2E de `mis-cursos` espera el apartado vacío] → se actualiza.
