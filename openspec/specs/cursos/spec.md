# cursos Specification

## Purpose

Define qué es un curso, quién es su profesor y quiénes son sus alumnos, y el curso de pruebas con el que nace una instalación
mientras no hay gestión de cursos. Origen: E03-HU14.

## Requirements

### Requirement: Curso de pruebas en una instalación nueva
Una instalación nueva SHALL tener un único curso, activo, llamado «Curso de pruebas», cuyos alumnos son la cuenta administradora
inicial y los alumnos de pruebas de la configuración, sin más intervención que esa configuración (R1).

#### Scenario: CA1 Curso de una instalación nueva
- **GIVEN** una instalación nueva con dos alumnos de pruebas en la configuración
- **WHEN** se consultan los cursos de la cuenta administradora inicial como profesor
- **THEN** hay un único curso, «Curso de pruebas», activo y con tres alumnos: ella misma y los dos de la configuración

### Requirement: Profesor del curso de pruebas
El profesor del curso de pruebas SHALL ser la cuenta administradora inicial, que SHALL recibir también el perfil de profesor al
crearse el curso y conservar el de administrador (R2).

#### Scenario: CA1 Perfil de profesor
- **GIVEN** una instalación nueva de la plataforma
- **WHEN** la cuenta administradora inicial entra
- **THEN** tiene los perfiles de administrador y de profesor

### Requirement: El profesor es también alumno del curso de pruebas
La cuenta administradora inicial SHALL ser también alumna del curso de pruebas, que es su curso activo (R2).

#### Scenario: CA1 Profesora y alumna
- **GIVEN** una instalación nueva de la plataforma
- **WHEN** se consulta el curso activo de la cuenta administradora inicial como alumna
- **THEN** es el curso de pruebas, del que es también profesora

### Requirement: Alumnos de pruebas de la configuración
Cada alumno de pruebas de la configuración SHALL ser una cuenta local, activa y con el correo confirmado, sin ningún perfil, cuyo
curso activo es el curso de pruebas (R3, RN1). SHALL entrar con su usuario y su contraseña de la configuración, sin tener que
cambiarla (R6).

#### Scenario: CA2 Los alumnos de pruebas entran
- **GIVEN** una instalación nueva con dos alumnos de pruebas en la configuración
- **WHEN** cualquiera de ellos inicia sesión con su usuario y su contraseña de la configuración
- **THEN** entra en la plataforma, no tiene ningún perfil y su curso activo es el curso de pruebas

#### Scenario: RN1 Cuentas como cualquier otra
- **GIVEN** una instalación nueva
- **WHEN** el administrador consulta las cuentas
- **THEN** las de los alumnos de pruebas aparecen y se pueden gestionar como las demás

### Requirement: Configuración de los alumnos de pruebas
La plataforma SHALL NOT arrancar sin una lista válida de uno o más alumnos de pruebas, con usuario, contraseña y nombre, y con
usuarios distintos entre sí y del de la cuenta administradora inicial (R6). SHALL indicar qué hay que corregir sin mostrar ninguna
contraseña.

#### Scenario: R6 Sin alumnos
- **GIVEN** una configuración sin la lista de alumnos de pruebas, o con la lista vacía o mal escrita
- **WHEN** arranca la plataforma
- **THEN** no arranca e indica que la lista falta o no es válida

#### Scenario: R6 Alumno incompleto
- **GIVEN** una lista cuyo segundo alumno no tiene contraseña
- **WHEN** arranca la plataforma
- **THEN** no arranca e indica qué alumno y qué dato falta

#### Scenario: R6 Usuario repetido
- **GIVEN** una lista en la que dos alumnos tienen el mismo usuario, o uno tiene el de la cuenta administradora inicial
- **WHEN** arranca la plataforma
- **THEN** no arranca e indica que los usuarios tienen que ser distintos

### Requirement: Alumnos añadidos después a la configuración
Al arrancar con el curso de pruebas ya creado, la plataforma SHALL crear y añadir al curso los alumnos de la configuración que no
hayan estado nunca en él (R7), salvo los que ya estén en otro curso activo (RN2).

#### Scenario: CA4 Alumno nuevo en la lista
- **GIVEN** una instalación con el curso de pruebas ya creado
- **WHEN** se añade un alumno a la lista de la configuración y la plataforma se reinicia
- **THEN** el alumno nuevo puede entrar y está en el curso, y los demás alumnos siguen igual

#### Scenario: RN2 Ya está en otro curso activo
- **GIVEN** una cuenta que está como alumna en otro curso activo
- **WHEN** se añade a la lista de la configuración y la plataforma se reinicia
- **THEN** sigue solo en su curso y no se añade al de pruebas

### Requirement: Un reinicio no modifica lo que ya existe
Con el curso de pruebas ya creado, un arranque SHALL NOT modificar ni quitar a los alumnos que ya están en él, aunque cambien o
desaparezcan de la configuración, ni cambiar los perfiles de ninguna cuenta (R7, RN3).

#### Scenario: R7 Datos cambiados en la lista
- **GIVEN** un alumno de pruebas que ha cambiado su contraseña
- **WHEN** la plataforma se reinicia, con la misma contraseña inicial u otra distinta en la configuración
- **THEN** el alumno sigue en el curso y entra con la contraseña que eligió

#### Scenario: R7 Alumno retirado de la lista
- **GIVEN** un alumno de pruebas que está en el curso
- **WHEN** se quita de la lista de la configuración y la plataforma se reinicia
- **THEN** sigue en el curso y puede entrar

#### Scenario: RN3 Perfil de profesor retirado
- **GIVEN** que a la cuenta administradora inicial se le ha quitado el perfil de profesor
- **WHEN** la plataforma se reinicia
- **THEN** la cuenta sigue sin ese perfil y continúa siendo la profesora del curso de pruebas

### Requirement: Instalación existente sin cursos
Una instalación que se actualiza y no tiene ningún curso SHALL recibir el curso de pruebas igual que una nueva. Si ya existe una
cuenta con el usuario de un alumno de la configuración, SHALL añadirse al curso sin modificar sus datos, su contraseña ni sus
perfiles.

#### Scenario: Actualización
- **GIVEN** una instalación en uso, sin cursos
- **WHEN** arranca con esta versión
- **THEN** tiene el curso de pruebas con sus alumnos y las demás cuentas no cambian

#### Scenario: La cuenta de un alumno ya existe
- **GIVEN** una instalación sin cursos con una cuenta cuyo usuario es el de un alumno de la configuración
- **WHEN** arranca con esta versión
- **THEN** esa cuenta está en el curso como alumna y conserva sus datos, su contraseña y sus perfiles

### Requirement: Cada profesor ve solo sus cursos y sus alumnos
Los cursos que se obtienen para un profesor SHALL ser solo aquellos de los que es profesor, con sus alumnos (RN2).

#### Scenario: RN2 Otro profesor
- **GIVEN** una cuenta con el perfil de profesor que no es la profesora del curso de pruebas
- **WHEN** se consultan sus cursos
- **THEN** no obtiene el curso de pruebas ni sus alumnos

### Requirement: Sin gestión de cursos
La plataforma SHALL NOT ofrecer ninguna acción para crear, cambiar, finalizar, reabrir o borrar cursos, ni para añadir, dar de
baja o gestionar alumnos en ellos (R5).

#### Scenario: CA3 Sin acciones de gestión
- **GIVEN** que soy el profesor del curso de pruebas
- **WHEN** busco cómo crear un curso o añadir un alumno
- **THEN** no se me ofrece ninguna de esas acciones
