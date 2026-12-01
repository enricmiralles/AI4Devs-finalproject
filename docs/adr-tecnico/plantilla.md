---
# Plantilla MADR 4.0 de un ADR técnico. Se copia como ADR-T-nnnn-<titulo-en-kebab-case>.md.
# Valores de status: Propuesta | Aceptada | Rechazada | Sustituida por ADR-T-nnnn
status: Propuesta
date: <aaaa-mm-dd>
decision-makers: <personas o rol que deciden>
consulted: <personas consultadas (comunicación en ambos sentidos); opcional>
informed: <personas informadas (comunicación en un sentido); opcional>
---

# ADR-T-nnnn: <Título breve: el problema resuelto y la solución elegida>

## Contexto y planteamiento del problema

<!-- Qué situación técnica obliga a decidir, en dos o tres frases o como pregunta. Se pueden enlazar incidencias o
hallazgos. -->

## Factores de decisión

<!-- Opcional. Fuerzas o requisitos que pesan en la decisión. -->

- <factor 1>
- <factor 2>

## Opciones consideradas

1. <opción 1>
2. <opción 2>
3. <opción 3>

## Resultado de la decisión

Opción elegida: «<opción>», porque <justificación: cumple el factor X, es la única que..., etc.>.

### Consecuencias

- Bueno, porque <consecuencia positiva>.
- Malo, porque <consecuencia negativa o coste que se acepta>.
- Neutral, porque <consecuencia sin valoración clara>.

### Confirmación

<!-- Opcional. Cómo se comprueba que la implementación cumple la decisión: un test de arquitectura, una comprobación de
arranque, una revisión de código... -->

## Pros y contras de las opciones

<!-- Opcional. Una subsección por opción. -->

### <opción 1>

- Bueno, porque <argumento a favor>.
- Malo, porque <argumento en contra>.

### <opción 2>

- Bueno, porque <argumento a favor>.
- Malo, porque <argumento en contra>.

## Más información

- Sustituye a: — / ADR-T-nnnn
- Componentes afectados: <proyectos, clases, ficheros de configuración>
- Relacionadas: <ADR-T-nnnn, ADR-N-nnnn>
- Documentado en: <secciones de AGENTS.md o docs/dev-standards/*.md>
