# E03-HU07 — Desactivar y reactivar a un alumno

| Campo | Valor |
|---|---|
| Épica | [E03 — Clases](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Media |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** desactivar la cuenta de un alumno de mi clase, y reactivarla cuando haga falta, **para**
impedir que entre en la plataforma sin perder lo que ya ha hecho.

## Descripción

Desactivar una cuenta impide entrar con ella hasta que se reactiva (E01-HU13). El profesor puede hacerlo con sus
alumnos, por ejemplo si sospecha que otra persona usa la cuenta. También puede reactivar a un alumno de su clase cuya
cuenta desactivó el administrador o que añadió ya inactiva (E03-HU03 R6)
([ADR-N-0012](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)).
Desactivar no es dar de baja de la clase (E03-HU05): el alumno sigue en ella.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Desde una clase activa suya, el profesor desactiva la cuenta de un alumno, tras confirmarlo. Tiene el mismo efecto que cuando lo hace el administrador (E01-HU13): no se puede entrar con ella, se ve el mensaje de cuenta inactiva y sus sesiones abiertas se cierran al momento. |
| R2 | El alumno sigue en la clase, con la situación «inactiva» (E03-HU04), y conserva sus datos y sus resultados. |
| R3 | El profesor reactiva la cuenta inactiva de un alumno de su clase activa, aunque la desactivara el administrador. Reactivar levanta también el bloqueo temporal que hubiera (E01-HU13 R3). |
| R4 | No se avisa al alumno. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | El profesor solo desactiva y reactiva a los alumnos de sus clases activas; no a los dados de baja ni a los de sus clases finalizadas. |
| RN2 | El profesor no puede desactivar ni reactivar una cuenta con el perfil de profesor o de administrador, aunque esté como alumno en su clase, ni su propia cuenta. |
| RN3 | El profesor no puede desbloquear una cuenta bloqueada temporalmente: se desbloquea sola al pasar el tiempo, o lo hace el administrador (E01-HU13 R4). |
| RN4 | Desactivar una cuenta no la saca de la clase, y darla de baja de la clase no la desactiva. |

## Criterios de aceptación

### CA1: Desactivar a un alumno

- **Dado** un alumno de mi clase activa con la cuenta activa
- **Cuando** lo desactivo y confirmo
- **Entonces** el alumno aparece como inactivo en la lista de la clase y no puede entrar con ninguna contraseña

### CA2: Sesión abierta

- **Dado** que el alumno tiene la sesión abierta
- **Cuando** desactivo su cuenta
- **Entonces** su sesión se cierra al momento

### CA3: Reactivar a un alumno

- **Dado** un alumno de mi clase activa con la cuenta inactiva, que desactivó el administrador
- **Cuando** lo reactivo
- **Entonces** el alumno puede volver a entrar con su contraseña y conserva sus resultados

### CA4: Sigue en la clase

- **Dado** un alumno al que he desactivado
- **Cuando** abro la clase
- **Entonces** el alumno sigue en la lista de alumnos, no como baja

### CA5: Cuenta de un profesor o administrador

- **Dado** que un profesor o un administrador está como alumno en mi clase
- **Cuando** busco la opción de desactivar su cuenta
- **Entonces** no la tengo disponible

### CA6: Alumno de otra clase

- **Dado** un alumno dado de baja de mi clase, o de una clase mía finalizada
- **Cuando** busco la opción de desactivarlo o reactivarlo
- **Entonces** no la tengo disponible

## Fuera de alcance

- Desbloquear una cuenta bloqueada temporalmente (lo hace el administrador, E01-HU13).

## Decisiones relacionadas

- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿A qué alumnos puede desactivar el profesor? | Responsable de producto | Solo a los de sus clases activas, y nunca cuentas con el perfil de profesor o de administrador (RN1, RN2). |
| ¿Puede el profesor desbloquear la cuenta de un alumno bloqueada temporalmente? | Responsable de producto | Pendiente de confirmar. Propuesta: no; se desbloquea sola o lo hace el administrador (RN3). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
