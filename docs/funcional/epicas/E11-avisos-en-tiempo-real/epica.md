# E11 — Avisos en tiempo real

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Baja (fuera del MVP) |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-10 |

## Objetivo de negocio

Que los alumnos conectados sepan al momento que algo ha cambiado y les afecta, sin recargar la página. De momento, solo
que una ronda en la que hacen una prueba deja de estar activa. Es una mejora posterior al MVP: no entra en el plazo
del piloto.

## Perfiles implicados

- Alumno

## Alcance

### Incluido

- Aviso dentro de la plataforma, en el momento en que ocurre, a los alumnos conectados de la clase de una ronda que
  deja de estar activa (por llegar su fecha de fin, por un cambio de fechas del profesor o por finalizar la clase) o
  cuyos verbos cambian, para que dejen de hacer una prueba que ya no podrán enviar (E07).

### Fuera de alcance

- Avisos fuera de la plataforma (correo, notificaciones del móvil) y recordatorios.
- Avisar a quien no está conectado.
- Avisar al profesor o al administrador.

## Historias de usuario

| Historia | Título | Prioridad | Estado |
|---|---|---|---|
| [E11-HU01](E11-HU01-aviso-de-ronda-que-deja-de-estar-activa.md) | Aviso de ronda que deja de estar activa | Baja | Pendiente de revisar |

E11-HU01 viene de E07-HU05 ([ADR-N-0022](../../adr-negocio.md#adr-n-0022-la-prueba-se-responde-verbo-a-verbo-con-detalle-de-errores-al-terminar-y-se-descarta-si-no-se-envía-a-tiempo)):
su identificador anterior no se reutiliza.

## Decisiones relacionadas

- [ADR-N-0022: La prueba se responde verbo a verbo, con detalle de errores al terminar, y se descarta si no se envía a tiempo](../../adr-negocio.md#adr-n-0022-la-prueba-se-responde-verbo-a-verbo-con-detalle-de-errores-al-terminar-y-se-descarta-si-no-se-envía-a-tiempo)

## Dudas abiertas

Las dudas pendientes están en cada historia.
