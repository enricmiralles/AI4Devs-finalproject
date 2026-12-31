# E13-HU05 — Dar de baja a un alumno de mi curso

| Campo | Valor |
|---|---|
| Épica | [E13 — Gestión de cursos](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Media |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** dar de baja a un alumno de mi curso **para** que deje de formar parte de él sin perder
su cuenta ni lo que ya ha hecho.

## Descripción

Un alumno puede cambiar de grupo o dejar la asignatura a mitad del año escolar, o se le puede haber añadido por error. Darlo
de baja lo saca del curso, pero no borra nada: el alumno conserva el curso como un curso pasado y el profesor sigue
viendo lo que hizo en él. Dar de baja del curso no es desactivar la cuenta (E13-HU07): el alumno puede seguir
entrando.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Desde un curso activo suyo, el profesor da de baja a un alumno, tras confirmarlo. |
| R2 | El alumno deja de estar en el curso activo: queda libre para que lo añadan a otro curso activo (E13-HU03). |
| R3 | La cuenta del alumno no cambia: sigue con su situación y su contraseña, y sus sesiones abiertas no se cierran. |
| R4 | El alumno sigue viendo el curso en su historial como un curso pasado: ve sus rondas, sus resultados y sus verbos, pero ni practica ni hace pruebas en ellas (E13-HU15). |
| R5 | El profesor sigue viendo al alumno en el curso, marcado como baja (E13-HU04), y sus resultados en el seguimiento (E08). |
| R6 | Se conserva todo lo que el alumno hizo en el curso. Si se le vuelve a añadir, lo recupera (E13-HU03 R8). |
| R7 | No se avisa al alumno. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Solo se puede dar de baja a un alumno de un curso activo. En un curso finalizado no se da de baja a nadie. |
| RN2 | Una vez dado de baja, el profesor ya no puede corregir su nombre ni desactivar o reactivar su cuenta (E13-HU06, E13-HU07). |
| RN3 | El profesor puede darse de baja a sí mismo si se había añadido como alumno. |

## Criterios de aceptación

### CA1: Dar de baja

- **Dado** un alumno de mi curso activo
- **Cuando** lo doy de baja y confirmo
- **Entonces** el alumno aparece marcado como baja en la lista del curso y su cuenta no cambia

### CA2: Cancelar

- **Dado** que estoy dando de baja a un alumno
- **Cuando** cancelo
- **Entonces** el alumno sigue en el curso

### CA3: Lo que ve el alumno

- **Dado** que me han dado de baja de mi curso
- **Cuando** entro en la plataforma
- **Entonces** puedo entrar con mi contraseña, veo ese curso como un curso pasado, con mis resultados y sus verbos, pero no puedo practicar ni hacer pruebas

### CA4: Puede entrar en otro curso

- **Dado** un alumno al que otro profesor ha dado de baja de su curso activo
- **Cuando** lo añado a mi curso
- **Entonces** queda como alumno de mi curso

### CA5: Lo que ve el profesor

- **Dado** un alumno que di de baja después de que hiciera pruebas en mi curso
- **Cuando** consulto el seguimiento del curso
- **Entonces** sigo viendo sus resultados, marcado como baja

### CA6: Curso finalizado

- **Dado** un curso mío finalizado
- **Cuando** consulto sus alumnos
- **Entonces** no tengo la opción de dar de baja a ninguno

## Fuera de alcance

- Desactivar la cuenta del alumno (E13-HU07).
- Qué pasa con una prueba que el alumno tiene a medias en el momento de la baja: se descarta (E07-HU02 y E07-HU03).
- Cómo se muestran los cursos pasados al alumno (E13-HU14 y E13-HU15).

## Decisiones relacionadas

- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Al dar de baja a un alumno, ¿qué conserva él y qué conserva el profesor? | Responsable de producto | Todo: el alumno ve el curso como pasado y consulta sus resultados y verbos, sin poder practicar (rectificado en E13-HU15); el profesor sigue viendo sus resultados, marcado como baja (R4 a R6). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E03-HU05 a E13-HU05: la gestión de cursos se aplaza a después de E12 ([ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | Referencias actualizadas a E07-HU02, E07-HU03, E13-HU14 y E13-HU15, sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
