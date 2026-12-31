# E06-HU04 — Continuar la práctica donde la dejé

| Campo | Valor |
|---|---|
| Épica | [E06 — Práctica](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Media |
| Perfil | Alumno |
| Validada por | — |

## Historia

**Como** alumno, **quiero** que al volver a practicar una ronda se continúe por el verbo siguiente al último que
practiqué **para** repasar todos los verbos aunque practique un rato cada vez, sin repetir siempre los primeros.

## Descripción

En la práctica, la plataforma propone los verbos de la ronda en orden alfabético (E06-HU02). Si cada práctica empezara
por el primer verbo, quien practica poco a poco repetiría siempre los mismos. Por eso, al empezar a practicar una
ronda, la plataforma continúa por el verbo siguiente al último que el alumno practicó en ella, aunque lo hiciera en
otro dispositivo. El alumno no elige por qué verbo empieza: si nunca ha practicado en la ronda, se empieza por el
primero (orden alfabético).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Al empezar a practicar una ronda en la que ya ha practicado, el primer verbo que se propone es el siguiente, en orden alfabético, al último verbo que contó como práctica suya en esa ronda (E06-HU03). |
| R2 | Si el último verbo practicado es el último de la ronda, se empieza por el primero. |
| R3 | *Eliminado: el alumno no elige por qué verbo empieza; la práctica siempre continúa por donde la dejó (R1) o, si no hay punto de continuación, por el primer verbo (R2 y R4). El identificador no se reutiliza.* |
| R4 | Si el alumno no ha practicado nunca en esa ronda, se empieza por el primer verbo. |
| R5 | Si el último verbo practicado ya no está en la ronda, se continúa por el siguiente que esté en ella en orden alfabético. |
| R6 | El punto en que se dejó la práctica se recuerda en cualquier dispositivo. |
| R7 | La pista se elige de nuevo cada vez que se empieza (E06-HU02). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Cada ronda tiene su propio punto de continuación: practicar en una ronda no cambia dónde se continúa en otra. |
| RN2 | Solo cuentan los verbos que contaron como práctica (E06-HU03): un verbo enviado todo en blanco o que se deja sin enviar al parar no mueve el punto de continuación, así que se vuelve a proponer. |
| RN3 | El orden alfabético es el de los verbos que tiene la ronda en el momento de empezar (E04-HU05). |

## Criterios de aceptación

### CA1: Continuar donde lo dejé

- **Dado** una ronda con los verbos *be*, *go*, *see* y *take*, en la que practiqué *be* y *go* y paré
- **Cuando** vuelvo a empezar a practicar en ella
- **Entonces** se me propone *see*

### CA2: Después del último verbo

- **Dado** una ronda en la que el último verbo que practiqué fue *take*, el último de la ronda
- **Cuando** vuelvo a empezar a practicar en ella
- **Entonces** se me propone *be*, el primero

### CA3: El alumno no elige el punto de partida

- **Dado** una ronda en la que paré después de practicar *go*
- **Cuando** vuelvo a empezar a practicar
- **Entonces** no se me ofrece elegir por qué verbo empiezo y se me propone *see*, el siguiente

### CA4: Primera vez

- **Dado** una ronda en la que nunca he practicado
- **Cuando** empiezo a practicar
- **Entonces** se me propone el primer verbo de la ronda

### CA5: Otro dispositivo

- **Dado** que practiqué *be* y *go* de una ronda en el ordenador
- **Cuando** empiezo a practicar esa ronda en el móvil
- **Entonces** se me propone *see*

### CA6: Verbo enviado en blanco

- **Dado** que practiqué *be*, envié *go* con todo en blanco y paré
- **Cuando** vuelvo a empezar a practicar en esa ronda
- **Entonces** se me propone *go*

### CA7: El profesor quita el verbo

- **Dado** que el último verbo que practiqué fue *go* y el profesor lo ha quitado de la ronda
- **Cuando** vuelvo a empezar a practicar en ella
- **Entonces** se me propone *see*

### CA8: Cada ronda por su lado

- **Dado** que en la ronda 1 practiqué hasta *go* y en la ronda 2 nunca he practicado
- **Cuando** empiezo a practicar en la ronda 2
- **Entonces** se me propone su primer verbo

## Fuera de alcance

- Recordar la pista elegida la última vez.
- Priorizar los verbos que más falla el alumno (repetición espaciada).
- Que el alumno elija por qué verbo empezar, ni siquiera para volver al principio de la ronda.

## Decisiones relacionadas

- [ADR-N-0033: Práctica seguida que siempre continúa donde se dejó](../../adr-negocio.md#adr-n-0033-práctica-seguida-que-siempre-continúa-donde-se-dejó)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Cada vez que el alumno empieza a practicar una ronda, ¿por qué verbo empieza? | Responsable de producto | Por el siguiente al último que practicó en esa ronda, o por el primero si nunca ha practicado en ella; el alumno no puede elegir (R1, R2 y R4). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | El alumno ya no puede elegir empezar desde el principio: se elimina R3 y CA3 pasa a comprobar que no se ofrece | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | Enlace actualizado a ADR-N-0033, que sustituye a ADR-N-0020, sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
