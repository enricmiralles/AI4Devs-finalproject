# mis-cursos Specification

## Purpose

Define la pantalla «Mis cursos»: qué cursos ve cada persona, cómo entra en ellos y a dónde llega al iniciar sesión.
Origen: E04-HU09.

## Requirements

### Requirement: Acceso a Mis cursos
Quien ha iniciado sesión SHALL tener la opción «Mis cursos» en el menú y, al iniciar sesión sin haber pedido una página
concreta, SHALL llegar a ella (R1). La pantalla SHALL verse bien en móvil, tableta y ordenador, en castellano y en catalán
(R8).

#### Scenario: CA1 El profesor pasa por la lista
- **GIVEN** un profesor con un solo curso
- **WHEN** inicia sesión
- **THEN** ve «Mis cursos» con ese curso, su número de alumnos y de rondas, y entra en él desde la lista

### Requirement: Cursos de la lista
La lista SHALL mostrar los cursos de los que la persona es profesora, si tiene el perfil de profesor, y su curso activo como
alumna, con el nombre y la situación de cada uno y, en los que es profesora, el número de alumnos y de rondas (R2). Un curso
del que es profesora y alumna SHALL aparecer una sola vez y abrirse como profesora (RN2).

#### Scenario: CA4 Profesor y alumno del mismo curso
- **GIVEN** la cuenta administradora inicial, profesora y alumna del curso de pruebas
- **WHEN** abre «Mis cursos»
- **THEN** ve el curso una sola vez y al entrar ve sus rondas como profesora

#### Scenario: CA5 Sin cursos
- **GIVEN** una persona que no está en ningún curso
- **WHEN** abre «Mis cursos»
- **THEN** se le indica que todavía no tiene cursos

### Requirement: Entrada en un curso
Desde cada curso de la lista SHALL poder entrarse en su apartado «Rondas» (R3 de E04-HU09). En el curso en el que la persona
es alumna, el apartado SHALL mostrar las rondas como define `consulta-de-rondas-alumno`.

#### Scenario: CA2 El alumno salta a su curso
- **GIVEN** un alumno sin perfiles que está en un curso
- **WHEN** inicia sesión
- **THEN** llega directamente a su curso, con el apartado «Rondas» seleccionado y sus rondas

### Requirement: Salto directo solo para el alumno
Quien no tiene el perfil de profesor ni el de administrador y solo tiene un curso SHALL ir directamente a ese curso (R4). El
profesor y el administrador SHALL ver siempre la lista (R5).

#### Scenario: CA3 El administrador no salta
- **GIVEN** un administrador sin perfil de profesor que es alumno de un curso
- **WHEN** inicia sesión
- **THEN** ve la lista de «Mis cursos»

### Requirement: Solo los cursos propios
Cada persona SHALL ver solo sus cursos y SHALL NOT entrar en los de otras, tampoco el administrador (RN1).

#### Scenario: CA6 Curso ajeno
- **GIVEN** un curso del que no soy profesor ni alumno
- **WHEN** intento entrar en él
- **THEN** no puedo verlo

### Requirement: Sin gestión de cursos desde la pantalla
«Mis cursos» SHALL NOT ofrecer crear, cambiar, finalizar ni borrar cursos (RN3).

#### Scenario: CA7 Sin gestión de cursos
- **GIVEN** que soy profesor
- **WHEN** abro «Mis cursos»
- **THEN** no se me ofrece crear, cambiar ni borrar cursos
