# E03-HU07 — Desactivar, reactivar y desbloquear a un alumno

| Campo | Valor |
|---|---|
| Épica | [E03 — Clases](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Media |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** desactivar la cuenta de un alumno de mi clase, reactivarla y desbloquearla cuando haga
falta, **para** decidir si puede entrar en la plataforma sin perder lo que ya ha hecho ni depender del administrador.

## Descripción

Desactivar una cuenta impide entrar con ella hasta que se reactiva (E01-HU13). El profesor puede hacerlo con sus
alumnos, por ejemplo si sospecha que otra persona usa la cuenta. También puede reactivar a un alumno de su clase cuya
cuenta desactivó el administrador o que añadió ya inactiva (E03-HU03 R6)
([ADR-N-0012](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)).
Desactivar no es dar de baja de la clase (E03-HU05): el alumno sigue en ella. Además, si un alumno se queda bloqueado
temporalmente por intentos fallidos (E01-HU02), el profesor lo puede desbloquear sin esperar a que pase el tiempo.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Desde una clase activa suya, el profesor desactiva la cuenta de un alumno, tras confirmarlo. Tiene el mismo efecto que cuando lo hace el administrador (E01-HU13): no se puede entrar con ella, se ve el mensaje de cuenta inactiva y sus sesiones abiertas se cierran al momento. |
| R2 | El alumno sigue en la clase, con la situación «inactiva» (E03-HU04), y conserva sus datos y sus resultados. |
| R3 | El profesor reactiva la cuenta inactiva de un alumno de su clase activa, aunque la desactivara el administrador. Reactivar levanta también el bloqueo temporal que hubiera (E01-HU13 R3). |
| R4 | No se avisa al alumno. |
| R5 | El profesor desbloquea la cuenta de un alumno de su clase activa que está bloqueada temporalmente por intentos fallidos, sin esperar a que pase el tiempo, igual que el administrador (E01-HU13 R4). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | El profesor solo desactiva, reactiva y desbloquea a los alumnos de sus clases activas; no a los dados de baja ni a los de sus clases finalizadas. |
| RN2 | El profesor no puede desactivar, reactivar ni desbloquear una cuenta con el perfil de profesor o de administrador, aunque esté como alumno en su clase, ni su propia cuenta. |
| RN3 | Desbloquear no cambia la contraseña ni la marca de cambio obligatorio: el alumno entra con su contraseña correcta. |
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
- **Cuando** busco la opción de desactivar, reactivar o desbloquear su cuenta
- **Entonces** no la tengo disponible

### CA6: Alumno de otra clase

- **Dado** un alumno dado de baja de mi clase, o de una clase mía finalizada
- **Cuando** busco la opción de desactivarlo, reactivarlo o desbloquearlo
- **Entonces** no la tengo disponible

### CA7: Desbloquear a un alumno

- **Dado** un alumno de mi clase activa bloqueado temporalmente por intentos fallidos
- **Cuando** lo desbloqueo
- **Entonces** el alumno puede entrar enseguida con su contraseña correcta

## Fuera de alcance

- Restablecer la contraseña del alumno o exigir su cambio (lo hace el administrador, E01-HU15).

## Decisiones relacionadas

- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿A qué alumnos puede desactivar el profesor? | Responsable de producto | Solo a los de sus clases activas, y nunca cuentas con el perfil de profesor o de administrador (RN1, RN2). |
| ¿Puede el profesor desbloquear la cuenta de un alumno bloqueada temporalmente? | Responsable de producto | Sí, para los alumnos de sus clases activas (R5, CA7). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Duda resuelta: el profesor desbloquea a los alumnos de sus clases activas (R5, RN3, CA7; ADR-N-0017). Cambia el título y el nombre del fichero | Enric Miralles (redacción asistida por IA) |
