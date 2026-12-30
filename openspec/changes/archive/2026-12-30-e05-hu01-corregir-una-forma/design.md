# Design

## Context

`Verbo` ya expone sus tres `FormaVerbo` (una o dos palabras, con `CombinacionPalabras`). No hay código de corrección. Las
formas del catálogo son solo letras sin acentos. Ver proposal.md.

## Goals / Non-Goals

**Goals:** una única corrección, sin estado, que usen la práctica y la prueba y que amplíen HU02, HU03, HU05 y HU06.

**Non-Goals:** command o query, endpoint, DTO, textos y persistencia: llegan con E06 y E07.

## Decisions

- **La corrección vive en `IrregularVerbs.Domain/Correccion`**, como funciones puras sobre `Verbo`. Es una regla de
  negocio sin dependencias. Alternativa descartada: un handler de MediatR, porque todavía no hay caso de uso y obligaría
  a los de práctica y prueba a anidar requests.
- **`ResultadoRespuesta` en `IrregularVerbs.Shared`**, con los valores numéricos de `readme.md` (3.2): lo usarán el
  dominio y los DTO. Se declara completo para que los números no cambien.
- **Resultado por campo:** campo, `ResultadoRespuesta`, puntos (`decimal`, 0 a 1) y la `FormaVerbo` correcta. El
  dominio no genera textos (R11).
- **Orden de la comprobación:** normalizar; en blanco; igual a la forma pedida; incorrecta. No hace falta reconocer
  otras formas del verbo: valen 0 como cualquier otra respuesta. HU05 añadirá el error leve antes de «incorrecta» y ahí
  excluirá las otras formas.
- **Normalización en un solo sitio**, reutilizable por la traducción: forma compuesta Unicode, apóstrofos, espacios,
  puntuación final y comparación sin mayúsculas.
- **Forma pedida con dos palabras:** la corrección la rechaza con una excepción de programación hasta HU02.
- **Campos a completar:** los cuatro `CampoVerbo` menos la pista.

Ninguna decisión se propone como ADR. Sigue el modelo de datos y los endpoints de `readme.md`.

## Risks / Trade-offs

- [Hasta HU02 no se corrigen *be*, *learn*, *burn* ni *spoil* en sus formas dobles] → no hay pantallas que la usen antes;
  HU02 va antes de E06 en el orden de implementación.
