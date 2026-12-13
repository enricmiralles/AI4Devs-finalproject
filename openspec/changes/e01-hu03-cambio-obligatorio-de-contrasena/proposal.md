# Proposal

> Historia de origen: [E01-HU03 — Cambio obligatorio de contraseña](../../../docs/funcional/epicas/E01-acceso-y-cuentas/E01-HU03-cambio-obligatorio-de-contrasena.md).
> La historia está `Validada` (2026-12-13). Parte de lo ya implementado en E01-HU01 (orden de los mensajes de acceso, en el
> que el cambio obligatorio va después de inactiva, correo sin confirmar y bloqueo).

## Why

La plataforma ya pide una contraseña nueva a las cuentas con la marca de cambio obligatorio, pero lo hace con una regla
que la historia excluye (rechaza una contraseña nueva igual a la actual, R3), deja cambiar la contraseña de una cuenta que
ya no puede entrar, y el comportamiento que pide la historia no está fijado con tests (R2, R4, R5, R8). E01-HU03 es la base de
las altas por invitación (E01-HU06) y del restablecimiento por el administrador (E01-HU15).

## What Changes

- La contraseña nueva solo exige al menos 6 caracteres y escribirla dos veces igual: deja de rechazarse que coincida con la
  actual (R3; la historia deja fuera de alcance «que sea distinta de la anterior o de la temporal»).
- Una cuenta que ya no puede entrar (por ejemplo, desactivada después de que se le pidiera el cambio) no cambia la
  contraseña ni conserva la página de cambio: corrección técnica, coherente con E01-HU01 (R5 de HU01).
- Se fijan con tests los comportamientos que la base ya cumple: se pide el cambio al entrar con contraseña y la marca (R1,
  CA1), no se puede usar la plataforma hasta cambiarla y se vuelve a pedir al volver a entrar (R2, CA2), mensajes de
  contraseña corta o que no coincide sin quitar la marca (R3, CA3), al cambiarla se quita la marca y se entra (R4, CA4), sin
  la marca no se pide nada (R5, CA5) y las demás sesiones se cierran (R8, CA8).
- CA2 se precisó en la historia (2026-12-13): no se abre sesión hasta cambiar la contraseña, así que otra pantalla pide
  iniciar sesión y, al volver a entrar, se vuelve a la de cambio. Es lo que ya hace la base.
- Una interpretación acordada con el usuario (ver `design.md`):
  - **CA8:** «al momento» es como mucho la revalidación de 1 minuto de la sesión abierta en otro dispositivo; las
    renovaciones de token caen al instante.
- Sin cambios en la API (`/api/*`).

## Capabilities

### New Capabilities
- `cambio-obligatorio-de-contrasena`: qué pasa al entrar con contraseña con una cuenta que tiene la marca de cambio
  obligatorio, qué se exige a la contraseña nueva y qué ocurre al cambiarla.

### Modified Capabilities
<!-- Ninguna: acceso-con-contrasena no cambia sus requisitos; el cambio obligatorio ya figura como paso posterior al orden
     de los mensajes de rechazo. -->

## Impact

- **Aplicación** (`IrregularVerbs.Application/Usuario/Auth/ManagePassword`): `CambiarPasswordObligatorioCommand` y
  `ValidarTokenCambioPasswordQuery` (sin la regla de contraseña distinta y sin cambio para cuentas que no pueden entrar).
- **Host** (`IrregularVerbsWeb`): `CambioPasswordObligatorio.razor` (sin el mensaje de contraseña igual).
- **Idioma**: se retira la clave `CambioPasswordIgualALaActual` (es, ca y `Designer.cs`), que queda sin uso.
- **Tests**: unit de Application e integración.
- **Docs**: `docs/dev-standards/autenticacion.md` (flujo del cambio obligatorio), con confirmación del usuario.

### Fuera de alcance

Los de la historia: cambiar la contraseña de forma voluntaria (E01-HU05), caducidad periódica y otras exigencias sobre la
contraseña; entrar con Google con la marca (E10-HU01) y el aviso en cuentas de Google (E10-HU04). Además: **poner** la
marca (alta por invitación E01-HU06, restablecimiento y orden del administrador E01-HU15) y quitarla desde «Mi cuenta»
(RN2, E01-HU05); aquí solo se respeta la marca que ya exista.
