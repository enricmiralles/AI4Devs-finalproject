## Context

«Nueva ronda» y la consulta de rondas existen con los cambios anteriores.

## Goals / Non-Goals

**Goals:** precargar el formulario. **Non-Goals:** copiar entre cursos.

## Decisions

- **Se resuelve en el cliente:** el selector usa `ListarAsync` del curso y, al elegir, `GET /api/rondas/{id}`; el guardado es el
  `POST` normal, así que la ronda nace independiente. Alternativa descartada: un endpoint de copia.
- **Verbos desactivados:** `readme.md` dice que `GET /api/rondas/{id}` los devuelve «ya descontados»; aquí los devuelve con
  `Activo = false` (E04-HU05 necesitará verlos) y el formulario los descarta y cuenta. Se propone ajustar `readme.md`.
- **Confirmación** con `Modal`; al cancelar, el selector vuelve a su valor anterior.
- El selector no se muestra si el curso no tiene rondas.

## Risks / Trade-offs

- [La ronda de origen cambia tras cargarla] → la copia es la de ese momento; el servidor vuelve a validar al guardar.
