# Design

## Context

`CorrectorRespuestas.CorregirForma` compara la respuesta entera con `Palabra1` y lanza `NotSupportedException` en las
formas de dos palabras. `FormaVerbo` ya tiene `Palabra1`, `Palabra2` y `Combinacion`, y `ResultadoRespuesta.Parcial`
existe. Ver proposal.md.

## Goals / Non-Goals

**Goals:** una sola regla para las tres combinaciones y un punto claro donde E05-HU05 añada el medio punto por palabra.

**Non-Goals:** redondeo, presentación y persistencia de los puntos.

## Decisions

- **Todo dentro de `CorregirForma`**, sin tipos nuevos. `CorreccionForma` ya devuelve la `FormaVerbo`, con las dos
  palabras y la combinación (R7).
- **Troceado:** primero `NormalizadorRespuestas.Normalizar` (puntuación final y apóstrofos, como ahora), después se
  parte por espacio, `/` y `,` y se descartan las palabras separadoras sin distinguir mayúsculas. No se cambia el
  normalizador: la traducción se sigue comparando entera. Las formas del catálogo solo llevan letras y ninguna es una
  palabra separadora.
- **Una fórmula:** aciertos distintos ÷ `max(pedidas, escritas)`, con pedidas = 2 solo en las obligatorias. Dar las dos
  alternativas sale 2/2 sin caso especial (R3). Alternativa descartada: una rama por combinación.
- **Puntos sin redondear** (`decimal`); el estado sale de ellos.
- **Solo separadores** (p. ej. «/» o «y»): no queda ninguna palabra y consta como sin responder. La historia no lo
  dice; es un supuesto, con 0 puntos en cualquier caso.

Ninguna decisión se propone como ADR. No cambia el modelo de datos ni los endpoints de `readme.md`.

## Risks / Trade-offs

- [`readme.md` guarda los puntos como `numeric(5,4)` y el total como `numeric(8,4)`, así que tres respuestas de 2/3
  suman 2,0001 y la nota «exacta» (E05-HU04 R5) se desvía en los últimos decimales] → no afecta a este cambio; se
  decide al diseñar la nota y la persistencia (E05-HU04 y E07).
