# E05 — Corrección y puntuación

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Alta (núcleo); la tolerancia a errores de escritura, según el plazo |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-30 |

## Objetivo de negocio

Decidir si cada respuesta es correcta y cuánto vale, con el mismo criterio en la práctica (E06) y en la prueba (E07).
Es el elemento diferencial del producto: distinguir un despiste de no saberse el verbo.

## Perfiles implicados

- Alumno

## Alcance

### Incluido

- Cada forma que hay que completar vale un punto. La nota es el porcentaje sobre el total.
- Si una forma tiene dos palabras obligatorias y el alumno solo da una, puntúa en proporción (0,5 si da 1 de 2). Si la
  forma tiene una sola palabra y el alumno da más de una, se descuenta en la misma proporción.
- En una forma con dos alternativas opcionales vale cualquiera de las dos, y dar las dos no resta; si escribe de más o
  alguna está mal, se puntúa cada palabra escrita.
- La traducción es correcta si coincide con cualquiera de las del catálogo, en castellano o en catalán.
- La corrección distingue las palabras con acento de las que no lo llevan: una respuesta sin un acento que lleva el
  catálogo, o con uno que no lleva (p. ej. «reir» en lugar de «reír»), no es igual a la respuesta correcta. Las
  búsquedas de la plataforma, en cambio, no distinguen los acentos.
- De cada respuesta se da su estado (correcta, parcialmente correcta, incorrecta o sin responder), sus puntos y la
  respuesta correcta, sin mensajes que expliquen el resultado.
- **Prioridad 2 del plazo.** Un error leve de escritura (una tecla de al lado, una letra que se confunde con otra por su
  forma, como *b* y *d*, una letra que falta o sobra, dos letras cambiadas de orden; una confusión por el sonido, como *c* y *s*
  o *ñ* y *ny*; en la traducción, también un espacio o un signo) cuenta como parcialmente
  correcto, con un descuento.
- La corrección es determinista: solo usa los datos del catálogo y las reglas anteriores. La corrección con IA de las
  traducciones incorrectas es la épica [E09](../E09-correccion-con-ia/epica.md).

### Fuera de alcance

- Criterios de corrección distintos en la práctica y en la prueba.
- Que el profesor ajuste los criterios de corrección.

## Historias de usuario

| Historia | Título | Prioridad | Estado |
|---|---|---|---|
| [E05-HU01](E05-HU01-corregir-una-forma-del-verbo.md) | Corregir una forma del verbo | Alta (plazo 1) | Implementada |
| [E05-HU02](E05-HU02-formas-con-dos-palabras-y-palabras-de-mas.md) | Formas con dos palabras y palabras de más | Alta (plazo 1) | Implementada |
| [E05-HU03](E05-HU03-corregir-la-traduccion.md) | Corregir la traducción | Alta (plazo 1) | Implementada |
| [E05-HU04](E05-HU04-nota-de-la-prueba.md) | Nota de la prueba | Alta (plazo 1) | Implementada |
| [E05-HU05](E05-HU05-errores-leves-de-escritura.md) | Errores leves de escritura | Media (plazo 2) | Implementada |
| [E05-HU06](E05-HU06-acentos-que-faltan-o-sobran.md) | Acentos que faltan o sobran | Media (plazo 2) | Pendiente de validar |

Orden de implementación propuesto: E05-HU01, E05-HU03, E05-HU02 y E05-HU04 (prioridad 1 del plazo, lo mínimo para el
piloto); después E05-HU05 y E05-HU06 (prioridad 2). Las historias de prioridad 2 se pueden sacar del alcance sin afectar al resto: sin ellas, esas respuestas valen 0. La corrección no tiene pantallas
propias: cómo se presenta se valida del todo con la práctica (E06) y la prueba (E07).

E05-HU07 (traducción aceptada por la IA) se ha movido a [E09-HU01](../E09-correccion-con-ia/E09-HU01-traduccion-aceptada-por-la-ia.md);
su identificador no se reutiliza.

## Decisiones relacionadas

- [ADR-N-0001: Traducción válida en cualquier idioma de la plataforma](../../adr-negocio.md#adr-n-0001-traducción-válida-en-cualquier-idioma-de-la-plataforma)
- [ADR-N-0002: Puntuación parcial de los errores leves de escritura](../../adr-negocio.md#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura)
- [ADR-N-0005: Corrección por pasos con la IA como último recurso](../../adr-negocio.md#adr-n-0005-corrección-por-pasos-con-la-ia-como-último-recurso)
- [ADR-N-0016: Los acentos en las búsquedas y en la corrección](../../adr-negocio.md#adr-n-0016-los-acentos-en-las-búsquedas-y-en-la-corrección)
- [ADR-N-0030: Criterios de corrección sin mensajes que expliquen el resultado](../../adr-negocio.md#adr-n-0030-criterios-de-corrección-sin-mensajes-que-expliquen-el-resultado)
- [ADR-N-0031: Las letras que se confunden por su forma son un error leve](../../adr-negocio.md#adr-n-0031-las-letras-que-se-confunden-por-su-forma-son-un-error-leve)
- [ADR-N-0032: Las grafías que se confunden por su sonido son un error leve](../../adr-negocio.md#adr-n-0032-las-grafías-que-se-confunden-por-su-sonido-son-un-error-leve)

## Dudas abiertas

Las dudas pendientes están en cada historia, en su apartado «Dudas abiertas». Las que tenía la épica se han resuelto
así:

- Un error leve de escritura vale la mitad: la palabra vale medio punto (E05-HU05).
- Un acento que falta o que sobra cuenta como un error leve de escritura, con el mismo descuento (E05-HU06). Sin la
  prioridad 2 del plazo, la respuesta es incorrecta.
