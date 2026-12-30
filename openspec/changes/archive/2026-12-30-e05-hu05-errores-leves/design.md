# Design

## Context

`CorrectorRespuestas` (`IrregularVerbs.Domain/Correccion`) compara palabras y traducciones por igualdad, tras
`NormalizadorRespuestas`. En las formas, los puntos son el número de palabras del catálogo acertadas. Ningún caso de uso
consume todavía la corrección. Ver proposal.md.

## Goals / Non-Goals

**Goals:** detectar un error leve con una regla general, igual para formas y traducciones, y dejar un único punto donde
E05-HU06 añada los errores de acento.

**Non-Goals:** command, endpoint, DTO, textos y persistencia (E06 y E07); configurar el teclado o el descuento.

## Decisions

- **`ErrorLeve.Es(escrita, esperada)`**, función pura en `Correccion`, sobre textos ya normalizados y sin distinguir
  mayúsculas. Recorre los dos textos hasta la primera diferencia y comprueba que el resto coincide tras una sola
  operación: sustitución admitida (también de una grafía por otra de distinta longitud), letra que falta, letra que sobra o trasposición de dos seguidas. Devuelve `false` si
  son iguales o si lo escrito tiene una sola letra. Alternativa descartada: distancia de Damerau-Levenshtein, que da
  la distancia pero no distingue qué sustituciones se admiten sin añadir más lógica.
- **Teclas vecinas por distancia (`TecladoQwerty`).** Se declaran solo las tres filas de letras con su desplazamiento
  horizontal (en anchos de tecla): `qwertyuiop` 0, `asdfghjklñ` 0,25 y `zxcvbnm` 0,75. La posición de cada tecla sale
  de su fila y columna. Dos teclas son vecinas si están en la misma fila a distancia 1, o en filas contiguas a menos
  de 1 (se tocan). No hay lista de pares ni casos de los criterios de aceptación en el código; los criterios son tests.
  Alternativa descartada: tabla de vecinas escrita a mano, más difícil de revisar y propensa a asimetrías.
- **La «ñ» forma parte del teclado** (R1: teclado habitual de castellano y catalán), así que es vecina de *l* y *p*.
  La «ç» no toca ninguna letra y no se declara en las filas.
- **Confusiones por la forma (R12):** no salen de ninguna distancia; son un conjunto explícito (*b/d*, *p/q*, *b/p*,
  *n/u*) junto a `TecladoQwerty`.
- **Confusiones por el sonido (R13):** dos grupos explícitos, {*c*, *ç*, *s*, *ss*} y {*ñ*, *ny*, *n*}. En la primera
  diferencia se prueba a cambiar una grafía por otra del mismo grupo y comparar el resto, así que «ss» por «ç» o «ny»
  por «ñ» cuentan como un solo error. E05-HU06 queda solo con acentos y diéresis (ADR-N-0032).
- **Signos (R8).** Una sustitución entre espacio, guion, apóstrofo y punto es un error leve; entre una letra y un signo,
  no. Los signos que faltan o sobran ya los cubren la inserción y el borrado. La regla vale para la traducción; las
  formas no llegan con signos separadores. El punto volado ya se compara como punto.
- **Formas.** Cada palabra del catálogo vale 1 si está escrita, 1/2 si alguna palabra escrita tiene un error leve
  respecto de ella, y 0 si no. Cada palabra escrita se usa una sola vez: se asignan primero las exactas y después, entre
  las restantes, la asignación que más puntúa (como mucho dos palabras del catálogo).
- **Otra forma del mismo verbo (RN2).** Una palabra escrita igual a una palabra de cualquier forma del verbo no se
  considera error leve de ninguna. En la traducción no aplica.
- **Traducción.** Primero la coincidencia exacta con cualquiera; si no hay, el error leve. En los dos casos se
  mantiene el orden actual (principal y después menor `Id`).

Ninguna decisión se propone como ADR (las de negocio son ADR-N-0031 y ADR-N-0032). No cambia el modelo de datos ni los endpoints de
`readme.md`, cuya columna `Puntos` ya contempla la mitad por error leve.

## Risks / Trade-offs

- [Una palabra inventada o de otro verbo a un solo error puntúa la mitad] → riesgo asumido (RN5, ADR-N-0002).
- [Con otro teclado físico las vecinas no coinciden] → fuera de alcance.
