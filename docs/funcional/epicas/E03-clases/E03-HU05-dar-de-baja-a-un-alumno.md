# E03-HU05 — Dar de baja a un alumno de mi clase

| Campo | Valor |
|---|---|
| Épica | [E03 — Clases](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Media |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** dar de baja a un alumno de mi clase **para** que deje de formar parte de ella sin perder
su cuenta ni lo que ya ha hecho.

## Descripción

Un alumno puede cambiar de grupo o dejar la asignatura a mitad de curso, o se le puede haber añadido por error. Darlo
de baja lo saca de la clase, pero no borra nada: el alumno conserva la clase como una clase pasada y el profesor sigue
viendo lo que hizo en ella. Dar de baja de la clase no es desactivar la cuenta (E03-HU07): el alumno puede seguir
entrando.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Desde una clase activa suya, el profesor da de baja a un alumno, tras confirmarlo. |
| R2 | El alumno deja de estar en la clase activa: queda libre para que lo añadan a otra clase activa (E03-HU03). |
| R3 | La cuenta del alumno no cambia: sigue con su situación y su contraseña, y sus sesiones abiertas no se cierran. |
| R4 | El alumno sigue viendo la clase en su historial como una clase pasada: ve sus rondas, sus resultados y sus verbos, pero ni practica ni hace pruebas en ellas (E08-HU04). |
| R5 | El profesor sigue viendo al alumno en la clase, marcado como baja (E03-HU04), y sus resultados en el seguimiento (E08). |
| R6 | Se conserva todo lo que el alumno hizo en la clase. Si se le vuelve a añadir, lo recupera (E03-HU03 R8). |
| R7 | No se avisa al alumno. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Solo se puede dar de baja a un alumno de una clase activa. En una clase finalizada no se da de baja a nadie. |
| RN2 | Una vez dado de baja, el profesor ya no puede corregir su nombre ni desactivar o reactivar su cuenta (E03-HU06, E03-HU07). |
| RN3 | El profesor puede darse de baja a sí mismo si se había añadido como alumno. |

## Criterios de aceptación

### CA1: Dar de baja

- **Dado** un alumno de mi clase activa
- **Cuando** lo doy de baja y confirmo
- **Entonces** el alumno aparece marcado como baja en la lista de la clase y su cuenta no cambia

### CA2: Cancelar

- **Dado** que estoy dando de baja a un alumno
- **Cuando** cancelo
- **Entonces** el alumno sigue en la clase

### CA3: Lo que ve el alumno

- **Dado** que me han dado de baja de mi clase
- **Cuando** entro en la plataforma
- **Entonces** puedo entrar con mi contraseña, veo esa clase como una clase pasada, con mis resultados y sus verbos, pero no puedo practicar ni hacer pruebas

### CA4: Puede entrar en otra clase

- **Dado** un alumno al que otro profesor ha dado de baja de su clase activa
- **Cuando** lo añado a mi clase
- **Entonces** queda como alumno de mi clase

### CA5: Lo que ve el profesor

- **Dado** un alumno que di de baja después de que hiciera pruebas en mi clase
- **Cuando** consulto el seguimiento de la clase
- **Entonces** sigo viendo sus resultados, marcado como baja

### CA6: Clase finalizada

- **Dado** una clase mía finalizada
- **Cuando** consulto sus alumnos
- **Entonces** no tengo la opción de dar de baja a ninguno

## Fuera de alcance

- Desactivar la cuenta del alumno (E03-HU07).
- Qué pasa con una prueba que el alumno tiene a medias en el momento de la baja (E07).
- Cómo se muestran las clases pasadas al alumno (E08).

## Decisiones relacionadas

- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Al dar de baja a un alumno, ¿qué conserva él y qué conserva el profesor? | Responsable de producto | Todo: el alumno ve la clase como pasada y consulta sus resultados y verbos, sin poder practicar (rectificado en E08-HU04); el profesor sigue viendo sus resultados, marcado como baja (R4 a R6). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
