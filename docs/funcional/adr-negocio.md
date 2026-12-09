# ADR — Decisiones funcionales y de negocio

Registro de decisiones de negocio en formato [MADR](https://adr.github.io/madr/). Todas las decisiones están en este
documento, cada una en su propia sección (`## ADR-N-nnnn: <título>`). Es de solo añadir: una decisión aceptada no se
modifica nunca; si se sustituye, se añade una nueva y en la original solo se cambia su **Estado** a
`Sustituida por ADR-N-nnnn`. Reglas completas en "Reglas de los ADR" de [documentacion.md](../documentacion.md).

## Índice

| ID | Título | Fecha | Estado |
|---|---|---|---|
| [ADR-N-0001](#adr-n-0001-traducción-válida-en-cualquier-idioma-de-la-plataforma) | Traducción válida en cualquier idioma de la plataforma | 2026-12-04 | Aceptada |
| [ADR-N-0002](#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura) | Puntuación parcial de los errores leves de escritura | 2026-12-04 | Aceptada |
| [ADR-N-0003](#adr-n-0003-alta-de-cuentas-sin-autorregistro) | Alta de cuentas sin autorregistro | 2026-12-04 | Sustituida por ADR-N-0006 |
| [ADR-N-0004](#adr-n-0004-selección-de-los-verbos-de-la-prueba) | Selección de los verbos de la prueba | 2026-12-04 | Aceptada |
| [ADR-N-0005](#adr-n-0005-corrección-por-pasos-con-la-ia-como-último-recurso) | Corrección por pasos con la IA como último recurso | 2026-12-04 | Aceptada |
| [ADR-N-0006](#adr-n-0006-alta-de-cuentas-por-invitación-o-con-contraseña-permanente) | Alta de cuentas por invitación o con contraseña permanente | 2026-12-09 | Sustituida por ADR-N-0009 |
| [ADR-N-0007](#adr-n-0007-el-alumno-no-es-un-perfil) | El alumno no es un perfil | 2026-12-09 | Aceptada |
| [ADR-N-0008](#adr-n-0008-cuenta-mínima-y-desactivación-de-cuentas) | Cuenta mínima y desactivación de cuentas | 2026-12-09 | Sustituida por ADR-N-0010 |
| [ADR-N-0009](#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella) | Contraseña propia en todas las cuentas y acceso con Google independiente de ella | 2026-12-09 | Aceptada |
| [ADR-N-0010](#adr-n-0010-cuenta-mínima-bloqueo-temporal-de-la-contraseña-y-desactivación-de-cuentas) | Cuenta mínima, bloqueo temporal de la contraseña y desactivación de cuentas | 2026-12-09 | Sustituida por ADR-N-0011 |
| [ADR-N-0011](#adr-n-0011-cuenta-mínima-sin-desvincular-google-y-gestión-de-cuentas-por-el-administrador-y-el-profesor) | Cuenta mínima sin desvincular Google y gestión de cuentas por el administrador y el profesor | 2026-12-09 | Aceptada |

## Decisiones

<!-- Cada decisión nueva se añade aquí, al final de las anteriores, copiando la plantilla del final del documento. -->

## ADR-N-0001: Traducción válida en cualquier idioma de la plataforma

- **Estado:** Aceptada
- **Fecha:** 2026-12-04
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

Los alumnos responden la traducción de cada verbo y la plataforma está en castellano y catalán. En un entorno
bilingüe, hay que decidir en qué idioma se acepta esa traducción.

### Opciones consideradas

1. Aceptar la traducción en cualquiera de los dos idiomas, sin distinguirlos.
2. Aceptarla solo en un idioma (castellano, catalán o ambos), elegido por el alumno, el grupo o el profesor.

### Resultado de la decisión

Opción elegida: «aceptar la traducción en cualquiera de los dos idiomas», porque lo que se quiere comprobar es el
inglés y que el alumno conoce el significado, sin favorecer ni perjudicar a quien prefiere un idioma u otro.

#### Consecuencias

- Neutral, porque en el MVP las traducciones del catálogo no indican a qué idioma pertenecen: se muestra la primera
  como respuesta correcta y se acepta cualquiera de ellas.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 (catálogo de verbos; corrección y puntuación)
- Relacionadas: —

## ADR-N-0002: Puntuación parcial de los errores leves de escritura

- **Estado:** Aceptada
- **Fecha:** 2026-12-04
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

Una respuesta puede no coincidir exactamente con la esperada por un error leve de escritura (una tecla de al lado,
una letra que falta o sobra, dos letras cambiadas de orden). Hay que decidir cómo se puntúa y si se trata igual en la
práctica y en la prueba.

### Opciones consideradas

1. Darla por correcta.
2. Darla por correcta, con un aviso.
3. Darla por parcialmente correcta, con un aviso y un descuento.
4. Darla por fallo, con una explicación.

También se planteó si el criterio debía ser el mismo en la práctica y en la prueba.

### Resultado de la decisión

Opción elegida: «parcialmente correcta, con un aviso y un descuento», igual en la práctica y en la prueba, porque se
salvan las faltas leves y, con criterios distintos, parecería que el sistema se comporta de forma diferente según el
caso. El criterio es propio de la herramienta y no depende del que se use en el aula.

#### Consecuencias

- Bueno, porque una falta leve (*b* por *v*, *o* en lugar de *oo*...) no cuenta como un desconocimiento del verbo.
- Malo, porque puede puntuar en parte una confusión real; es un riesgo asumido y siempre se muestra el error.
- Neutral, porque falta decidir cuánto se descuenta.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 (corrección y puntuación)
- Relacionadas: —

## ADR-N-0003: Alta de cuentas sin autorregistro

- **Estado:** Sustituida por ADR-N-0006
- **Fecha:** 2026-12-04
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

Los alumnos son menores de ESO con la cuenta de correo de su centro. Hay que decidir cómo se crean las cuentas de
alumnos y profesores, y qué pasa si alguien entra con Google sin tener cuenta.

### Opciones consideradas

1. Sin autorregistro: el administrador da de alta a los profesores y el profesor a sus alumnos.
2. Que el alumno se registre solo y se una a su clase con un código.
3. Que los alumnos se importen desde el centro.
4. Que cualquiera se registre como profesor, o que el administrador apruebe ese registro, o que lo dé de alta el
   centro.

### Resultado de la decisión

Opción elegida: «sin autorregistro». El administrador da de alta a los profesores, o da el rol de profesor a una
cuenta existente. El profesor da de alta a sus alumnos, o asocia a su clase a una cuenta existente.

#### Consecuencias

- Neutral, porque cada alta recibe una contraseña provisional por correo, que cambia en su primer acceso, y no se
  valida el correo.
- Neutral, porque quien entra con Google sin tener cuenta no accede: ve un mensaje que le dice que hable con su
  profesor y no se le crea ninguna cuenta.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 (acceso y cuentas)
- Relacionadas: —

## ADR-N-0004: Selección de los verbos de la prueba

- **Estado:** Aceptada
- **Fecha:** 2026-12-04
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

El profesor fija en cada ronda el número máximo de verbos de la prueba. Hay que decidir qué verbos entran cuando la
ronda tiene más verbos que ese máximo.

### Opciones consideradas

1. Incluir todos los verbos nuevos de la ronda y completar con una selección aleatoria del resto. No se plantearon
   alternativas.

### Resultado de la decisión

Opción elegida: «verbos nuevos más una selección aleatoria». Si la ronda tiene tantos verbos como el máximo o menos,
entran todos. Si tiene más, entran todos los verbos nuevos (los que no salían en rondas anteriores) y el resto se
completa al azar.

#### Consecuencias

- Neutral, porque la selección aleatoria cambia en cada prueba: no se fija por ronda.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 (prueba)
- Relacionadas: —

## ADR-N-0005: Corrección por pasos con la IA como último recurso

- **Estado:** Aceptada
- **Fecha:** 2026-12-04
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

Cuando una respuesta no coincide con ninguna de las del catálogo, hay que decidir cómo se comprueba si es un error leve
de escritura o una respuesta válida que no está en el catálogo, y cuándo interviene la IA, con un plazo de 6 semanas.

### Opciones consideradas

1. Comprobar por pasos: primero las respuestas del catálogo, después los errores leves de escritura y, solo para la
   traducción y si no se ha resuelto antes, la IA (sinónimo o traducción a otro idioma).
2. Sin IA: solo las respuestas del catálogo y los errores leves de escritura.

### Resultado de la decisión

Opción elegida: «comprobar por pasos», por motivos económicos: la IA se reserva para el final del proceso (solo cuando
la respuesta no es correcta y no se ha determinado antes que sea un error de escritura) para ahorrar tokens, es decir,
el consumo que se paga al servicio de IA.

#### Consecuencias

- Bueno, porque se reconocen sinónimos y traducciones al otro idioma que no están en el catálogo.
- Malo, porque la IA tiene coste, depende de un servicio externo y no siempre responde igual.
- Neutral, porque depende del plazo: si no cabe, se aplica la opción 2.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 (corrección y puntuación) y 6 (restricciones)
- Relacionadas: ADR-N-0001, ADR-N-0002

## ADR-N-0006: Alta de cuentas por invitación o con contraseña permanente

- **Estado:** Sustituida por ADR-N-0009
- **Fecha:** 2026-12-09
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

ADR-N-0003 decidió que nadie se registra por su cuenta y que cada alta recibe por correo una contraseña provisional.
Al detallar las historias de E01 aparecen casos que esa decisión no cubre: dar acceso a alguien sin depender del
correo, dar el perfil de profesor a quien ya tiene cuenta (por ejemplo, un alumno) y las cuentas de los centros que
entran con su cuenta de Google, que no necesitan ninguna contraseña de la plataforma.

### Opciones consideradas

1. Mantener una única forma de alta: invitación con contraseña provisional por correo.
2. Dos formas de alta para el administrador (invitación o contraseña permanente) y la invitación para el profesor.

### Resultado de la decisión

Opción elegida: «dos formas de alta para el administrador y la invitación para el profesor», porque cubre el alta
habitual sin trabajo manual y deja al administrador una salida cuando el correo no es posible.

- Nadie se registra por su cuenta (se mantiene de ADR-N-0003).
- El administrador crea las cuentas de una de estas dos formas:
  - **Por invitación:** la plataforma genera una contraseña temporal al azar, la envía por correo y la cuenta queda
    marcada para que cambie la contraseña en su siguiente acceso.
  - **Con contraseña permanente:** el administrador fija la contraseña, no se envía ningún correo y la persona la
    conserva hasta que decida cambiarla.
- Al crear la cuenta, el administrador elige si es un usuario normal o si además tiene el perfil de profesor. Si el
  correo ya tiene cuenta, no se crea otra: si se ha elegido el perfil de profesor, se le añade a la cuenta existente
  (sin cambiar sus datos ni su contraseña); si no, o si ya era profesor, se muestra una advertencia y no cambia nada.
- El profesor da de alta a sus alumnos por invitación desde su clase; si el correo ya tiene cuenta, se reutiliza
  (E03).
- Las cuentas de un dominio de Google habilitado para el centro (puede haber varios) no reciben contraseña: el correo
  les indica que entren con su cuenta de Google.
- No se pide confirmar el correo (se mantiene de ADR-N-0003).
- Quien entra con Google sin tener cuenta ve el mensaje «No tienes cuenta en la plataforma. Si crees que deberías
  tenerla, habla con tu profesor.». No se le crea ninguna cuenta, no se avisa a nadie y no se guarda ninguna solicitud:
  es la propia persona quien habla con su profesor.
- No se envía ninguna notificación a quien ya tenía cuenta cuando se le añade el perfil de profesor o una clase.

#### Consecuencias

- Bueno, porque el alta habitual no necesita que el administrador invente ni comunique contraseñas.
- Bueno, porque una misma persona conserva una sola cuenta aunque sea alumno y profesor.
- Malo, porque una contraseña permanente fijada por el administrador la conocen dos personas; se acepta para los casos
  en que el correo no es posible.
- Neutral, porque el idioma de los correos y los dominios de Google habilitados son ajustes de cada instalación.

### Más información

- Sustituye a: ADR-N-0003
- Ámbito: PRD, 4.1 (acceso y cuentas); E01 (E01-HU06 a E01-HU12); E03 (invitación de alumnos)
- Relacionadas: ADR-N-0007, ADR-N-0008, [ADR-T-0004](../dev-standards/adr-tecnico.md#adr-t-0004-alta-de-cuentas-sin-autorregistro-con-la-autenticación-existente)

## ADR-N-0007: El alumno no es un perfil

- **Estado:** Aceptada
- **Fecha:** 2026-12-09
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

La plataforma distingue administradores, profesores y alumnos, y una misma persona puede ser profesor y alumno a la
vez (por ejemplo, para comprobar lo que ve un alumno). Hay que decidir si ser alumno es un perfil que se asigna.

### Opciones consideradas

1. Un perfil «alumno» que se asigna al dar de alta la cuenta.
2. Sin perfil: es alumno quien tiene una clase asignada.

### Resultado de la decisión

Opción elegida: «sin perfil», porque cualquier usuario es un alumno en potencia y lo que le da acceso a las rondas,
la práctica y la prueba es estar en una clase, no un perfil.

#### Consecuencias

- Bueno, porque un profesor o el administrador pueden ser alumnos sin gestionar otro perfil.
- Bueno, porque la cuenta que crea el profesor no necesita ningún perfil: pasa a ser alumno al quedar en su clase.
- Neutral, porque los únicos perfiles que se asignan son administrador y profesor.

### Más información

- Sustituye a: —
- Ámbito: PRD, 2 (usuarios); E01; E03
- Relacionadas: ADR-N-0006

## ADR-N-0008: Cuenta mínima y desactivación de cuentas

- **Estado:** Sustituida por ADR-N-0010
- **Fecha:** 2026-12-09
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

Los alumnos son menores de edad y solo se debe guardar lo necesario. Las opciones que cada persona tiene sobre su
propia cuenta y quién puede impedir el acceso a una cuenta tienen que encajar con eso y con que las cuentas las crean
el administrador y el profesor.

### Opciones consideradas

1. Mantener todas las opciones de cuenta habituales (datos personales, teléfono, cambio de correo, verificación en dos
   pasos, eliminar la propia cuenta).
2. Una cuenta mínima, gestionada por el administrador y, para sus alumnos, por el profesor.

### Resultado de la decisión

Opción elegida: «una cuenta mínima», porque reduce los datos de menores que se guardan y deja la gestión de las
cuentas en manos de quien las crea.

- En «Mi cuenta» cada persona solo puede cambiar su contraseña y vincular o desvincular su cuenta de Google. No se
  guarda el teléfono.
- Hay dos situaciones distintas que impiden el acceso:
  - **Bloqueo temporal:** tras varios intentos de acceso con una contraseña incorrecta, la cuenta queda bloqueada
    durante un tiempo y después se puede volver a entrar.
  - **Cuenta inactiva:** el administrador (o el profesor, para sus alumnos, en E03) la desactiva y no se puede entrar
    hasta que se reactive.
- El administrador conserva la gestión completa de las cuentas y además desbloquea las bloqueadas temporalmente y
  reactiva las inactivas.
- El profesor puede dar de baja a un alumno de su clase sin que pierda la cuenta, y desactivarlo (E03).

#### Consecuencias

- Bueno, porque se guardan menos datos de menores.
- Bueno, porque el profesor puede actuar sobre sus alumnos sin esperar al administrador.
- Malo, porque la persona no puede corregir sus propios datos (nombre) ni eliminar su cuenta: lo pide al
  administrador.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 (acceso y cuentas) y 6 (restricciones); E01 (E01-HU02, E01-HU05, E01-HU13 a E01-HU16); E03
- Relacionadas: ADR-N-0006, ADR-N-0007

## ADR-N-0009: Contraseña propia en todas las cuentas y acceso con Google independiente de ella

- **Estado:** Aceptada
- **Fecha:** 2026-12-09
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

ADR-N-0006 decidió que las cuentas de un dominio de Google habilitado para el centro se crearan sin contraseña y que no
se pidiera confirmar el correo. Al resolver las dudas de las historias de E01 aparecen problemas: una cuenta sin
contraseña no puede entrar si falla Google, ni recuperar o restablecer una contraseña que no tiene, y hay
instalaciones que pueden querer confirmar el correo. Además hay que aclarar qué pasa con la contraseña cuando se entra
con Google.

### Opciones consideradas

1. Mantener las cuentas de los dominios de Google sin contraseña.
2. Dar a todas las cuentas una contraseña propia de la plataforma y que el acceso con Google no dependa de ella.

### Resultado de la decisión

Opción elegida: «todas las cuentas con contraseña propia y acceso con Google independiente», porque nadie se queda sin
forma de entrar y todas las cuentas se gestionan igual, sea cual sea el dominio de su correo.

- Nadie se registra por su cuenta (se mantiene de ADR-N-0006).
- El administrador crea las cuentas de una de estas dos formas, sea cual sea el dominio del correo:
  - **Por invitación:** la plataforma genera una contraseña temporal al azar, la envía por correo y la cuenta queda
    marcada para que cambie la contraseña en su siguiente acceso con contraseña.
  - **Con contraseña permanente:** el administrador fija la contraseña y la persona la conserva hasta que decida
    cambiarla.
- Al crear la cuenta, el administrador elige si es un usuario normal o si además tiene el perfil de profesor. Si el
  correo ya tiene cuenta, no se crea otra: si se ha elegido el perfil de profesor, se le añade a la cuenta existente
  (sin cambiar sus datos ni su contraseña); si no, o si ya era profesor, se muestra una advertencia y no cambia nada (se
  mantiene de ADR-N-0006).
- El profesor da de alta a sus alumnos por invitación desde su clase; si el correo ya tiene cuenta, se reutiliza
  (E03).
- Todas las cuentas tienen una contraseña propia de la plataforma, también las de los dominios de Google habilitados.
  El correo de invitación de una cuenta de un dominio de Google habilitado indica además que puede entrar con su
  cuenta de Google.
- Entrar con Google no depende de la contraseña: no se pide la contraseña ni su cambio obligatorio, y el bloqueo
  temporal por intentos fallidos no lo impide. El cambio obligatorio solo se pide al entrar con contraseña.
- Una **cuenta de Google** es la que tiene vinculada una cuenta de Google o, si la instalación tiene dominios de Google
  habilitados, la que tiene un correo de uno de esos dominios. Cuando una cuenta de Google cambia, recupera o
  restablece su contraseña, se le indica que es la contraseña de acceso a la plataforma y no la de Google, que no
  cambia nunca.
- Confirmar el correo es un ajuste de cada instalación. Si está activado, cada cuenta nueva recibe un correo de
  confirmación y no puede entrar, de ninguna forma, hasta que lo confirma.
- Quien entra con Google sin tener cuenta ve el mensaje «No tienes cuenta en la plataforma. Si crees que deberías
  tenerla, habla con tu profesor.». No se le crea ninguna cuenta, no se avisa a nadie y no se guarda ninguna solicitud:
  es la propia persona quien habla con su profesor (se mantiene de ADR-N-0006).
- No se envía ninguna notificación a quien ya tenía cuenta cuando se le añade el perfil de profesor o una clase (se
  mantiene de ADR-N-0006).

#### Consecuencias

- Bueno, porque una cuenta de Google puede seguir entrando con su contraseña si Google no está disponible.
- Bueno, porque recuperar, restablecer y exigir el cambio de la contraseña funcionan igual en todas las cuentas.
- Malo, porque quien entra siempre con Google tiene una contraseña de la plataforma que no usa; se mitiga indicando
  que no es la de Google.
- Neutral, porque el idioma de los correos, los dominios de Google habilitados y la confirmación del correo son ajustes
  de cada instalación.

### Más información

- Sustituye a: ADR-N-0006
- Ámbito: PRD, 4.1 (acceso y cuentas); E01 (E01-HU01 a E01-HU07, E01-HU11, E01-HU14, E01-HU15); E03 (invitación de
  alumnos)
- Relacionadas: ADR-N-0007, ADR-N-0010, [ADR-T-0004](../dev-standards/adr-tecnico.md#adr-t-0004-alta-de-cuentas-sin-autorregistro-con-la-autenticación-existente)

## ADR-N-0010: Cuenta mínima, bloqueo temporal de la contraseña y desactivación de cuentas

- **Estado:** Sustituida por ADR-N-0011
- **Fecha:** 2026-12-09
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

ADR-N-0008 decidió una cuenta mínima y separó el bloqueo temporal de la cuenta inactiva. Al resolver las dudas de las
historias de E01 hay que precisar tres puntos: si el bloqueo temporal impide también entrar con Google, si el
administrador puede cambiar el correo de una cuenta y con qué cuentas de Google se puede vincular una cuenta.

### Opciones consideradas

1. Mantener ADR-N-0008 sin precisar estos puntos.
2. Precisar que el bloqueo temporal solo afecta a la contraseña, que el administrador puede cambiar el correo salvo en
   las cuentas con Google vinculado y que solo se vincula una cuenta de Google con el mismo correo.

### Resultado de la decisión

Opción elegida: «precisar los tres puntos», porque el bloqueo protege la contraseña y no tiene sentido impedir entrar
con Google, y porque el correo identifica la cuenta y la vincula con Google.

- En «Mi cuenta» cada persona solo puede cambiar su contraseña y vincular o desvincular su cuenta de Google. No se
  guarda el teléfono (se mantiene de ADR-N-0008).
- Solo se puede vincular una cuenta de Google con el mismo correo que la cuenta de la plataforma; con otro, se muestra
  un error.
- Hay dos situaciones distintas que impiden el acceso:
  - **Bloqueo temporal:** tras varios intentos de acceso con una contraseña incorrecta, no se puede entrar con
    contraseña durante un tiempo; después se puede volver a entrar. Mientras dura, se puede entrar con Google.
  - **Cuenta inactiva:** el administrador (o el profesor, para sus alumnos, en E03) la desactiva y no se puede entrar
    de ninguna forma hasta que se reactive.
- El administrador conserva la gestión completa de las cuentas y además desbloquea las bloqueadas temporalmente y
  reactiva las inactivas (se mantiene de ADR-N-0008).
- El administrador puede cambiar el correo de una cuenta, salvo si tiene una cuenta de Google vinculada. Si la
  instalación exige confirmar el correo (ADR-N-0009), la cuenta recibe en el correo nuevo el mismo correo de
  confirmación que una cuenta nueva y no puede entrar hasta confirmarlo.
- El profesor puede dar de baja a un alumno de su clase sin que pierda la cuenta, y desactivarlo (E03) (se mantiene de
  ADR-N-0008).

#### Consecuencias

- Bueno, porque se guardan menos datos de menores.
- Bueno, porque el profesor puede actuar sobre sus alumnos sin esperar al administrador.
- Bueno, porque quien olvida su contraseña puede seguir entrando con Google mientras espera.
- Malo, porque la persona no puede corregir sus propios datos (nombre, correo) ni eliminar su cuenta: lo pide al
  administrador.
- Neutral, porque el correo de una cuenta con Google vinculado no se puede cambiar.

### Más información

- Sustituye a: ADR-N-0008
- Ámbito: PRD, 4.1 (acceso y cuentas) y 6 (restricciones); E01 (E01-HU02, E01-HU05, E01-HU13 a E01-HU16); E03
- Relacionadas: ADR-N-0007, ADR-N-0009

## ADR-N-0011: Cuenta mínima sin desvincular Google y gestión de cuentas por el administrador y el profesor

- **Estado:** Aceptada
- **Fecha:** 2026-12-09
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

Una revisión de coherencia de E01 encontró huecos en ADR-N-0010: desvincular Google desde «Mi cuenta» no tenía efecto,
porque la cuenta se vuelve a vincular sola al entrar con Google con el mismo correo; quien no puede recibir correos no
tenía forma de recuperar el acceso; no estaba claro si el profesor puede reactivar a sus alumnos; no se podía reenviar
el correo de confirmación, y nadie asigna el perfil de administrador.

### Opciones consideradas

1. Mantener ADR-N-0010 y resolver los huecos en cada historia.
2. Sustituir ADR-N-0010 por una decisión que los resuelva.

### Resultado de la decisión

Opción elegida: «sustituir ADR-N-0010», porque los cambios afectan a lo que puede hacer cada persona con las cuentas.

- En «Mi cuenta» cada persona solo puede cambiar su contraseña y vincular su cuenta de Google, con el mismo correo
  que la cuenta de la plataforma. No se puede desvincular Google. No se guarda el teléfono.
- Hay dos situaciones distintas que impiden el acceso (se mantiene de ADR-N-0010):
  - **Bloqueo temporal:** tras varios intentos de acceso con una contraseña incorrecta, no se puede entrar con
    contraseña durante un tiempo; después se puede volver a entrar. Mientras dura, se puede entrar con Google.
  - **Cuenta inactiva:** no se puede entrar de ninguna forma hasta que se reactive.
- El administrador conserva la gestión completa de las cuentas: desbloquea las bloqueadas temporalmente, desactiva y
  reactiva, restablece la contraseña o exige su cambio y, además, puede:
  - fijar a mano una contraseña nueva, sin enviar ningún correo, para quien no puede recibirlos;
  - reenviar el correo de confirmación a una cuenta pendiente de confirmar el correo;
  - cambiar el correo de una cuenta, salvo si tiene una cuenta de Google vinculada: el correo de una cuenta vinculada
    no lo cambia nadie.
- El profesor puede dar de baja a un alumno de su clase sin que pierda la cuenta, y desactivarlo y reactivarlo (E03).
- Solo existe el administrador inicial de la instalación: nadie da ni quita el perfil de administrador.

#### Consecuencias

- Bueno, porque se guardan menos datos de menores.
- Bueno, porque el profesor puede actuar sobre sus alumnos sin esperar al administrador, también para reactivarlos.
- Bueno, porque nadie se queda sin forma de recuperar el acceso, aunque no pueda recibir correos.
- Malo, porque la persona no puede corregir sus propios datos (nombre, correo) ni eliminar su cuenta: lo pide al
  administrador.
- Malo, porque una cuenta con Google vinculado no puede cambiar de correo; si hace falta, se crea otra cuenta.
- Neutral, porque el mensaje de bloqueo temporal revela que el correo tiene cuenta; se acepta como excepción.

### Más información

- Sustituye a: ADR-N-0010
- Ámbito: PRD, 4.1 y 4.2 (acceso y cuentas); E01 (E01-HU01, E01-HU02, E01-HU05, E01-HU13 a E01-HU17); E03
- Relacionadas: ADR-N-0007, ADR-N-0009

## Plantilla de una decisión

Se copia el bloque siguiente al final de "Decisiones", se sustituye `nnnn` por el siguiente número libre y se rellenan
los campos. Los títulos de la plantilla ya tienen el nivel que deben tener en el documento.

````markdown
## ADR-N-nnnn: <Título breve de la decisión>

- **Estado:** Propuesta <!-- Propuesta | Aceptada | Rechazada | Sustituida por ADR-N-nnnn -->
- **Fecha:** <aaaa-mm-dd>
- **Decisores:** <personas o rol que deciden>
- **Consultados:** <personas consultadas (comunicación en ambos sentidos); opcional>
- **Informados:** <personas informadas (comunicación en un sentido); opcional>

### Contexto y planteamiento del problema

<!-- Qué situación o necesidad de negocio obliga a decidir, en lenguaje no técnico. -->

### Factores de decisión

<!-- Opcional. Qué pesa en la decisión para el negocio: plazos, costes, usuarios afectados, normativa... -->

- <factor 1>
- <factor 2>

### Opciones consideradas

1. <opción 1>
2. <opción 2>

### Resultado de la decisión

Opción elegida: «<opción>», porque <justificación en lenguaje no técnico>.

#### Consecuencias

<!-- Qué cambia para usuarios, procesos o alcance; qué se gana y qué se acepta perder. -->

- Bueno, porque <consecuencia positiva>.
- Malo, porque <consecuencia negativa que se acepta>.

#### Confirmación

<!-- Opcional. Cómo comprueba negocio que se cumple la decisión (p. ej. criterios de aceptación de una historia). -->

### Pros y contras de las opciones

<!-- Opcional. Una subsección por opción, con ventajas e inconvenientes para el negocio. -->

#### <opción 1>

- Bueno, porque <ventaja>.
- Malo, porque <inconveniente>.

#### <opción 2>

- Bueno, porque <ventaja>.
- Malo, porque <inconveniente>.

### Más información

- Sustituye a: — / ADR-N-nnnn
- Ámbito: <épicas o historias afectadas: E01, E01-HU02...>
- Relacionadas: <ADR-N-nnnn, ADR-T-nnnn>
````
