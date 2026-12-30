# Design

## Context

- `Ronda` (`Domain/Rondas/Ronda.cs`) valida en el constructor, tiene `VersionVerbos` y `Situacion(hoy, finalizado)`, pero
  no tiene métodos de edición ni eventos de dominio.
- `IRepositoryRonda` solo lee sin seguimiento y guarda rondas nuevas. `ObtenerRondaQuery` ya da los verbos con su marca
  `Activo`.
- No existen prácticas ni pruebas. No hay forma de desactivar verbos desde la plataforma (E12).
- Normas: [backend](../../../docs/dev-standards/backend.md), [API y cliente](../../../docs/dev-standards/api-cliente.md),
  [frontend](../../../docs/dev-standards/frontend.md), [localización](../../../docs/dev-standards/localizacion.md) y
  [tests](../../../docs/dev-standards/tests.md).

## Goals / Non-Goals

**Goals:** editar y borrar rondas, y que E06 y E07 se conecten sin modificar estos casos de uso.

**Non-Goals:** entidades, tablas o recuentos reales de prácticas y pruebas; control de concurrencia entre pestañas.

## Decisions

### 1. Un solo guardado: `PUT /api/rondas/{idRonda}`

Recibe `GuardarRondaRequest` (nombre, fechas, máximo, lista completa de ids de verbos y `Confirmado`), que atiende
`EditarRondaCommand`. **Se aparta de `readme.md`** (4.2), que separa `PUT /api/rondas/{id}/verbos`: las historias exigen
una pantalla en la que cancelar descarta todo, y dos llamadas no son atómicas. Decidido con el usuario.

`GuardarRondaRequest` no exige verbos en el DTO: la regla («no puede quedar sin verbos») la aplica el dominio y admite la
lista vacía solo si la ronda ya estaba sin verbos, para poder cambiar sus datos (E12-HU09 R6).

### 2. El aviso es una respuesta, no un error

Si hace falta confirmar y `Confirmado` es falso, no se guarda nada y se devuelve `RespuestaApi<ResultadoRondaDTO>` con
`Realizado = false` y el `AvisoRondaDTO`: verbos que se quitan, si queda sin verbos, prácticas, pruebas y alumnos con
pruebas. Con `Confirmado` se ejecuta sin volver a avisar.

- Alternativa descartada: `ValidationException`, cuyo contrato solo lleva clave y mensaje.
- Alternativa descartada: que el cliente calcule el aviso; no conoce el «hoy» de la plataforma y la regla quedaría
  duplicada.

Se pide confirmación si: la lista pedida difiere de la guardada y hay pruebas; o la ronda pasa de empezada a no empezada
y tiene verbos desactivados que se van a quitar.

### 3. Reglas en el dominio

`Ronda.Editar(...)` recibe los datos, el día de hoy y los verbos desactivados, y devuelve qué ha cambiado. Reutiliza las
validaciones del constructor. Retira los desactivados solo al pasar de empezada a no empezada y sube `VersionVerbos` con
cualquier cambio de la lista.

El cambio del profesor se mide comparando la lista pedida con la guardada, antes de la retirada automática: retirar
desactivados no cuenta como cambio suyo y conserva las pruebas (ADR-N-0028). Los ids que no estaban guardados MUST ser de
verbos activos (`RondaVerboNoDisponible`).

### 4. Puntos de enganche para E06 y E07

Decidido con el usuario.

- **Recuento (lectura):** `IProveedorActividadRonda` en `Application`, de 0 a n implementaciones (como
  `IProveedorClaimsUsuario`), cuyos recuentos se suman. Sin ninguna, cero. No se registra implementación en este cambio.
- **Borrado (escritura sobre otros agregados):** eventos de dominio de `Ronda`, sin manejadores en este cambio.

| Evento | Cuándo | Qué hará quien lo atienda |
|---|---|---|
| `VerbosRondaCambiadosEvent` | El profesor cambia la lista | E07 borra las pruebas |
| `RondaSinVerbosEvent` | La retirada deja la ronda vacía | E06 y E07 borran prácticas y pruebas |
| `RondaBorradaEvent` | Antes de borrar la ronda | E06 y E07 borran prácticas y pruebas |

`RondaBorradaEvent` se publica antes de guardar, así que sus manejadores pueden quitar las filas que la FK `Restrict`
protegería (ver «Eventos de dominio entre agregados» en backend). Los tests registran un proveedor y manejadores de
prueba.

### 5. Borrado: `DELETE /api/rondas/{idRonda}?confirmado=`

`BorrarRondaCommand`. Con actividad y sin `confirmado`, no borra y devuelve el aviso. La pantalla siempre pide
confirmación y envía `confirmado=true` solo si mostró la actividad, de modo que la surgida entretanto se avisa. Los
recuentos para la pantalla se añaden a `RondaDetalleDTO`.

### 6. Autorización y errores

Los dos commands llevan `[AuthorizeActions(Rol.Profesor)]`. Ronda inexistente o ajena: `RondaNoEncontrada`; curso
finalizado: `CursoFinalizado`; nombre repetido (excluyendo la propia, también por el índice único): `RondaNombreRepetido`.

### 7. Cliente

- Página nueva `/mis-cursos/rondas/{RondaId}/editar` (no `Modal`, por la lista de verbos, como `NuevaRonda`). El selector
  de verbos se extrae de `NuevaRonda` a un componente común, que aquí incluye los desactivados de la ronda, señalados.
- `DetalleRonda` ofrece «Editar» y «Borrar» si el curso no está finalizado. Avisos y confirmaciones en `Modal`.

## Risks / Trade-offs

- [Los criterios con actividad solo se prueban con simulaciones] → La propuesta los lista para E06, E07, E08, E12 y E13.
- [E06 o E07 olvidan conectarse y el borrado falla o no borra] → La FK `Restrict` del `readme.md` lo hace fallar; la
  propuesta lo deja escrito.
- [Dos guardados a la vez] → Gana el último (aceptado en las historias).

## Migration Plan

Sin migración. Subir `VersionCliente.Actual` y `Version` (procedimiento de «Versión del cliente»).

## Documentación a actualizar (requiere confirmación del usuario)

`readme.md`: el `PUT` único, el `DELETE` con actividad, la nota de `Ronda` «solo se borra sin prácticas ni pruebas» y la
de `Curso` «nunca ha tenido alumnos ni rondas». No se propone ningún ADR nuevo.
