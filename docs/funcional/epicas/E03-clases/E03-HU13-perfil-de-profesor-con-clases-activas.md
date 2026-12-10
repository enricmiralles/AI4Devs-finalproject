# E03-HU13 — No quitar el perfil de profesor a quien tiene clases activas

| Campo | Valor |
|---|---|
| Épica | [E03 — Clases](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Media |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** que no se pueda quitar el perfil de profesor a quien todavía tiene clases activas
**para** que ningún alumno se quede en una clase sin profesor.

## Descripción

E01-HU09 permite quitar el perfil de profesor sin más comprobaciones y deja para esta épica la de las clases activas
(E01-HU09 RN1 y RN2). Antes de quitar el perfil, sus clases activas se tienen que finalizar (E03-HU08) o pasar a otro
profesor (E03-HU12). Las clases finalizadas se conservan.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Si la cuenta tiene alguna clase activa, no se le puede quitar el perfil de profesor: el administrador ve un mensaje con la lista de esas clases y el perfil no cambia. |
| R2 | Si solo tiene clases finalizadas, el perfil se quita como indica E01-HU09. Sus clases finalizadas se conservan con sus alumnos y sus resultados. |
| R3 | La persona deja de ver sus clases finalizadas mientras no tenga el perfil de profesor. Si se le vuelve a dar (E01-HU08), las recupera. |
| R4 | El administrador puede pasar a otro profesor las clases finalizadas de quien ya no es profesor (E03-HU12), y sigue viéndolas en la consulta de todas las clases (E03-HU11). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | La regla se aplica también cuando un administrador se quita a sí mismo el perfil de profesor (E01-HU09 RN4). |
| RN2 | Desactivar la cuenta de un profesor con clases activas sí se permite (E01-HU13): sus clases siguen activas y el administrador puede pasarlas a otro profesor. |

## Criterios de aceptación

### CA1: Profesor con clases activas

- **Dado** un profesor con una clase activa
- **Cuando** intento quitarle el perfil de profesor
- **Entonces** veo un mensaje con el nombre de esa clase y el perfil no cambia

### CA2: Profesor solo con clases finalizadas

- **Dado** un profesor cuyas clases están todas finalizadas
- **Cuando** le quito el perfil de profesor
- **Entonces** el perfil se quita y sus clases finalizadas siguen apareciendo en la consulta de todas las clases

### CA3: Después de pasar sus clases

- **Dado** un profesor cuya única clase activa he pasado a otro profesor
- **Cuando** le quito el perfil de profesor
- **Entonces** el perfil se quita

### CA4: Recuperar el perfil

- **Dado** una persona a la que se quitó el perfil de profesor cuando tenía clases finalizadas
- **Cuando** se le vuelve a dar el perfil
- **Entonces** vuelve a ver esas clases finalizadas en su lista

### CA5: Administrador que se quita el perfil de profesor

- **Dado** que soy administrador y profesor, con una clase activa
- **Cuando** intento quitarme el perfil de profesor
- **Entonces** veo el mensaje con mi clase activa y sigo siendo profesor

## Fuera de alcance

- Pasar o finalizar automáticamente las clases activas al quitar el perfil.

## Decisiones relacionadas

- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué pasa con las clases de un profesor al que se le quita el perfil? | Responsable de producto | No se le puede quitar si tiene clases activas; las finalizadas se conservan y el administrador puede pasarlas a otro profesor (R1 a R4). |
| ¿Se puede desactivar la cuenta de un profesor que tiene clases activas? | Responsable de producto | Sí (E01-HU13); sus clases siguen activas y después el administrador las pasa a otro profesor (RN2). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Duda resuelta: se puede desactivar la cuenta de un profesor con clases activas (RN2; ADR-N-0017) | Enric Miralles (redacción asistida por IA) |
