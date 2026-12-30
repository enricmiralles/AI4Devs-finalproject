# Spec Delta

## MODIFIED Requirements

### Requirement: Entrada en un curso
Desde cada curso de la lista SHALL poder entrarse en su apartado «Rondas» (R3 de E04-HU09). En el curso en el que la persona
es alumna, el apartado SHALL mostrar las rondas como define `consulta-de-rondas-alumno`.

#### Scenario: CA2 El alumno salta a su curso
- **GIVEN** un alumno sin perfiles que está en un curso
- **WHEN** inicia sesión
- **THEN** llega directamente a su curso, con el apartado «Rondas» seleccionado y sus rondas
