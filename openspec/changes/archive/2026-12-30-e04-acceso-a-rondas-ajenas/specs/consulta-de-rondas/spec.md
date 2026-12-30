# Spec Delta

## REMOVED Requirements

### Requirement: Solo las rondas propias
**Reason**: su escenario solo cubre abrir una ronda ajena y se sustituye por el criterio CA12.
**Migration**: lo recoge `Control de acceso a las rondas`.

## ADDED Requirements

### Requirement: Control de acceso a las rondas
El profesor SHALL ver solo las rondas de sus cursos (RN6). Las de otro profesor SHALL tratarse como inexistentes.

#### Scenario: CA12 Rondas de otro profesor
- **GIVEN** un curso de otro profesor, con rondas
- **WHEN** intento consultar como profesor sus rondas o una de ellas, también conociendo su dirección
- **THEN** no veo sus datos ni sus verbos y se me responde igual que si no existieran
