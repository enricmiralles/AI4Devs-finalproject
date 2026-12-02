# ADR — Decisiones funcionales y de negocio

Registro de decisiones de negocio en formato [MADR](https://adr.github.io/madr/). Todas las decisiones están en este
documento, cada una en su propia sección (`## ADR-N-nnnn: <título>`). Es de solo añadir: una decisión aceptada no se
modifica nunca; si se sustituye, se añade una nueva y en la original solo se cambia su **Estado** a
`Sustituida por ADR-N-nnnn`. Reglas completas en "Reglas de los ADR" de [documentacion.md](../documentacion.md).

## Índice

| ID | Título | Fecha | Estado |
|---|---|---|---|
| — | Todavía no hay decisiones de negocio registradas | — | — |

## Decisiones

<!-- Cada decisión nueva se añade aquí, al final de las anteriores, copiando la plantilla del final del documento. -->

Todavía no hay decisiones registradas.

## Plantilla de una decisión

Se copia el bloque siguiente al final de "Decisiones", se sustituye `nnnn` por el siguiente número libre y se rellenan
los campos. Los títulos de la plantilla ya tienen el nivel que deben tener en el documento.

````markdown
## ADR-N-nnnn: <Título breve de la decisión>

- **Estado:** Propuesta <!-- Propuesta | Aceptada | Rechazada | Sustituida por ADR-N-nnnn -->
- **Fecha:** <aaaa-mm-dd>
- **Decisores:** <personas o rol que deciden>
- **Consultados:** <personas consultadas (comunicación en ambos sentidos); opcional>
- **Informados:** <personas informadas (comunicación en un sentido); opcional>

### Contexto y planteamiento del problema

<!-- Qué situación o necesidad de negocio obliga a decidir, en lenguaje no técnico. -->

### Factores de decisión

<!-- Opcional. Qué pesa en la decisión para el negocio: plazos, costes, usuarios afectados, normativa... -->

- <factor 1>
- <factor 2>

### Opciones consideradas

1. <opción 1>
2. <opción 2>

### Resultado de la decisión

Opción elegida: «<opción>», porque <justificación en lenguaje no técnico>.

#### Consecuencias

<!-- Qué cambia para usuarios, procesos o alcance; qué se gana y qué se acepta perder. -->

- Bueno, porque <consecuencia positiva>.
- Malo, porque <consecuencia negativa que se acepta>.

#### Confirmación

<!-- Opcional. Cómo comprueba negocio que se cumple la decisión (p. ej. criterios de aceptación de una historia). -->

### Pros y contras de las opciones

<!-- Opcional. Una subsección por opción, con ventajas e inconvenientes para el negocio. -->

#### <opción 1>

- Bueno, porque <ventaja>.
- Malo, porque <inconveniente>.

#### <opción 2>

- Bueno, porque <ventaja>.
- Malo, porque <inconveniente>.

### Más información

- Sustituye a: — / ADR-N-nnnn
- Ámbito: <épicas o historias afectadas: E01, E01-HU02...>
- Relacionadas: <ADR-N-nnnn, ADR-T-nnnn>
````
