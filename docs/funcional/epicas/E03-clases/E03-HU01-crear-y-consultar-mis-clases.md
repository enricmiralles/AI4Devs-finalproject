# E03-HU01 — Crear y consultar mis clases

| Campo | Valor |
|---|---|
| Épica | [E03 — Clases](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** crear mis clases, cambiarles el nombre y verlas todas en una lista **para** organizar a
mis alumnos por grupos.

## Descripción

La clase es el punto de partida del trabajo del profesor: en ella están sus alumnos (E03-HU02 a E03-HU07) y sus rondas
(E04). Un profesor puede llevar varias clases a la vez (por ejemplo, dos grupos del mismo curso) y conserva las de los
cursos anteriores, ya finalizadas (E03-HU08). De una clase solo se guarda su nombre, que el profesor elige libremente
(por ejemplo, «3.º ESO B 2026-27»).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El profesor crea una clase indicando su nombre, que es obligatorio y admite como máximo 100 caracteres. |
| R2 | Una clase nueva está activa y no tiene alumnos ni rondas. |
| R3 | El profesor ve la lista de sus clases, con el nombre, su situación (activa o finalizada) y el número de alumnos que tiene. Primero aparecen las activas y después las finalizadas. |
| R4 | El profesor puede cambiar el nombre de una clase suya, activa o finalizada, con las mismas reglas que al crearla. |
| R5 | Desde la lista, el profesor entra en una clase para ver sus alumnos (E03-HU04) y sus rondas (E04). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Solo las cuentas con el perfil de profesor crean clases. |
| RN2 | Cada profesor solo ve y gestiona sus propias clases. El administrador las consulta todas (E03-HU11). |
| RN3 | Un profesor no puede tener dos clases con el mismo nombre, estén activas o finalizadas. El nombre se compara sin espacios al principio ni al final y sin distinguir mayúsculas de minúsculas. Dos profesores distintos sí pueden usar el mismo nombre. |
| RN4 | No hay un número máximo de clases por profesor, ni de clases activas a la vez. |

## Criterios de aceptación

### CA1: Crear una clase

- **Dado** que soy profesor
- **Cuando** creo una clase con el nombre «3.º ESO B 2026-27»
- **Entonces** la clase aparece en mi lista como activa y sin alumnos

### CA2: Nombre obligatorio o demasiado largo

- **Dado** que estoy creando una clase
- **Cuando** dejo el nombre sin rellenar o escribo uno de más de 100 caracteres
- **Entonces** veo un mensaje junto al nombre y no se crea la clase

### CA3: Nombre repetido

- **Dado** que ya tengo una clase finalizada llamada «3.º ESO B»
- **Cuando** creo otra clase con el nombre « 3.º eso b »
- **Entonces** veo un mensaje que indica que ya tengo una clase con ese nombre y no se crea

### CA4: Mismo nombre que la clase de otro profesor

- **Dado** que otro profesor tiene una clase llamada «3.º ESO B»
- **Cuando** creo una clase con ese mismo nombre
- **Entonces** la clase se crea

### CA5: Cambiar el nombre

- **Dado** una clase mía
- **Cuando** le cambio el nombre por otro que no uso en ninguna otra clase
- **Entonces** la lista muestra el nombre nuevo, y la clase conserva sus alumnos y sus rondas

### CA6: Lista de mis clases

- **Dado** que tengo dos clases activas y una finalizada
- **Cuando** abro mis clases
- **Entonces** veo primero las dos activas y después la finalizada, cada una con su número de alumnos

### CA7: Solo mis clases

- **Dado** que otro profesor tiene clases
- **Cuando** abro mis clases
- **Entonces** no veo ninguna de las suyas

### CA8: Sin perfil de profesor

- **Dado** que mi cuenta no tiene el perfil de profesor
- **Cuando** entro en la plataforma
- **Entonces** no tengo la opción de crear clases

## Fuera de alcance

- Finalizar, reabrir y borrar una clase (E03-HU08 a E03-HU10).
- Otros datos de la clase, como el curso escolar o el nivel: el profesor los incluye en el nombre si quiere.
- Clases compartidas por varios profesores.
- Crear rondas en la clase (E04).

## Decisiones relacionadas

- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué datos tiene una clase? | Responsable de producto | Solo un nombre obligatorio, único entre las clases del profesor y que se puede cambiar (R1, R4, RN3). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
