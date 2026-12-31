# PRD — Irregular Verbs

<!-- Documento de producto en lenguaje no técnico. Reglas en docs/documentacion.md. -->

| Campo | Valor |
|---|---|
| Versión | 0.32 |
| Estado | Borrador |
| Responsable de producto | Enric Miralles |
| Última actualización | 2026-12-31 |

## 1. Encuadre del problema

En la asignatura de inglés de ESO, los alumnos memorizan los verbos irregulares de forma incremental. Tienen el
listado completo de verbos y cada semana el profesor indica cuáles se añaden a lo que hay que saber; algunas semanas
no se añade ninguno, para consolidar lo aprendido, y en algún momento se puede empezar de cero sin los verbos
anteriores. En el aula se les evalúa así: de cada verbo se da una forma (infinitivo, pasado simple, participio o la
traducción) y el alumno completa las demás.

Hoy no hay ninguna herramienta de estudio para esto: cada alumno estudia con el listado en papel y algunos se hacen
sus propias tarjetas. Esto tiene tres consecuencias:

- El alumno no sabe si domina los verbos hasta que hace la prueba en el aula.
- Repasar los verbos de las semanas anteriores depende de la constancia de cada uno.
- El profesor no sabe cuánto se practica en casa.

El caso es real. Se empieza con un piloto (un profesor y un alumno) y, si funciona, se podría ampliar a un curso,
después a un centro y, más adelante, ofrecerlo a otros centros.

## 2. Usuarios y estado actual

| Perfil | Quién es | Cómo lo resuelve hoy | Qué necesita |
|---|---|---|---|
| Alumno | Estudiante de ESO (menor de edad) con la cuenta de correo de su centro | Listado en papel; algunos hacen tarjetas a mano | Practicar los verbos que le tocan, desde cualquier dispositivo, y saber cómo va antes de la prueba en el aula |
| Profesor | Docente de inglés que organiza el estudio semanal de su curso | Indica en clase los verbos de la semana; no sabe quién estudia en casa | Preparar las rondas de su curso y ver si los alumnos usan la herramienta |
| Administrador | Quien mantiene la plataforma (en el piloto, el mismo profesor) | — | Mantener el catálogo de verbos y las cuentas, y dar de alta a los profesores |

Ser alumno no es un perfil: es alumno cualquier usuario que tenga un curso asignado. Por eso una misma persona puede
ser profesor y alumno a la vez; por ejemplo, para comprobar lo que ve un alumno.

## 3. Propuesta de valor

- **Para el alumno.** Practica los verbos que le tocan, cuando quiere y desde cualquier dispositivo, en las mismas
  condiciones que la prueba del aula. Recibe la corrección al momento, con la respuesta correcta, y una nota orientativa.
  Cada verbo se presenta como una tarjeta con sus tres formas, la traducción y una imagen que ayuda a recordarlo.
- **Una corrección que distingue el despiste de no saberse el verbo.** Este es el elemento diferencial:
  - Se aceptan las respuestas alternativas válidas.
  - Un error leve de escritura (*b* por *v*, *b* por *d*, una *o* en lugar de *oo*, dos letras cambiadas de orden) cuenta en parte
    en vez de dar toda la respuesta por mala. La herramienta aplica su propio criterio de
    puntuación, independiente del que use cada profesor en el aula.
  - Si es posible, se reconocen sinónimos y traducciones al otro idioma.
- **Pensada para un entorno bilingüe.** La traducción vale en castellano o en catalán, indistintamente, sea cual sea
  el idioma en que se usa la plataforma.
- **Para el profesor.** Organiza el estudio semanal de su curso en rondas y ve cuánto practica cada alumno y su mejor
  nota, para decidir si vale la pena mantener la herramienta.
- **No es evaluativa.** Las notas son orientativas, para el alumno, y no tienen valor académico.

## 4. Alcance

### 4.1 Incluido

**Acceso y cuentas**
- Nadie se registra por su cuenta. Los únicos perfiles son administrador y profesor, que asigna un administrador: ser
  alumno no es un perfil, es tener un curso asignado.
- Puede haber varios administradores. La instalación crea el administrador inicial y cualquier administrador puede dar
  el perfil de administrador a una cuenta que ya existe, sea o no de un profesor o de un alumno, o quitárselo a otro
  administrador, también al inicial. Nadie puede quitarse a sí mismo el perfil de administrador ni desactivar su propia
  cuenta, así que siempre queda al menos un administrador.
- El administrador crea las cuentas, con un correo de cualquier dominio, de una de estas dos formas:
  - **por invitación:** la plataforma genera una contraseña temporal al azar, la envía por correo y la persona tiene
    que cambiarla en su siguiente acceso;
  - **con contraseña permanente:** el administrador fija la contraseña y no se envía ningún correo con ella.
- Todas las cuentas tienen una contraseña propia de la plataforma. Hasta que se implemente el acceso con Google (la
  última épica), solo hay cuentas locales: se entra con el correo y la contraseña, con los mismos perfiles
  (administrador y profesor).
- Al crear una cuenta, el administrador elige si es un usuario normal o si además es profesor. Si el correo ya tiene
  cuenta, no se crea otra: si se ha elegido «profesor», se le añade el perfil a la cuenta existente; si no, o si ya era
  profesor, se muestra una advertencia y no cambia nada. El administrador también puede quitar el perfil de profesor.
- El profesor da de alta a sus alumnos por invitación desde su curso, o añade a su curso a alguien que ya tiene cuenta.
- No se avisa a nadie cuando a una cuenta existente se le añade el perfil de profesor o de administrador o un curso.
- Quien olvida su contraseña la recupera por correo desde la página de inicio de sesión; no se envía otro correo
  mientras el anterior siga vigente. Si no puede recibir correos, el administrador le fija una contraseña nueva.
- Tras varios intentos con una contraseña incorrecta, no se puede entrar con contraseña durante un tiempo; el
  administrador (y el profesor, para sus alumnos) puede levantar ese bloqueo antes. Además, el administrador (y el
  profesor, para sus alumnos) puede desactivar una cuenta: no se puede entrar hasta que se reactive. Los dos pueden
  reactivarla.
- Las cuentas no se eliminan: dar de baja a alguien es desactivar su cuenta, que conserva sus datos, sus cursos y sus
  resultados. Un administrador no puede gestionar su propia cuenta (solo cambia su contraseña desde «Mi cuenta» y, desde la edición de su cuenta, corrige su nombre y apellidos y puede
  darse o quitarse el perfil de profesor), pero sí las de los demás administradores, como cualquier otra.
- Las acciones que cambian cómo se entra en una cuenta (desactivarla, restablecer o fijar su contraseña, exigir su
  cambio, cambiar su correo o quitarle el perfil de profesor o de administrador) cierran al momento sus sesiones abiertas. La contraseña
  exige al menos 6 caracteres y nada más.
- En «Mi cuenta», cada persona solo puede cambiar su contraseña. El resto de la gestión de las cuentas la hace el
  administrador, que también puede cambiar el correo de una cuenta, salvo lo que el profesor puede hacer con los alumnos
  de sus cursos activos: corregir su nombre y sus apellidos, y desactivar, reactivar y desbloquear su cuenta.
- Confirmar el correo es un ajuste de cada instalación: si está activado, las cuentas nuevas y las que cambian de correo
  no pueden entrar hasta confirmarlo; mientras tanto ven una página de cuenta pendiente de activación desde la que
  pueden reenviar el correo cuando el anterior haya caducado. El idioma de los correos que envía la plataforma también es un ajuste de cada
  instalación.
- La plataforma está en castellano y catalán, y se puede usar en el móvil, la tableta y el ordenador.

**Acceso con Google (la última épica en implementarse)**
- Mientras no se implementa, el acceso con Google no se activa en ninguna instalación.
- Si está activado el acceso con la cuenta de Google del centro, quien tiene cuenta con el mismo correo puede entrar con
  ella sin usar la contraseña: no se le pide la contraseña ni su cambio obligatorio, y el bloqueo temporal de la
  contraseña no se lo impide. Cada instalación puede limitarlo a uno o varios dominios de correo del centro; el correo
  de invitación de las cuentas de esos dominios les indica que pueden entrar con su cuenta de Google.
- Cuando una cuenta de Google (con Google vinculado o con un correo de un dominio de Google habilitado) cambia,
  recupera o restablece su contraseña, se le indica que es la contraseña de acceso a la plataforma, no la de Google.
- Si alguien entra con Google y no tiene cuenta en la plataforma, la plataforma solo le muestra un mensaje que le indica
  que no tiene cuenta y que, si cree que debería tenerla, hable con su profesor. No se le crea ninguna cuenta, no se avisa
  a nadie y no se guarda ninguna solicitud: es la propia persona quien habla con su profesor.
- En «Mi cuenta», cada persona puede vincular su cuenta de Google, pero no desvincularla. Desactivar una cuenta quita
  su vinculación con Google, y el correo de una cuenta con Google vinculado no se puede cambiar.

**Catálogo de verbos (administrador)**
- Hay un único catálogo para toda la plataforma. Cada verbo tiene su infinitivo, su pasado simple, su participio, una
  o varias traducciones válidas y, opcionalmente, una imagen de uso libre. No puede haber dos verbos con el mismo
  infinitivo.
- Cada verbo tiene una sola traducción principal, que es la que se muestra como respuesta correcta, pero se acepta
  cualquiera de ellas. El orden de las demás no importa y no se indica a qué idioma pertenece cada una.
- Una forma puede tener dos palabras que hay que dar las dos (p. ej. *was / were*), o dos alternativas de las que vale
  cualquiera (p. ej. *learnt / learned*), marcadas como opcionales. Esto ya viene indicado en el catálogo.
- Una instalación nueva trae el catálogo precargado, con las formas y las traducciones en castellano y catalán y las
  imágenes de los verbos que la tienen.
- En una primera fase el catálogo es fijo: no se puede consultar ni modificar desde la plataforma, y para corregir un
  verbo el cambio llega con una nueva versión de la plataforma. El mantenimiento del catálogo por el administrador y la
  consulta de los profesores, que se describen a continuación, llegan con E12, después de E09 ([ADR-N-0025](adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)).
- El administrador da de alta, modifica, desactiva y borra verbos:
  - una modificación se aplica en todas las rondas y, si cambia las formas o las traducciones, se recalculan las notas
    de las pruebas ya hechas con ese verbo;
  - un verbo desactivado no se puede añadir a las rondas; las rondas ya empezadas lo conservan y las que no han empezado
    lo pierden;
  - solo se puede borrar un verbo que no está en ninguna ronda.
- Los profesores consultan el catálogo (solo los verbos activos), pero no lo modifican.

**Cursos**
- En una primera fase hay un único curso de pruebas, con un conjunto de alumnos de pruebas, que trae la propia versión
  de la plataforma, sin gestión de cursos. Su profesor es la cuenta administradora inicial, que recibe también el perfil
  de profesor. La gestión de cursos que se describe a continuación llega con E13, después de E12 ([ADR-N-0026](adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)).
- El profesor crea sus cursos, con un nombre que no repite entre los suyos, y decide qué alumnos tiene cada uno. Solo
  puede borrar un curso que nunca ha tenido alumnos y no tiene rondas.
- Un alumno solo está en un curso activo a la vez, pero conserva los cursos de años anteriores. Si ya está en otro
  curso activo, no se le puede añadir a uno nuevo: quien lleva ese curso tiene que darlo de baja antes.
- Dar de baja a un alumno de un curso no borra nada: el alumno lo conserva como curso pasado y el profesor sigue viendo
  sus resultados.
- El profesor ve el nombre, los apellidos, el correo y la situación de la cuenta de sus alumnos. Con los de sus cursos
  activos, salvo las cuentas de profesores y administradores, corrige el nombre y los apellidos y desactiva, reactiva y
  desbloquea su cuenta.
- Al terminar el año escolar, el profesor da el curso por finalizado: sus rondas dejan de admitir pruebas y sus alumnos quedan
  libres para otro curso activo. Si se equivoca, puede reabrirlo.
- El administrador consulta todos los cursos y puede pasar un curso a otro profesor. No se puede quitar el perfil de
  profesor a quien tiene cursos activos.

**Rondas (profesor)**
- En cada curso, el profesor crea, edita y borra rondas. Para cada ronda decide:
  - las fechas entre las que está activa;
  - la lista completa de verbos, que normalmente acumula los de las rondas anteriores pero no tiene por qué;
  - el número máximo de verbos de la prueba, que es opcional (sin él, entran todos).
- Cada ronda tiene un nombre, que no se repite en su curso, y fechas de día completo, inicio y fin incluidos. Siempre
  tiene al menos un verbo. Puede haber varias rondas activas a la vez, aunque se solapen.
- El profesor puede crear una ronda partiendo de los verbos y del máximo de otra de su curso, y ve qué verbos son
  nuevos en cada ronda.
- El nombre, las fechas y el máximo se cambian siempre. Cambiar los verbos de una ronda con pruebas las borra (las
  prácticas se conservan), con aviso y confirmación.
- Una ronda se puede borrar aunque tenga actividad: antes se advierte de lo que se perderá y de que se puede bloquear
  cambiando sus fechas.
- Los verbos desactivados en el catálogo salen de las rondas sin empezar. Una ronda que se queda sin verbos se conserva,
  sin prácticas ni pruebas, y no admite ninguna hasta que se le añada alguno.
- El alumno ve las rondas ya empezadas de su curso activo y sus verbos.

**Práctica (alumno)**
- Se puede practicar con los verbos de cualquier ronda del curso activo: las activas y las ya pasadas. Los cursos
  pasados (finalizados o de baja) son de solo consulta.
- Al abrir una ronda, el alumno ve sus verbos como tarjetas, de una en una y en orden alfabético, con la imagen, las tres
  formas y la traducción a la vista. El profesor los ve en una lista. La misma tarjeta se usa en la práctica y en la
  prueba, con campos que completar.
- El alumno elige la forma que se le da como pista (o «al azar») y la plataforma le propone los verbos de la ronda uno
  tras otro, en orden alfabético, hasta que decide parar. Cada vez continúa por el verbo siguiente al último que
  practicó en esa ronda. Las rondas de los cursos anteriores se consultan desde el historial.
- Si el verbo tiene imagen, se ve siempre en las tarjetas y en la práctica.
- La corrección es inmediata, antes de pasar al verbo siguiente, con las mismas reglas que la prueba: se indica si cada
  respuesta es correcta, parcialmente correcta, incorrecta o sin responder y se muestra la respuesta correcta, sin
  explicar el motivo.

**Prueba (alumno)**
- Solo se puede hacer en las rondas activas, sin límite de tiempo y tantas veces como se quiera.
- Se hace verbo a verbo, en la misma tarjeta que la práctica y en orden aleatorio. El alumno puede ir hacia delante y
  hacia atrás y cambiar sus respuestas hasta enviarla, no hay corrección intermedia y no se ve la imagen del
  verbo.
- Solo cuenta una prueba que se envía: una prueba abandonada o a medias se descarta y no se puede retomar.
- Verbos que entran:
  - si la ronda tiene tantos verbos como el máximo o menos, entran todos;
  - si tiene más, entran todos los verbos nuevos de la ronda (los que no salían en ninguna ronda anterior del curso)
    y el resto se completa con una selección aleatoria, distinta en cada prueba.
- De cada verbo se da una forma al azar como pista y el alumno completa las demás.
- De cada verbo, la pista puede ser cualquiera de sus formas o la traducción.
- Al enviarla, se corrige con el catálogo vigente en ese momento y el alumno ve su nota en porcentaje (de 0 a 100) y el
  detalle de sus errores, agrupados por verbo. El detalle solo se ve al terminar la prueba. Si en el momento
  de enviarla la ronda ya no está activa, o el profesor ha cambiado sus verbos o la ha borrado, la prueba se descarta.
- Se guarda el resultado de cada prueba, con las respuestas, para poder ver la evolución.

**Corrección y puntuación**
- Cada forma que hay que completar vale un punto. La nota final es el porcentaje sobre el total.
- No se tienen en cuenta las mayúsculas ni los espacios de sobra. Si la respuesta es otra forma del mismo verbo (p. ej.
  el pasado en el lugar del participio), vale 0.
- Si una forma tiene dos palabras obligatorias y el alumno solo da una, puntúa en proporción a las que faltan (0,5 si
  da 1 de 2). Si da más palabras de las que pide la forma, se descuenta en la misma proporción. El orden de las
  palabras no importa.
- La traducción es correcta si coincide con cualquiera de las del catálogo, en castellano o en catalán. Se compara la
  respuesta entera: varias traducciones a la vez no se dan por buenas.
- La corrección distingue las palabras con acento de las que no lo llevan (p. ej. «reir» no es igual a «reír»). Las
  búsquedas de la plataforma (cuentas, catálogo...), en cambio, no distinguen los acentos.
- Un error leve de escritura cuenta como parcialmente correcto y la palabra vale la
  mitad. Son errores leves: una tecla vecina, una letra que se confunde con otra por su forma (*b/d*, *p/q*, *b/p* y
  *n/u*), grafías que se confunden por su sonido (*c*, *ç*, *s* y *ss*; *ñ*, *ny* y *n*), una letra que falta, una que
  sobra, dos letras cambiadas de orden y un acento o una diéresis que falta, que sobra o equivocado. En la traducción
  también lo es un espacio o un signo mal puesto. Se admite uno solo por palabra en las formas y uno solo en
  toda la traducción.
- La nota se muestra como un número entero redondeado.
- **Condicional según el plazo:** solo para la traducción y solo cuando la respuesta no es correcta ni es un error leve
  de escritura, un servicio de IA comprueba si es un sinónimo o una traducción del verbo en cualquier idioma salvo el
  inglés. En ese caso, se da por correcta. Si la IA no responde, la traducción se corrige sin ella.
- Si el administrador modifica las formas o las traducciones de un verbo, se vuelven a corregir las pruebas ya hechas
  con él y su nota puede subir o bajar.

**Seguimiento e historial**
- Al entrar, quien solo es alumno va directamente a su curso activo; el profesor y el administrador pasan antes por
  «Mis cursos». Desde el curso puede consultar las rondas pasadas y los cursos
  finalizados. De cada ronda ve los verbos, el número de prácticas y de pruebas y su nota máxima.
- Si el alumno no tiene curso activo, ve un mensaje y sus cursos pasados. Los cursos pasados, también aquellos de los que lo dieron de baja, son de solo consulta: ve sus resultados y
  los verbos de sus rondas, pero ni practica ni hace pruebas en ellas.
- El profesor ve, para cada alumno y ronda, el número de prácticas, el número de pruebas y la nota máxima, por ronda y
  por alumno. Los alumnos dados de baja se ocultan por defecto y se pueden mostrar. La nota máxima es un número entero
  y, sin pruebas, se indica «sin pruebas».

### 4.2 Fuera de alcance

- Que los alumnos o los profesores se registren por su cuenta.
- Avisar al profesor o al administrador de que alguien sin cuenta ha intentado entrar, o pedir acceso desde la
  plataforma.
- Notificar a una persona que ya tenía cuenta cuando se le añade el perfil de profesor o un curso.
- Que cada persona edite sus datos, cambie su correo, desvincule su cuenta de Google o elimine su cuenta desde «Mi
  cuenta».
- Eliminar cuentas: se desactivan.
- Varios centros.
- Que cada profesor tenga su propio catálogo de verbos.
- Distinguir las traducciones por idioma.
- Hacer pruebas en las rondas que ya no están activas.
- Consultar más tarde el detalle de las pruebas ya hechas (solo se ve al terminar la prueba) y gráficas de evolución. Es una mejora futura.
- El tiempo dedicado y los verbos que más falla cada alumno o el curso. Son deseables para una versión posterior.
- Practicar solo los verbos en los que el alumno se ha equivocado en una prueba («practicar errores»). Es una posible
  mejora futura.
- Avisar en tiempo real a los alumnos conectados de que una ronda deja de estar activa: queda para una épica posterior al MVP (E11).
- Gamificación, rankings, notificaciones y recordatorios, exportación de notas, repetición espaciada, vocabulario que
  no sean verbos irregulares, otros idiomas y una aplicación nativa.
- Cualquier uso de las notas con valor académico.

## 5. Métricas de éxito

| Objetivo | Cómo se mide | Valor esperado |
|---|---|---|
| Puesta en marcha a tiempo | Plataforma en producción con el alcance mínimo (cursos, rondas, práctica y prueba) | En 6 semanas como máximo |
| Uso durante el piloto | Rondas que tienen alguna práctica | Todas las rondas |
| Aprendizaje durante el piloto | Evolución de la nota de las pruebas dentro de cada ronda (semana) | Tendencia ascendente |
| Uso al ampliar a un curso | Porcentaje de alumnos que practican cada semana | Pendiente de fijar al ampliar |
| Utilidad para el profesor | El profesor decide mantener la herramienta a partir de los datos de uso | Se mantiene después del piloto |

En el piloto, estos datos se consultan directamente de los resultados guardados; no se necesita ninguna pantalla de
informes.

## 6. Supuestos y restricciones

**Supuestos**
- Los alumnos tienen la cuenta de correo del centro y la usan para acceder.
- El catálogo llega precargado y el responsable de producto revisa su listado antes de la puesta en producción; también
  aporta las imágenes precargadas; a partir de E12, el administrador añade las que faltan cuando puede. Las imágenes son
  de uso libre.
- Un verbo es nuevo en una ronda si no aparecía en ninguna ronda anterior del mismo curso.
- Si los verbos nuevos de una ronda superan el máximo de la prueba, se elige al azar entre ellos.
- Cuenta como una práctica cada verbo que se le corrige al alumno en la práctica con al menos una forma respondida;
  si lo repite, cuenta otra vez.
- Cuando la pista es la traducción, se muestra la traducción principal del catálogo.
- En una forma con dos alternativas opcionales, vale cualquiera de las dos, y dar las dos no resta.

**Restricciones**
- Plazo máximo de 6 semanas hasta la puesta en producción. Orden de prioridad: (1) cuentas locales, cursos, rondas,
  práctica, prueba y seguimiento; (2) tolerancia a los errores de escritura; (3) corrección con IA; (4) mantenimiento del
  catálogo de verbos (consulta y edición); (5) gestión de cursos; (6) acceso con la cuenta de Google del centro.
- Los alumnos son menores de edad. Solo se guarda lo necesario y el profesor solo ve los datos de uso y las notas.
  Para ampliar más allá del piloto hace falta la autorización del centro para tratar los datos de sus alumnos.

**Riesgos**

| Riesgo | Impacto | Cómo se mitiga |
|---|---|---|
| El alcance no cabe en las 6 semanas | No se llega a producción a tiempo | Prioridad fijada; el acceso con Google y, después, la gestión de cursos, el mantenimiento del catálogo y la corrección con IA son lo primero que sale del alcance |
| **Riesgo asumido:** la tolerancia a errores da por buena en parte una confusión real | El alumno puede creer que domina el verbo cuando no es así | Se asume a propósito: la herramienta tiene su propio criterio de puntuación, que no depende del que se use en el aula (donde un profesor también puede dar por medio bien un error ortográfico o tipográfico). Siempre se muestra el error y se descuenta una parte de la nota |
| La corrección con IA tiene coste, depende de un servicio externo y no siempre responde igual | Notas que no se pueden reproducir, o un coste inesperado | Solo como último paso y solo para la traducción |
| **Riesgo asumido en las cuentas:** la contraseña temporal de una invitación no caduca; quien conozca el correo de otra persona puede mantener bloqueado su acceso con contraseña; algunos mensajes (bloqueo temporal, cuenta inactiva, enlace ya enviado) revelan que un correo tiene cuenta | Acceso a una cuenta nueva por error en el correo, molestias a una persona, saber quién tiene cuenta | Una cuenta nueva no contiene datos sensibles; el administrador puede restablecer la contraseña y desbloquear la cuenta |
| Un piloto con un solo alumno | No permite concluir que la herramienta mejore el aprendizaje | El piloto valida que funciona; el efecto en el aprendizaje se mide al ampliar a un curso |

**Pendiente de decidir**
- El porcentaje de alumnos que practican cada semana que se considerará un éxito al ampliar a un curso.

## 7. Épicas

Las épicas se agrupan por capacidades del producto. El detalle y sus historias están en el
[índice de épicas](epicas/README.md).

| Épica | Capacidad | Prioridad del plazo |
|---|---|---|
| [E01 — Acceso y cuentas](epicas/E01-acceso-y-cuentas/epica.md) | Quién entra y cómo, con cuentas locales | 1 |
| [E02 — Catálogo de verbos](epicas/E02-catalogo-de-verbos/epica.md) | El contenido común, fijo y precargado | 1 |
| [E03 — Cursos](epicas/E03-cursos/epica.md) | Un curso de pruebas con sus alumnos | 1 |
| [E04 — Rondas](epicas/E04-rondas/epica.md) | Planificar el estudio | 1 |
| [E05 — Corrección y puntuación](epicas/E05-correccion-y-puntuacion/epica.md) | Decidir si una respuesta es correcta y cuánto vale | 1; errores de escritura, 2 |
| [E06 — Práctica](epicas/E06-practica/epica.md) | Estudiar sin nota | 1 |
| [E07 — Prueba](epicas/E07-prueba/epica.md) | Autoevaluarse | 1 |
| [E08 — Seguimiento e historial](epicas/E08-seguimiento-e-historial/epica.md) | Ver el progreso | 1 |
| [E09 — Corrección con IA](epicas/E09-correccion-con-ia/epica.md) | Aceptar traducciones válidas que el catálogo no recoge, solo cuando la corrección ha dado incorrecto | 3 |
| [E12 — Mantenimiento del catálogo](epicas/E12-mantenimiento-del-catalogo/epica.md) | Mantener el catálogo (consulta, edición e imágenes) y que los profesores lo consulten | 4 |
| [E13 — Gestión de cursos](epicas/E13-gestion-de-cursos/epica.md) | Organizar a los alumnos en cursos desde la plataforma y conservar los cursos pasados | 5 |
| [E10 — Acceso con Google](epicas/E10-acceso-con-google/epica.md) | Entrar con la cuenta de Google del centro | 6 (la última del plazo) |
| [E11 — Avisos en tiempo real](epicas/E11-avisos-en-tiempo-real/epica.md) | Avisar a los alumnos conectados de que una ronda deja de estar activa | Fuera del MVP |

El idioma (castellano y catalán) y el uso en el móvil, la tableta y el ordenador no son una épica: los cumple cada
historia.

## 8. Historial de cambios

| Versión | Fecha | Cambio | Decisión relacionada |
|---|---|---|---|
| 0.1 | 2026-12-04 | Versión inicial, a partir de la definición del producto con su responsable | [ADR-N-0001](adr-negocio.md#adr-n-0001-traducción-válida-en-cualquier-idioma-de-la-plataforma), [ADR-N-0002](adr-negocio.md#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura), [ADR-N-0003](adr-negocio.md#adr-n-0003-alta-de-cuentas-sin-autorregistro), [ADR-N-0005](adr-negocio.md#adr-n-0005-corrección-por-pasos-con-la-ia-como-último-recurso) |
| 0.2 | 2026-12-04 | Distribución en épicas por capacidades (sección 7) | — |
| 0.3 | 2026-12-09 | Acceso y cuentas detallados al redactar las historias de E01: dos formas de alta, el alumno no es un perfil, mensaje a quien entra con Google sin cuenta (solo un mensaje, sin avisar a nadie), dominios de Google, bloqueo temporal y cuentas inactivas, «Mi cuenta» mínima | [ADR-N-0006](adr-negocio.md#adr-n-0006-alta-de-cuentas-por-invitación-o-con-contraseña-permanente), [ADR-N-0007](adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil), [ADR-N-0008](adr-negocio.md#adr-n-0008-cuenta-mínima-y-desactivación-de-cuentas) |
| 0.4 | 2026-12-09 | Todas las cuentas tienen contraseña propia y el acceso con Google no depende de ella; el bloqueo temporal solo afecta a la contraseña; confirmar el correo pasa a ser un ajuste de la instalación; el administrador puede cambiar el correo de una cuenta | [ADR-N-0009](adr-negocio.md#adr-n-0009-contraseña-propia-en-todas-las-cuentas-y-acceso-con-google-independiente-de-ella) |
| 0.5 | 2026-12-09 | Revisión de coherencia de E01: «Mi cuenta» sin desvincular Google, el profesor reactiva a sus alumnos, el administrador fija contraseñas y reenvía la confirmación del correo, página de cuenta pendiente de activación, sin reenvíos mientras el enlace siga vigente, solo el administrador inicial, el correo de una cuenta con Google vinculado no se cambia | — |
| 0.6 | 2026-12-09 | Revisión de casos límite de E01: las cuentas no se eliminan (se desactivan), el administrador no gestiona su propia cuenta, acciones que cierran las sesiones, contraseña de al menos 6 caracteres y riesgos asumidos en las cuentas | — |
| 0.7 | 2026-12-10 | El acceso con Google sale de E01 y pasa a E09, la última épica en implementarse; hasta entonces solo hay cuentas locales, con los mismos perfiles | [ADR-N-0013](adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse) |
| 0.8 | 2026-12-10 | Catálogo de verbos detallado al redactar las historias de E02: catálogo precargado sin imágenes, imagen opcional, infinitivo único, borrar solo los verbos sin uso, desactivar (las rondas empezadas lo conservan y las no empezadas lo pierden), modificar con recálculo de las notas y consulta del profesor | [ADR-N-0014](adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos) |
| 0.9 | 2026-12-10 | Las búsquedas no distinguen las palabras con o sin acento; la corrección sí las distingue | [ADR-N-0016](adr-negocio.md#adr-n-0016-los-acentos-en-las-búsquedas-y-en-la-corrección) |
| 0.10 | 2026-12-10 | Puede haber varios administradores: un administrador da el perfil a otra cuenta y lo quita a otros administradores, pero no a sí mismo, y no puede desactivar su propia cuenta | [ADR-N-0015](adr-negocio.md#adr-n-0015-varios-administradores) |
| 0.11 | 2026-12-10 | Cursos detallados al redactar las historias de E03: un solo curso activo por alumno (sin moverlo de uno a otro sin su profesor), la baja conserva todo, reabrir y borrar cursos, el profesor corrige el nombre y desactiva, reactiva y desbloquea a sus alumnos, y el administrador consulta todos los cursos y los pasa a otro profesor | [ADR-N-0017](adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor) |
| 0.12 | 2026-12-10 | Rondas detalladas al redactar las historias de E04: nombre y fechas de día completo, máximo de la prueba opcional, partir de otra ronda, verbos nuevos, cambiar los verbos borra las pruebas con aviso y confirmación, borrar solo sin actividad y rondas sin verbos | [ADR-N-0018](adr-negocio.md#adr-n-0018-rondas-edición-borrado-y-rondas-sin-verbos) |
| 0.13 | 2026-12-10 | Corrección y puntuación detalladas al redactar las historias de E05: un error leve vale la mitad, los acentos y la diéresis mal puestos son errores leves, regla de proporción para las palabras que faltan o sobran, nota redondeada a un entero y corrección con IA en cualquier idioma, sin recordar sus decisiones | [ADR-N-0019](adr-negocio.md#adr-n-0019-criterios-de-corrección-proporción-de-palabras-errores-leves-y-corrección-con-ia) |
| 0.14 | 2026-12-10 | Práctica detallada al redactar las historias de E06: tarjetas con todo a la vista, verbos de la ronda en orden alfabético, la plataforma propone los verbos y el alumno solo elige la pista, continuar donde se dejó y qué cuenta como una práctica | [ADR-N-0020](adr-negocio.md#adr-n-0020-práctica-seguida-la-plataforma-propone-los-verbos-y-el-alumno-elige-la-pista) |
| 0.15 | 2026-12-10 | La corrección con IA sale de E05 y pasa a la nueva E09, que solo actúa cuando la corrección con los datos existentes da la traducción por incorrecta; el acceso con Google pasa de E09 a E10 | [ADR-N-0021](adr-negocio.md#adr-n-0021-la-corrección-con-ia-pasa-a-una-épica-propia-e09-y-solo-actúa-sobre-lo-incorrecto) |
| 0.16 | 2026-12-10 | Prueba detallada al redactar las historias de E07: verbo a verbo y en orden aleatorio, sin corrección intermedia, nota y detalle de errores por verbo al terminar, descarte de la prueba no enviada o enviada con la ronda caducada, corrección con el catálogo vigente al enviar; el aviso en tiempo real pasa a la nueva E11, fuera del MVP | [ADR-N-0022](adr-negocio.md#adr-n-0022-la-prueba-se-responde-verbo-a-verbo-con-detalle-de-errores-al-terminar-y-se-descarta-si-no-se-envía-a-tiempo) |
| 0.17 | 2026-12-10 | Seguimiento e historial detallados al redactar las historias de E08: el alumno sin curso activo ve sus cursos pasados, resultados por ronda y por alumno para el profesor, alumnos de baja ocultos por defecto y nota máxima entera o «sin pruebas» | [ADR-N-0023](adr-negocio.md#adr-n-0023-seguimiento-e-historial-vistas-del-alumno-y-del-profesor) |
| 0.18 | 2026-12-14 | Edición unificada de la cuenta: datos y perfiles se editan y guardan juntos, y el administrador corrige también su propio nombre y apellidos (E01-HU09, E01-HU14, E01-HU18) | — |
| 0.19 | 2026-12-21 | El mantenimiento del catálogo se aplaza: en una primera fase el catálogo es fijo y precargado (E02), y su consulta y edición pasan a la nueva E12, después de E09 y antes de E10, junto con las rondas que se quedan sin verbos y el recálculo de las pruebas al modificar un verbo | [ADR-N-0025](adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado) |
| 0.20 | 2026-12-21 | La gestión de cursos se aplaza: en una primera fase hay un curso de pruebas con alumnos de pruebas, cuyo profesor es la cuenta administradora inicial (E03), y la gestión de cursos pasa a la nueva E13, después de E12 y antes de E10, junto con los cursos pasados del alumno | [ADR-N-0026](adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas) |
| 0.21 | 2026-12-21 | El catálogo precargado trae las imágenes de los verbos que la tienen, con la propia versión; la imagen sigue siendo opcional | [ADR-N-0025](adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado) |
| 0.22 | 2026-12-21 | Practicar solo los verbos fallados en una prueba queda fuera de alcance, como posible mejora futura | — |
| 0.23 | 2026-12-24 | Las traducciones de un verbo no tienen orden: una sola es la principal, la que se muestra como respuesta correcta y como pista | — |
| 0.24 | 2026-12-28 | Pantalla «Mis cursos»: el profesor y el administrador pasan siempre por ella, aunque también sean alumnos, y quien solo es alumno va directamente a su curso (E04-HU09) | — |
| 0.25 | 2026-12-30 | Rondas: se pueden borrar aunque tengan actividad, tras advertirlo; un curso sin alumnos cuyas rondas se han borrado se puede borrar; una ronda que se queda sin verbos pierde sus prácticas y pruebas | [ADR-N-0028](adr-negocio.md#adr-n-0028-rondas-edición-borrado-con-actividad-verbos-desactivados-y-rondas-sin-verbos) |
| 0.26 | 2026-12-30 | Casos límite de la corrección (E05): más errores leves en la traducción y cada palabra escrita puntúa en las formas con dos alternativas | [ADR-N-0029](adr-negocio.md#adr-n-0029-criterios-de-corrección-puntuación-por-palabra-escrita-y-más-errores-leves) |
| 0.27 | 2026-12-30 | La corrección da el estado, los puntos y la respuesta correcta, sin mensajes que expliquen el resultado | [ADR-N-0030](adr-negocio.md#adr-n-0030-criterios-de-corrección-sin-mensajes-que-expliquen-el-resultado) |
| 0.28 | 2026-12-30 | Las letras que se confunden por su forma (*b/d*, *p/q*, *b/p* y *n/u*) son un error leve de escritura | [ADR-N-0031](adr-negocio.md#adr-n-0031-las-letras-que-se-confunden-por-su-forma-son-un-error-leve) |
| 0.29 | 2026-12-30 | Las grafías que se confunden por su sonido (*c*, *ç*, *s* y *ss*; *ñ*, *ny* y *n*) son un error leve de escritura | [ADR-N-0032](adr-negocio.md#adr-n-0032-las-grafías-que-se-confunden-por-su-sonido-son-un-error-leve) |
| 0.30 | 2026-12-31 | Una misma tarjeta para ver los verbos, practicar y hacer la prueba; el alumno entra directamente en las tarjetas, de una en una, y el profesor conserva la lista | — |
| 0.31 | 2026-12-31 | La imagen del verbo se ve en las tarjetas y en la práctica, nunca en la prueba; la práctica siempre continúa donde se dejó y los cursos pasados son de solo consulta | [ADR-N-0033](adr-negocio.md#adr-n-0033-práctica-seguida-que-siempre-continúa-donde-se-dejó) |
| 0.32 | 2026-12-31 | Alineado con las historias: la prueba también se descarta si el profesor ha cambiado los verbos de la ronda o la ha borrado | [ADR-N-0022](adr-negocio.md#adr-n-0022-la-prueba-se-responde-verbo-a-verbo-con-detalle-de-errores-al-terminar-y-se-descarta-si-no-se-envía-a-tiempo) |
