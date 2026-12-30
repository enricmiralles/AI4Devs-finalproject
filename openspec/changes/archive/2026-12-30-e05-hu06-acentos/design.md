# Design

## Context

`ErrorLeve` (`IrregularVerbs.Domain/Correccion`) ya detecta una sola diferencia y decide qué cambios de letra admite con
`TecladoQwerty`. Ver proposal.md.

## Goals / Non-Goals

**Goals:** tratar el acento como un cambio de letra admitido, sin reglas nuevas de puntuación.

**Non-Goals:** búsquedas, textos, API y persistencia.

## Decisions

- **Un cambio de letra más.** `TecladoQwerty` declara los grupos de vocales que solo difieren en el acento o la
  diéresis (`aáà`, `eéè`, `iíìï`, `oóò`, `uúùü`) y `ErrorLeve` admite la sustitución dentro de un grupo. Con eso salen
  solos R4 (dos diferencias nunca son un error leve), R5 (formas y traducción) y el caso del acento que falta, sobra o
  está equivocado, que siempre es cambiar una letra por otra.
- **Grupos explícitos**, en lugar de quitar las marcas con la descomposición Unicode: esta convertiría «ñ» en «n» y «ç»
  en «c», que ya tienen su regla en E05-HU05.
- **La igualdad no cambia:** `NormalizadorRespuestas` sigue conservando los acentos, así que un acento mal puesto nunca
  es una respuesta correcta.

Ninguna decisión se propone como ADR. No cambia el modelo de datos ni los endpoints de `readme.md`.
