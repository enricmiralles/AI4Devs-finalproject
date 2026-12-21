> Detalla en esta sección los prompts principales utilizados durante la creación del proyecto, que justifiquen el uso de asistentes de código en todas las fases del ciclo de vida del desarrollo. Esperamos un máximo de 3 por sección, principalmente los de creación inicial o  los de corrección o adición de funcionalidades que consideres más relevantes.
Puedes añadir adicionalmente la conversación completa como link o archivo adjunto si así lo consideras


## Índice

1. [Descripción general del producto](#1-descripción-general-del-producto)
2. [Arquitectura del sistema](#2-arquitectura-del-sistema)
3. [Modelo de datos](#3-modelo-de-datos)
4. [Especificación de la API](#4-especificación-de-la-api)
5. [Historias de usuario](#5-historias-de-usuario)
6. [Tickets de trabajo](#6-tickets-de-trabajo)
7. [Pull requests](#7-pull-requests)

---

## 1. Descripción general del producto

**Prompt 1:**

**Modelo:** claude-opus-5-5 · Effort: high · Modo: plan
**Herramienta:** Claude Code

```
Actúa como product partner escéptico. En el readme (Descripción general del producto) tienes una idea difusa para Irregular Verbs.
Antes de proponer nada, hazme las preguntas que más reducirán la incertidumbre sobre el problema, los usuarios y el alcance. No asumas; pregunta.
Ten en cuenta el estado del repo que acabas de mapear (los verbos, profesores, calses, rondas, no existen).
Una sola iteración: con mis respuestas, continúa sin abrir otra tanda de preguntas.

Quédate a nivel de producto: nada de modelo de datos, esquema, estados internos, endpoints ni latencias, eso se decide más adelante. La separación en épicas y historias de usuario se realizará según el alcance documentado en el PRD.

Cuando esté todo resuleto y te confirme que ya se puede documentar, dejaras escrito el documento prd, incluyendo los puntos actuales.
```

**Prompt 2:**

**Modelo:** claude-opus-5-5 · Effort: high · Modo: auto
**Herramienta:** Claude Code

```
Para cada adr de negocio detectado. Resume contenido y que alternativas consideradas plantearas. No inventes nada. Si no se ha planteado ninguna alternativa, no las inventes.
Trata de ser lo mas conciso y breve posible en los adr.
```



**Prompt 3:**

**Modelo:** claude-opus-5-5 · Effort: high · Modo: auto
**Herramienta:** Claude Code

```
Propon un una distribucion en epicas
Prioriza agrupacion por capabilities.
```

---

## 2. Arquitectura del Sistema

### **2.1. Diagrama de arquitectura:**

**Prompt 1:**

**Modelo:** claude-opus-5-5 · Effort: high · Modo: plan
**Herramienta:** Claude Code

```
Analiza la estructura real de este proyecto. No toques nada todavía.
Mira también la rama `Estructura-código-inicial---Carga-brownfield` para tener ejemplos de como funcionará la carga de datos desde el frontal al servidor.

Primero, identifica si hay algo en la documentación de la arquitectura (readme, agents o carpeta docs/) que no se corresponda con la realidad del proyecto actual.

```



**Prompt 2:**

**Modelo:** claude-opus-5-5 · Effort: high · Modo: auto
**Herramienta:** Claude Code

```
Ahora, genera un diagrama de contenedores estilo C4 con sintxis Mermaid. Guardalo en la seción 2.1 del readme, con un parrafo corto encima.
```


**Prompt 3:**

### **2.2. Descripción de componentes principales:**

**Prompt 1:**

**Prompt 2:**

**Prompt 3:**

### **2.3. Descripción de alto nivel del proyecto y estructura de ficheros**

**Prompt 1:**

**Modelo:** claude-opus-5-5 · Effort: high · Modo: auto
**Herramienta:** Claude Code

```
Analiza la estructura del proyecto. COntrastalo contra lo documentado en docs/documentacion.md, secciones de Estructura y  Documentos
```

**Prompt 2:**

**Modelo:** claude-opus-5-5 · Effort: high · Modo: auto
**Herramienta:** Claude Code

```
En la sección de ADR añade una sección con la excplicación del salto, y motivo de ADR borrados. Debe justificar que en las primeras versiones del harness, el LLM proponia y regisraba como ADR de negocio decisiones propias de las historias de usuario. De ahi que se generaran ADR's excesivos y que no estaban justifcados. Como excepción a la regla se decidió hacer una limpieza y aplicar ajustes en las reglas de los ADR.
```

**Prompt 3:**

### **2.4. Infraestructura y despliegue**

**Prompt 1:**

**Modelo:** claude-opus-5-5 · Effort: high · Modo: auto
**Herramienta:** Claude Code

```
 Redacta un resumen (lo más breve y conciso posible) para explicar el proceso de puesta en marcha del proyecto en un nuevo equipo de desarollo. Debe incluir la configuración del entorno de ejecución, la
  configuración de ficheros de entorno (appsettings), configuración de user-secrets para ejecución en local (mediante .net sdk) o de ficheros .env para ejecución en docker.

  Las instrucciones deben considerar la posible ejecución en entorno linux, Windows o MacOS.

  Tambien incluye las opciones de ejecución desde VS Code con hot reload (local o docker) y desde Visual Studio en Windows.
```

**Prompt 2:**

**Prompt 3:**

### **2.5. Seguridad**

**Prompt 1:**

**Prompt 2:**

**Prompt 3:**

### **2.6. Tests**

**Prompt 1:**

**Modelo:** claude-sonnet-5-5 · Effort: high · Modo: auto
**Herramienta:** Claude Code

```
en el documento readme.md, sección 2.6. Tests, añade una cabecera indicando como ejecutar los tests unitarios, de integracion y e2e. Indica en cada caso si es necesaria alguna configuración de fchero .env y si es necsario arrancar algun entorno docker (en tal caso indica como levantarlo y como pararlo)
```

**Prompt 2:**

**Modelo:** claude-sonnet-5-5 · Effort: high · Modo: auto
**Herramienta:** Claude Code

```
¿Como hacen seed los datos para los tests de Integracion? ¿Cada test genera su propio seed? ¿Y como se queda el entorno en estado limpio?
```

**Prompt 3:**

---

### 3. Modelo de Datos

**Prompt 1:**

```
Quiero definir el modelo de datos completo que va a tener la herramienta. Primero (y sin tocar nada de código) define el modelo de datos necesario completo. Documenta el diagrama en la sección 3.1 del readme, en formato mermais. Y documenta las entidades en la sección 3.2 (incluyentod claves primarias, foráneas y propiedades relevantes). En las entidades de seguridad (usuarios, roles, tokens, openiddct...) incluye detalle mínimo.
```

**Prompt 2:**

```
En los diagramas no incluyas el segundo diagrama para LogDBContext. Son entidades de observabilidad que no deben quedar representadas en el mermaid. Mantenlas en la sección 3.2 como tablas de logs.
En el diagrama mermaid principal de la sección 3.1, no quiero de detalle de autenticación y tablas de usuarios irrelevantes (como tablas de claims, Login Externo, Tokens). Manten en el diagrama únicamente la tabla de usuario y UsuarioRol.
Manten el detalle de estas tablas o entidades en la sección 3.2, con detalle mínimo
```

**Prompt 3:**

```
Las imagenes de los verbos se gesationarán mediante ficheros que se alamcertan en el frontal y se descargaran los clientes mediante llamadas independientes. No se guardarán en la base de datos.
```

---

### 4. Especificación de la API

**Prompt 1:**

**Modelo:** claude-opus-5-5 · Effort: high · Modo: auto
**Herramienta:** Claude Code

```
verifica que swagger sea usable por un usuario interactivo. Que exista una aplicación que permita autenticarse y le redirija all propio swagger con la sesión ya iniciada.
Documenta el funcionamiento de uso en la sección 4 del readme.
```

**Prompt 2:**

```
Partiendo de la definición de épicas e historias de usuario, haz una propuesta de endpoints necesarios para su funcionamiento. Solo esquemática. Agrupalos por entidades, que cuando se implemente se corresponderá a los disntos controladores API que se definirán.
Documentalos de forma esquemática en la sección 4.2 del readme (sin llegar al formato  OpenAPI, que se generará durante la implementación.
Usa una tabla con la entidad / controlador, enpoints necesarios, método, y una breve descripción de datos que recibe y los datos que devuelve)
```

**Prompt 3:**

---

### 5. Historias de Usuario

**Prompt 1:**

**Modelo:** claude-sonnet-5-5 · Effort: high · Modo: auto
**Herramienta:** Claude Code

```
Sin modificar nada todavia. Quiero crear las historias de usuario.  Incluyendo su listado de requerimientos, y criterios  de aceptacion.  Siguiendo el formato de definir historia bajo el formato Como/quiero/para, y los criterios de aceptacion en formato dado/cuando/entonces.

La historia de usuario debe cumplir la checklist invest. 
Siguiendo este criterio, una historia no puede superar 1 o 2 dias de trabajo humano equivalente.

De momento limitate solo a la epica 1 acceso y cuentas, teniendo en cuenta los requerimientos detivados del resto de epicas y documentacion general.

Preguntame sobre posibles dudas funcionales.

Quiero mantener las historias en lenguaje de negocio / no tecnico.
El detalle de implementacion se resolvera en fases posteriores
```

**Prompt 2:**

**Modelo:** claude-sonnet-5-5 · Effort: high · Modo: auto
**Herramienta:** Claude Code

```
En las historias de usuario de la epica E01, busca edge cases no previstos en los criterios de aceptación ya definidos.
```

**Prompt 3:**

**Modelo:** claude-opus-5-5 · Effort: high · Modo: auto
**Herramienta:** Claude Code

```
Historia HU15. cambia que las sesiones se cierran al momento por menos de un minuto (como en historias anteriores). Duda abierta ¿Exigir el cambio (sin cambiar la contraseña) levanta también el bloqueo temporal? No, no lo levanta. Si se hay bloquo temporal es que está intentando acceder con una contraseña incorrecta. Que deba cambiarla no quita que pueda ser un acceso fraudulento de fuerza bruta.

Márcala como validada.
```

---

### 6. Tickets de Trabajo

**Prompt 1:**

**Modelo:** claude-opus-5-5 · Effort: high · Modo: auto
**Herramienta:** Claude Code

```
/openspec-propose E01-HU01 — Iniciar y cerrar sesión con correo y contraseña
```

**Prompt 2:**

**Modelo:** claude-sonnet-5-5 · Effort: high · Modo: auto
**Herramienta:** Claude Code

(Prompt consecutivo a la generación de la propose, y revisión manual de los artefactos generados)

```
aplica esos tres cambios
```

**Prompt 3:**

**Modelo:** claude-sonnet-5-5 · Effort: high · Modo: auto
**Herramienta:** Claude Code

(Prompt consecutivo a la implementación de una historia de usuario con openSpec.)

```
Haz commit sin PR.
Despues, valida, sinroniza y archiva los cambios de openspec. Si no hay error, haz commit de nuevo, y lanza PR contra main
```

---

### 7. Pull Requests

**Prompt 1:**

**Modelo:** claude-sonnet-5-5 · Effort: medium · Modo: auto
**Herramienta:** Claude Code

```
Modifica la norma que provoca que cada PR lance el agente revisor para que cada PR sugiera abrirlo y pida confirmación. Hay cambios que no merecen revisión y consumen tokens.
```

**Prompt 2:**

**Modelo:** claude-sonnet-5-5 · Effort: medium · Modo: auto
**Herramienta:** Claude Code

```
marca tarea 5.2 como marcada.
Despues marca historias como implementadas, y valida y sincroniza cambios de OpenSpec. Por ultimo, lanza PR. Con revisor adversarial
```

**Prompt 3:**
