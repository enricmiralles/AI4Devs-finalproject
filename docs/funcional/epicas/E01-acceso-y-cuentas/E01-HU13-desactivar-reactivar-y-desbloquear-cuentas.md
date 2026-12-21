# E01-HU13 — Desactivar, reactivar y desbloquear cuentas

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Implementada |
| Prioridad | Alta |
| Perfil | Administrador |
| Validada por | Enric Miralles (2026-12-13) |

## Historia

**Como** administrador, **quiero** desactivar y reactivar cuentas y desbloquear las que están bloqueadas
temporalmente **para** controlar quién puede entrar en la plataforma.

## Descripción

Hay dos situaciones que impiden entrar:
el bloqueo temporal por intentos fallidos (E01-HU02), que solo impide entrar con contraseña y se levanta solo, y la cuenta inactiva, que no puede entrar
hasta que se reactiva. La plataforma ya permite bloquear y desbloquear cuentas; esta historia separa las dos
situaciones. El profesor podrá desactivar y reactivar a sus alumnos desde su curso (E03). Las cuentas no se eliminan:
desactivar es la forma de dar de baja a alguien, y conserva sus datos.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El administrador puede desactivar una cuenta. Desde ese momento no se puede entrar con ella. Con la contraseña correcta se ve el mensaje de cuenta inactiva; con una incorrecta, el de acceso no válido, sin referencia al estado de la cuenta (E01-HU01 RN6). |
| R2 | Si la persona tenía la sesión abierta, se cierra como mucho en el minuto siguiente. |
| R3 | El administrador puede reactivar una cuenta inactiva. La persona vuelve a entrar con su contraseña y conserva sus datos, sus cursos y sus resultados. Reactivar levanta también el bloqueo temporal que hubiera. |
| R4 | El administrador puede desbloquear una cuenta bloqueada temporalmente, sin esperar a que pase el tiempo. *El profesor también puede, para los alumnos de sus cursos activos ([E13-HU07](../E13-gestion-de-cursos/E13-HU07-desactivar-reactivar-y-desbloquear-a-un-alumno.md)).* |
| R5 | El listado de usuarios indica si cada cuenta está activa, inactiva, bloqueada temporalmente o pendiente de confirmar el correo, y se puede filtrar por esa situación. Por defecto muestra todas las cuentas. |
| R6 | Desactivar una cuenta no borra ningún dato. |
| R7 | Si una cuenta inactiva está además bloqueada temporalmente o pendiente de confirmar el correo, el listado la muestra como inactiva. |
| R8 | *Movido a [E10-HU04](../E10-acceso-con-google/E10-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md) (R3): desactivar una cuenta elimina su vinculación con Google.* |
| R9 | Las cuentas no se pueden eliminar: la gestión de usuarios no ofrece esa opción. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | El administrador no puede desactivar su propia cuenta (E01-HU14 RN6), pero sí la de otro administrador (E01-HU18, [ADR-N-0015](../../adr-negocio.md#adr-n-0015-varios-administradores)). |
| RN2 | El bloqueo temporal y la cuenta inactiva son situaciones distintas: reactivar no es lo mismo que desbloquear. |
| RN3 | No se avisa a la persona. |
| RN4 | Reactiva una cuenta el administrador o, para sus alumnos, el profesor actual de su curso (E03), aunque la desactivación la hubiera hecho el administrador. |
| RN5 | Al desactivar una cuenta administradora tiene que quedar al menos otra cuenta administradora activa; si no, se rechaza y la cuenta sigue activa (E01-HU18 RN7). Lo comprueba la plataforma con los datos del momento, no con la sesión de quien actúa, que puede estar desactivada ya. |

## Criterios de aceptación

### CA1: Desactivar una cuenta

- **Dado** una cuenta activa
- **Cuando** la desactivo
- **Entonces** el listado la muestra como inactiva y la persona no puede entrar con ninguna contraseña; con la correcta ve el mensaje de cuenta inactiva y con una incorrecta, el de acceso no válido

### CA2: Sesión abierta

- **Dado** que la persona tiene la sesión abierta
- **Cuando** desactivo su cuenta
- **Entonces** su sesión se cierra como mucho en el minuto siguiente y ya no puede volver a entrar

### CA3: Reactivar una cuenta

- **Dado** una cuenta inactiva
- **Cuando** la reactivo
- **Entonces** la persona puede volver a entrar con su contraseña y conserva sus datos y sus resultados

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

### CA9: Reactivar levanta el bloqueo temporal

- **Dado** una cuenta inactiva que además está bloqueada temporalmente
- **Cuando** la reactivo
- **Entonces** la persona puede entrar enseguida con su contraseña correcta

### CA10: Desactivar elimina la vinculación con Google

*Movido a [E10-HU04](../E10-acceso-con-google/E10-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md) (CA9).*

### CA11: No se pueden eliminar cuentas

- **Dado** que estoy en la gestión de usuarios
- **Cuando** busco la opción de eliminar una cuenta
- **Entonces** no existe; solo puedo desactivarla

### CA12: Desactivar al último administrador activo

- **Dado** dos cuentas administradoras A y B, y que A ha desactivado a B mientras B tenía la sesión abierta
- **Cuando** B, sin haber vuelto a entrar, intenta desactivar a A
- **Entonces** se rechaza, A sigue activa y la plataforma sigue teniendo un administrador activo

## Fuera de alcance

- Que el profesor desactive, reactive y desbloquee a sus alumnos (E13-HU07).
- Eliminar cuentas: no se permite (R9).

## Decisiones relacionadas

- [ADR-N-0013: El acceso con Google pasa a una épica propia, la última en implementarse](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)
- [ADR-N-0015: Varios administradores](../../adr-negocio.md#adr-n-0015-varios-administradores)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué filtro muestra el listado por defecto (hoy, las cuentas activas)? | Responsable de producto | Todas las cuentas (R5). |
| ¿Se pueden eliminar cuentas? ¿Qué pasa con las de quien ya no usa la plataforma? | Responsable de producto | No se eliminan: se desactivan (R9). Que desactivar elimine la vinculación con Google se ha movido a E10-HU04 (R3). |
| ¿Reactivar una cuenta con el bloqueo temporal vigente lo conserva? | Responsable de producto | No: reactivar lo levanta (R3). |
| ¿Quién puede reactivar una cuenta que desactivó el administrador? | Responsable de producto | El administrador y el profesor actual del curso del alumno (RN4). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Duda resuelta: el listado muestra por defecto todas las cuentas | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Nueva situación «pendiente de confirmar el correo» y prioridad de «inactiva» | Enric Miralles (redacción asistida por IA) |
| 2026-12-09 | Revisión de casos límite: la sesión se cierra al momento (R2); reactivar levanta el bloqueo (R3, CA9); desactivar elimina la vinculación con Google (R8, CA10); las cuentas no se eliminan (R9, CA11, sustituye a E01-HU16); quién reactiva (RN4); el administrador no gestiona su propia cuenta (RN1) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Solo cuentas locales: lo relativo a Google se mueve a E09-HU04 (R1, R3, R8, CA1, CA3, CA10; ADR-N-0013) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Enlace a la decisión vigente (ADR-N-0012 sustituye a ADR-N-0011) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Varios administradores: se puede desactivar la cuenta de otro administrador (RN1; ADR-N-0015) | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Nota en R4: el profesor también desbloquea a los alumnos de sus cursos activos (E03-HU07, ADR-N-0017) | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | El mensaje de cuenta inactiva solo se muestra con la contraseña correcta (R1, CA1; E01-HU01 RN6, ADR-N-0024) | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | El cierre de la sesión abierta pasa de «al momento» a «como mucho en el minuto siguiente» (R2, CA2), como en E01-HU03, E01-HU04 y E01-HU18 | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | Validada | Enric Miralles |
| 2026-12-14 | Pasa a Implementada | Enric Miralles (redacción asistida por IA) |
| 2026-12-14 | Nueva validación, tras la revisión del PR: al desactivar una cuenta administradora tiene que quedar otra administradora activa, comprobado con los datos del momento (RN5, CA12) | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E13 (E13-HU07) por [ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
