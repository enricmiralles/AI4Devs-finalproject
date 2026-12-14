# E01-HU18 — Dar y quitar el perfil de administrador

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Implementada |
| Prioridad | Media |
| Perfil | Administrador |
| Validada por | Enric Miralles (2026-12-14) |

## Historia

**Como** administrador, **quiero** dar el perfil de administrador a otra cuenta y quitárselo a otro administrador
**para** que más de una persona pueda mantener la plataforma sin depender de una sola.

## Descripción

Puede haber varios administradores
([ADR-N-0015](../../adr-negocio.md#adr-n-0015-varios-administradores)). El administrador inicial se crea al instalar la
plataforma y, a partir de ahí, cualquier administrador puede dar el perfil al crear una cuenta (E01-HU08) o a otra
cuenta que ya exista, sea de un profesor, de un alumno o de ninguno de los dos, y quitárselo a otro administrador. Los
perfiles de una cuenta que ya existe se cambian desde la edición de la cuenta en el listado de usuarios (E01-HU09). El
perfil de administrador es independiente del de profesor y de tener cursos como alumno.

Un administrador gestiona las cuentas de los demás administradores como cualquier otra, pero no puede quitarse a sí mismo
el perfil ni desactivar su propia cuenta: así, quien actúa siempre sigue siendo administrador.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Desde la edición de la cuenta en el listado de usuarios (E01-HU09 R1), el administrador puede dar el perfil de administrador a cualquier cuenta que ya exista y no lo tenga. Si la persona no tiene cuenta, se le puede dar al crearla (E01-HU08). |
| R2 | Desde esa misma edición, el administrador puede quitar el perfil de administrador a cualquier otra cuenta que lo tenga, también a la del administrador inicial. |
| R3 | El listado de usuarios muestra qué cuentas tienen el perfil de administrador y se puede filtrar por él (E01-HU14, R1 y R2). |
| R4 | Dar el perfil a una cuenta que ya existe cierra las sesiones que tuviera abiertas como mucho en el minuto siguiente, como cualquier cambio de perfiles (E01-HU09 R3): al volver a iniciar sesión, la persona tiene las opciones de administrador. |
| R5 | Quitar el perfil cierra las sesiones que la cuenta tuviera abiertas como mucho en el minuto siguiente. La cuenta se conserva con sus datos, su contraseña, su perfil de profesor, si lo tiene, y sus cursos como alumno. |
| R6 | No se avisa a la persona de que se le ha dado o quitado el perfil. |
| R7 | Un administrador puede aplicar a la cuenta de otro administrador todas las acciones de gestión, como a cualquier otra cuenta: quitarle el perfil de profesor (E01-HU09), desactivarla, reactivarla y desbloquearla (E01-HU13), editar sus datos y su correo y reenviar la confirmación (E01-HU14), y restablecer o fijar su contraseña o exigir su cambio (E01-HU15). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Un administrador no puede quitarse a sí mismo el perfil de administrador ni desactivar su propia cuenta. El resto de acciones sobre su propia cuenta siguen como en E01-HU14 RN6: solo cambia su contraseña desde «Mi cuenta» y, desde la edición de su cuenta, corrige su nombre y apellidos y puede darse o quitarse el perfil de profesor. |
| RN2 | Como quien actúa no puede quitarse el perfil ni desactivarse, siempre queda al menos un administrador con acceso. |
| RN7 | Al quitar el perfil de administrador a una cuenta tiene que quedar al menos otra cuenta administradora activa (no desactivada); si no, se rechaza y la cuenta conserva el perfil. Lo comprueba la plataforma con los datos del momento, no con la sesión de quien actúa, que puede tener el perfil ya retirado. Lo mismo al desactivar una cuenta administradora (E01-HU13 RN5). |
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

- **Dado** que tengo la sesión abierta sin el perfil de administrador
- **Cuando** un administrador me da el perfil de administrador
- **Entonces** mi sesión se cierra como mucho en el minuto siguiente y, al volver a entrar, tengo las opciones de administrador y conservo mi perfil de profesor y mis cursos como alumno, si los tenía

### CA3: Quitar el perfil a otro administrador

- **Dado** otra cuenta con el perfil de administrador que tiene la sesión abierta
- **Cuando** le quito el perfil
- **Entonces** el listado ya no la muestra como administradora, su sesión se cierra como mucho en el minuto siguiente y, al volver a entrar, ya no tiene las opciones de administrador

### CA4: Mi propio perfil

- **Dado** que soy administrador y estoy en el listado de usuarios
- **Cuando** busco las acciones de mi propia cuenta o abro mi edición y miro mis perfiles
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

### CA9: Quitar el perfil al último administrador activo

- **Dado** que la única otra cuenta administradora está inactiva, o que no hay ninguna otra
- **Cuando** le quito el perfil de administrador a una cuenta
- **Entonces** veo un mensaje que explica que tiene que quedar al menos un administrador activo y la cuenta conserva el perfil

### CA10: Administrador al que ya le han quitado el perfil

- **Dado** dos cuentas administradoras A y B, y que A le ha quitado el perfil a B mientras B tenía la sesión abierta
- **Cuando** B, sin haber vuelto a entrar, intenta quitarle el perfil a A
- **Entonces** se rechaza, A conserva el perfil y la plataforma sigue teniendo un administrador activo

## Fuera de alcance

- Que un profesor dé o quite el perfil de administrador o gestione cuentas de administradores (E03).
- Avisar a la persona de que se le ha dado o quitado el perfil.
- Distintos niveles de administrador.

## Decisiones relacionadas

- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0015: Varios administradores](../../adr-negocio.md#adr-n-0015-varios-administradores)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Cómo se da el perfil de administrador? | Responsable de producto | Al crear la cuenta (E01-HU08) o, a una cuenta que ya existe, desde la edición de la cuenta en el listado (R1). *Respuesta cambiada el 2026-12-13: antes no se daba al crearla.* |
| ¿Qué puede hacer un administrador con la cuenta de otro administrador? | Responsable de producto | Todo, como con cualquier cuenta (R7). |
| ¿El administrador inicial tiene alguna protección especial? | Responsable de producto | No: es un administrador como los demás (RN3). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación, al decidir que puede haber varios administradores (ADR-N-0015) | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | El perfil se puede dar al crear la cuenta (E01-HU08) y, a una cuenta existente, desde la ventana de perfiles del listado (R1, R2, CA4); darlo y quitarlo cierran las sesiones como mucho en el minuto siguiente (R4, R5, CA2, CA3) | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | Validada | Enric Miralles |
| 2026-12-14 | Pasa a Implementada | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | Nueva validación, tras la revisión del PR: al quitar el perfil de administrador tiene que quedar al menos otra cuenta administradora activa, comprobado con los datos del momento (RN7, CA9, CA10) | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | La misma comprobación de RN7 se aplica al desactivar una cuenta administradora (E01-HU13 RN5, CA12) | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | Ajuste de redacción: los perfiles se cambian desde la edición de la cuenta, no desde una ventana propia (descripción, R1, R2, CA4, dudas); el comportamiento no cambia | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | Vuelve a Validada tras la nueva validación de la edición unificada de la cuenta (datos y perfiles en una sola acción, edición de la cuenta propia) | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | Pasa a Implementada | Enric Miralles (redacción asistida por IA) |
