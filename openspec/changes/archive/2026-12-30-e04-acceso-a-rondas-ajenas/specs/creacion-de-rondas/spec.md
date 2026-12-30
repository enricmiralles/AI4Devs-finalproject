# Spec Delta

## REMOVED Requirements

### Requirement: Permisos
**Reason**: el escenario del curso ajeno se sustituye por el criterio CA13, más preciso.
**Migration**: lo recoge `Permisos para crear rondas`, que conserva CA10.

## ADDED Requirements

### Requirement: Permisos para crear rondas
Solo el profesor de un curso activo SHALL poder crear rondas en él (RN7). Un curso de otro profesor SHALL tratarse como
inexistente.

#### Scenario: CA10 Curso finalizado
- **GIVEN** un curso mío finalizado
- **WHEN** busco crear una ronda en él
- **THEN** no puedo

#### Scenario: CA13 Curso de otro profesor
- **GIVEN** un curso de otro profesor
- **WHEN** intento crear una ronda en él, también conociendo su dirección
- **THEN** la ronda no se crea y se me responde igual que si el curso no existiera
