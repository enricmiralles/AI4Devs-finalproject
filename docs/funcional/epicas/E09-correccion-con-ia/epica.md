# E09 — Corrección con IA

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Baja (prioridad 3 del plazo, condicional) |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-31 |

## Objetivo de negocio

Que no se penalice al alumno por una traducción válida que el catálogo no recoge (un sinónimo o una traducción a otro
idioma), consultando un servicio de IA solo para lo que la corrección con los datos existentes no ha podido resolver.
Se separa de E05 para que la corrección de E05 sea siempre determinista y no dependa de un servicio externo, con coste
y que no siempre responde igual ([ADR-N-0005](../../adr-negocio.md#adr-n-0005-corrección-por-pasos-con-la-ia-como-último-recurso)).

## Perfiles implicados

- Alumno

## Alcance

### Incluido

- La IA solo interviene cuando la corrección de E05 ha dado la respuesta por **incorrecta**, es decir, sin error leve
  de escritura ni de acento. Lo que se corrige con los datos existentes (traducciones del catálogo y errores leves) no
  se consulta y queda determinista.
- Solo para la traducción: si es un sinónimo o una traducción del verbo en cualquier idioma salvo el inglés, se da por
  correcta.
- Si la IA no responde, la respuesta se corrige como en E05 (vale 0).
- A la IA no se le envía ningún dato del alumno.

### Fuera de alcance

- Cambiar el resultado de una respuesta correcta o parcialmente correcta.
- Corregir con IA las formas en inglés.
- Recordar lo que decidió la IA o añadirlo al catálogo.

## Historias de usuario

| Historia | Título | Prioridad | Estado |
|---|---|---|---|
| [E09-HU01](E09-HU01-traduccion-aceptada-por-la-ia.md) | Traducción aceptada por la IA | Baja (plazo 3, condicional) | Pendiente de revisar |

E09-HU01 era E05-HU07 y se movió aquí al separar la corrección con IA de E05. Depende de E05 (E05-HU03, E05-HU05 y
E05-HU06) y se aplica en la práctica (E06) y la prueba (E07). Se implementa después de E08 y antes de E12
(mantenimiento del catálogo), E13 (gestión de cursos) y E10 (acceso con Google).

## Decisiones relacionadas

- [ADR-N-0001: Traducción válida en cualquier idioma de la plataforma](../../adr-negocio.md#adr-n-0001-traducción-válida-en-cualquier-idioma-de-la-plataforma)
- [ADR-N-0005: Corrección por pasos con la IA como último recurso](../../adr-negocio.md#adr-n-0005-corrección-por-pasos-con-la-ia-como-último-recurso)
- [ADR-N-0030: Criterios de corrección sin mensajes que expliquen el resultado](../../adr-negocio.md#adr-n-0030-criterios-de-corrección-sin-mensajes-que-expliquen-el-resultado)

## Dudas abiertas

Las dudas pendientes están en la historia. Pendiente de confirmar si la IA debe intervenir también en las formas en
inglés incorrectas (por ahora, no).
