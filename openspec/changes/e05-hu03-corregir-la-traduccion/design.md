# Design

## Context

`IrregularVerbs.Domain/Correccion` tiene `NormalizadorRespuestas`, `CorrectorRespuestas.CorregirForma` y
`CorreccionRespuesta`, cuya respuesta correcta es una `FormaVerbo`. `Verbo` expone `Traducciones` y
`TraduccionPrincipal`. Todavía no hay ningún caso de uso que use la corrección. Ver proposal.md.

## Goals / Non-Goals

**Goals:** corregir la traducción con la misma normalización que las formas, y que HU04 sume puntos sin distinguir
formas de traducción.

**Non-Goals:** command o query, endpoint, DTO, textos y persistencia: llegan con E06 y E07.

## Decisions

- **`CorrectorRespuestas.CorregirTraduccion(Verbo, string?)`**, función pura como la de las formas. No recibe el idioma
  (ADR-N-0001).
- **Resultado:** `CorreccionRespuesta` pasa a ser una base abstracta (campo, resultado, puntos), con `CorreccionForma`
  (`FormaVerbo` correcta) y `CorreccionTraduccion` (texto correcto). Alternativas descartadas: convertir la respuesta
  correcta en texto, porque obligaría a decidir ahora cómo se presentan las formas de dos palabras (E05-HU02, E06), y
  dos propiedades opcionales en un solo tipo.
- **Punto volado:** se sustituye `·` por `.` solo al comparar traducciones, en la respuesta y en el catálogo. El texto
  devuelto es el del catálogo. Las formas no llevan puntos, así que la normalización común no cambia.
- **El texto del catálogo también se normaliza** antes de comparar (espacios y apóstrofos), para que los dos lados se
  comparen igual.
- **Coincidencia con varias traducciones** (p. ej. dos que solo difieren en `·` y `.`): se muestra la principal si
  está entre ellas y, si no, la de menor `Id`.

Ninguna decisión se propone como ADR. No cambia el modelo de datos ni los endpoints de `readme.md`.
