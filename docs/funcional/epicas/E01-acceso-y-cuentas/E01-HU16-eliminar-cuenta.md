# E01-HU16 — Eliminar una cuenta

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Media |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** eliminar una cuenta **para** que no queden en la plataforma cuentas ni datos de
personas que ya no la van a usar.

## Descripción

La plataforma ya permite eliminar cuentas. Como las personas no pueden eliminar su propia cuenta (E01-HU05), lo hace
el administrador. Si solo se quiere impedir el acceso, se desactiva la cuenta (E01-HU13).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El administrador puede eliminar una cuenta, después de confirmarlo. |
| R2 | La cuenta deja de aparecer en el listado y ya no se puede entrar con ella, ni con contraseña ni con Google. |
| R3 | El correo queda libre: se puede crear una cuenta nueva con él. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | El administrador no puede eliminar su propia cuenta. |
| RN2 | Qué pasa con las clases y los resultados de un alumno (si impiden eliminar la cuenta o se eliminan con ella) lo deciden E03 y E08. |
| RN3 | Eliminar una cuenta no se puede deshacer. |

## Criterios de aceptación

### CA1: Eliminar una cuenta

- **Dado** una cuenta que no es la mía
- **Cuando** la elimino y confirmo
- **Entonces** deja de aparecer en el listado y la persona ya no puede entrar

### CA2: Cancelar

- **Dado** que he pedido eliminar una cuenta
- **Cuando** cancelo la confirmación
- **Entonces** la cuenta sigue igual

### CA3: Mi propia cuenta

- **Dado** que estoy en el listado de usuarios
- **Cuando** busco la opción de eliminar en mi propia cuenta
- **Entonces** no la tengo disponible

### CA4: Correo libre

- **Dado** que he eliminado una cuenta
- **Cuando** creo una cuenta nueva con el mismo correo
- **Entonces** se crea como una cuenta nueva, sin los datos de la anterior

## Fuera de alcance

- Que cada persona elimine su propia cuenta.
- Eliminar cuentas de forma automática al terminar el curso.

## Decisiones relacionadas

- [ADR-N-0011: Cuenta mínima sin desvincular Google y gestión de cuentas por el administrador y el profesor](../../adr-negocio.md#adr-n-0011-cuenta-mínima-sin-desvincular-google-y-gestión-de-cuentas-por-el-administrador-y-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué pasa con las clases y los resultados de un alumno al eliminar su cuenta? Se resolverá en E03 y E08. | Responsable de producto | |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Enlace a la decisión vigente (ADR-N-0010 sustituye a ADR-N-0008) | Enric Miralles (redacción asistida por IA) |
