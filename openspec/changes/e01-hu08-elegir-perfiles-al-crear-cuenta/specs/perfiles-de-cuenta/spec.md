# Spec Delta

## Purpose

Define los perfiles que puede tener una cuenta (profesor y administrador; ser alumno no es un perfil) y cómo los muestra y
filtra el listado de usuarios. Origen: E01-HU08; E01-HU09 y E01-HU18 añadirán el cambio de perfiles de una cuenta existente.

## ADDED Requirements

### Requirement: Catálogo de perfiles
Una cuenta SHALL poder tener el perfil de profesor, el de administrador, los dos o ninguno. Ser alumno SHALL NOT ser un
perfil: depende de tener un curso asignado (E01-HU08 RN2). Un perfil no cambia los cursos que la cuenta tenga como alumno.

#### Scenario: RN2 Profesor que también es alumno
- **GIVEN** una cuenta con el perfil de profesor
- **WHEN** se consulta en el listado de usuarios
- **THEN** aparece como profesor, y tener ese perfil no le impide ser alumno de un curso

### Requirement: Perfil de profesor en el listado
El listado de usuarios SHALL mostrar qué cuentas tienen el perfil de profesor y SHALL permitir filtrar por él, igual que por
el de administrador (E01-HU08 R6).

#### Scenario: CA9 Filtrar por profesores
- **GIVEN** que hay cuentas con y sin el perfil de profesor
- **WHEN** el administrador filtra el listado por el perfil de profesor
- **THEN** solo ve las cuentas que lo tienen
