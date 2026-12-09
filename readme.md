## Índice

0. [Ficha del proyecto](#0-ficha-del-proyecto)
1. [Descripción general del producto](#1-descripción-general-del-producto)
2. [Arquitectura del sistema](#2-arquitectura-del-sistema)
3. [Modelo de datos](#3-modelo-de-datos)
4. [Especificación de la API](#4-especificación-de-la-api)
5. [Historias de usuario](#5-historias-de-usuario)
6. [Tickets de trabajo](#6-tickets-de-trabajo)
7. [Pull requests](#7-pull-requests)

---

## 0. Ficha del proyecto

### **0.1. Tu nombre completo:**

Enric Miralles Andreu

### **0.2. Nombre del proyecto:**

Irregular Verbs

### **0.3. Descripción breve del proyecto:**

Plataforma web que permite a los estudiantes de la asignatura de inglés, practicar y autoevaluarse en la memorización de los verbos irregulares.

No pretende ser una herramienta de evaluación con resultados utilizables a nivel académico. Se trata únicamente de un sistema pensado para facilitar el aprendizaje incremental y que el propio alumno pueda evaluar su evolución y grado de asimilación. Inicialmente se contempla solo para alumnos cuya lengua habitual sea el español o el catalán.

#### Proyecto montado sobre una base de código ya existente:

Se parte de un proyecto base que ya incluye la arquitectura inicial, y las funcionalidades de autenticación. 

**Se usa el proyecto base como punto de partida para simular un proyecto brownfield no documentado**, de forma que el código se importa sin documentación funcional,  (sí contiene instrucciones y reglas de implementación).

Este proyecto base del cual se parte se ha ido generando de forma paralela a la realización de las primeras sesiones del curso AI4Devs de LIDR. Se realizó en paralelo como proyecto de pruebas. Su finalidad era servir como  plantilla reutilizable para otros proyectos basados en la misma arquitectura, stack tecnológico.

El proyecto base del cual se parte implementa un sistema de autenticación completo (basado en cookies de sesión). Además reaprovecha la autenticación ya existente como mecanismo para autenticación en un servidor OpenID Connect (implementado mediante OpenIddict). Esto permite que las apis definidas en el proyecto actual puedan ser expuestas y reaprovechadas por sistemas externos que precisen autenticarse con otros sistemas.
Dado que se pensó la plantilla o carga inicial como proyecto reaprovechable para varios proyectos, ofrece opciones de configuración según necesidades del proyecto (como permitir cuentas locales o no, poder integrarse contra proveedores de identidad externos, requerir validación de email o no, posibilidad de usar 2FA...)




### **0.4. URL del proyecto:**

***TBD***


### 0.5. URL o archivo comprimido del repositorio

> [Github - Fork del curso: https://github.com/enricmiralles/AI4Devs-finalproject](https://github.com/enricmiralles/AI4Devs-finalproject)


---

## 1. Descripción general del producto


### **1.1. Objetivo:**

El propósito del proyecto es facilitar a los alumnos el aprendizaje y memorización incremental de verbos irregulares.

Aporta a los alumnos la capacidad de realizar una autoevaluación (no académica), previa a la realización de las pruebas reales en el aula.

Sigue la metodología de aprendizaje incremental: Hay un conjunto de verbos sobre los que se les evaluará. En este conjunto de verbos cada semana se introducen nuevos verbos en el conjunto a memorizar. 

En clase se les evalúa de forma que se les da alguna forma verbal de cada verbo (Infinitivo, Past Simple, Past Participle, o la traducción), y los alumnos deben completar el resto de formas y/o traducción. 

> A los alumnos les aporta una herramienta para facilitar la autoevaluación y conocer su nivel de aprendizaje.

> A los profesores les aporta la posibilidad de ver la dedicación que cada alumno ha dedicado en casa (más allá del resultado de las pruebas que realicen en clase).

Como punto diferencial respecto otras herramientas de aprendizaje en línea, se quiere estudiar los fallos antes de marcar una opción como incorrecta en caso de que la respuesta del alumno no coincida al 100% con la esperada. A tal efecto se prevé la posibilidad de dejar varios resultados posibles como válidos ya configurados. En caso contrario, se plantea el análisis de la distancia de tecleo, la omisión, adición o transposición de caracteres. En última instancia, en caso de error y solo para las traducciones, se plantea el uso de herramientas de IA para determinar si la palabra introducida es un sinónimo de la esperada o bien si está escrita en otro idioma distinto al previsto (confusión de alumnos bilingües, por ejemplo español-catalán).


### **1.2. Características y funcionalidades principales:**

El producto permite registrar usuarios, que podrán ser profesores o alumnos. 

Los profesores serán responsables de crear y gestionar sus grupos o aulas.

En cada grupo su profesor podrá:

    - Definir los alumnos que forman parte de ese grupo. 

    - Crear rondas semanales (normalmente serán semanales, aunque no tiene por qué ser así). En cada ronda incluirá un conjunto de verbos (podrán ser verbos nuevos, o ya usados en rondas anteriores).

    - Ver el número de intentos y resultado máximo de cada alumno / ronda.

Los alumnos podrán: 

    - Acceder a las rondas activas de las clases en las que estén registrados. En cada ronda podrán:

        - Practicar de forma libre con los verbos de esa ronda (ellos eligen la forma verbal que se les da como ejemplo, y rellenan el resto).

        - Realizar una autoevaluación o prueba, simulando el sistema de evaluación que repiten en el aula (El sistema escogerá al azar un número máximo de verbos de cada ronda, y para cada verbo una forma verbal que se usará como pregunta o pista. Con esta forma verbal ya dada, los alumnos deberán completar el resto de formas verbales). Al finalizar la ronda obtendrán una puntuación.

    - Acceder al historial de rondas pasadas, y consultar el contenido, número de prácticas, nº de pruebas realizadas y puntuación máxima obtenida.



### **1.3. Diseño y experiencia de usuario:**

Inicialmente únicamente se plantea que cada verbo aparezca como una tarjeta, donde constarán las 3 formas verbales, la traducción y una imagen asociada a cada verbo para facilitar la memorización.

### **1.4. Instrucciones de instalación:**

***TBD***

## 2. Arquitectura del Sistema

### **2.1. Diagrama de arquitectura:**

Diagrama de contenedores (modelo C4) de la plataforma. Backend y frontend se despliegan juntos en una única aplicación web ASP.NET Core. Esa aplicación sirve las páginas de cuenta, la API, el servidor OpenID Connect y el hub de SignalR, y entrega al navegador el cliente Blazor WebAssembly (modo de render Auto: la primera visita es interactiva en el servidor mientras se descarga WebAssembly). Los datos se guardan en PostgreSQL. Los sistemas externos son el inicio de sesión con Google, el correo con el que se envían las credenciales y, como último recurso para corregir traducciones, un servicio de IA (previsto).

```mermaid
C4Container
    title Diagrama de contenedores - Irregular Verbs

    Person(alumno, "Alumno", "Practica los verbos de las rondas activas, hace pruebas y consulta su historial")
    Person(profesor, "Profesor", "Gestiona sus clases y alumnos, publica rondas y sigue la actividad")
    Person(admin, "Administrador", "Mantiene el catálogo de verbos y da de alta a los profesores")
    System_Ext(sistemaExterno, "Sistema externo", "Aplicación de terceros que consume la API")

    System_Boundary(plataforma, "Irregular Verbs") {
        Container(wasm, "Cliente Blazor WebAssembly", "C#, Blazor WebAssembly, .NET 10", "Páginas interactivas que se ejecutan en el navegador. Accede a los datos solo a través de la API")
        Container(web, "Aplicación web", "ASP.NET Core, .NET 10, MediatR, EF Core", "Prerender e interactividad en el servidor, páginas de cuenta (Identity), API REST /api/*, servidor OpenID Connect (OpenIddict) y hub SignalR")
        ContainerDb(db, "Base de datos principal", "PostgreSQL 19 + pgvector", "Cuentas y roles, clientes y tokens de OpenIddict y datos del dominio")
        ContainerDb(logs, "Base de datos de logs", "PostgreSQL 19", "Errores, estadísticas de uso y rendimiento de las peticiones. Puede ser la misma instancia que la principal")
    }

    System_Ext(google, "Google", "Inicio de sesión con la cuenta del centro (OpenID Connect)")
    System_Ext(correo, "Servidor de correo", "SMTP o Microsoft Graph")
    System_Ext(ia, "Servicio de IA", "Comprueba sinónimos y traducciones a otro idioma (previsto)")

    Rel(alumno, wasm, "Practica y hace pruebas", "HTTPS")
    Rel(profesor, wasm, "Gestiona clases y rondas", "HTTPS")
    Rel(admin, wasm, "Administra catálogo y cuentas", "HTTPS")
    Rel(web, wasm, "Entrega y prerenderiza las páginas", "HTTPS")
    Rel(wasm, web, "Llama a la API", "HTTPS, JSON, cookie de sesión")
    Rel(web, wasm, "Avisa de cambios para invalidar la caché", "SignalR, WebSocket")
    Rel(sistemaExterno, web, "Llama a la API", "HTTPS, token Bearer OAuth2")
    Rel(web, db, "Lee y escribe", "EF Core, Npgsql")
    Rel(web, logs, "Escribe", "EF Core, Npgsql")
    Rel(web, google, "Autentica a la persona", "OpenID Connect")
    Rel(web, correo, "Envía las credenciales de las cuentas nuevas", "SMTP o HTTPS")
    Rel(web, ia, "Corrige traducciones dudosas", "HTTPS")

    UpdateLayoutConfig($c4ShapeInRow="4", $c4BoundaryInRow="1")
```

### **2.2. Descripción de componentes principales:**

**Stack tecnológico**

- .NET 10 y C# en servidor y cliente. Solución `IrregularVerbs.slnx`.
- Blazor Web App con modo de render `InteractiveAuto`: prerender en el servidor, interactividad en el servidor (circuito SignalR) mientras se descarga WebAssembly y, después, en el navegador.
- ASP.NET Core Identity (cookie de sesión) y OpenIddict (servidor OAuth2/OpenID Connect y cliente para el login externo).
- MediatR (CQRS) y EF Core con PostgreSQL 19 y la extensión pgvector (Npgsql).
- SignalR para los avisos en tiempo real del servidor a los clientes.
- Recursos `.resx` para los textos, en español y catalán.
- xUnit v3, NSubstitute, Testcontainers y Playwright para los tests. Docker Compose para el entorno local y el de los tests E2E.

**Contenedores** (los del diagrama 2.1)

| Contenedor | Responsabilidad |
|---|---|
| Aplicación web (`IrregularVerbsWeb`) | Host único: sirve el cliente Blazor y hace su prerender, mantiene el circuito de Blazor Server, muestra las páginas de cuenta (login, alta, 2FA, recuperación de contraseña) en HTML estático, expone la API REST `/api/*`, actúa como servidor OpenID Connect (OpenIddict) y aloja el hub de SignalR. Al arrancar aplica las migraciones y crea los datos iniciales (roles, cuenta administradora, clientes OAuth). |
| Cliente Blazor WebAssembly (`IrregularVerbsWeb.Client`) | Páginas interactivas (práctica, pruebas, gestión de clases y rondas) que se ejecutan en el navegador. No accede nunca a la base de datos: usa un servicio por controller de la API. Las mismas páginas se ejecutan también en el servidor (prerender y modo Server). |
| Base de datos principal (PostgreSQL) | Cuentas y roles (Identity), aplicaciones y tokens de OpenIddict y datos del dominio. |
| Base de datos de logs (PostgreSQL) | Errores (también los del navegador), estadísticas de navegación y tiempos de las peticiones. Tiene su propio contexto y su propia conexión: los logs se conservan aunque la operación de negocio haga rollback. Puede apuntar a la misma base de datos que la principal. |

**Organización interna del servidor**

Arquitectura limpia (hexagonal) en capas, con las dependencias siempre hacia el dominio. Un test de arquitectura impide añadir referencias no permitidas entre proyectos.

- **Domain** (`IrregularVerbs.Domain`): entidades, agregados y reglas de negocio, con eventos de dominio para coordinar agregados.
- **Application** (`IrregularVerbs.Application`): casos de uso como commands y queries de MediatR (CQRS). Cada petición pasa por un `pipeline` común: registro de tiempos, transacción (con acciones que solo se ejecutan tras el commit) y autorización (cada command o query declara quién puede ejecutarlo).
- **Infrastructure** (`IrregularVerbs.Infrastructure`): EF Core y repositorios, envío de correo (SMTP o Microsoft Graph), SignalR y publicación de los eventos de dominio.
- **DTO, Idioma y Shared**: contratos compartidos por servidor y cliente (DTO con sus reglas de validación, envoltorio común de las respuestas de la API), textos traducidos y tipos comunes.

**Aspectos transversales**

- **Autenticación:** cookie de Identity para el navegador y token Bearer (OAuth2, flujo `authorization_code` con PKCE o `client_credentials`) para sistemas externos. El login externo con Google vincula la cuenta existente por correo verificado. No hay autorregistro: las cuentas las crea quien tiene permiso.
- **Contrato de la API:** toda respuesta usa el mismo envoltorio con `success`, `data` y un error tipado. El cliente traduce los códigos de error al idioma de la persona y se comprueba la versión del cliente WebAssembly tras cada despliegue.
- **Tiempo real:** el servidor avisa por SignalR a los clientes conectados para que invaliden su caché de datos maestros.
- **Idioma:** español y catalán, elegidos por la persona o tomados del navegador.

*Esta arquitectura (backend y frontend desplegados como un único servicio conjunto, bajo un mismo hostname, configuración y proceso) responde a la necesidad de desplegar aplicaciones de la forma más rápida y fácil posible. Está indicada para proyectos de baja carga o prototipos. En proyectos donde la escalabilidad sea un requisito esta arquitectura no es la indicada: en su lugar se separaría el frontend del backend (separado por responsabilidades o controladores), y el servidor de autenticación OpenID conservaría los componentes de interfaz de autenticación.*


### **2.3. Descripción de alto nivel del proyecto y estructura de ficheros**

> Representa la estructura del proyecto y explica brevemente el propósito de las carpetas principales, así como si obedece a algún patrón o arquitectura específica.

### **2.4. Infraestructura y despliegue**

> Detalla la infraestructura del proyecto, incluyendo un diagrama en el formato que creas conveniente, y explica el proceso de despliegue que se sigue

### **2.5. Seguridad**

> Enumera y describe las prácticas de seguridad principales que se han implementado en el proyecto, añadiendo ejemplos si procede

### **2.6. Tests**

> Describe brevemente algunos de los tests realizados

---

## 3. Modelo de Datos

### **3.1. Diagrama del modelo de datos:**

> Recomendamos usar mermaid para el modelo de datos, y utilizar todos los parámetros que permite la sintaxis para dar el máximo detalle, por ejemplo las claves primarias y foráneas.


### **3.2. Descripción de entidades principales:**

> Recuerda incluir el máximo detalle de cada entidad, como el nombre y tipo de cada atributo, descripción breve si procede, claves primarias y foráneas, relaciones y tipo de relación, restricciones (unique, not null…), etc.

---

## 4. Especificación de la API

> Si tu backend se comunica a través de API, describe los endpoints principales (máximo 3) en formato OpenAPI. Opcionalmente puedes añadir un ejemplo de petición y de respuesta para mayor claridad

---

## 5. Historias de Usuario

> Documenta 3 de las historias de usuario principales utilizadas durante el desarrollo, teniendo en cuenta las buenas prácticas de producto al respecto.

**Historia de Usuario 1**

**Historia de Usuario 2**

**Historia de Usuario 3**

---

## 6. Tickets de Trabajo

> Documenta 3 de los tickets de trabajo principales del desarrollo, uno de backend, uno de frontend, y uno de bases de datos. Da todo el detalle requerido para desarrollar la tarea de inicio a fin teniendo en cuenta las buenas prácticas al respecto. 

**Ticket 1**

**Ticket 2**

**Ticket 3**

---

## 7. Pull Requests

> Documenta 3 de las Pull Requests realizadas durante la ejecución del proyecto

**Pull Request 1**

**Pull Request 2**

**Pull Request 3**

