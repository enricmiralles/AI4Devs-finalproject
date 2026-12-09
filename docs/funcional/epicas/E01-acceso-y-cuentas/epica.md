# E01 — Acceso y cuentas

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Alta |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-09 |

## Objetivo de negocio

Que solo entren en la plataforma las personas que el administrador o un profesor han dado de alta, con un acceso
sencillo para alumnos menores de edad que usan la cuenta de correo de su centro. Es la base de todas las demás épicas.

## Perfiles implicados

- Administrador
- Profesor
- Alumno

## Alcance

### Incluido

- Nadie se registra por su cuenta. Los perfiles que se asignan son administrador y profesor; ser alumno no es un
  perfil, es tener una clase asignada (E03).
- Iniciar y cerrar sesión con correo y contraseña, con bloqueo temporal del acceso con contraseña tras varios
  intentos fallidos (mientras dura, se puede entrar con Google).
- Cambio obligatorio de contraseña en el siguiente acceso con contraseña para las cuentas que tienen esa marca.
- Recuperar la contraseña olvidada por correo, desde la página de inicio de sesión.
- «Mi cuenta» mínima: solo cambiar la contraseña y vincular la cuenta de Google (no se puede desvincular).
- El administrador crea cuentas, con un correo de cualquier dominio, por invitación (contraseña temporal al azar enviada
  por correo, con la marca de cambio obligatorio) o con contraseña permanente (sin correo con la contraseña). Todas las
  cuentas tienen contraseña propia de la plataforma, también las de los dominios de Google del centro. Al crearla elige
  si es de un profesor; si el correo ya tiene cuenta, se le añade el perfil de profesor o, si no se ha elegido, se
  muestra una advertencia.
- El administrador quita el perfil de profesor, desactiva (las cuentas no se eliminan: desactivar es darlas de baja y
  quita su vinculación con Google), reactiva, desbloquea, edita (también el correo, salvo con Google vinculado),
  restablece o fija la contraseña, exige su cambio y reenvía el correo de confirmación. No puede hacer nada de esto
  sobre su propia cuenta: solo cambiar su contraseña desde «Mi cuenta» y darse o quitarse el perfil de profesor.
- Las acciones que cambian cómo se entra (desactivar, restablecer o fijar la contraseña, exigir su cambio, cambiar el
  correo y quitar el perfil de profesor) cierran al momento las sesiones abiertas de la cuenta; cambiar la contraseña
  cierra las demás sesiones. Recuperar, restablecer o fijar la contraseña y reactivar la cuenta levantan el bloqueo
  temporal. Los enlaces con código que quedan obsoletos dejan de ser válidos. Si una acción envía un correo y el
  correo no se puede enviar, la acción no se hace.
- Reglas comunes: el correo se compara sin espacios ni mayúsculas; la contraseña exige al menos 6 caracteres y nada más;
  el correo, el nombre y los apellidos son obligatorios y admiten 200 caracteres como máximo.
- Acceso con la cuenta de Google del centro, solo para quien ya tiene cuenta y con el mismo correo, con los dominios
  de correo habilitados como ajuste de la instalación. Entrar con Google no pide la contraseña ni su cambio
  obligatorio. El correo de invitación de una cuenta de un dominio de Google habilitado indica que puede entrar con
  Google. Una entrada rechazada (cuenta inactiva o dominio no habilitado) no vincula la cuenta, y un correo con «+»
  no puede entrar con Google.
- Una **cuenta de Google** es la que tiene vinculada una cuenta de Google o, si la instalación tiene dominios de Google
  habilitados, la que tiene un correo de uno de ellos. Cuando cambia, recupera o restablece su contraseña, se le
  indica que es la contraseña de acceso a la plataforma, no la de Google.
- Quien entra con Google sin tener cuenta solo ve el mensaje «No tienes cuenta en la plataforma. Si crees que deberías
  tenerla, habla con tu profesor.». No se crea ninguna cuenta, no se avisa a nadie y no se guarda ninguna solicitud.
- Confirmar el correo es un ajuste de la instalación: si está activado, las cuentas nuevas y las que cambian de correo
  no pueden entrar hasta confirmarlo: al intentarlo, llegan a una página de cuenta pendiente de activación desde la que
  pueden reenviar el correo cuando el anterior haya caducado. Si se activa cuando ya hay cuentas en uso, las que no lo
  habían confirmado quedan pendientes. La verificación de Google no cuenta como confirmación (la cuenta pendiente que
  entra con Google queda vinculada, pero sigue pendiente) y el administrador inicial se crea con el correo confirmado.
  El idioma de los correos también es un ajuste de la instalación.
- Deja preparadas para E03 la invitación y la desactivación de cuentas, que el profesor usará con sus alumnos.

### Fuera de alcance

- Que alguien se registre por su cuenta, sea alumno o profesor.
- Que el profesor invite, dé de baja, desactive o reactive alumnos: lo hará desde su clase (E03).
- Dar o quitar el perfil de administrador: solo existe el administrador inicial de la instalación.
- Desvincular la cuenta de Google.
- Avisar al profesor o al administrador de un intento de acceso sin cuenta, o pedir acceso desde la plataforma.
- Notificar a una persona cuando se le añade el perfil de profesor o una clase.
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
| [E01-HU05](E01-HU05-mi-cuenta.md) | Mi cuenta: cambiar la contraseña y vincular Google | Alta | Pendiente de validar |
| [E01-HU06](E01-HU06-crear-cuenta-por-invitacion.md) | Crear una cuenta por invitación | Alta | Pendiente de validar |
| [E01-HU07](E01-HU07-crear-cuenta-con-contrasena-permanente.md) | Crear una cuenta con contraseña permanente | Media | Pendiente de validar |
| [E01-HU08](E01-HU08-perfil-de-profesor-al-crear-cuenta.md) | Dar el perfil de profesor al crear una cuenta | Alta | Pendiente de validar |
| [E01-HU09](E01-HU09-quitar-perfil-de-profesor.md) | Quitar el perfil de profesor | Media | Pendiente de validar |
| [E01-HU11](E01-HU11-entrar-con-google.md) | Entrar con la cuenta de Google del centro | Alta | Pendiente de validar |
| [E01-HU12](E01-HU12-aviso-sin-cuenta-al-entrar-con-google.md) | Aviso de cuenta inexistente al entrar con Google | Alta | Pendiente de validar |
| [E01-HU13](E01-HU13-desactivar-reactivar-y-desbloquear-cuentas.md) | Desactivar, reactivar y desbloquear cuentas | Alta | Pendiente de validar |
| [E01-HU14](E01-HU14-consultar-y-editar-cuentas.md) | Consultar y editar las cuentas | Alta | Pendiente de validar |
| [E01-HU15](E01-HU15-restablecer-contrasena-o-exigir-cambio.md) | Restablecer o fijar la contraseña, o exigir su cambio | Media | Pendiente de validar |
| [E01-HU17](E01-HU17-cuenta-pendiente-de-confirmar-el-correo.md) | Cuenta pendiente de confirmar el correo | Media | Pendiente de validar |

E01-HU10 («Cuentas de los dominios de Google del centro») se eliminó al decidir que todas las cuentas tienen contraseña
([ADR-N-0009](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella)): su único punto vigente, el mensaje del correo de invitación,
pasó a E01-HU06. Su identificador no se reutiliza.

E01-HU16 («Eliminar una cuenta») se eliminó al decidir que las cuentas no se eliminan: se desactivan y pierden su
vinculación con Google (E01-HU13). Su identificador no se reutiliza.

Parte de lo necesario ya existe en la plataforma (acceso, bloqueo temporal, cambio obligatorio, recuperación de la
contraseña, acceso con Google y gestión de usuarios): sus historias sirven para validarlo. Lo nuevo es el perfil de
profesor, el mensaje para los dominios de Google, la cuenta inactiva separada del bloqueo temporal, el mensaje a quien
entra con Google sin cuenta, quitar la opción de registrarse y reducir «Mi cuenta».

## Decisiones relacionadas

- [ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella](../../adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella) (sustituye a [ADR-N-0006](../../adr-negocio.md#adr-n-0006-alta-de-cuentas-por-invitación-o-con-contraseña-permanente))
- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0011: Cuenta mínima sin desvincular Google y gestión de cuentas por el administrador y el profesor](../../adr-negocio.md#adr-n-0011-cuenta-mínima-sin-desvincular-google-y-gestión-de-cuentas-por-el-administrador-y-el-profesor) (sustituye a [ADR-N-0010](../../adr-negocio.md#adr-n-0010-cuenta-mínima-bloqueo-temporal-de-la-contraseña-y-desactivación-de-cuentas))

## Dudas abiertas

Las dudas pendientes están en cada historia, en su apartado «Dudas abiertas».
