# E05 — Corrección y puntuación

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Alta (núcleo); la tolerancia a errores de escritura y la corrección con IA, según el plazo |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-10 |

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
- En una forma con dos alternativas opcionales vale cualquiera de las dos, y dar las dos no resta.
- La traducción es correcta si coincide con cualquiera de las del catálogo, en castellano o en catalán.
- La corrección distingue las palabras con acento de las que no lo llevan: una respuesta sin un acento que lleva el
  catálogo, o con uno que no lleva (p. ej. «reir» en lugar de «reír»), no es igual a la respuesta correcta. Las
  búsquedas de la plataforma, en cambio, no distinguen los acentos.
- Se muestra siempre la respuesta correcta y, si hay error, de qué tipo es.
- **Prioridad 2 del plazo.** Un error leve de escritura (una tecla de al lado, una letra que falta o sobra, dos letras
  cambiadas de orden) cuenta como parcialmente correcto, con un aviso y un descuento.
- **Prioridad 3 del plazo, condicional.** Solo para la traducción, y solo si la respuesta no es correcta ni es un error
  leve de escritura, un servicio de IA comprueba si es un sinónimo o una traducción a otro idioma que no está en el
  catálogo. En ese caso se da por correcta.

### Fuera de alcance

- Criterios de corrección distintos en la práctica y en la prueba.
- Que el profesor ajuste los criterios de corrección.

## Historias de usuario

Pendientes de redactar. Las de errores leves de escritura y corrección con IA se marcarán con su prioridad del plazo,
para poder sacarlas del alcance sin afectar al resto.

## Decisiones relacionadas

- [ADR-N-0001: Traducción válida en cualquier idioma de la plataforma](../../adr-negocio.md#adr-n-0001-traducción-válida-en-cualquier-idioma-de-la-plataforma)
- [ADR-N-0002: Puntuación parcial de los errores leves de escritura](../../adr-negocio.md#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura)
- [ADR-N-0005: Corrección por pasos con la IA como último recurso](../../adr-negocio.md#adr-n-0005-corrección-por-pasos-con-la-ia-como-último-recurso)
- [ADR-N-0016: Los acentos en las búsquedas y en la corrección](../../adr-negocio.md#adr-n-0016-los-acentos-en-las-búsquedas-y-en-la-corrección)

## Dudas abiertas

- Cuánto se descuenta por un error leve de escritura (pendiente en el PRD).
- Si un acento que falta o que sobra cuenta como un error leve de escritura (prioridad 2 del plazo) o como una
  respuesta incorrecta.
