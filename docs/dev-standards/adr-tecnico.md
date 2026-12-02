# ADR — Decisiones técnicas y de arquitectura

Registro de decisiones técnicas en formato [MADR](https://adr.github.io/madr/). Todas las decisiones están en este
documento, cada una en su propia sección (`## ADR-T-nnnn: <título>`). Es de solo añadir: una decisión aceptada no se
modifica nunca; si se sustituye, se añade una nueva y en la original solo se cambia su **Estado** a
`Sustituida por ADR-T-nnnn`. Reglas completas en "Reglas de los ADR" de [documentacion.md](../documentacion.md).

## Índice

| ID | Título | Fecha | Estado |
|---|---|---|---|
| — | Todavía no hay decisiones técnicas registradas | — | — |

## Decisiones

<!-- Cada decisión nueva se añade aquí, al final de las anteriores, copiando la plantilla del final del documento. -->

Todavía no hay decisiones registradas.

## Plantilla de una decisión

Se copia el bloque siguiente al final de "Decisiones", se sustituye `nnnn` por el siguiente número libre y se rellenan
los campos. Los títulos de la plantilla ya tienen el nivel que deben tener en el documento.

````markdown
## ADR-T-nnnn: <Título breve: el problema resuelto y la solución elegida>

- **Estado:** Propuesta <!-- Propuesta | Aceptada | Rechazada | Sustituida por ADR-T-nnnn -->
- **Fecha:** <aaaa-mm-dd>
- **Decisores:** <personas o rol que deciden>
- **Consultados:** <personas consultadas (comunicación en ambos sentidos); opcional>
- **Informados:** <personas informadas (comunicación en un sentido); opcional>

### Contexto y planteamiento del problema

<!-- Qué situación técnica obliga a decidir, en dos o tres frases o como pregunta. Se pueden enlazar incidencias o
hallazgos. -->

### Factores de decisión

<!-- Opcional. Fuerzas o requisitos que pesan en la decisión. -->

- <factor 1>
- <factor 2>

### Opciones consideradas

1. <opción 1>
2. <opción 2>
3. <opción 3>

### Resultado de la decisión

Opción elegida: «<opción>», porque <justificación: cumple el factor X, es la única que..., etc.>.

#### Consecuencias

- Bueno, porque <consecuencia positiva>.
- Malo, porque <consecuencia negativa o coste que se acepta>.
- Neutral, porque <consecuencia sin valoración clara>.

#### Confirmación

<!-- Opcional. Cómo se comprueba que la implementación cumple la decisión: un test de arquitectura, una comprobación de
arranque, una revisión de código... -->

### Pros y contras de las opciones

<!-- Opcional. Una subsección por opción. -->

#### <opción 1>

- Bueno, porque <argumento a favor>.
- Malo, porque <argumento en contra>.

#### <opción 2>

- Bueno, porque <argumento a favor>.
- Malo, porque <argumento en contra>.

### Más información

- Sustituye a: — / ADR-T-nnnn
- Componentes afectados: <proyectos, clases, ficheros de configuración>
- Relacionadas: <ADR-T-nnnn, ADR-N-nnnn>
- Documentado en: <secciones de AGENTS.md o docs/dev-standards/*.md>
````
