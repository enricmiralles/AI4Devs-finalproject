# nota-de-la-prueba Specification

## Purpose

Define cómo se calcula la nota de una prueba a partir de los puntos de sus respuestas. Es orientativa y no tiene valor
académico. Origen: E05-HU04.

## Requirements

### Requirement: Cálculo de la nota
La nota SHALL ser los puntos obtenidos divididos por los puntos posibles, por 100, de 0 a 100 (R2, RN1). Cada respuesta
que hay que completar SHALL sumar un punto posible, también en blanco, con 0 obtenidos; la pista SHALL NOT contar (R1,
R3).

#### Scenario: CA1 Todo correcto
- **GIVEN** una prueba de 3 verbos, con 9 puntos posibles
- **WHEN** el alumno acierta todas las respuestas
- **THEN** la nota es 100

#### Scenario: CA3 Respuestas en blanco
- **GIVEN** una prueba de 2 verbos, con 6 puntos posibles
- **WHEN** el alumno acierta tres respuestas y deja tres en blanco
- **THEN** la nota es 50

#### Scenario: CA6 Nada correcto
- **GIVEN** una prueba de 2 verbos
- **WHEN** el alumno no acierta ninguna respuesta
- **THEN** la nota es 0

### Requirement: Nota mostrada y nota exacta
La nota que se muestra SHALL ser un entero, redondeado al más cercano y con las medias hacia arriba, también cerca de 0 y
de 100 (R4, RN2). La nota exacta, sin redondear a entero, SHALL conservarse para guardarla y comparar pruebas (R5).

#### Scenario: CA2 Nota con decimales
- **GIVEN** una prueba de 3 verbos, con 9 puntos posibles
- **WHEN** el alumno obtiene 8,5 puntos
- **THEN** la nota exacta es 94,44… y se muestra 94

#### Scenario: CA4 Casi todo correcto
- **GIVEN** una prueba de 50 verbos, con 150 puntos posibles
- **WHEN** el alumno obtiene 149,5 puntos
- **THEN** se muestra la nota 100

#### Scenario: CA5 Casi nada correcto
- **GIVEN** una prueba de 50 verbos, con 150 puntos posibles
- **WHEN** el alumno obtiene 0,5 puntos
- **THEN** se muestra la nota 0
