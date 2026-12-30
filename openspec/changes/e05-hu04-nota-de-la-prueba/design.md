# Design

## Context

`IrregularVerbs.Domain/Correccion` da por cada respuesta una `CorreccionRespuesta` con sus `Puntos` (`decimal`, de 0 a
1, sin redondear). No existe todavía la entidad de la prueba. Ver proposal.md.

## Goals / Non-Goals

**Goals:** una función pura que E07 use al enviar y al volver a corregir una prueba (RN4).

**Non-Goals:** entidades, persistencia y presentación.

## Decisions

- **`NotaPrueba.Calcular(IEnumerable<CorreccionRespuesta>)`** en `Domain/Correccion`. Devuelve puntos obtenidos, puntos
  posibles (una por corrección: la pista no se corrige), nota exacta y nota mostrada. Sin ninguna corrección,
  `ArgumentException`: no hay prueba sin respuestas que completar.
- **Nota exacta con 6 decimales**, la precisión de `Pruebas.Nota` en `readme.md` (`numeric(9,6)`). La mostrada se
  redondea desde ella con `MidpointRounding.AwayFromZero`. Los tercios no son exactos en `decimal`, así que sin este
  paso una nota que es exactamente x,5 podría redondearse hacia abajo. Las notas reales que no son x,5 distan de x,5
  mucho más que la sexta cifra, por lo que no les afecta. Alternativa descartada: puntos como fracciones, que obliga a
  cambiar la corrección y el modelo de datos.
- **Puntos obtenidos sin redondear**: su precisión al guardarlos se decide con la persistencia.

Ninguna decisión se propone como ADR. No cambia el modelo de datos ni los endpoints de `readme.md`.

## Risks / Trade-offs

- [`readme.md` guarda cada respuesta como `numeric(5,4)`, así que una nota recalculada a partir de los valores
  guardados puede diferir en los últimos decimales (tres veces 2/3 suman 2,0001)] → E07 MUST calcular la nota con los
  puntos de la corrección, no con los leídos de la base de datos, o ampliar la precisión de la columna.
