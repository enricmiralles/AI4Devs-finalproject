# E01 — Acceso y cuentas

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Alta |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-10 |

## Objetivo de negocio

Que solo entren en la plataforma las personas que el administrador o un profesor han dado de alta, con un acceso
sencillo para alumnos menores de edad que usan la cuenta de correo de su centro. Es la base de todas las demás épicas.

Solo contempla **cuentas locales**: se entra con el correo y la contraseña de la plataforma, con los perfiles que ya
hay (administrador y profesor). El acceso con la cuenta de Google del centro se ha movido a
[E09 — Acceso con Google](../E09-acceso-con-google/epica.md), la última épica en implementarse ([ADR-N-0013](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)).
Hasta entonces, el acceso con Google no se activa en ninguna instalación.

## Perfiles implicados

- Administrador
- Profesor
- Alumno

## Alcance

### Incluido

- Nadie se registra por su cuenta. Los perfiles que se asignan son administrador y profesor; ser alumno no es un
  perfil, es tener una clase asignada (E03).
- Puede haber varios administradores: un administrador da el perfil de administrador a cualquier cuenta que ya exista
  (sea o no de un profesor o de un alumno) y se lo quita a otro administrador, también al inicial. No puede quitárselo
  a sí mismo ni desactivar su propia cuenta ([ADR-N-0015](../../adr-negocio.md#adr-n-0015-varios-administradores)).
- Iniciar y cerrar sesión con correo y contraseña, con bloqueo temporal del acceso con contraseña tras varios
  intentos fallidos.
- Cambio obligatorio de contraseña en el siguiente acceso con contraseña para las cuentas que tienen esa marca.
- Recuperar la contraseña olvidada por correo, desde la página de inicio de sesión.
- «Mi cuenta» mínima: solo cambiar la contraseña.
- El administrador crea cuentas, con un correo de cualquier dominio, por invitación (contraseña temporal al azar enviada
  por correo, con la marca de cambio obligatorio) o con contraseña permanente (sin correo con la contraseña). Todas las
  cuentas son locales: tienen contraseña propia de la plataforma. Al crearla elige si es de un profesor; si el correo ya tiene cuenta, se le añade el perfil de profesor o, si no se ha elegido, se
  muestra una advertencia.
- El administrador quita el perfil de profesor, desactiva (las cuentas no se eliminan: desactivar es darlas de baja),
  reactiva, desbloquea, edita (también el correo), restablece o fija la contraseña, exige su cambio y reenvía el correo de confirmación. Puede hacerlo también con las cuentas de
  otros administradores. No puede hacer nada de esto sobre su propia cuenta: solo cambiar su contraseña desde «Mi
  cuenta» y darse o quitarse el perfil de profesor.
- Las acciones que cambian cómo se entra (desactivar, restablecer o fijar la contraseña, exigir su cambio, cambiar el
  correo y quitar el perfil de profesor o de administrador) cierran al momento las sesiones abiertas de la cuenta; cambiar la contraseña
  cierra las demás sesiones. Recuperar, restablecer o fijar la contraseña y reactivar la cuenta levantan el bloqueo
  temporal. Los enlaces con código que quedan obsoletos dejan de ser válidos. Si una acción envía un correo y el
  correo no se puede enviar, la acción no se hace.
- Reglas comunes: el correo se compara sin espacios ni mayúsculas; la contraseña exige al menos 6 caracteres y nada más;
  el correo, el nombre y los apellidos son obligatorios y admiten 200 caracteres como máximo.
- Confirmar el correo es un ajuste de la instalación: si está activado, las cuentas nuevas y las que cambian de correo
  no pueden entrar hasta confirmarlo: al intentarlo, llegan a una página de cuenta pendiente de activación desde la que
  pueden reenviar el correo cuando el anterior haya caducado. Si se activa cuando ya hay cuentas en uso, las que no lo
  habían confirmado quedan pendientes. El administrador inicial se crea con el correo confirmado.
  El idioma de los correos también es un ajuste de la instalación.
- Deja preparadas para E03 la invitación y la desactivación de cuentas, que el profesor usará con sus alumnos.

### Fuera de alcance

- Que alguien se registre por su cuenta, sea alumno o profesor.
- Que el profesor invite, dé de baja, desactive, reactive o desbloquee alumnos: lo hará desde su clase (E03).
- Dar el perfil de administrador al crear la cuenta (se da después, sobre la cuenta ya creada) y distintos niveles de
  administrador.
- Todo lo relativo al acceso con la cuenta de Google del centro: entrar con Google, el aviso a quien entra con Google
  sin cuenta, vincular la cuenta de Google desde «Mi cuenta» y las reglas de las cuentas de Google. Se ha movido a
  E09, la última épica en implementarse ([ADR-N-0013](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)).
- Avisar al profesor o al administrador de un intento de acceso sin cuenta, o pedir acceso desde la plataforma.
- Notificar a una persona cuando se le añade o se le quita el perfil de profesor o de administrador, o una clase.
- Que cada persona edite sus datos, cambie su correo, use la verificación en dos pasos o elimine su cuenta.
- Eliminar cuentas: nadie puede hacerlo, se desactivan (E01-HU13).
- Importar alumnos desde el centro o unirse a una clase con un código.

## Historias de usuario

| Historia | Título | Prioridad | Estado |
|---|---|---|---|
| [E01-HU01](E01-HU01-iniciar-y-cerrar-sesion.md) | Iniciar y cerrar sesión con correo y contraseña | Alta | Pendiente de validar |
| [E01-HU02](E01-HU02-bloqueo-temporal-por-intentos-fallidos.md) | Bloqueo temporal por intentos fallidos | Alta | Pendiente de validar |
| [E01-HU03](E01-HU03-cambio-obligatorio-de-contrasena.md) | Cambio obligatorio de contraseña | Alta | Pendiente de validar |
| [E01-HU04](E01-HU04-recuperar-contrasena-olvidada.md) | Recuperar la contraseña olvidada | Alta | Pendiente de validar |
| [E01-HU05](E01-HU05-mi-cuenta.md) | Mi cuenta: cambiar la contraseña | Alta | Pendiente de validar |
| [E01-HU06](E01-HU06-crear-cuenta-por-invitacion.md) | Crear una cuenta por invitación | Alta | Pendiente de validar |
| [E01-HU07](E01-HU07-crear-cuenta-con-contrasena-permanente.md) | Crear una cuenta con contraseña permanente | Media | Pendiente de validar |
| [E01-HU08](E01-HU08-perfil-de-profesor-al-crear-cuenta.md) | Dar el perfil de profesor al crear una cuenta | Alta | Pendiente de validar |
| [E01-HU09](E01-HU09-quitar-perfil-de-profesor.md) | Quitar el perfil de profesor | Media | Pendiente de validar |
| [E01-HU13](E01-HU13-desactivar-reactivar-y-desbloquear-cuentas.md) | Desactivar, reactivar y desbloquear cuentas | Alta | Pendiente de validar |
| [E01-HU14](E01-HU14-consultar-y-editar-cuentas.md) | Consultar y editar las cuentas | Alta | Pendiente de validar |
| [E01-HU15](E01-HU15-restablecer-contrasena-o-exigir-cambio.md) | Restablecer o fijar la contraseña, o exigir su cambio | Media | Pendiente de validar |
| [E01-HU17](E01-HU17-cuenta-pendiente-de-confirmar-el-correo.md) | Cuenta pendiente de confirmar el correo | Media | Pendiente de validar |
| [E01-HU18](E01-HU18-dar-y-quitar-perfil-de-administrador.md) | Dar y quitar el perfil de administrador | Media | Pendiente de validar |

E01-HU10 («Cuentas de los dominios de Google del centro») se eliminó al decidir que todas las cuentas tienen contraseña
([ADR-N-0009](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)): su único punto vigente, el mensaje del correo de invitación,
pasó a E01-HU06. Su identificador no se reutiliza.

E01-HU16 («Eliminar una cuenta») se eliminó al decidir que las cuentas no se eliminan: se desactivan y pierden su
vinculación con Google (E01-HU13). Su identificador no se reutiliza.

E01-HU11 («Entrar con la cuenta de Google del centro») y E01-HU12 («Aviso de cuenta inexistente al entrar con Google»)
se movieron a E09 al sacar de esta épica el acceso con Google ([ADR-N-0013](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)): ahora son
[E09-HU01](../E09-acceso-con-google/E09-HU01-entrar-con-google.md) y
[E09-HU02](../E09-acceso-con-google/E09-HU02-aviso-sin-cuenta-al-entrar-con-google.md). Lo relativo a Google de las
demás historias pasó a [E09-HU03](../E09-acceso-con-google/E09-HU03-vincular-cuenta-de-google.md) (vincular la
cuenta de Google, de E01-HU05) y a [E09-HU04](../E09-acceso-con-google/E09-HU04-cuentas-de-google-en-la-gestion-de-cuentas.md)
(las cuentas de Google en la gestión de cuentas). En cada historia, los requerimientos, las reglas y los criterios
movidos conservan su identificador con una nota que indica adónde han ido. Los identificadores E01-HU11 y E01-HU12 no
se reutilizan.

Parte de lo necesario ya existe en la plataforma (acceso, bloqueo temporal, cambio obligatorio, recuperación de la
contraseña y gestión de usuarios): sus historias sirven para validarlo. Lo nuevo es el perfil de
profesor, la cuenta inactiva separada del bloqueo temporal, quitar la opción de registrarse y reducir «Mi cuenta».

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella) (sustituye a [ADR-N-0006](../../adr-negocio.md#adr-n-0006-alta-de-cuentas-por-invitación-o-con-contraseña-permanente))
- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas) (sustituye a [ADR-N-0011](../../adr-negocio.md#adr-n-0011-cuenta-mínima-sin-desvincular-google-y-gestión-de-cuentas-por-el-administrador-y-el-profesor))
- [ADR-N-0013: El acceso con Google pasa a una épica propia, la última en implementarse](../../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)
- [ADR-N-0015: Varios administradores](../../adr-negocio.md#adr-n-0015-varios-administradores)

## Dudas abiertas

Las dudas pendientes están en cada historia, en su apartado «Dudas abiertas».
