# E08-HU01 — Entrar directamente en mi clase activa

| Campo | Valor |
|---|---|
| Épica | [E08 — Seguimiento e historial](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Alumno |
| Validada por | — |

## Historia

**Como** alumno, **quiero** que al entrar en la plataforma me lleve directamente a mi clase activa **para** empezar a
practicar sin buscar nada.

## Descripción

El alumno es, sobre todo, un adolescente con el móvil que quiere practicar un rato. Por eso, nada más entrar, ve las
rondas de su clase activa (E04-HU08), sin pasos intermedios. Si no tiene ninguna clase activa (porque nunca la ha tenido,
su clase se ha finalizado o le han dado de baja), ve un mensaje que se lo explica y, debajo, sus clases pasadas
(E08-HU03), para que pueda seguir repasando.

Ser alumno no es un perfil, sino tener una clase (ADR-N-0007): una misma persona puede ser profesor y alumno. Esa persona
también entra directamente en su clase activa como alumno, y accede a sus clases de profesor desde el menú.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Al entrar, una persona que tiene una clase activa como alumno ve directamente las rondas de esa clase (E04-HU08). |
| R2 | Si no tiene ninguna clase activa, ve un mensaje que se lo indica, con la indicación de que hable con su profesor si cree que debería tenerla, y debajo la lista de sus clases pasadas (E08-HU03). |
| R3 | Si no ha tenido nunca ninguna clase, ve solo el mensaje. |
| R4 | Una persona con el perfil de profesor que además es alumno de una clase activa entra directamente en esa clase, y accede a sus clases de profesor desde el menú. |
| R5 | Un profesor que no es alumno de ninguna clase no ve esta pantalla: entra en sus clases. |
| R6 | La pantalla se ve bien en el móvil, la tableta y el ordenador, y en castellano y en catalán. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | La clase activa del alumno es la única clase activa en la que está (E03-HU03): nunca hay dos. |
| RN2 | Esta pantalla solo cambia dónde se llega al entrar; se puede volver a ella en cualquier momento desde el menú. |
| RN3 | No se avisa a nadie de que un alumno no tiene clase activa. |

## Criterios de aceptación

### CA1: Entrar con clase activa

- **Dado** un alumno con una clase activa que tiene rondas
- **Cuando** inicia sesión
- **Entonces** ve directamente las rondas de su clase, sin pasar por ninguna otra pantalla

### CA2: Sin clase activa pero con clases pasadas

- **Dado** un alumno cuya clase se ha finalizado y que no está en otra clase activa
- **Cuando** inicia sesión
- **Entonces** ve un mensaje que le indica que no tiene clase activa y la lista de sus clases pasadas

### CA3: Dado de baja

- **Dado** un alumno al que han dado de baja de su clase
- **Cuando** inicia sesión
- **Entonces** ve el mensaje de que no tiene clase activa y esa clase en su lista de clases pasadas

### CA4: Nunca ha tenido clase

- **Dado** una cuenta que nunca ha estado en una clase y que no es profesor
- **Cuando** inicia sesión
- **Entonces** ve solo el mensaje de que no tiene clase activa

### CA5: Profesor y alumno a la vez

- **Dado** una persona con el perfil de profesor que además es alumno de una clase activa
- **Cuando** inicia sesión
- **Entonces** ve las rondas de su clase como alumno y encuentra sus clases de profesor en el menú

### CA6: Profesor que no es alumno

- **Dado** un profesor que no es alumno de ninguna clase
- **Cuando** inicia sesión
- **Entonces** va a sus clases, no a esta pantalla

### CA7: Volver a la clase desde el menú

- **Dado** un alumno que está viendo otra pantalla
- **Cuando** elige su clase en el menú
- **Entonces** vuelve a las rondas de su clase activa

## Fuera de alcance

- Las rondas de la clase y su contenido (E04-HU08).
- La lista de las clases pasadas y sus rondas (E08-HU03 y E08-HU04).
- Qué ve un profesor o un administrador que no es alumno al entrar (E03).
- Iniciar sesión (E01-HU01).

## Decisiones relacionadas

- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué ve el alumno que no tiene ninguna clase activa? | Responsable de producto | Un mensaje y la lista de sus clases pasadas (R2). |
| ¿A dónde va al entrar quien es profesor y alumno a la vez? | Responsable de producto | A su clase activa como alumno (R4). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
