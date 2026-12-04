# ADR — Decisiones funcionales y de negocio

Registro de decisiones de negocio en formato [MADR](https://adr.github.io/madr/). Todas las decisiones están en este
documento, cada una en su propia sección (`## ADR-N-nnnn: <título>`). Es de solo añadir: una decisión aceptada no se
modifica nunca; si se sustituye, se añade una nueva y en la original solo se cambia su **Estado** a
`Sustituida por ADR-N-nnnn`. Reglas completas en "Reglas de los ADR" de [documentacion.md](../documentacion.md).

## Índice

| ID | Título | Fecha | Estado |
|---|---|---|---|
| [ADR-N-0001](#adr-n-0001-traducción-válida-en-cualquier-idioma-de-la-plataforma) | Traducción válida en cualquier idioma de la plataforma | 2026-12-04 | Aceptada |
| [ADR-N-0002](#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura) | Puntuación parcial de los errores leves de escritura | 2026-12-04 | Aceptada |
| [ADR-N-0003](#adr-n-0003-alta-de-cuentas-sin-autorregistro) | Alta de cuentas sin autorregistro | 2026-12-04 | Aceptada |
| [ADR-N-0004](#adr-n-0004-selección-de-los-verbos-de-la-prueba) | Selección de los verbos de la prueba | 2026-12-04 | Aceptada |
| [ADR-N-0005](#adr-n-0005-corrección-por-pasos-con-la-ia-como-último-recurso) | Corrección por pasos con la IA como último recurso | 2026-12-04 | Aceptada |

## Decisiones

<!-- Cada decisión nueva se añade aquí, al final de las anteriores, copiando la plantilla del final del documento. -->

## ADR-N-0001: Traducción válida en cualquier idioma de la plataforma

- **Estado:** Aceptada
- **Fecha:** 2026-12-04
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

Los alumnos responden la traducción de cada verbo y la plataforma está en castellano y catalán. En un entorno
bilingüe, hay que decidir en qué idioma se acepta esa traducción.

### Opciones consideradas

1. Aceptar la traducción en cualquiera de los dos idiomas, sin distinguirlos.
2. Aceptarla solo en un idioma (castellano, catalán o ambos), elegido por el alumno, el grupo o el profesor.

### Resultado de la decisión

Opción elegida: «aceptar la traducción en cualquiera de los dos idiomas», porque lo que se quiere comprobar es el
inglés y que el alumno conoce el significado, sin favorecer ni perjudicar a quien prefiere un idioma u otro.

#### Consecuencias

- Neutral, porque en el MVP las traducciones del catálogo no indican a qué idioma pertenecen: se muestra la primera
  como respuesta correcta y se acepta cualquiera de ellas.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 (catálogo de verbos; corrección y puntuación)
- Relacionadas: —

## ADR-N-0002: Puntuación parcial de los errores leves de escritura

- **Estado:** Aceptada
- **Fecha:** 2026-12-04
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

Una respuesta puede no coincidir exactamente con la esperada por un error leve de escritura (una tecla de al lado,
una letra que falta o sobra, dos letras cambiadas de orden). Hay que decidir cómo se puntúa y si se trata igual en la
práctica y en la prueba.

### Opciones consideradas

1. Darla por correcta.
2. Darla por correcta, con un aviso.
3. Darla por parcialmente correcta, con un aviso y un descuento.
4. Darla por fallo, con una explicación.

También se planteó si el criterio debía ser el mismo en la práctica y en la prueba.

### Resultado de la decisión

Opción elegida: «parcialmente correcta, con un aviso y un descuento», igual en la práctica y en la prueba, porque se
salvan las faltas leves y, con criterios distintos, parecería que el sistema se comporta de forma diferente según el
caso. El criterio es propio de la herramienta y no depende del que se use en el aula.

#### Consecuencias

- Bueno, porque una falta leve (*b* por *v*, *o* en lugar de *oo*...) no cuenta como un desconocimiento del verbo.
- Malo, porque puede puntuar en parte una confusión real; es un riesgo asumido y siempre se muestra el error.
- Neutral, porque falta decidir cuánto se descuenta.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 (corrección y puntuación)
- Relacionadas: —

## ADR-N-0003: Alta de cuentas sin autorregistro

- **Estado:** Aceptada
- **Fecha:** 2026-12-04
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

Los alumnos son menores de ESO con la cuenta de correo de su centro. Hay que decidir cómo se crean las cuentas de
alumnos y profesores, y qué pasa si alguien entra con Google sin tener cuenta.

### Opciones consideradas

1. Sin autorregistro: el administrador da de alta a los profesores y el profesor a sus alumnos.
2. Que el alumno se registre solo y se una a su clase con un código.
3. Que los alumnos se importen desde el centro.
4. Que cualquiera se registre como profesor, o que el administrador apruebe ese registro, o que lo dé de alta el
   centro.

### Resultado de la decisión

Opción elegida: «sin autorregistro». El administrador da de alta a los profesores, o da el rol de profesor a una
cuenta existente. El profesor da de alta a sus alumnos, o asocia a su clase a una cuenta existente.

#### Consecuencias

- Neutral, porque cada alta recibe una contraseña provisional por correo, que cambia en su primer acceso, y no se
  valida el correo.
- Neutral, porque quien entra con Google sin tener cuenta no accede: ve un mensaje que le dice que hable con su
  profesor y no se le crea ninguna cuenta.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 (acceso y cuentas)
- Relacionadas: —

## ADR-N-0004: Selección de los verbos de la prueba

- **Estado:** Aceptada
- **Fecha:** 2026-12-04
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

El profesor fija en cada ronda el número máximo de verbos de la prueba. Hay que decidir qué verbos entran cuando la
ronda tiene más verbos que ese máximo.

### Opciones consideradas

1. Incluir todos los verbos nuevos de la ronda y completar con una selección aleatoria del resto. No se plantearon
   alternativas.

### Resultado de la decisión

Opción elegida: «verbos nuevos más una selección aleatoria». Si la ronda tiene tantos verbos como el máximo o menos,
entran todos. Si tiene más, entran todos los verbos nuevos (los que no salían en rondas anteriores) y el resto se
completa al azar.

#### Consecuencias

- Neutral, porque la selección aleatoria cambia en cada prueba: no se fija por ronda.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 (prueba)
- Relacionadas: —

## ADR-N-0005: Corrección por pasos con la IA como último recurso

- **Estado:** Aceptada
- **Fecha:** 2026-12-04
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

Cuando una respuesta no coincide con ninguna de las del catálogo, hay que decidir cómo se comprueba si es un error leve
de escritura o una respuesta válida que no está en el catálogo, y cuándo interviene la IA, con un plazo de 6 semanas.

### Opciones consideradas

1. Comprobar por pasos: primero las respuestas del catálogo, después los errores leves de escritura y, solo para la
   traducción y si no se ha resuelto antes, la IA (sinónimo o traducción a otro idioma).
2. Sin IA: solo las respuestas del catálogo y los errores leves de escritura.

### Resultado de la decisión

Opción elegida: «comprobar por pasos», por motivos económicos: la IA se reserva para el final del proceso (solo cuando
la respuesta no es correcta y no se ha determinado antes que sea un error de escritura) para ahorrar tokens, es decir,
el consumo que se paga al servicio de IA.

#### Consecuencias

- Bueno, porque se reconocen sinónimos y traducciones al otro idioma que no están en el catálogo.
- Malo, porque la IA tiene coste, depende de un servicio externo y no siempre responde igual.
- Neutral, porque depende del plazo: si no cabe, se aplica la opción 2.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 (corrección y puntuación) y 6 (restricciones)
- Relacionadas: ADR-N-0001, ADR-N-0002

## Plantilla de una decisión

Se copia el bloque siguiente al final de "Decisiones", se sustituye `nnnn` por el siguiente número libre y se rellenan
los campos. Los títulos de la plantilla ya tienen el nivel que deben tener en el documento.

````markdown
## ADR-N-nnnn: <Título breve de la decisión>

- **Estado:** Propuesta <!-- Propuesta | Aceptada | Rechazada | Sustituida por ADR-N-nnnn -->
- **Fecha:** <aaaa-mm-dd>
- **Decisores:** <personas o rol que deciden>
- **Consultados:** <personas consultadas (comunicación en ambos sentidos); opcional>
- **Informados:** <personas informadas (comunicación en un sentido); opcional>

### Contexto y planteamiento del problema

<!-- Qué situación o necesidad de negocio obliga a decidir, en lenguaje no técnico. -->

### Factores de decisión

<!-- Opcional. Qué pesa en la decisión para el negocio: plazos, costes, usuarios afectados, normativa... -->

- <factor 1>
- <factor 2>

### Opciones consideradas

1. <opción 1>
2. <opción 2>

### Resultado de la decisión

Opción elegida: «<opción>», porque <justificación en lenguaje no técnico>.

#### Consecuencias

<!-- Qué cambia para usuarios, procesos o alcance; qué se gana y qué se acepta perder. -->

- Bueno, porque <consecuencia positiva>.
- Malo, porque <consecuencia negativa que se acepta>.

#### Confirmación

<!-- Opcional. Cómo comprueba negocio que se cumple la decisión (p. ej. criterios de aceptación de una historia). -->

### Pros y contras de las opciones

<!-- Opcional. Una subsección por opción, con ventajas e inconvenientes para el negocio. -->

#### <opción 1>

- Bueno, porque <ventaja>.
- Malo, porque <inconveniente>.

#### <opción 2>

- Bueno, porque <ventaja>.
- Malo, porque <inconveniente>.

### Más información

- Sustituye a: — / ADR-N-nnnn
- Ámbito: <épicas o historias afectadas: E01, E01-HU02...>
- Relacionadas: <ADR-N-nnnn, ADR-T-nnnn>
````
