# E06 — Práctica

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Alta |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-31 |

## Objetivo de negocio

Que el alumno estudie los verbos que le tocan cuando quiera y desde cualquier dispositivo, con corrección inmediata,
sin que cuente como prueba.

## Perfiles implicados

- Alumno

## Alcance

### Incluido

- Ver los verbos de una ronda como tarjetas, de una en una y en orden alfabético, con sus tres formas, la traducción y la
  imagen a la vista. El alumno entra directamente en ellas al abrir la ronda; el profesor conserva la lista (E04-HU03).
- La misma tarjeta sirve para ver los verbos, para practicar y para hacer la prueba (E07): cambia si cada dato se muestra
  o lo completa el alumno.
- Practicar con los verbos de cualquier ronda del curso activo, activa o pasada. Los cursos pasados (finalizados o de
  baja) se consultan desde el historial (E13) pero no se practican.
- El alumno elige la forma que se le da como pista (o «al azar») y la plataforma le propone los verbos de la ronda uno
  tras otro, en orden alfabético, hasta que decide parar. Cada vez continúa por el verbo siguiente al último que
  practicó en esa ronda.
- Corrección inmediata con los criterios de E05: cada verbo se corrige antes de pasar al siguiente.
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
(las prácticas, que necesita la métrica de uso del piloto) y E06-HU04. El número de prácticas se ve en E08.

Relación con otras épicas: E07 reutiliza la tarjeta de E06-HU01 y E08 muestra las prácticas de E06-HU03 y las pruebas de
E07-HU03. Ver las tarjetas no cuenta en E08.

## Decisiones relacionadas

- [ADR-N-0002: Puntuación parcial de los errores leves de escritura](../../adr-negocio.md#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura)
- [ADR-N-0030: Criterios de corrección sin mensajes que expliquen el resultado](../../adr-negocio.md#adr-n-0030-criterios-de-corrección-sin-mensajes-que-expliquen-el-resultado)
- [ADR-N-0020: Práctica seguida: la plataforma propone los verbos y el alumno elige la pista](../../adr-negocio.md#adr-n-0020-práctica-seguida-la-plataforma-propone-los-verbos-y-el-alumno-elige-la-pista)

## Dudas abiertas

Las dudas pendientes están en cada historia, en su apartado «Dudas abiertas». Al redactar las historias se ha decidido
([ADR-N-0020](../../adr-negocio.md#adr-n-0020-práctica-seguida-la-plataforma-propone-los-verbos-y-el-alumno-elige-la-pista)):

- El alumno no elige los verbos: elige la pista al empezar y la plataforma le propone los verbos en orden alfabético,
  continuando donde lo dejó (E06-HU02 y E06-HU04).
- Un verbo enviado todo en blanco se corrige, pero no cuenta como práctica (E06-HU03).
- Las rondas de los cursos pasados se consultan desde el historial (E13-HU15), sin practicar.
