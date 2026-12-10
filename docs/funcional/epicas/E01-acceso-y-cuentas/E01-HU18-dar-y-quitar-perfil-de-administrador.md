# E01-HU18 — Dar y quitar el perfil de administrador

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Media |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** dar el perfil de administrador a otra cuenta y quitárselo a otro administrador
**para** que más de una persona pueda mantener la plataforma sin depender de una sola.

## Descripción

Puede haber varios administradores
([ADR-N-0015](../../adr-negocio.md#adr-n-0015-varios-administradores)). El administrador inicial se crea al instalar la
plataforma y, a partir de ahí, cualquier administrador puede dar el perfil a otra cuenta que ya exista, sea de un
profesor, de un alumno o de ninguno de los dos, y quitárselo a otro administrador. El perfil de administrador es
independiente del de profesor y de tener clases como alumno.

Un administrador gestiona las cuentas de los demás administradores como cualquier otra, pero no puede quitarse a sí mismo
el perfil ni desactivar su propia cuenta: así, quien actúa siempre sigue siendo administrador.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Desde la gestión de usuarios, el administrador puede dar el perfil de administrador a cualquier cuenta que ya exista y no lo tenga. Si la persona no tiene cuenta, primero se crea (E01-HU06, E01-HU07). |
| R2 | El administrador puede quitar el perfil de administrador a cualquier otra cuenta que lo tenga, también a la del administrador inicial. |
| R3 | El listado de usuarios muestra qué cuentas tienen el perfil de administrador y se puede filtrar por él (E01-HU14, R1 y R2). |
| R4 | Dar el perfil no cierra las sesiones abiertas de la cuenta: se aplica la próxima vez que la persona inicia sesión, como el perfil de profesor (E01-HU08, RN3). |
| R5 | Quitar el perfil cierra al momento las sesiones que la cuenta tuviera abiertas. La cuenta se conserva con sus datos, su contraseña, su perfil de profesor, si lo tiene, y sus clases como alumno. |
| R6 | No se avisa a la persona de que se le ha dado o quitado el perfil. |
| R7 | Un administrador puede aplicar a la cuenta de otro administrador todas las acciones de gestión, como a cualquier otra cuenta: quitarle el perfil de profesor (E01-HU09), desactivarla, reactivarla y desbloquearla (E01-HU13), editar sus datos y su correo y reenviar la confirmación (E01-HU14), y restablecer o fijar su contraseña o exigir su cambio (E01-HU15). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Un administrador no puede quitarse a sí mismo el perfil de administrador ni desactivar su propia cuenta. El resto de acciones sobre su propia cuenta siguen como en E01-HU14 RN6: solo cambia su contraseña desde «Mi cuenta» y puede darse o quitarse el perfil de profesor. |
| RN2 | Como quien actúa no puede quitarse el perfil ni desactivarse, siempre queda al menos un administrador con acceso. |
| RN3 | El administrador inicial no tiene ninguna protección especial: una vez instalada la plataforma es un administrador como los demás. |
| RN4 | El perfil de administrador es independiente del de profesor y de ser alumno: darlo o quitarlo no cambia los otros ([ADR-N-0007](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)). |
| RN5 | Solo un administrador da y quita el perfil de administrador. |
| RN6 | Se puede dar el perfil a una cuenta inactiva o pendiente de confirmar el correo: no podrá entrar hasta que se reactive o confirme el correo. |

## Criterios de aceptación

### CA1: Dar el perfil

- **Dado** una cuenta sin el perfil de administrador
- **Cuando** le doy el perfil de administrador
- **Entonces** el listado la muestra como administradora

### CA2: El perfil se aplica en el siguiente acceso

- **Dado** que a mi cuenta se le acaba de dar el perfil de administrador y tengo la sesión abierta
- **Cuando** vuelvo a iniciar sesión
- **Entonces** tengo las opciones de administrador y conservo mi perfil de profesor y mis clases como alumno, si los tenía

### CA3: Quitar el perfil a otro administrador

- **Dado** otra cuenta con el perfil de administrador que tiene la sesión abierta
- **Cuando** le quito el perfil
- **Entonces** el listado ya no la muestra como administradora, su sesión se cierra al momento y, al volver a entrar, ya no tiene las opciones de administrador

### CA4: Mi propio perfil

- **Dado** que soy administrador y estoy en el listado de usuarios
- **Cuando** busco las acciones de mi propia cuenta
- **Entonces** no puedo quitarme el perfil de administrador ni desactivar mi cuenta

### CA5: Desactivar a otro administrador

- **Dado** otra cuenta con el perfil de administrador
- **Cuando** la desactivo
- **Entonces** la cuenta queda inactiva, sus sesiones se cierran y no puede entrar hasta que la reactive un administrador

### CA6: Administrador inicial

- **Dado** que soy administrador y no soy el administrador inicial
- **Cuando** le quito el perfil de administrador al administrador inicial
- **Entonces** deja de ser administrador, como cualquier otra cuenta

### CA7: Gestionar a otro administrador

- **Dado** otra cuenta con el perfil de administrador
- **Cuando** busco sus acciones en el listado de usuarios
- **Entonces** puedo editar sus datos y su correo, restablecer o fijar su contraseña, exigir su cambio y quitarle el perfil de profesor, como en cualquier otra cuenta

### CA8: Filtrar por administradores

- **Dado** que hay cuentas con y sin el perfil de administrador
- **Cuando** filtro el listado por el perfil de administrador
- **Entonces** solo veo las cuentas que lo tienen

## Fuera de alcance

- Que un profesor dé o quite el perfil de administrador o gestione cuentas de administradores (E03).
- Dar el perfil de administrador al crear la cuenta: se da después, sobre la cuenta ya creada.
- Avisar a la persona de que se le ha dado o quitado el perfil.
- Distintos niveles de administrador.

## Decisiones relacionadas

- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)
- [ADR-N-0015: Varios administradores](../../adr-negocio.md#adr-n-0015-varios-administradores)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Cómo se da el perfil de administrador? | Responsable de producto | A una cuenta que ya existe, desde la gestión de usuarios; no al crearla (R1). |
| ¿Qué puede hacer un administrador con la cuenta de otro administrador? | Responsable de producto | Todo, como con cualquier cuenta (R7). |
| ¿El administrador inicial tiene alguna protección especial? | Responsable de producto | No: es un administrador como los demás (RN3). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación, al decidir que puede haber varios administradores (ADR-N-0015) | Enric Miralles (redacción asistida por IA) |
