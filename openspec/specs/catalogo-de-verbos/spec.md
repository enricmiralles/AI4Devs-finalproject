# catalogo-de-verbos Specification

## Purpose

Define el catálogo común de verbos irregulares: qué datos y reglas tiene cada verbo, cómo llega precargado y se corrige con
cada versión de la plataforma, y qué ofrece a las rondas, la práctica y la corrección. Origen: E02-HU09.

## Requirements

### Requirement: Catálogo precargado en una instalación nueva
Una instalación nueva SHALL tener el catálogo cargado con el listado de verbos irregulares de esa versión, sin que nadie haga
nada (R1). Todos los verbos precargados SHALL estar activos (R4).

#### Scenario: CA1 Instalación nueva
- **GIVEN** una instalación nueva de la plataforma
- **WHEN** un profesor consulta los verbos que puede elegir para una ronda
- **THEN** obtiene todo el listado de verbos irregulares de la versión, todos activos y en orden alfabético del infinitivo

### Requirement: Formas del verbo
Cada verbo SHALL tener infinitivo, pasado simple y participio (R2). Cada forma SHALL ser una sola palabra, dos palabras
obligatorias o dos alternativas de las que vale cualquiera, y SHALL indicar cuál de los tres casos es (RN1).

#### Scenario: CA2 Dos palabras obligatorias
- **GIVEN** una instalación nueva
- **WHEN** se consulta el verbo *be*
- **THEN** su pasado simple son las palabras *was* y *were*, indicadas como obligatorias las dos

#### Scenario: CA2 Dos alternativas
- **GIVEN** una instalación nueva
- **WHEN** se consulta el verbo *learn*
- **THEN** su pasado simple son las palabras *learnt* y *learned*, indicadas como alternativas de las que vale cualquiera

### Requirement: Traducciones del verbo
Cada verbo precargado SHALL tener traducciones en castellano y en catalán (R2). Cada verbo SHALL tener una sola traducción
principal, que en la precarga es la primera del listado aportado (R7); el orden de las demás no significa nada. El catálogo SHALL NOT indicar el
idioma de cada traducción (RN3).

#### Scenario: CA6 Traducción principal de la precarga
- **GIVEN** una instalación nueva
- **WHEN** se consulta el verbo *swim*
- **THEN** «nadar» es su traducción principal y las demás no lo son

#### Scenario: R7 Una sola traducción principal
- **GIVEN** un verbo con una traducción principal
- **WHEN** se intenta guardar otra de sus traducciones también como principal
- **THEN** se rechaza y el verbo queda como estaba

#### Scenario: R7 Traducción principal por defecto
- **GIVEN** un verbo nuevo con varias traducciones, sin indicar cuál es la principal
- **WHEN** se guarda en el catálogo
- **THEN** la primera que se indicó es la principal

### Requirement: Traducción principal cuando la marca falta o se repite
Si un verbo no tiene ninguna traducción marcada como principal, el catálogo SHALL ofrecer como principal la primera que se
añadió. Si por error tiene más de una marcada, SHALL ofrecer la primera que se añadió de las marcadas. En los dos casos SHALL
ofrecer exactamente una (RN5).

#### Scenario: CA10 Verbo sin traducción principal marcada
- **GIVEN** un verbo con las traducciones «coger» y «agafar», añadidas en ese orden, sin ninguna marcada como principal
- **WHEN** se consulta el verbo
- **THEN** su traducción principal es «coger» y «agafar» no lo es

#### Scenario: CA11 Verbo con más de una traducción principal por error
- **GIVEN** un verbo con «coger», «agafar» y «prendre», añadidas en ese orden, con las dos últimas marcadas como principales
- **WHEN** se consulta el verbo
- **THEN** su traducción principal es «agafar» y las demás no lo son

### Requirement: Reglas de los verbos del catálogo
Todo verbo SHALL cumplir las reglas de alta de un verbo (RN1; E12-HU02 y E12-HU03): infinitivo único, al menos una traducción,
ninguna traducción repetida y dos palabras distintas en las formas que tienen dos. Las comparaciones SHALL NOT distinguir
mayúsculas ni espacios al principio o al final. Las traducciones SHALL admitir la ela geminada («col·locar»).

#### Scenario: RN1 El catálogo precargado cumple las reglas
- **GIVEN** una instalación nueva
- **WHEN** se revisan todos los verbos del catálogo
- **THEN** ninguno repite infinitivo, le faltan traducciones o la principal, tiene una traducción repetida o una forma con la misma palabra dos veces

#### Scenario: RN1 Infinitivo repetido
- **GIVEN** un catálogo con el verbo *swim*
- **WHEN** se intenta guardar otro verbo con el infinitivo *Swim*
- **THEN** se rechaza y el catálogo queda como estaba

#### Scenario: RN1 Traducción con ela geminada
- **GIVEN** un verbo con la traducción «col·locar»
- **WHEN** se guarda en el catálogo
- **THEN** se acepta y se obtiene escrita igual

### Requirement: Imagen opcional del verbo
La versión de la plataforma SHALL traer las imágenes del catálogo, cada una asociada a su verbo (R3). Un verbo SHALL tener como
máximo una imagen y SHALL poder usarse sin ella.

#### Scenario: CA9 Verbo con imagen y verbo sin imagen
- **GIVEN** una instalación nueva con un verbo que trae imagen y otro que no
- **WHEN** se consultan los dos verbos
- **THEN** el primero ofrece su imagen, que se puede ver, y el segundo se obtiene igualmente e indica que no tiene imagen

#### Scenario: La imagen no revela el verbo
- **GIVEN** un verbo precargado con imagen
- **WHEN** se consulta la dirección de su imagen
- **THEN** la dirección no contiene ninguna forma ni traducción del verbo

### Requirement: Corrección del catálogo con una nueva versión
Al ponerse en marcha una versión que corrige un verbo (sus formas, sus traducciones o su imagen), el catálogo SHALL ofrecer el
verbo corregido (R8). El verbo SHALL seguir siendo el mismo para lo que ya lo usa, también si se corrige su infinitivo.

#### Scenario: CA7 Corrección de un verbo con una nueva versión
- **GIVEN** un verbo precargado con una errata, en uso en la plataforma
- **WHEN** se pone en marcha una nueva versión que la corrige
- **THEN** quien ya usaba ese verbo obtiene sus datos corregidos y no aparece un verbo duplicado

#### Scenario: R8 Reinicio sin cambios en el catálogo
- **GIVEN** una instalación con el catálogo cargado
- **WHEN** se vuelve a poner en marcha la misma versión
- **THEN** el catálogo no cambia ni se vuelve a cargar

### Requirement: Una corrección solo afecta al catálogo
Corregir un verbo con una nueva versión SHALL cambiar solo los datos de ese verbo en el catálogo; SHALL NOT volver a corregir
las pruebas ya hechas ni cambiar su nota (RN4).

#### Scenario: CA8 Las pruebas ya hechas no se vuelven a corregir
- **GIVEN** una prueba hecha con un verbo que tenía una errata
- **WHEN** se pone en marcha una nueva versión que la corrige
- **THEN** la nota de esa prueba no cambia

### Requirement: Catálogo sin cambios desde la plataforma
La plataforma SHALL NOT ofrecer a nadie, tampoco al administrador, ninguna forma de añadir, modificar, desactivar o borrar
verbos ni sus imágenes (R8). La lista de verbos que se pueden elegir SHALL estar disponible solo para profesores.

#### Scenario: R8 Sin edición del catálogo
- **GIVEN** un administrador con sesión
- **WHEN** busca cómo cambiar un verbo en la plataforma
- **THEN** no existe ninguna opción para hacerlo

#### Scenario: Consulta sin perfil de profesor
- **GIVEN** una persona con sesión que no tiene el perfil de profesor
- **WHEN** intenta consultar los verbos que se pueden elegir para una ronda
- **THEN** se le deniega la consulta
