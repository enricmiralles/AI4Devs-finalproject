# creacion-de-rondas Specification

## Purpose

Define los datos, las reglas y los permisos para que un profesor cree una ronda en su curso. Origen: E04-HU01.

## Requirements

### Requirement: Crear una ronda
El profesor SHALL poder crear una ronda en un curso suyo activo con nombre, fecha de inicio, fecha de fin y verbos (R1). La
ronda creada SHALL formar parte de las rondas del curso (R6) y SHALL NOT avisarse a los alumnos (R7).

#### Scenario: CA1 Crear una ronda
- **GIVEN** un curso mío activo
- **WHEN** creo una ronda con nombre, fechas y tres verbos del catálogo
- **THEN** la ronda aparece en la lista de rondas del curso con esos datos

### Requirement: Máximo de verbos de la prueba
El máximo SHALL ser opcional; sin él, la prueba incluye todos los verbos (R2). Si se indica, SHALL ser un entero de 1 o más, y
puede superar el número de verbos (RN6).

#### Scenario: CA2 Máximo opcional
- **GIVEN** que creo una ronda de diez verbos
- **WHEN** no indico el máximo
- **THEN** la ronda se crea y su prueba incluirá todos sus verbos

#### Scenario: CA8 Máximo no válido
- **GIVEN** que estoy creando una ronda
- **WHEN** indico 0 o un número con decimales como máximo
- **THEN** se me indica el error y no se crea

### Requirement: Elección de verbos
El profesor SHALL elegir entre los verbos activos buscando por el infinitivo, entero o en parte, sin distinguir mayúsculas ni
acentos (R3, RN8). Los marcados SHALL conservarse al cambiar la búsqueda, y SHALL verse cuántos y cuáles hay (R9). La ronda
SHALL tener al menos un verbo (R4).

#### Scenario: CA3 Buscar verbos
- **GIVEN** que estoy eligiendo los verbos de una ronda
- **WHEN** busco «sw» o «SW»
- **THEN** veo los verbos activos cuyo infinitivo contiene ese texto, como *swim*, y puedo marcarlos

#### Scenario: CA4 Sin verbos
- **GIVEN** que estoy creando una ronda
- **WHEN** intento guardarla sin ningún verbo
- **THEN** se me indica que hace falta al menos uno y no se crea

#### Scenario: CA12 Los marcados se conservan al buscar
- **GIVEN** que he marcado *swim* y después busco otro verbo
- **WHEN** marco el segundo
- **THEN** los dos siguen elegidos y veo que son dos y cuáles son

### Requirement: Nombre de la ronda
El nombre SHALL tener como máximo 100 caracteres, guardarse sin espacios al principio ni al final y no estar formado solo por
espacios (R8). SHALL NOT repetirse en el curso sin distinguir mayúsculas ni acentos; dos cursos pueden repetirlo (RN1).

#### Scenario: CA6 Nombre repetido
- **GIVEN** un curso mío con una ronda «Semana 1»
- **WHEN** creo otra ronda en ese curso llamada «semana 1»
- **THEN** se me indica que ese nombre ya existe en el curso y no se crea

#### Scenario: CA7 Mismo nombre en otro curso
- **GIVEN** una ronda «Semana 1» en un curso mío
- **WHEN** creo una ronda «Semana 1» en otro curso mío
- **THEN** se crea

#### Scenario: CA11 Nombre demasiado largo o en blanco
- **GIVEN** que estoy creando una ronda
- **WHEN** indico un nombre de más de 100 caracteres o solo espacios
- **THEN** se me indica el error y no se crea

### Requirement: Fechas de la ronda
Las fechas SHALL ser días completos, ambos incluidos, en la zona horaria de la plataforma, que es la de España peninsular
salvo que la instalación indique otra (RN2). La de fin SHALL NOT ser anterior a la de inicio (RN3). Las rondas pueden
solaparse, sin duración mínima ni máxima (RN4), y tener fechas pasadas (RN5).

#### Scenario: CA5 Fechas incoherentes
- **GIVEN** que estoy creando una ronda
- **WHEN** indico una fecha de fin anterior a la de inicio
- **THEN** se me indica el error y no se crea

#### Scenario: CA9 Rondas solapadas
- **GIVEN** una ronda activa en mi curso
- **WHEN** creo otra que coincide en parte con sus fechas
- **THEN** se crea, y las dos están activas a la vez

### Requirement: Datos obligatorios
Si falta el nombre, una fecha o los verbos, o un dato no es válido, la plataforma SHALL indicar qué corregir y no crear la
ronda (R5).

#### Scenario: R5 Falta un dato
- **GIVEN** que estoy creando una ronda
- **WHEN** intento guardarla sin nombre o sin una fecha
- **THEN** se indica qué falta y no se crea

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
