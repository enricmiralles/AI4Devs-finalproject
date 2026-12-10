# E08-HU04 — Repasar las rondas de una clase pasada

| Campo | Valor |
|---|---|
| Épica | [E08 — Seguimiento e historial](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Media |
| Perfil | Alumno |
| Validada por | — |

## Historia

**Como** alumno, **quiero** abrir una clase pasada y ver sus rondas, mis resultados en ellas y sus verbos **para**
repasar y practicar los verbos de cursos anteriores.

## Descripción

Desde su historial (E08-HU03), el alumno abre una clase pasada y ve sus rondas igual que las de su clase activa
(E04-HU08), con sus prácticas, sus pruebas y su nota máxima (E08-HU02). Puede abrir cada ronda para ver sus verbos
(E06-HU01). En una clase finalizada puede además practicar con ellos (E06-HU02), pero no hacer pruebas. En una clase de la
que lo han dado de baja solo puede consultar: ve sus resultados y los verbos, pero ni practica ni hace pruebas.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Al abrir una clase pasada, el alumno ve sus rondas ya empezadas y con verbos, de la más reciente a la más antigua, con su nombre, sus fechas y su situación. |
| R2 | De cada ronda ve sus prácticas, sus pruebas y su nota máxima, con las mismas reglas que en E08-HU02. |
| R3 | Al abrir una ronda, ve sus verbos como tarjetas (E06-HU01). |
| R4 | En una clase finalizada, puede practicar con los verbos de cualquier ronda (E06-HU02), y esas prácticas se cuentan en la ronda (E06-HU03). |
| R5 | No ofrece hacer pruebas en ninguna ronda de una clase pasada, aunque la ronda siga dentro de sus fechas. |
| R6 | Las rondas que no habían empezado al finalizar la clase, o que no tienen verbos, no aparecen. |
| R7 | Si la clase pasada no tiene ninguna ronda que mostrar, se le indica. |
| R8 | La clase pasada se ve marcada como «finalizada» o «baja», igual que en la lista (E08-HU03). |
| R9 | En una clase de la que lo han dado de baja, no ofrece practicar: el alumno solo consulta sus resultados y los verbos de las rondas. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Las rondas de una clase pasada se ven siempre como pasadas, tengan las fechas que tengan (E03-HU08, E04-HU08 RN3). |
| RN2 | Los resultados que se ven son los que el alumno consiguió mientras estuvo en la clase. En una clase finalizada las prácticas pueden seguir aumentando; las pruebas no. En una clase de la que lo dieron de baja, ningún resultado aumenta: quedan fijos. |
| RN3 | Las prácticas y las pruebas que ya tenía se conservan aunque lo den de baja o se finalice la clase (E03-HU05, E03-HU08). |
| RN4 | Se ven los verbos con las formas y traducciones actuales del catálogo (E02-HU05). |
| RN5 | El alumno solo ve sus propios datos y los de las clases que están en su historial. |

## Criterios de aceptación

### CA1: Rondas de una clase finalizada

- **Dado** una clase finalizada con tres rondas empezadas
- **Cuando** el alumno la abre desde su historial
- **Entonces** ve las tres rondas como pasadas, con sus fechas, y sus prácticas, pruebas y nota máxima

### CA2: Practicar en una clase pasada

- **Dado** una ronda de una clase pasada
- **Cuando** el alumno la abre y empieza a practicar
- **Entonces** practica con sus verbos, y el número de prácticas de esa ronda aumenta

### CA3: Sin pruebas

- **Dado** una ronda de una clase finalizada cuyas fechas aún no han terminado
- **Cuando** el alumno la abre
- **Entonces** no se le ofrece hacer la prueba

### CA4: Ronda no abierta

- **Dado** una clase finalizada con una ronda que no había empezado
- **Cuando** el alumno abre la clase
- **Entonces** esa ronda no aparece

### CA5: Clase de la que me han dado de baja

- **Dado** un alumno dado de baja de una clase que sigue activa para los demás
- **Cuando** abre esa clase desde su historial
- **Entonces** ve sus rondas empezadas, con sus resultados y sus verbos, pero no puede practicar ni hacer pruebas

### CA5b: Resultados fijos tras la baja

- **Dado** un alumno dado de baja con 5 prácticas en una ronda
- **Cuando** consulta de nuevo esa ronda desde su historial
- **Entonces** sigue viendo 5 prácticas y no se le ofrece practicar más

### CA6: Clase sin rondas

- **Dado** una clase pasada sin rondas empezadas
- **Cuando** el alumno la abre
- **Entonces** se le indica que no tiene rondas

### CA7: Resultados conservados

- **Dado** una ronda en la que hice 2 pruebas con nota máxima 90 antes de que se finalizara la clase
- **Cuando** la abro desde el historial
- **Entonces** veo 2 pruebas y la nota máxima 90

### CA8: Solo mi historial

- **Dado** un alumno
- **Cuando** intenta abrir una clase que no está en su historial
- **Entonces** no la ve ni accede a sus rondas

## Fuera de alcance

- Hacer pruebas en una ronda pasada: no se admiten (E07).
- Practicar en las rondas de una clase de la que lo han dado de baja: no se admite.
- Lista de las clases pasadas (E08-HU03).
- El detalle de las pruebas ya hechas y las gráficas de evolución.
- Las rondas de una clase finalizada que el profesor reabre: vuelven a ser las de su clase activa (E03-HU09).

## Decisiones relacionadas

- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)
- [ADR-N-0020: Práctica seguida: la plataforma propone los verbos y el alumno elige la pista](../../adr-negocio.md#adr-n-0020-práctica-seguida-la-plataforma-propone-los-verbos-y-el-alumno-elige-la-pista)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué rondas ve un alumno dado de baja: las que habían empezado al darle de baja o todas las empezadas de la clase, incluidas las que el profesor cree después? | Responsable de producto | Las empezadas en el momento de consultar, incluidas las que se creen después de su baja (R1). |
| ¿Puede practicar un alumno dado de baja? | Responsable de producto | No: solo consulta sus resultados y los verbos (R9). Rectificado el 2026-12-10; sustituye a lo que decía E03-HU05 R4. |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Rectificación: el alumno dado de baja ve sus resultados y los verbos, pero deja de poder practicar (R4, R9, RN2, CA5) | Enric Miralles (redacción asistida por IA) |
