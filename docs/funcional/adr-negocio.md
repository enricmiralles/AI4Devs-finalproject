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
| [ADR-N-0005](#adr-n-0005-corrección-por-pasos-con-la-ia-como-último-recurso) | Corrección por pasos con la IA como último recurso | 2026-12-04 | Aceptada |
| [ADR-N-0006](#adr-n-0006-alta-de-cuentas-por-invitación-o-con-contraseña-permanente) | Alta de cuentas por invitación o con contraseña permanente | 2026-12-09 | Sustituida por ADR-N-0009 |
| [ADR-N-0007](#adr-n-0007-el-alumno-no-es-un-perfil) | El alumno no es un perfil | 2026-12-09 | Aceptada |
| [ADR-N-0008](#adr-n-0008-cuenta-mínima-y-desactivación-de-cuentas) | Cuenta mínima y desactivación de cuentas | 2026-12-09 | Aceptada |
| [ADR-N-0009](#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella) | Contraseña propia en todas las cuentas y acceso con Google independiente de ella | 2026-12-09 | Aceptada |
| [ADR-N-0013](#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse) | El acceso con Google pasa a una épica propia, la última en implementarse | 2026-12-10 | Aceptada |
| [ADR-N-0014](#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos) | Catálogo precargado y ciclo de vida de sus verbos | 2026-12-10 | Aceptada |
| [ADR-N-0015](#adr-n-0015-varios-administradores) | Varios administradores | 2026-12-10 | Aceptada |
| [ADR-N-0016](#adr-n-0016-los-acentos-en-las-búsquedas-y-en-la-corrección) | Los acentos en las búsquedas y en la corrección | 2026-12-10 | Aceptada |
| [ADR-N-0017](#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor) | Pertenencia a las clases y gestión de los alumnos por el profesor | 2026-12-10 | Aceptada |
| [ADR-N-0018](#adr-n-0018-rondas-edición-borrado-y-rondas-sin-verbos) | Rondas: edición, borrado y rondas sin verbos | 2026-12-10 | Sustituida por ADR-N-0027 |
| [ADR-N-0019](#adr-n-0019-criterios-de-corrección-proporción-de-palabras-errores-leves-y-corrección-con-ia) | Criterios de corrección: proporción de palabras, errores leves y corrección con IA | 2026-12-10 | Sustituida por ADR-N-0029 |
| [ADR-N-0020](#adr-n-0020-práctica-seguida-la-plataforma-propone-los-verbos-y-el-alumno-elige-la-pista) | Práctica seguida: la plataforma propone los verbos y el alumno elige la pista | 2026-12-10 | Sustituida por ADR-N-0033 |
| [ADR-N-0021](#adr-n-0021-la-corrección-con-ia-pasa-a-una-épica-propia-e09-y-solo-actúa-sobre-lo-incorrecto) | La corrección con IA pasa a una épica propia (E09) y solo actúa sobre lo incorrecto | 2026-12-10 | Aceptada |
| [ADR-N-0022](#adr-n-0022-la-prueba-se-responde-verbo-a-verbo-con-detalle-de-errores-al-terminar-y-se-descarta-si-no-se-envía-a-tiempo) | La prueba se responde verbo a verbo, con detalle de errores al terminar, y se descarta si no se envía a tiempo | 2026-12-10 | Aceptada |
| [ADR-N-0023](#adr-n-0023-seguimiento-e-historial-vistas-del-alumno-y-del-profesor) | Seguimiento e historial: vistas del alumno y del profesor | 2026-12-10 | Aceptada |
| [ADR-N-0025](#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado) | El mantenimiento del catálogo se aplaza: primera fase con un catálogo fijo precargado | 2026-12-21 | Aceptada |
| [ADR-N-0026](#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas) | La gestión de cursos se aplaza: primera fase con un curso de pruebas | 2026-12-21 | Aceptada |
| [ADR-N-0027](#adr-n-0027-rondas-edición-borrado-verbos-desactivados-y-rondas-sin-verbos) | Rondas: edición, borrado, verbos desactivados y rondas sin verbos | 2026-12-30 | Sustituida por ADR-N-0028 |
| [ADR-N-0028](#adr-n-0028-rondas-edición-borrado-con-actividad-verbos-desactivados-y-rondas-sin-verbos) | Rondas: edición, borrado con actividad, verbos desactivados y rondas sin verbos | 2026-12-30 | Aceptada |
| [ADR-N-0029](#adr-n-0029-criterios-de-corrección-puntuación-por-palabra-escrita-y-más-errores-leves) | Criterios de corrección: puntuación por palabra escrita y más errores leves | 2026-12-30 | Sustituida por ADR-N-0030 |
| [ADR-N-0030](#adr-n-0030-criterios-de-corrección-sin-mensajes-que-expliquen-el-resultado) | Criterios de corrección sin mensajes que expliquen el resultado | 2026-12-30 | Aceptada |
| [ADR-N-0031](#adr-n-0031-las-letras-que-se-confunden-por-su-forma-son-un-error-leve) | Las letras que se confunden por su forma son un error leve | 2026-12-30 | Aceptada |
| [ADR-N-0032](#adr-n-0032-las-grafías-que-se-confunden-por-su-sonido-son-un-error-leve) | Las grafías que se confunden por su sonido son un error leve | 2026-12-30 | Aceptada |
| [ADR-N-0033](#adr-n-0033-práctica-seguida-que-siempre-continúa-donde-se-dejó) | Práctica seguida que siempre continúa donde se dejó | 2026-12-31 | Aceptada |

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

#### Consecuencias de la decisión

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

#### Consecuencias de la decisión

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

#### Consecuencias de la decisión

- Neutral, porque cada alta recibe una contraseña provisional por correo, que cambia en su primer acceso, y no se
  valida el correo.
- Neutral, porque quien entra con Google sin tener cuenta no accede: ve un mensaje que le dice que hable con su
  profesor y no se le crea ninguna cuenta.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 (acceso y cuentas)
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

#### Consecuencias de la decisión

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

#### Consecuencias de la decisión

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

#### Consecuencias de la decisión

- Bueno, porque un profesor o el administrador pueden ser alumnos sin gestionar otro perfil.
- Bueno, porque la cuenta que crea el profesor no necesita ningún perfil: pasa a ser alumno al quedar en su clase.
- Neutral, porque los únicos perfiles que se asignan son administrador y profesor.

### Más información

- Sustituye a: —
- Ámbito: PRD, 2 (usuarios); E01; E03
- Relacionadas: ADR-N-0006

## ADR-N-0008: Cuenta mínima y desactivación de cuentas

- **Estado:** Aceptada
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

#### Consecuencias de la decisión

- Bueno, porque se guardan menos datos de menores.
- Bueno, porque el profesor puede actuar sobre sus alumnos sin esperar al administrador.
- Malo, porque la persona no puede corregir sus propios datos (nombre) ni eliminar su cuenta: lo pide al
  administrador.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 (acceso y cuentas) y 6 (restricciones); E01 (E01-HU02, E01-HU05, E01-HU13 a E01-HU16); E03
- Relacionadas: ADR-N-0006, ADR-N-0007
- El detalle de esta decisión (qué ofrece «Mi cuenta», bloqueo, cuenta inactiva) se ha precisado después en las
  historias de E01, que son las vigentes.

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

#### Consecuencias de la decisión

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
- Relacionadas: ADR-N-0007, ADR-N-0008, [ADR-T-0004](../dev-standards/adr-tecnico.md#adr-t-0004-alta-de-cuentas-sin-autorregistro-con-la-autenticación-existente)

## ADR-N-0013: El acceso con Google pasa a una épica propia, la última en implementarse

- **Estado:** Aceptada
- **Fecha:** 2026-12-10
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

E01 mezclaba las cuentas locales (correo y contraseña de la plataforma) con el acceso con la cuenta de Google del
centro. Las reglas de Google (vinculación, dominios habilitados, avisos sobre la contraseña y su combinación con el
bloqueo temporal, el cambio obligatorio, la desactivación y la confirmación del correo) estaban repartidas en casi
todas las historias de E01, que se hacía larga y difícil de validar. E01 es la base de todas las demás épicas y el plazo
es de 6 semanas, mientras que en el piloto (un profesor y un alumno) basta con entrar con correo y contraseña.

### Opciones consideradas

1. Mantener el acceso con Google en E01.
2. Mover el acceso con Google a una épica propia, la última en implementarse, y que hasta entonces solo haya cuentas
   locales.
3. Sacar el acceso con Google del alcance del producto.

### Resultado de la decisión

Opción elegida: «mover el acceso con Google a una épica propia, la última en implementarse», porque reduce E01 a lo
imprescindible para empezar sin perder lo ya decidido sobre Google.

- Todo lo relativo al acceso con Google pasa a la nueva épica E09 — Acceso con Google: entrar con Google, el mensaje a
  quien entra con Google sin cuenta, vincular la cuenta de Google desde «Mi cuenta» y las reglas de las cuentas de
  Google en la gestión de cuentas y contraseñas.
- E09 es la última épica en orden de implementación, también después de la corrección con IA: es la prioridad 4 del
  plazo.
- Hasta que se implemente E09, solo hay cuentas locales: se entra con el correo y la contraseña, con los mismos perfiles
  que ya hay (administrador y profesor; ser alumno sigue siendo tener una clase asignada), y el acceso con Google no se
  activa en ninguna instalación.
- E01-HU11 y E01-HU12 pasan a E09 como E09-HU01 y E09-HU02. Lo relativo a Google de las demás historias de E01 se reúne
  en E09-HU03 (vincular la cuenta de Google, de E01-HU05) y E09-HU04. Las historias de E09 quedan «Pendiente de
  revisar»: antes de validarlas de nuevo hay que comprobar que siguen siendo coherentes con E01.
- Las reglas sobre Google de ADR-N-0009 y de las historias de E01 siguen vigentes y se aplican cuando se implemente E09.

#### Consecuencias de la decisión

- Bueno, porque E01 es más corta y se puede validar e implementar antes.
- Bueno, porque no se pierde nada de lo decidido sobre Google: queda en E09.
- Bueno, porque todas las cuentas ya tienen contraseña (ADR-N-0009): las que se creen antes de E09 no hay que cambiarlas
  al activar el acceso con Google.
- Malo, porque hasta E09 los alumnos tienen que recordar una contraseña de la plataforma, aunque tengan la cuenta de
  Google del centro.
- Malo, porque si se llega al final del plazo sin tiempo, el acceso con Google es lo primero que se queda fuera.
- Neutral, porque las historias de E09 tendrán que revisarse y validarse otra vez.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1, 6 y 7; E01 (E01-HU01 a E01-HU07, E01-HU13 a E01-HU15 y E01-HU17; E01-HU11 y E01-HU12 pasan a
  E09); E09
- Relacionadas: ADR-N-0009

## ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos

- **Estado:** Aceptada
- **Fecha:** 2026-12-10
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

El catálogo de verbos es único para toda la plataforma y los profesores lo usan para preparar las rondas de sus
clases, que los alumnos practican, en las que hacen pruebas y que consultan en su historial. Al redactar las historias
de E02 había que decidir cómo se carga el catálogo antes de la primera ronda y qué pasa con las rondas y las notas
cuando el administrador retira o modifica un verbo que ya se está usando (duda abierta de E02).

### Opciones consideradas

1. Retirar un verbo solo impide añadirlo a rondas; todas las rondas que ya lo tienen lo conservan.
2. No se puede retirar un verbo que está en alguna ronda.
3. Retirar un verbo lo quita del catálogo y de todas sus rondas.
4. Borrar solo los verbos que no están en ninguna ronda y desactivar el resto: las rondas empezadas lo conservan y las
   no empezadas lo pierden.

### Resultado de la decisión

Opción elegida: «borrar solo los verbos que no están en ninguna ronda y desactivar el resto», porque permite limpiar
los errores del catálogo sin alterar nunca lo que el alumno ya ha empezado a estudiar, y evita que un verbo retirado
entre en rondas que aún no han empezado.

- **Carga inicial.** Una instalación nueva trae el catálogo precargado con las tres formas de cada verbo (con las dos
  palabras obligatorias y las alternativas ya indicadas) y sus traducciones en castellano y catalán, sin imágenes y
  todos activos. La precarga solo se hace en una instalación nueva: no vuelve a hacerse ni sobrescribe los cambios del
  administrador.
- **Imagen.** Es opcional: un verbo sin imagen se puede usar en las rondas. No se guarda su autor ni su fuente; el
  administrador es responsable de que sea de uso libre.
- **Reglas del verbo.** No puede haber dos verbos con el mismo infinitivo. Una forma tiene como máximo dos palabras
  (dos obligatorias o dos alternativas).
- **Borrar.** Solo se puede borrar un verbo que no está en ninguna ronda (activa, pasada o no empezada, de cualquier
  clase). El borrado es definitivo.
- **Desactivar.** Un verbo que está en alguna ronda solo se puede desactivar. Un verbo desactivado no se puede añadir a
  ninguna ronda. Las rondas que ya han empezado (activas o pasadas) no cambian: se sigue practicando, entra en la prueba
  de las activas y se ve en el historial. Las rondas que todavía no han empezado lo pierden. Antes de desactivarlo se
  muestran al administrador las clases y las rondas que lo incluyen. Se puede reactivar, pero no vuelve a las rondas de
  las que salió.
- **Modificar.** Un cambio se aplica en todas las rondas que incluyen el verbo, también las pasadas. Si cambian sus
  formas o sus traducciones, se recalculan las notas de las pruebas ya hechas con él, en cualquier ronda; la nota puede
  subir o bajar. Cambiar la imagen o el orden de las traducciones no recalcula nada. Para poder recalcular, se guardan
  las respuestas de cada prueba (E07), aunque ver el detalle de las pruebas sigue fuera de alcance.
- **Profesor.** Consulta el catálogo en solo lectura y solo ve los verbos activos.

#### Consecuencias de la decisión

- Bueno, porque el catálogo está listo desde el primer día y el administrador solo tiene que revisarlo y añadir las
  imágenes.
- Bueno, porque las rondas empezadas nunca cambian al desactivar o borrar un verbo.
- Bueno, porque corregir un error del catálogo corrige también las notas afectadas.
- Malo, porque la mejor nota de un alumno puede bajar después de hecha la prueba, si el administrador corrige un error
  que le favorecía.
- Malo, porque una ronda que todavía no ha empezado puede perder verbos sin que se avise al profesor, que lo ve en la
  ronda; qué pasa si se queda sin verbos se decide en E04.
- Neutral, porque hay que guardar las respuestas de cada prueba (E07) para poder recalcular las notas.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 y 6; E02 (E02-HU01 a E02-HU09); E04; E07
- Relacionadas: ADR-N-0001

## ADR-N-0015: Varios administradores

- **Estado:** Aceptada
- **Fecha:** 2026-12-10
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

Hasta ahora solo existía el administrador inicial de la instalación y nadie podía dar ni quitar el perfil de
administrador. Si esa persona deja de estar disponible, pierde el acceso o
cambia de puesto, nadie puede mantener las cuentas ni el catálogo, y al ampliar el piloto a una clase o a un centro la
gestión recae en una sola persona.

### Opciones consideradas

1. Mantener un único administrador, el inicial de la instalación.
2. Varios administradores: cualquier administrador da el perfil a otra cuenta y lo quita a otro administrador, sin
   poder quitárselo a sí mismo ni desactivar su propia cuenta.
3. Varios administradores, pero el administrador inicial no puede perder el perfil ni ser desactivado.

### Resultado de la decisión

Opción elegida: «varios administradores», porque reparte el mantenimiento de la plataforma sin riesgo de quedarse sin
administrador: quien actúa no puede quitarse el perfil ni desactivarse, así que siempre queda al menos uno.

- La instalación sigue creando el administrador inicial. A partir de ahí, cualquier administrador puede dar el perfil de
  administrador a una cuenta que ya existe, sea o no de un profesor o de un alumno. No se da al crear la cuenta.
- Un administrador puede quitar el perfil de administrador a otro administrador, también al inicial, que no tiene
  ninguna protección especial.
- Un administrador gestiona las cuentas de los demás administradores como cualquier otra: desactivarlas, reactivarlas,
  desbloquearlas, editar sus datos y su correo, restablecer o fijar su contraseña, exigir su cambio, reenviar la
  confirmación del correo y quitarles el perfil de profesor.
- Un administrador no puede quitarse a sí mismo el perfil de administrador ni desactivar su propia cuenta. El resto de
  reglas sobre su propia cuenta siguen vigentes (E01-HU14 RN6): solo cambia su contraseña desde «Mi cuenta» y puede darse
  o quitarse el perfil de profesor.
- Quitar el perfil de administrador cierra al momento las sesiones abiertas de la cuenta; darlo se aplica en el
  siguiente inicio de sesión. No se avisa a la persona en ningún caso.
- Esta decisión solo cambia la regla de que solo existe un administrador y nadie puede dar ni quitar ese perfil.

#### Consecuencias de la decisión

- Bueno, porque la plataforma no depende de una sola persona.
- Bueno, porque siempre queda al menos un administrador con acceso.
- Bueno, porque un administrador que deja de serlo pierde el perfil sin perder su cuenta, sus clases ni sus resultados.
- Malo, porque un administrador puede quitar el perfil o desactivar la cuenta de otro, incluido el inicial, sin que este
  lo sepa: se confía en las personas a las que se da el perfil.
- Neutral, porque el administrador sigue sin poder corregir sus propios datos, pero ahora puede hacerlo otro
  administrador.

### Más información

- Sustituye a: — (cambia la regla del administrador único)
- Ámbito: PRD, 4.1 y 4.2 (acceso y cuentas); E01 (E01-HU13, E01-HU14 y E01-HU18)
- Relacionadas: ADR-N-0007

## ADR-N-0016: Los acentos en las búsquedas y en la corrección

- **Estado:** Aceptada
- **Fecha:** 2026-12-10
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

La plataforma tiene búsquedas por texto (las cuentas en la gestión de usuarios y los verbos del catálogo) y corrige las
respuestas de los alumnos, entre ellas las traducciones en castellano y catalán, que llevan acentos (p. ej. «reír»,
«Núria»). Había que decidir si una palabra con acento y la misma sin él se tratan como iguales.

### Opciones consideradas

1. No distinguir los acentos en ningún caso.
2. Distinguir los acentos en las búsquedas y en la corrección.
3. No distinguirlos en las búsquedas y sí en la corrección.

### Resultado de la decisión

Opción elegida: «no distinguirlos en las búsquedas y sí en la corrección», porque buscar tiene que ser fácil y corregir
tiene que ser exacto.

- Todas las búsquedas por texto de la plataforma encuentran las palabras con o sin acento: buscar «nuria» encuentra
  «Núria» y buscar «reir» encuentra «reír», y al revés.
- La corrección distingue las palabras con acento de las que no lo llevan: una respuesta sin un acento que lleva el
  catálogo, o con uno que no lleva, no es igual a la respuesta correcta.

#### Consecuencias de la decisión

- Bueno, porque las búsquedas encuentran lo que se busca aunque no se escriban los acentos.
- Bueno, porque la corrección no da por bien escrita una palabra a la que le falta o le sobra un acento.
- Neutral, porque queda por decidir si un acento que falta o sobra cuenta como un error leve de escritura (con una parte
  de la nota) o como una respuesta incorrecta (duda abierta de E05).

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 (corrección y puntuación); E01-HU14, E02-HU01, E02-HU08 y E05
- Relacionadas: ADR-N-0001, ADR-N-0002

## ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor

- **Estado:** Aceptada
- **Fecha:** 2026-12-10
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

Al redactar las historias de E03 quedaban por decidir varias reglas de las clases: qué pasa si se añade a una clase a un
alumno que ya está en otra clase activa, qué conserva un alumno dado de baja, si una clase finalizada se puede reabrir o
una clase se puede borrar, qué puede hacer el profesor con las cuentas de sus alumnos y qué pasa con las clases de un
profesor que deja de serlo. E01 dejó algunas de estas dudas para esta épica (E01-HU09, E01-HU13 y E01-HU14).

### Opciones consideradas

1. Reglas mínimas: el alumno se mueve solo de una clase a otra, la baja y la finalización son definitivas y el profesor
   no gestiona las cuentas de sus alumnos.
2. Reglas que conservan todo, piden a cada profesor que libere a sus alumnos y dan al profesor la gestión básica de las
   cuentas de sus alumnos.

### Resultado de la decisión

Opción elegida: «reglas que conservan todo», porque no se pierde nada de lo que han hecho los alumnos, cada profesor
controla quién está en su clase y los problemas habituales se resuelven en la clase.

- **Pertenencia.**
  - Un alumno solo está en una clase activa a la vez. Si ya está en otra, no se le puede añadir: se indica la clase y su
    profesor, y quien la lleva tiene que darlo de baja antes. Se puede añadir como alumno cualquier cuenta, también la de
    un profesor o un administrador.
  - Al añadir un correo que ya tiene cuenta, se añade esa cuenta aunque esté inactiva, y se avisa al profesor.
  - Dar de baja a un alumno no borra nada: el alumno ve la clase como pasada y puede practicar sus rondas, pero no hacer
    pruebas; el profesor sigue viendo sus resultados, marcado como baja. Se le puede volver a añadir.
- **Clases.**
  - Una clase tiene solo un nombre, que no se repite entre las clases del profesor y se puede cambiar.
  - Solo se puede borrar una clase que nunca ha tenido alumnos ni rondas; las demás se finalizan.
  - Se puede finalizar una clase con rondas activas o pendientes, con un aviso: desde entonces ninguna ronda admite
    pruebas, las activas se pueden seguir practicando y las no empezadas no se abren. Los alumnos quedan libres para otra
    clase activa.
  - Una clase finalizada se puede reabrir; los alumnos que ya están en otra clase activa quedan como baja.
- **Cuentas de los alumnos.** El profesor ve el nombre, los apellidos, el correo y la situación de la cuenta de los
  alumnos de sus clases. De los alumnos de sus clases activas corrige el nombre y los apellidos y desactiva, reactiva y
  desbloquea su cuenta, salvo las cuentas con el perfil de profesor o de administrador y la suya. El correo y la
  contraseña los sigue gestionando solo el administrador.
- **Administrador.** Consulta todas las clases y puede pasar una clase, con sus alumnos, sus rondas y sus resultados, a
  otro profesor. No se puede quitar el perfil de profesor a quien tiene clases activas; sí se puede desactivar su
  cuenta, y después el administrador pasa sus clases a otro profesor.

#### Consecuencias de la decisión

- Bueno, porque ningún alumno pierde lo que ha hecho al cambiar de clase, al ser dado de baja o al finalizar el curso.
- Bueno, porque ningún profesor pierde un alumno sin enterarse.
- Bueno, porque el profesor corrige un nombre, desbloquea o reactiva a un alumno sin esperar al administrador.
- Bueno, porque una clase no se queda sin profesor: el administrador la pasa a otro.
- Malo, porque para cambiar a un alumno de clase hacen falta dos pasos, y a veces dos profesores.
- Malo, porque al añadir un correo el profesor sabe si tiene cuenta y, si está en otra clase activa, en cuál: se acepta
  como riesgo, igual que los mensajes de E01 que revelan que un correo tiene cuenta.
- Neutral, porque mientras una clase está sin profesor (por ejemplo, con la cuenta de su profesor desactivada), sus
  alumnos siguen trabajando con las rondas que ya tenía.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 (acceso y cuentas, clases); E03; E01-HU09, E01-HU13 y E01-HU14
- Relacionadas: ADR-N-0007, ADR-N-0015

## ADR-N-0018: Rondas: edición, borrado y rondas sin verbos

- **Estado:** Sustituida por ADR-N-0027
- **Fecha:** 2026-12-10
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

Al redactar las historias de E04 quedaban por decidir qué puede hacer el profesor con una ronda que ya tiene prácticas o
pruebas, si una ronda se puede borrar, cómo se definen sus fechas y qué pasa con una ronda que todavía no ha empezado y
se queda sin verbos porque el administrador los ha desactivado (ADR-N-0014).

### Opciones consideradas

1. Una ronda con actividad no se puede cambiar ni borrar.
2. Una ronda con actividad se puede cambiar, pero cambiar sus verbos borra sus pruebas con aviso y confirmación; solo se
   borra una ronda sin actividad.
3. Todo se puede cambiar y borrar siempre, perdiendo los resultados.

### Resultado de la decisión

Opción elegida: «cambiar con aviso y borrar solo sin actividad», porque el profesor puede corregir y ajustar sus
rondas, y no se pierde ningún resultado sin que lo confirme.

- **Datos de la ronda.** Nombre libre, único en la clase; fechas de día completo, inicio y fin incluidos, con el fin no
  anterior al inicio; varias rondas pueden solaparse y no hay duración mínima ni máxima. El máximo de verbos de la
  prueba es opcional (sin él, entran todos). Una ronda tiene siempre al menos un verbo.
- **Cambios.** El nombre, las fechas y el máximo se cambian siempre, sin aviso y sin perder nada. Cambiar los verbos
  (añadir o quitar) de una ronda con pruebas borra todas sus pruebas, con aviso de cuántas y de cuántos alumnos, y solo
  si el profesor confirma; las prácticas se conservan. Sin pruebas, se cambian sin aviso.
- **Borrado.** Solo se borra una ronda sin prácticas ni pruebas. Una clase que ha tenido rondas, aunque se hayan
  borrado, no se puede borrar.
- **Rondas sin verbos.** Una ronda no empezada que se queda sin verbos por una desactivación se conserva, marcada
  como sin verbos; no admite práctica ni prueba hasta que se le añada alguno. No se avisa al profesor.
- **Ayudas.** El profesor puede partir de los verbos y del máximo de otra ronda de la clase (no de sus fechas), ver qué
  verbos son nuevos en cada ronda (los que no están en ninguna ronda anterior, la que empieza antes) y buscar en el
  catálogo sin distinguir acentos.
- **Alumno.** Ve las rondas ya empezadas de su clase activa y sus verbos, no las no empezadas ni las sin verbos.

#### Consecuencias de la decisión

- Bueno, porque el profesor corrige errores sin perder el trabajo de los alumnos por descuido.
- Bueno, porque las notas guardadas de una ronda siempre corresponden a su lista actual de verbos.
- Malo, porque un cambio de verbos borra las pruebas de todos los alumnos de la ronda, aunque se confirme.
- Malo, porque el profesor no sabe que una ronda se ha quedado sin verbos hasta que la ve en su lista.
- Neutral, porque cambiar las fechas o los verbos de una ronda cambia qué verbos son nuevos en las demás.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 (rondas); E04
- Relacionadas: ADR-N-0014, ADR-N-0017

## ADR-N-0019: Criterios de corrección: proporción de palabras, errores leves y corrección con IA

- **Estado:** Sustituida por ADR-N-0029
- **Fecha:** 2026-12-10
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

Al redactar las historias de E05 quedaban por concretar los criterios de corrección: cuánto se descuenta por un error
leve de escritura (pendiente desde ADR-N-0002), si un acento mal puesto es un error leve o una respuesta incorrecta
(pendiente desde ADR-N-0016), cómo se puntúan las palabras que faltan o sobran en una forma, cómo se muestra la nota y
cómo se comporta la corrección con IA (ADR-N-0005).

### Opciones consideradas

Para el descuento de un error leve:

1. La palabra vale la mitad (0,5).
2. La palabra vale 0,75.
3. La palabra vale 0,25.

Para un acento que falta, que sobra o equivocado:

1. Error leve, con el mismo descuento.
2. Siempre incorrecto.
3. Error leve, con un descuento propio.

Para las palabras de más en una forma:

1. La misma regla de proporción que las que faltan.
2. Si sobran palabras, la forma vale 0.

Para la corrección con IA:

1. Recordar su decisión para la misma respuesta del mismo verbo.
2. Preguntarle cada vez.

### Resultado de la decisión

Opciones elegidas: «la mitad», «error leve con el mismo descuento», «la misma regla de proporción» y «preguntar cada
vez», porque mantienen una única regla fácil de entender para todos los casos y distinguen el despiste de la confusión
real. Los criterios quedan así:

- **Mayúsculas y espacios.** No se tienen en cuenta las mayúsculas ni los espacios de sobra.
- **Otra forma del mismo verbo.** Si la respuesta es exactamente otra forma del mismo verbo (p. ej. el pasado en el
  lugar del participio), vale 0 y se indica qué forma se ha escrito, aunque se parezca a un error leve.
- **Proporción de palabras.** Una forma vale las palabras acertadas (como máximo, las que pide) dividido por el mayor
  entre las palabras que pide y las que escribe el alumno. Las dos alternativas de una forma cuentan como una sola
  palabra. El orden de las palabras no importa y se pueden separar con espacios, barras o comas.
- **Traducción.** Se compara la respuesta entera: si el alumno escribe varias traducciones, no coincide con ninguna y
  vale 0.
- **Errores leves de escritura.** Una tecla vecina (la de al lado en la misma fila o una de las dos que la tocan en la
  fila de arriba o en la de abajo), una letra que falta, una que sobra o dos letras seguidas cambiadas de orden. La
  palabra vale la mitad. Se admite uno solo por palabra en las formas y uno solo en toda la traducción.
- **Acentos y diéresis.** Un acento o una diéresis que falta, que sobra o equivocado es un error leve, con el mismo
  descuento, y cuenta como el único error leve admitido.
- **Nota.** Se muestra como un número entero redondeado y se guarda la nota exacta.
- **Corrección con IA.** Acepta un sinónimo o una traducción del verbo en cualquier idioma, salvo el inglés (el idioma
  del verbo que se pregunta). Se le pregunta cada vez que hay que corregir, también al volver a corregir una prueba, sin
  recordar sus decisiones. Si no responde, la traducción se corrige sin ella (vale 0), sin aviso. Solo se le envían el
  verbo y la respuesta, nunca datos del alumno.

#### Consecuencias de la decisión

- Bueno, porque un despiste o una falta de ortografía puntúa en parte, siempre con su aviso.
- Bueno, porque escribir varias respuestas a la vez no sube la nota.
- Malo, porque, al no recordar las decisiones de la IA, la misma respuesta puede corregirse distinto en dos momentos, y
  cada corrección de una traducción dudosa tiene coste.
- Malo, porque si la IA no responde, una traducción válida vale 0 y el alumno no sabe por qué.
- Neutral, porque sin las prioridades 2 y 3 del plazo los errores leves, los acentos y los sinónimos valen 0.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 (corrección y puntuación) y 6 (pendiente de decidir); E05
- Relacionadas: ADR-N-0001, ADR-N-0002, ADR-N-0005, ADR-N-0016

## ADR-N-0020: Práctica seguida: la plataforma propone los verbos y el alumno elige la pista

- **Estado:** Sustituida por ADR-N-0033
- **Fecha:** 2026-12-10
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

El PRD decía que, en la práctica, el alumno elige el verbo y la forma que se le da como pista. Al redactar las
historias de E06 había que concretar cómo se practica: si el alumno elige cada verbo o la plataforma se los propone, en
qué orden, cuándo se elige la pista, qué cuenta como una práctica y cómo se presentan las tarjetas de los verbos.
Además, ninguna historia fijaba en qué orden se muestran los verbos de una ronda, y a las rondas de las clases
anteriores del alumno solo se llega desde el historial (E08), que se implementa después.

### Opciones consideradas

Para elegir los verbos de la práctica:

1. El alumno elige cada verbo y su pista, y vuelve a la lista para elegir otro.
2. El alumno elige el verbo y la pista, con una opción de pasar al siguiente verbo con una pista al azar.
3. El alumno solo elige la pista (o «al azar») y la plataforma le propone los verbos de la ronda hasta que decide parar.

Para el orden en que se proponen los verbos:

1. Al azar, sin repetir ninguno hasta que han salido todos.
2. Totalmente al azar.
3. El orden de la ronda.

Para el orden de los verbos de una ronda:

1. Alfabético, por el infinitivo.
2. Primero los verbos nuevos de la ronda y después los demás.
3. El orden en que los añade el profesor.

Para el verbo por el que se empieza cada práctica:

1. El siguiente al último que se practicó en esa ronda, con la opción de empezar desde el principio.
2. Siempre el primero.
3. El alumno elige cada vez entre continuar o empezar desde el principio.

Para qué cuenta como una práctica:

1. Cada verbo corregido con al menos una forma respondida; cada repetición cuenta.
2. Cualquier verbo corregido, aunque esté todo en blanco.
3. Una vez por verbo y día.

### Resultado de la decisión

Opciones elegidas: «el alumno solo elige la pista», «el orden de la ronda», «alfabético», «el siguiente al último que se
practicó» y «al menos una forma respondida», porque hacen la práctica rápida y continua, garantizan que se repasan todos
los verbos aunque se practique a ratos y hacen que el número de prácticas refleje el estudio real. La práctica queda
así:

- **Tarjetas.** Los verbos de una ronda se muestran como tarjetas con la imagen, las tres formas y la traducción, todo a
  la vista. Para comprobar si se los sabe, el alumno practica.
- **Orden de los verbos.** Los verbos de una ronda se muestran y se practican en orden alfabético del infinitivo.
- **Pista.** Al empezar, el alumno elige la forma que se le da como pista: infinitivo, pasado simple, participio,
  traducción o «al azar» (una distinta en cada verbo). Vale para toda la práctica: para cambiarla, para y vuelve a
  empezar.
- **Verbos.** El alumno no elige los verbos: la plataforma se los propone uno tras otro, en el orden de la ronda, y al
  llegar al último vuelve a empezar, hasta que el alumno decide parar. Al parar vuelve a la ronda, sin resumen ni nota.
- **Continuación.** Cada práctica de una ronda continúa por el verbo siguiente al último que el alumno practicó en ella,
  en cualquier dispositivo; si quiere, puede empezar desde el principio.
- **Práctica.** Cuenta como una práctica de la ronda cada verbo que se corrige con al menos una forma respondida; si lo
  deja todo en blanco, se corrige pero no cuenta. Cada repetición cuenta otra vez. Solo se guarda el alumno, la ronda, el
  verbo y la fecha y la hora, no las respuestas.
- **Clases anteriores.** Se puede practicar en las rondas de las clases anteriores del alumno, pero se llega a ellas
  desde el historial (E08).

#### Consecuencias de la decisión

- Bueno, porque el alumno practica seguido, sin volver a la lista después de cada verbo.
- Bueno, porque quien practica un rato cada vez acaba repasando todos los verbos de la ronda.
- Bueno, porque enviar un verbo en blanco para ver las respuestas no infla el número de prácticas.
- Malo, porque el alumno no puede practicar un verbo concreto que le cuesta: tiene que esperar a que le toque.
- Malo, porque, en orden alfabético, el alumno puede llegar a recordar las respuestas por la posición del verbo y no por
  el verbo.
- Neutral, porque hasta que se implemente E08 no se practica en las rondas de las clases anteriores.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 (práctica) y 6 (supuestos); E06; orden de los verbos de una ronda que ve el alumno (E04-HU08)
- Relacionadas: ADR-N-0018, ADR-N-0019

## ADR-N-0021: La corrección con IA pasa a una épica propia (E09) y solo actúa sobre lo incorrecto

- **Estado:** Aceptada
- **Fecha:** 2026-12-10
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

La corrección con IA (traducción aceptada por la IA) era la última historia de E05, junto a la corrección con los datos
existentes. Mezclarlas hacía que E05 dependiera de un servicio externo, con coste y que no siempre responde igual, aunque
la IA es la parte menos prioritaria y condicional del plazo. Había que decidir dónde vive y cuándo interviene.

### Opciones consideradas

1. Mantener la corrección con IA dentro de E05.
2. Separarla en una épica propia, que solo actúa cuando la corrección de E05 ha dado la respuesta por incorrecta.

### Resultado de la decisión

Opción elegida: «una épica propia que solo actúa sobre lo incorrecto», porque deja la corrección de E05 determinista y
reduce las consultas a la IA a lo que el código no ha podido corregir.

- La corrección con IA pasa a la nueva épica E09 — Corrección con IA. E05-HU07 pasa a E09-HU01 y queda «Pendiente de
  revisar».
- La IA solo se consulta si la traducción queda **incorrecta** tras la corrección de E05, es decir, sin error leve de
  escritura ni de acento. Una respuesta correcta o parcialmente correcta no se consulta.
- La IA solo puede cambiar una traducción incorrecta a correcta. Lo que se corrige con los datos existentes queda
  determinista.
- Sigue siendo solo para la traducción. Si la IA no responde, la traducción vale 0, como en E05.
- El acceso con Google, que era E09 (ADR-N-0013), pasa a ser E10. Sigue siendo la última épica en implementarse y E09 va
  antes. Sus reglas no cambian.
- Los ADR anteriores no se modifican: donde ADR-N-0013 dice «E09» (Google) debe leerse «E10», y donde ADR-N-0019 dice
  «E05-HU07», «E09-HU01».

#### Consecuencias de la decisión

- Bueno, porque la corrección de E05 es determinista y se puede implementar y validar sin el servicio de IA.
- Bueno, porque solo se paga la IA por lo que el código no ha podido corregir.
- Bueno, porque la IA se puede sacar del plazo sin afectar a E05.
- Malo, porque una traducción incorrecta puede corregirse distinto en dos momentos, al no recordarse lo que decidió la IA
  (ya asumido en ADR-N-0019).
- Neutral, porque cambia la numeración de las épicas y hay que leer los ADR anteriores con la equivalencia anterior.

### Más información

- Sustituye a: —
- Ámbito: PRD, 7 (épicas) y 8; E05, E09 y E10
- Relacionadas: ADR-N-0005, ADR-N-0013, ADR-N-0019

## ADR-N-0022: La prueba se responde verbo a verbo, con detalle de errores al terminar, y se descarta si no se envía a tiempo

- **Estado:** Aceptada
- **Fecha:** 2026-12-10
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

Al redactar las historias de E07 había que decidir cómo se hace la prueba, qué ve el alumno al terminarla y qué pasa con
una prueba que no llega a enviarse, que la ronda deja de estar activa o que el administrador modifica un verbo mientras
se hace.

### Opciones consideradas

1. Prueba de una sola pantalla, solo con la nota al terminar.
2. Prueba verbo a verbo, con la nota y el detalle de los errores al terminar.
3. Permitir retomar una prueba a medias o contarla como hecha.

### Resultado de la decisión

Opción elegida: «verbo a verbo, con nota y detalle de errores al terminar», porque da al alumno lo que necesita para
repasar y deja la nota máxima y el historial limpios.

- La prueba se responde de un verbo en uno, en tarjetas como las de la práctica, en orden aleatorio, pudiendo ir hacia
  delante y hacia atrás. No hay corrección intermedia.
- Solo cuenta una prueba que el alumno envía. Una prueba abandonada o a medias se descarta y no se puede retomar.
- Al enviarla se corrige con los criterios de E05 y el catálogo vigente en ese momento (no el de cuando empezó) y el
  alumno ve su nota y el detalle de sus errores, agrupados por verbo. Ese detalle solo se ve al terminar; consultarlo
  después queda fuera de alcance.
- Se guardan las respuestas de cada prueba, a diferencia de la práctica, porque tiene nota y hay que poder volver a
  corregirla.
- Si la ronda ya no está activa, o el profesor ha cambiado sus verbos, cuando el alumno envía la prueba, esta se descarta
  y se le informa. El aviso en tiempo real a los alumnos conectados queda para una épica final, E11, fuera del MVP.
- La pista de cada verbo puede ser también la traducción (se muestra la primera del catálogo).
- Se puede enviar la prueba con verbos sin responder, tras un aviso: lo no respondido vale 0.
- Al modificar un verbo, se vuelven a corregir las pruebas ya hechas con él y su nota puede subir o bajar (sin avisar
  al alumno, y sin conservar la nota anterior).

#### Consecuencias de la decisión

- Bueno, porque el alumno ve qué verbos fallar y por qué, sin perder el carácter de examen.
- Bueno, porque la nota máxima y el historial solo cuentan pruebas completas.
- Malo, porque quien se queda sin tiempo o pierde la conexión pierde lo respondido: tiene que empezar otra prueba.
- Malo, porque, sin el aviso en tiempo real, un alumno puede responder una prueba entera y enterarse al enviarla de que
  no contará.
- Neutral, porque la nota de una prueba ya hecha puede cambiar después, al corregirse el catálogo.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 (prueba) y 7 (épicas); E07 y E11
- Relacionadas: ADR-N-0002, ADR-N-0014, ADR-N-0019

## ADR-N-0023: Seguimiento e historial: vistas del alumno y del profesor

- **Estado:** Aceptada
- **Fecha:** 2026-12-10
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

Al redactar las historias de E08 había que decidir a dónde va el alumno al entrar (también si no tiene clase activa o es
a la vez profesor), cómo ve el profesor los resultados, qué pasa con los alumnos dados de baja y cómo se muestra la nota
máxima.

### Opciones consideradas

1. Solo vista por ronda para el profesor, y mensaje sin historial para el alumno sin clase.
2. Vistas por ronda y por alumno, y el alumno sin clase activa ve sus clases pasadas.
3. Mostrar siempre a los alumnos dados de baja y la nota máxima con decimales.

### Resultado de la decisión

Opción elegida: «vistas por ronda y por alumno, con el historial siempre accesible», porque responde a «¿se usó esta
ronda?» y a «¿cuánto estudia este alumno?» con el mismo dato.

- Al entrar, el alumno va a su clase activa. Si no tiene ninguna, ve un mensaje y la lista de sus clases pasadas. Quien es
  profesor y alumno a la vez entra en su clase activa como alumno.
- El alumno ve de cada ronda sus prácticas, sus pruebas y su nota máxima, y puede abrir las rondas de sus clases pasadas
  (finalizadas o de las que lo dieron de baja) para repasar y practicar, pero no para hacer pruebas.
- El profesor ve los resultados por ronda (una fila por alumno) y por alumno (una fila por ronda), solo con datos de uso.
  Los alumnos dados de baja se ocultan por defecto y se pueden mostrar.
- La nota máxima se muestra como número entero; si no hay pruebas, se indica «sin pruebas», no 0.
- Un alumno dado de baja ve las rondas empezadas de su antigua clase en el momento de consultar, incluidas las que se
  creen después de su baja.
- Se muestran totales de prácticas y pruebas, y cuántos alumnos han practicado en una ronda.

#### Consecuencias de la decisión

- Bueno, porque el profesor dispone de la métrica de uso del piloto sin pantallas de informes.
- Bueno, porque el alumno nunca se queda sin acceso a su historial.
- Malo, porque dos vistas del profesor duplican parte de la consulta.
- Neutral, porque un alumno de baja puede practicar en rondas creadas después de su baja.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 (seguimiento e historial), 7 y 8; E08
- Relacionadas: ADR-N-0007, ADR-N-0017, ADR-N-0020, ADR-N-0022

## ADR-N-0025: El mantenimiento del catálogo se aplaza: primera fase con un catálogo fijo precargado

- **Estado:** Aceptada
- **Fecha:** 2026-12-21
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

E02 incluía consultar, dar de alta, modificar, desactivar y borrar verbos, y sus imágenes, antes de las rondas. Para
practicar y hacer pruebas basta con tener los verbos, no con mantenerlos, y el plazo hasta la puesta en producción es de
6 semanas.

### Opciones consideradas

1. Implementar E02 completa antes de las demás épicas.
2. Una primera fase con el catálogo fijo y precargado, y la consulta y la edición del catálogo en una épica propia (E12),
   después de E09 y antes de E10.
3. Las dos fases dentro de E02.

### Resultado de la decisión

Opción elegida: «primera fase con el catálogo fijo y el mantenimiento en E12», porque libera tiempo del plazo de 6
semanas para las épicas de prioridad 1.

- E02 se queda con el catálogo precargado (E02-HU09) y lo que las demás épicas necesitan para usarlo.
- E02-HU01 a E02-HU08 pasan a E12. También pasan a E12 E04-HU07 (ronda que se queda sin verbos) y E07-HU06 (volver a
  corregir las pruebas al modificar un verbo), que solo ocurren al desactivar o modificar verbos.
- Hasta E12, para corregir un verbo precargado el cambio lo hace el equipo de desarrollo y llega con una nueva versión
  de la plataforma.
- El catálogo precargado trae, con la propia versión, las imágenes de los verbos que la tienen. La imagen sigue siendo
  opcional: un verbo puede llevarla o no. Esto cambia lo que decía ADR-N-0014 (catálogo precargado sin imágenes). Se
  añadió a este ADR el mismo día de su aceptación, antes de incorporarlo a la rama principal, por decisión del
  responsable de producto.

#### Consecuencias de la decisión

- Bueno, porque las rondas, la práctica y la prueba no esperan al mantenimiento del catálogo.
- Malo, porque hasta E12 el administrador no puede consultar ni corregir el catálogo, ni gestionar sus imágenes.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 (catálogo de verbos), 6 y 7; E02 (E02-HU09); E04; E07; E12
- Relacionadas: ADR-N-0013, ADR-N-0014, ADR-N-0021

## ADR-N-0026: La gestión de cursos se aplaza: primera fase con un curso de pruebas

- **Estado:** Aceptada
- **Fecha:** 2026-12-21
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

E03 incluía que el profesor creara y gestionara sus cursos y alumnos desde la plataforma, antes de las rondas. Para que
los alumnos practiquen y hagan pruebas basta con tener un curso con alumnos, y el plazo hasta la puesta en producción es
de 6 semanas.

### Opciones consideradas

1. Implementar E03 completa antes de las demás épicas.
2. Una primera fase con un curso de pruebas y alumnos de pruebas que trae la propia versión de la plataforma, y la
   gestión de cursos en una épica propia (E13), después de E12 y antes de E10.

### Resultado de la decisión

Opción elegida: «primera fase con un curso de pruebas y la gestión de cursos en E13», porque libera tiempo del plazo de 6
semanas para las épicas de prioridad 1.

- E03 se queda con el curso de pruebas (E03-HU14). Su profesor es la cuenta administradora inicial, que recibe también
  el perfil de profesor; los alumnos de pruebas los trae la propia versión.
- E03-HU01 a E03-HU13 pasan a E13. También pasan a E13 E08-HU03 y E08-HU04 (cursos pasados del alumno), que solo
  existen al finalizar un curso o dar de baja a un alumno.

#### Consecuencias de la decisión

- Bueno, porque las rondas, la práctica, la prueba y el seguimiento no esperan a la gestión de cursos.
- Malo, porque hasta E13 solo se trabaja con el curso de pruebas y sus alumnos.

### Más información

- Sustituye a: —
- Ámbito: PRD, 4.1 (cursos), 6 y 7; E03 (E03-HU14); E08; E13
- Relacionadas: ADR-N-0007, ADR-N-0017, ADR-N-0025

## ADR-N-0027: Rondas: edición, borrado, verbos desactivados y rondas sin verbos

- **Estado:** Sustituida por ADR-N-0028
- **Fecha:** 2026-12-30
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

Al retrasar el inicio de una ronda ya empezada, esta vuelve a no empezada y puede conservar verbos desactivados, que las
rondas sin empezar no deben tener. Puede tener ya prácticas y pruebas. ADR-N-0018 no contemplaba este caso.

### Opciones consideradas

1. Al quitar los verbos desactivados, conservar las prácticas y las pruebas.
2. Borrar las pruebas, como en cualquier otro cambio de la lista de verbos.

### Resultado de la decisión

Opción elegida: «conservar las prácticas y las pruebas», y borrarlas solo si la ronda se queda sin verbos. Se mantiene
el resto de ADR-N-0018:

- **Datos de la ronda.** Nombre libre, único en el curso; fechas de día completo, inicio y fin incluidos, con el fin no
  anterior al inicio; varias rondas pueden solaparse y no hay duración mínima ni máxima. El máximo de verbos de la
  prueba es opcional (sin él, entran todos). El profesor no puede guardar una ronda sin verbos.
- **Cambios.** El nombre, las fechas y el máximo se cambian siempre, sin perder nada salvo en el caso de una ronda que
  se queda sin verbos. Cambiar los verbos (añadir o quitar) de una ronda con pruebas borra todas sus pruebas, con aviso
  de cuántas y de cuántos alumnos, y solo si el profesor confirma; las prácticas se conservan. Sin pruebas, se cambian
  sin aviso.
- **Verbos desactivados.** Si una ronda vuelve a no empezada, se le quitan, avisando antes al profesor, que debe
  confirmar.
- **Borrado.** Solo se borra una ronda sin prácticas ni pruebas. Un curso que ha tenido rondas, aunque se hayan borrado,
  no se puede borrar.
- **Rondas sin verbos.** Una ronda no empezada que se queda sin verbos se conserva, marcada como sin verbos, y pierde
  sus prácticas y pruebas; no admite práctica ni prueba hasta que se le añada alguno. Si la causa es una desactivación,
  no se avisa al profesor, pero sí al administrador de que se borrarán.
- **Ayudas.** El profesor puede partir de los verbos y del máximo de otra ronda del curso (no de sus fechas), ver qué
  verbos son nuevos en cada ronda (los que no están en ninguna ronda anterior, la que empieza antes) y buscar en el
  catálogo sin distinguir acentos.
- **Alumno.** Ve las rondas ya empezadas de su curso activo y sus verbos, no las no empezadas ni las sin verbos.

#### Consecuencias de la decisión

- Bueno, porque retrasar una fecha no hace perder las pruebas mientras la ronda conserve algún verbo.
- Malo, porque una ronda así puede tener notas hechas con una lista de verbos distinta de la actual.
- Malo, porque las prácticas y pruebas de una ronda que se queda sin verbos no se pueden recuperar.

### Más información

- Sustituye a: ADR-N-0018
- Ámbito: PRD, 4.1 (rondas); E04 (E04-HU04, E04-HU05); E06 (E06-HU03); E12 (E12-HU06, E12-HU09)
- Relacionadas: ADR-N-0014, ADR-N-0017

## ADR-N-0028: Rondas: edición, borrado con actividad, verbos desactivados y rondas sin verbos

- **Estado:** Aceptada
- **Fecha:** 2026-12-30
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

ADR-N-0027 solo permitía borrar una ronda sin prácticas ni pruebas, y un curso que había tenido rondas no se podía
borrar. El profesor debe poder borrar una ronda aunque tenga actividad.

### Opciones consideradas

1. Borrar solo las rondas sin actividad; las demás se bloquean cambiando sus fechas.
2. Borrar cualquier ronda, advirtiendo antes de lo que se pierde y de que se puede bloquear cambiando sus fechas.

### Resultado de la decisión

Opción elegida: «borrar cualquier ronda con advertencia», porque el profesor debe poder borrarla aunque tenga actividad.
Se mantiene el resto de ADR-N-0027:

- **Datos de la ronda.** Nombre libre, único en el curso; fechas de día completo, inicio y fin incluidos, con el fin no
  anterior al inicio; varias rondas pueden solaparse y no hay duración mínima ni máxima. El máximo de verbos de la
  prueba es opcional (sin él, entran todos). El profesor no puede guardar una ronda sin verbos.
- **Cambios.** El nombre, las fechas y el máximo se cambian siempre, sin perder nada salvo en el caso de una ronda que
  se queda sin verbos. Cambiar los verbos (añadir o quitar) de una ronda con pruebas borra todas sus pruebas, con aviso
  de cuántas y de cuántos alumnos, y solo si el profesor confirma; las prácticas se conservan. Sin pruebas, se cambian
  sin aviso.
- **Verbos desactivados.** Si una ronda vuelve a no empezada, se le quitan, avisando antes al profesor, que debe
  confirmar.
- **Borrado.** Se puede borrar cualquier ronda, junto con sus prácticas y pruebas. Si tiene actividad, antes se advierte
  de cuántas se van a borrar y de que se puede bloquear cambiando sus fechas. Un curso cuyas rondas se han borrado
  todas se puede borrar si cumple las demás condiciones.
- **Rondas sin verbos.** Una ronda no empezada que se queda sin verbos se conserva, marcada como sin verbos, y pierde
  sus prácticas y pruebas; no admite práctica ni prueba hasta que se le añada alguno. Si la causa es una desactivación,
  no se avisa al profesor, pero sí al administrador de que se borrarán.
- **Ayudas.** El profesor puede partir de los verbos y del máximo de otra ronda del curso (no de sus fechas), ver qué
  verbos son nuevos en cada ronda (los que no están en ninguna ronda anterior, la que empieza antes) y buscar en el
  catálogo sin distinguir acentos.
- **Alumno.** Ve las rondas ya empezadas de su curso activo y sus verbos, no las no empezadas ni las sin verbos.

#### Consecuencias de la decisión

- Bueno, porque el profesor puede quitar cualquier ronda.
- Bueno, porque retrasar una fecha no hace perder las pruebas mientras la ronda conserve algún verbo.
- Malo, porque las prácticas y pruebas de una ronda borrada o que se queda sin verbos no se pueden recuperar.
- Malo, porque una ronda con el inicio retrasado puede tener notas hechas con una lista de verbos distinta de la actual.

### Más información

- Sustituye a: ADR-N-0027
- Ámbito: PRD, 4.1 (cursos y rondas); E04 (E04-HU04 a E04-HU06); E06 (E06-HU03); E12 (E12-HU06, E12-HU09); E13 (E13-HU10)
- Relacionadas: ADR-N-0014, ADR-N-0017 (cambia su regla de que un curso que ha tenido rondas no se puede borrar; el resto
  sigue vigente)

## ADR-N-0029: Criterios de corrección: puntuación por palabra escrita y más errores leves

- **Estado:** Sustituida por ADR-N-0030
- **Fecha:** 2026-12-30
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

Al revisar los casos límite de E05 antes de implementarla, los criterios de ADR-N-0019 no resolvían cuánto vale una
forma con dos alternativas cuando una está bien y la otra mal, ni qué pasa con otras diferencias leves al escribir.

### Opciones consideradas

Para una forma con dos alternativas, una bien escrita y la otra con un error leve:

1. Puntuar cada palabra escrita (3/4 de punto).
2. Tratar toda la forma como un error leve (1/2 punto).

### Resultado de la decisión

Opción elegida: «puntuar cada palabra escrita», porque si el alumno escribe de más se le puntúa según lo que ha
escrito. Los criterios quedan así:

- **Mayúsculas, espacios y signos.** No se tienen en cuenta las mayúsculas, los espacios de sobra ni la puntuación
  final. Los distintos tipos de apóstrofo son el mismo y el punto volado se puede escribir como un punto.
- **Otra forma del mismo verbo.** Vale 0 y se indica qué forma se ha escrito, aunque se parezca a un error leve. Si
  coincide con varias, se indica la primera: infinitivo, pasado simple y participio.
- **Proporción de palabras.** Una forma vale la suma de lo que valen las palabras acertadas dividido por el mayor entre
  las palabras que pide y las que escribe el alumno. Las dos alternativas bien escritas valen 1; si escribe de más o
  alguna está mal, se puntúa cada palabra escrita. Las palabras se separan con espacios, barras, comas, «o» u «or», en
  cualquier orden.
- **Traducción.** Se compara la respuesta entera: si el alumno escribe varias traducciones, vale 0.
- **Errores leves de escritura.** Una tecla vecina (la de al lado en la misma fila o una de las dos que la tocan en la
  fila de arriba o en la de abajo), una letra que falta, una que sobra o dos letras seguidas cambiadas de orden. En la
  traducción también lo es un espacio, guion, apóstrofo o punto volado que falta, que sobra o cambiado. La palabra vale
  la mitad. Se admite uno solo por palabra en las formas y uno solo en toda la traducción, y ninguno en una respuesta de
  una sola letra.
- **Acentos, diéresis, «ñ» y «ç».** Un acento o una diéresis que falta, que sobra o equivocado, y una «n» por «ñ» o una
  «c» por «ç» (o al revés), son un error leve, con el mismo descuento, y cuentan como el único admitido.
- **Nota.** Se muestra como un número entero redondeado y se guarda la nota exacta.
- **Corrección con IA.** Acepta un sinónimo o una traducción del verbo en cualquier idioma, salvo el inglés. Se le
  pregunta cada vez que hay que corregir, sin recordar sus decisiones. Si no responde, la traducción se corrige sin ella,
  sin aviso. Solo se le envían el verbo y la respuesta, nunca datos del alumno.

#### Consecuencias de la decisión

- Bueno, porque un despiste o una falta de ortografía puntúa en parte, siempre con su aviso.
- Bueno, porque escribir varias respuestas a la vez no sube la nota.
- Malo, porque, al no recordar las decisiones de la IA, la misma respuesta puede corregirse distinto en dos momentos, y
  cada corrección de una traducción dudosa tiene coste.
- Malo, porque si la IA no responde, una traducción válida vale 0 y el alumno no sabe por qué.
- Neutral, porque sin las prioridades 2 y 3 del plazo los errores leves, los acentos y los sinónimos valen 0.

### Más información

- Sustituye a: ADR-N-0019
- Ámbito: PRD, 4.1 (corrección y puntuación); E05
- Relacionadas: ADR-N-0001, ADR-N-0002, ADR-N-0005, ADR-N-0016

## ADR-N-0030: Criterios de corrección sin mensajes que expliquen el resultado

- **Estado:** Aceptada
- **Fecha:** 2026-12-30
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

Los criterios vigentes (ADR-N-0029) indicaban al alumno el motivo de cada resultado. Antes de implementar E05 se ha
decidido que no es necesario que la corrección devuelva esos mensajes.

### Opciones consideradas

1. Dar el estado, los puntos y la respuesta correcta.
2. Dar solo los puntos y la respuesta correcta.

### Resultado de la decisión

Opción elegida: «el estado, los puntos y la respuesta correcta», porque no es necesario un mensaje con el resultado de la
corrección. Los criterios quedan así:

- **Resultado.** De cada respuesta se da su estado (correcta, parcialmente correcta, incorrecta o sin responder), sus
  puntos y la respuesta correcta, sin mensajes que expliquen el resultado.
- **Mayúsculas, espacios y signos.** No se tienen en cuenta las mayúsculas, los espacios de sobra ni la puntuación
  final. Los distintos tipos de apóstrofo son el mismo y el punto volado se puede escribir como un punto.
- **Otra forma del mismo verbo.** Vale 0, aunque se parezca a un error leve.
- **Proporción de palabras.** Una forma vale la suma de lo que valen las palabras acertadas dividido por el mayor entre
  las palabras que pide y las que escribe el alumno. Las dos alternativas bien escritas valen 1; si escribe de más o
  alguna está mal, se puntúa cada palabra escrita. Las palabras se separan con espacios, barras, comas, «o» u «or», en
  cualquier orden.
- **Traducción.** Se compara la respuesta entera: si el alumno escribe varias traducciones, vale 0.
- **Errores leves de escritura.** Una tecla vecina (la de al lado en la misma fila o una de las dos que la tocan en la
  fila de arriba o en la de abajo), una letra que falta, una que sobra o dos letras seguidas cambiadas de orden. En la
  traducción también lo es un espacio, guion, apóstrofo o punto volado que falta, que sobra o cambiado. La palabra vale
  la mitad. Se admite uno solo por palabra en las formas y uno solo en toda la traducción, y ninguno en una respuesta de
  una sola letra.
- **Acentos, diéresis, «ñ» y «ç».** Un acento o una diéresis que falta, que sobra o equivocado, y una «n» por «ñ» o una
  «c» por «ç» (o al revés), son un error leve, con el mismo descuento, y cuentan como el único admitido.
- **Nota.** Se muestra como un número entero redondeado y se guarda la nota exacta.
- **Corrección con IA.** Acepta un sinónimo o una traducción del verbo en cualquier idioma, salvo el inglés. Se le
  pregunta cada vez que hay que corregir, sin recordar sus decisiones. Si no responde, la traducción se corrige sin ella,
  sin aviso. Solo se le envían el verbo y la respuesta, nunca datos del alumno.

#### Consecuencias de la decisión

- Neutral, porque el alumno ve si ha acertado y la respuesta correcta, pero no el motivo del error.
- Bueno, porque escribir varias respuestas a la vez no sube la nota.
- Malo, porque, al no recordar las decisiones de la IA, la misma respuesta puede corregirse distinto en dos momentos, y
  cada corrección de una traducción dudosa tiene coste.
- Malo, porque si la IA no responde, una traducción válida vale 0.
- Neutral, porque sin las prioridades 2 y 3 del plazo los errores leves, los acentos y los sinónimos valen 0.

### Más información

- Sustituye a: ADR-N-0029
- Ámbito: PRD, 3 y 4.1 (práctica, corrección y puntuación); E05; E06-HU02; E07-HU04; E09-HU01
- Relacionadas: ADR-N-0001, ADR-N-0002 (deja de aplicarse su aviso; el resto sigue vigente), ADR-N-0005, ADR-N-0016

## ADR-N-0031: Las letras que se confunden por su forma son un error leve

- **Estado:** Aceptada
- **Fecha:** 2026-12-30
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

Los errores leves de escritura (ADR-N-0030) solo admiten una letra cambiada por otra si sus teclas son vecinas. Quedan fuera
confusiones habituales en personas con dislexia, como *b* y *d*, que tampoco significan que el alumno no se sepa el verbo.

### Opciones consideradas

1. Añadir solo *b/d*.
2. Añadir las letras que se confunden por su forma: *b/d*, *p/q*, *b/p* y *n/u*.
3. Añadir también las que se confunden por su sonido (*d/t*, *c/g*) y las vocales parecidas (*a/e*, *e/i*).

### Resultado de la decisión

Opción elegida: «las letras que se confunden por su forma», porque son confusiones visuales y no de conocimiento. Las
vocales y *d/t* son justo lo que se evalúa en los verbos irregulares (*begin / began / begun*, *send / sent*).

Cambiar una letra por la otra de su par, en cualquiera de los dos sentidos, es un error leve más, con las reglas de
ADR-N-0030: la palabra vale la mitad y cuenta como el único admitido. Se aplica a todos los alumnos.

#### Consecuencias de la decisión

- Bueno, porque una confusión habitual en la dislexia no da toda la respuesta por mala.
- Bueno, porque no hace falta saber qué alumnos tienen dislexia.

### Más información

- Sustituye a: — (amplía los errores leves de escritura de ADR-N-0030, que sigue vigente)
- Ámbito: PRD, 3 y 4.1 (corrección y puntuación); E05-HU05
- Relacionadas: ADR-N-0002, ADR-N-0030

## ADR-N-0032: Las grafías que se confunden por su sonido son un error leve

- **Estado:** Aceptada
- **Fecha:** 2026-12-30
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

Además de las letras que se confunden por su forma (ADR-N-0031), hay grafías que se confunden por su sonido: *c*, *ç*,
*s* y *ss*, y *ñ* con *ny* o *n*.

### Opciones consideradas

1. Error leve en las formas en inglés y en la traducción.
2. Error leve solo en la traducción.

### Resultado de la decisión

Opción elegida: «en las formas en inglés y en la traducción», como el resto de errores leves de escritura.

Confundir *c*, *ç*, *s* y *ss* entre sí, o *ñ* con *ny* o *n*, en cualquier sentido, es un solo error leve, con las
reglas de ADR-N-0030.

#### Consecuencias de la decisión

- Neutral, porque también en inglés una respuesta como «cent» por *sent* vale la mitad.

### Más información

- Sustituye a: — (amplía los errores leves de escritura de ADR-N-0030 y ADR-N-0031, que siguen vigentes)
- Ámbito: PRD, 4.1 (corrección y puntuación); E05-HU05; E05-HU06
- Relacionadas: ADR-N-0002, ADR-N-0030, ADR-N-0031

## ADR-N-0033: Práctica seguida que siempre continúa donde se dejó

- **Estado:** Aceptada
- **Fecha:** 2026-12-31
- **Decisores:** Responsable de producto (Enric Miralles)

### Contexto y planteamiento del problema

ADR-N-0020 dejaba empezar la práctica desde el principio de la ronda porque no se contaba con una visualización de las
tarjetas aparte de la práctica. Ahora el alumno entra directamente en las tarjetas al abrir una ronda (E06-HU01) y puede
repasar en ellas todos sus verbos.

### Opciones consideradas

1. Continuar por el verbo siguiente al último practicado, con la opción de empezar desde el principio (ADR-N-0020).
2. Continuar siempre por el verbo siguiente al último practicado.

### Resultado de la decisión

Opción elegida: «continuar siempre por el verbo siguiente al último practicado», porque para volver a ver los verbos ya
están las tarjetas y no hace falta reempezar la práctica.

Se mantiene el resto de ADR-N-0020, con estos cambios:

- **Continuación.** El alumno no elige por qué verbo empieza. Si nunca ha practicado en la ronda, empieza por el primero.
- **Tarjetas.** Se ven de una en una, y la misma tarjeta se usa en la práctica y en la prueba, con campos que completar.
- **Imagen.** Si el verbo la tiene, se ve siempre en las tarjetas y en la práctica, y nunca en la prueba.
- **Cursos pasados.** Son de solo consulta: se ven sus tarjetas, pero no se practica en ellos.

#### Consecuencias de la decisión

- Bueno, porque el alumno puede repasar los verbos en las tarjetas sin reempezar la práctica.
- Neutral, porque en la práctica la imagen puede ayudar a acertar la traducción.

### Más información

- Sustituye a: ADR-N-0020
- Ámbito: PRD, 4.1 (práctica y prueba); E06; E07-HU02; E13-HU15
- Relacionadas: ADR-N-0022, ADR-N-0026

## ADR-N-nnnn: <Título breve de la decisión>

- **Estado:** Propuesta <!-- Propuesta | Aceptada | Rechazada | Sustituida por ADR-N-nnnn -->
- **Fecha:** <aaaa-mm-dd>
- **Decisores:** <personas o rol que deciden>

### Contexto y planteamiento del problema

<!-- Qué necesidad de negocio obliga a decidir, en pocas líneas y en lenguaje no técnico. -->

### Opciones consideradas

1. <opción 1>
2. <opción 2>

### Resultado de la decisión

Opción elegida: «<opción>», porque <justificación en lenguaje no técnico>.

#### Consecuencias de la decisión

<!-- Qué cambia para usuarios, procesos o alcance, en viñetas cortas. -->

- Bueno, porque <consecuencia positiva>.
- Malo, porque <consecuencia negativa que se acepta>.

### Pros y contras de las opciones

<!-- Opcional: solo si se discutieron. Una subsección por opción. -->

#### <opción 1>

- Bueno, porque <ventaja>.
- Malo, porque <inconveniente>.

### Más información

- Sustituye a: — / ADR-N-nnnn
- Ámbito: <épicas o historias afectadas: E01, E01-HU02...>
- Relacionadas: <ADR-N-nnnn, ADR-T-nnnn>
````
