# E10 — Acceso con Google

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Baja |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-10 |

## Objetivo de negocio

Que quien ya tiene cuenta en la plataforma pueda entrar con la cuenta de Google de su centro, sin tener que recordar
otra contraseña. Es la última épica en implementarse ([ADR-N-0013](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)):
hasta entonces solo hay cuentas locales (E01) y el acceso con Google no se activa en ninguna instalación. Amplía E01 sin
cambiar sus reglas: todas las cuentas siguen teniendo su contraseña de la plataforma.

## Perfiles implicados

- Administrador
- Profesor
- Alumno

## Alcance

### Incluido

- Acceso con la cuenta de Google del centro, solo para quien ya tiene cuenta y con el mismo correo, con los dominios
  de correo habilitados como ajuste de la instalación. Entrar con Google no pide la contraseña ni su cambio
  obligatorio, y el bloqueo temporal de la contraseña no lo impide. Una entrada rechazada (cuenta inactiva o dominio no
  habilitado) no vincula la cuenta, y un correo con «+» no puede entrar con Google.
- Si la instalación exige confirmar el correo, la verificación de Google no cuenta como confirmación: la cuenta
  pendiente que entra con Google queda vinculada, pero sigue pendiente.
- Quien entra con Google sin tener cuenta solo ve el mensaje «No tienes cuenta en la plataforma. Si crees que deberías
  tenerla, habla con tu profesor.». No se crea ninguna cuenta, no se avisa a nadie y no se guarda ninguna solicitud.
- En «Mi cuenta», vincular la cuenta de Google (no se puede desvincular).
- Una **cuenta de Google** es la que tiene vinculada una cuenta de Google o, si la instalación tiene dominios de Google
  habilitados, la que tiene un correo de uno de ellos. Cuando cambia, recupera o restablece su contraseña, se le
  indica que es la contraseña de acceso a la plataforma, no la de Google. El correo de invitación de una cuenta de un
  dominio de Google habilitado indica que puede entrar con Google.
- Desactivar una cuenta quita su vinculación con Google, y el correo de una cuenta con Google vinculado no se puede
  cambiar.

### Fuera de alcance

- Desvincular la cuenta de Google.
- Otros proveedores de acceso.
- Crear cuentas al entrar con Google, avisar a alguien del intento o guardar solicitudes de acceso.

## Historias de usuario

| Historia | Título | Prioridad | Estado |
|---|---|---|---|
| [E10-HU01](E10-HU01-entrar-con-google.md) | Entrar con la cuenta de Google del centro | Alta | Pendiente de revisar |
| [E10-HU02](E10-HU02-aviso-sin-cuenta-al-entrar-con-google.md) | Aviso de cuenta inexistente al entrar con Google | Alta | Pendiente de revisar |
| [E10-HU03](E10-HU03-vincular-cuenta-de-google.md) | Vincular la cuenta de Google desde «Mi cuenta» | Alta | Pendiente de revisar |
| [E10-HU04](E10-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md) | Las cuentas de Google en la gestión de cuentas y contraseñas | Alta | Pendiente de revisar |

Todas las historias vienen de E01 ([ADR-N-0013](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)):
E10-HU01 y E10-HU02 eran E01-HU11 y E01-HU12; E10-HU03 se separó de E01-HU05, y E10-HU04 reúne lo relativo a Google de
E01-HU03, E01-HU04, E01-HU05, E01-HU06, E01-HU07, E01-HU13, E01-HU14 y E01-HU15. Cada requerimiento, regla o criterio
indica de dónde procede. Están pendientes de revisar: antes de volver a validarlas hay que comprobar que siguen siendo
coherentes con E01 tal como se haya implementado.

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)
- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)
- [ADR-N-0013: El acceso con Google pasa a una épica propia, la última en implementarse](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)

## Dudas abiertas

- Revisar las cuatro historias (estado «Pendiente de revisar») antes de validarlas de nuevo.
- Las dudas pendientes de cada historia están en su apartado «Dudas abiertas».
