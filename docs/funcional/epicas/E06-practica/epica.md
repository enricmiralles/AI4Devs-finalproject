# E06 — Práctica

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Alta |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-10 |

## Objetivo de negocio

Que el alumno estudie los verbos que le tocan cuando quiera y desde cualquier dispositivo, con corrección inmediata,
sin que cuente como prueba.

## Perfiles implicados

- Alumno

## Alcance

### Incluido

- Ver los verbos de una ronda como tarjetas, en orden alfabético, con sus tres formas, la traducción y la imagen a la
  vista.
- Practicar con los verbos de cualquier ronda de la clase activa, activa o pasada. Las clases pasadas (finalizadas o de
  baja) se consultan desde el historial (E08) pero no se practican.
- El alumno elige la forma que se le da como pista (o «al azar») y la plataforma le propone los verbos de la ronda uno
  tras otro, en orden alfabético, hasta que decide parar. Cada vez continúa por el verbo siguiente al último que
  practicó en esa ronda.
- Corrección inmediata con los criterios de E05.
- Cuenta como una práctica cada verbo que se le corrige con al menos una forma respondida; cada repetición cuenta.

### Fuera de alcance

- Que el alumno elija qué verbos practica.
- Repetición espaciada.
- Gamificación, rankings, notificaciones y recordatorios.

## Historias de usuario

| Historia | Título | Prioridad | Estado |
|---|---|---|---|
| [E06-HU01](E06-HU01-tarjetas-de-los-verbos-de-una-ronda.md) | Tarjetas de los verbos de una ronda | Alta | Pendiente de validar |
| [E06-HU02](E06-HU02-practicar-los-verbos-de-una-ronda.md) | Practicar los verbos de una ronda | Alta | Pendiente de validar |
| [E06-HU03](E06-HU03-contar-mis-practicas.md) | Contar mis prácticas | Alta | Pendiente de validar |
| [E06-HU04](E06-HU04-continuar-la-practica-donde-la-deje.md) | Continuar la práctica donde la dejé | Media | Pendiente de validar |

Orden de implementación propuesto: E06-HU01 y E06-HU02 (ver y practicar los verbos, lo mínimo para el piloto), E06-HU03
(las prácticas, que necesita la métrica de uso del piloto) y E06-HU04. La práctica en las rondas de las clases
anteriores se valida del todo con E08, y el número de prácticas también se ve en E08.

## Decisiones relacionadas

- [ADR-N-0002: Puntuación parcial de los errores leves de escritura](../../adr-negocio.md#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura)
- [ADR-N-0019: Criterios de corrección: proporción de palabras, errores leves y corrección con IA](../../adr-negocio.md#adr-n-0019-criterios-de-corrección-proporción-de-palabras-errores-leves-y-corrección-con-ia)
- [ADR-N-0020: Práctica seguida: la plataforma propone los verbos y el alumno elige la pista](../../adr-negocio.md#adr-n-0020-práctica-seguida-la-plataforma-propone-los-verbos-y-el-alumno-elige-la-pista)

## Dudas abiertas

Las dudas pendientes están en cada historia, en su apartado «Dudas abiertas». Al redactar las historias se ha decidido
([ADR-N-0020](../../adr-negocio.md#adr-n-0020-práctica-seguida-la-plataforma-propone-los-verbos-y-el-alumno-elige-la-pista)):

- El alumno no elige los verbos: elige la pista al empezar y la plataforma le propone los verbos en orden alfabético,
  continuando donde lo dejó (E06-HU02 y E06-HU04).
- Un verbo enviado todo en blanco se corrige, pero no cuenta como práctica (E06-HU03).
- Las rondas de las clases anteriores se consultan desde el historial de E08, sin practicar.
