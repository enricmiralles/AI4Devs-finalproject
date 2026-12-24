# Spec Delta

## Purpose

Define qué es un curso, quién es su profesor y quiénes son sus alumnos, y el curso de pruebas con el que nace una instalación
mientras no hay gestión de cursos. Origen: E03-HU14.

## ADDED Requirements

### Requirement: Curso de pruebas en una instalación nueva
Una instalación nueva SHALL tener un único curso, activo, llamado «Curso de pruebas», con un único alumno, sin más
intervención que la configuración de la instalación (R1).

#### Scenario: CA1 Curso de una instalación nueva
- **GIVEN** una instalación nueva de la plataforma
- **WHEN** se consultan los cursos de la cuenta administradora inicial como profesor
- **THEN** hay un único curso, «Curso de pruebas», activo y con un único alumno

### Requirement: Profesor del curso de pruebas
El profesor del curso de pruebas SHALL ser la cuenta administradora inicial, que SHALL recibir también el perfil de profesor al
crearse el curso y conservar el de administrador (R2).

#### Scenario: CA1 Perfil de profesor
- **GIVEN** una instalación nueva de la plataforma
- **WHEN** la cuenta administradora inicial entra
- **THEN** tiene los perfiles de administrador y de profesor

### Requirement: Alumno de pruebas
El alumno de pruebas SHALL ser una cuenta local, activa y con el correo confirmado, sin ningún perfil, cuyo curso activo es el
curso de pruebas (R3, RN1). SHALL entrar con el usuario y la contraseña indicados en la configuración, sin tener que cambiarla
(R6).

#### Scenario: CA2 El alumno de pruebas entra
- **GIVEN** una instalación nueva
- **WHEN** el alumno de pruebas inicia sesión con el usuario y la contraseña de la configuración
- **THEN** entra en la plataforma, no tiene ningún perfil y su curso activo es el curso de pruebas

#### Scenario: RN1 Cuenta como cualquier otra
- **GIVEN** una instalación nueva
- **WHEN** el administrador consulta las cuentas
- **THEN** la del alumno de pruebas aparece y se puede gestionar como las demás

### Requirement: Configuración del alumno de pruebas
La plataforma SHALL NOT arrancar si falta el usuario o la contraseña del alumno de pruebas, o si su usuario es el de la cuenta
administradora inicial, y SHALL indicar qué hay que corregir (R3, R6).

#### Scenario: R6 Falta un valor
- **GIVEN** una configuración sin la contraseña del alumno de pruebas
- **WHEN** arranca la plataforma
- **THEN** no arranca e indica el valor que falta

#### Scenario: R3 Mismo usuario que la cuenta administradora
- **GIVEN** una configuración en la que el alumno de pruebas y la cuenta administradora inicial tienen el mismo usuario
- **WHEN** arranca la plataforma
- **THEN** no arranca e indica que tienen que ser distintos

### Requirement: La precarga ocurre una sola vez
Si ya existe algún curso, un arranque SHALL NOT crear ni modificar cursos, alumnos, cuentas ni perfiles, aunque la configuración
del alumno de pruebas haya cambiado (RN1, RN3).

#### Scenario: Reinicio sin cambios
- **GIVEN** una instalación con el curso de pruebas, cuyo alumno ha cambiado su contraseña
- **WHEN** la plataforma se reinicia
- **THEN** sigue habiendo un único curso con el mismo alumno, que entra con su contraseña nueva

#### Scenario: RN3 Perfil de profesor retirado
- **GIVEN** que a la cuenta administradora inicial se le ha quitado el perfil de profesor
- **WHEN** la plataforma se reinicia
- **THEN** la cuenta sigue sin ese perfil y continúa siendo la profesora del curso de pruebas

### Requirement: Instalación existente sin cursos
Una instalación que se actualiza y no tiene ningún curso SHALL recibir el curso de pruebas igual que una nueva. Si ya existe una
cuenta con el usuario configurado para el alumno, SHALL usarse sin modificar sus datos, su contraseña ni sus perfiles.

#### Scenario: Actualización
- **GIVEN** una instalación en uso, sin cursos
- **WHEN** arranca con esta versión
- **THEN** tiene el curso de pruebas con su alumno y las demás cuentas no cambian

#### Scenario: La cuenta del alumno ya existe
- **GIVEN** una instalación sin cursos con una cuenta cuyo usuario es el configurado para el alumno de pruebas
- **WHEN** arranca con esta versión
- **THEN** esa cuenta es la alumna del curso y conserva sus datos, su contraseña y sus perfiles

### Requirement: Cada profesor ve solo sus cursos y sus alumnos
Los cursos que se obtienen para un profesor SHALL ser solo aquellos de los que es profesor, con sus alumnos (RN2).

#### Scenario: RN2 Otro profesor
- **GIVEN** una cuenta con el perfil de profesor que no es la profesora del curso de pruebas
- **WHEN** se consultan sus cursos
- **THEN** no obtiene el curso de pruebas ni su alumno

### Requirement: Sin gestión de cursos
La plataforma SHALL NOT ofrecer ninguna acción para crear, cambiar, finalizar, reabrir o borrar cursos, ni para añadir, dar de
baja o gestionar alumnos en ellos (R5).

#### Scenario: CA3 Sin acciones de gestión
- **GIVEN** que soy el profesor del curso de pruebas
- **WHEN** busco cómo crear un curso o añadir un alumno
- **THEN** no se me ofrece ninguna de esas acciones
