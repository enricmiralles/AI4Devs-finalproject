# Spec Delta

## ADDED Requirements

### Requirement: Solo rondas propias como punto de partida
El profesor SHALL NOT obtener los datos ni los verbos de la ronda de otro profesor al elegir un punto de partida (RN1).

#### Scenario: CA8 Ronda de otro profesor como punto de partida
- **GIVEN** una ronda de un curso de otro profesor
- **WHEN** intento partir de ella, también conociendo su dirección
- **THEN** no veo sus datos ni sus verbos y se me responde igual que si la ronda no existiera
