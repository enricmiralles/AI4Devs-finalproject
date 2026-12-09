# E01-HU13 — Desactivar, reactivar y desbloquear cuentas

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** desactivar y reactivar cuentas y desbloquear las que están bloqueadas
temporalmente **para** controlar quién puede entrar en la plataforma.

## Descripción

Hay dos situaciones que impiden entrar ([ADR-N-0011](../../adr-negocio.md#adr-n-0011-cuenta-mínima-sin-desvincular-google-y-gestión-de-cuentas-por-el-administrador-y-el-profesor)):
el bloqueo temporal por intentos fallidos (E01-HU02), que solo impide entrar con contraseña y se levanta solo, y la cuenta inactiva, que no puede entrar
hasta que se reactiva. La plataforma ya permite bloquear y desbloquear cuentas; esta historia separa las dos
situaciones. El profesor podrá desactivar y reactivar a sus alumnos desde su clase (E03).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El administrador puede desactivar una cuenta. Desde ese momento no se puede entrar con ella, ni con contraseña ni con Google, y se ve el mensaje de cuenta inactiva. |
| R2 | Si la persona tenía la sesión abierta, se cierra en un plazo breve. |
| R3 | El administrador puede reactivar una cuenta inactiva. La persona vuelve a entrar como antes y conserva sus datos, sus clases y sus resultados. |
| R4 | El administrador puede desbloquear una cuenta bloqueada temporalmente, sin esperar a que pase el tiempo. |
| R5 | El listado de usuarios indica si cada cuenta está activa, inactiva, bloqueada temporalmente o pendiente de confirmar el correo, y se puede filtrar por esa situación. Por defecto muestra todas las cuentas. |
| R6 | Desactivar una cuenta no borra ningún dato. |
| R7 | Si una cuenta inactiva está además bloqueada temporalmente o pendiente de confirmar el correo, el listado la muestra como inactiva. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | El administrador no puede desactivar su propia cuenta. |
| RN2 | El bloqueo temporal y la cuenta inactiva son situaciones distintas: reactivar no es lo mismo que desbloquear. |
| RN3 | No se avisa a la persona. |

## Criterios de aceptación

### CA1: Desactivar una cuenta

- **Dado** una cuenta activa
- **Cuando** la desactivo
- **Entonces** el listado la muestra como inactiva y la persona no puede entrar, ni con contraseña ni con Google, y ve el mensaje de cuenta inactiva

### CA2: Sesión abierta

- **Dado** que la persona tiene la sesión abierta
- **Cuando** desactivo su cuenta
- **Entonces** su sesión se cierra en un plazo breve y ya no puede volver a entrar

### CA3: Reactivar una cuenta

- **Dado** una cuenta inactiva
- **Cuando** la reactivo
- **Entonces** la persona puede volver a entrar con su contraseña o con Google y conserva sus datos y sus resultados

### CA4: Desbloquear una cuenta bloqueada temporalmente

- **Dado** una cuenta bloqueada temporalmente por intentos fallidos
- **Cuando** la desbloqueo
- **Entonces** la persona puede entrar enseguida con su contraseña correcta

### CA5: No puedo desactivarme

- **Dado** que estoy en el listado de usuarios
- **Cuando** busco la opción de desactivar en mi propia cuenta
- **Entonces** no la tengo disponible

### CA6: Filtrar por situación

- **Dado** que hay cuentas activas, inactivas y bloqueadas temporalmente
- **Cuando** filtro el listado por una situación
- **Entonces** solo veo las cuentas que están en esa situación

### CA7: Listado por defecto

- **Dado** que hay cuentas activas, inactivas y bloqueadas temporalmente
- **Cuando** abro la gestión de usuarios
- **Entonces** veo todas las cuentas, sin ningún filtro por situación

### CA8: Varias situaciones a la vez

- **Dado** una cuenta inactiva que además está bloqueada temporalmente
- **Cuando** abro el listado de usuarios
- **Entonces** la cuenta aparece como inactiva

## Fuera de alcance

- Que el profesor desactive y reactive a sus alumnos (E03).
- Eliminar una cuenta (E01-HU16).

## Decisiones relacionadas

- [ADR-N-0011: Cuenta mínima sin desvincular Google y gestión de cuentas por el administrador y el profesor](../../adr-negocio.md#adr-n-0011-cuenta-mínima-sin-desvincular-google-y-gestión-de-cuentas-por-el-administrador-y-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué filtro muestra el listado por defecto (hoy, las cuentas activas)? | Responsable de producto | Todas las cuentas (R5). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Duda resuelta: el listado muestra por defecto todas las cuentas | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Nueva situación «pendiente de confirmar el correo» y prioridad de «inactiva» | Enric Miralles (redacción asistida por IA) |
