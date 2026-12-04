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



### **2.2. Descripción de componentes principales:**

Stack tecnológico:

    .Net 10.
    
    Backend API y Frontend basado en Blazor (usando render mode Auto: SSR interactivo, Static Server, Webassembly). 

    Autenticación compatible con OpenID connect (mediante OpenIddict). Páginas / componentes de autenticación con ejecución privada en modo servidor html estático.

    Base de datos PostgreSQL.

    Canal de comunicación servidor / clientes via push a tiempo real con  websockets / SignalR.
    
    Implementación bajo arquitectura hexagonal / clean code. CQRS

    Backend y Frontend desplegados como un único servicio conjunto (bajo un mismo hostname, configuración y proceso)    


*Esta arquitectura responde a la necesidad de desplegar aplicaciones de la forma más rápida y fácil posible. Indicada para proyectos de baja carga / prototipaje. En proyectos donde la escalabilidad sea un requisito esta arquitectura no es la indicada. En su lugar se separaría el frontend del backend (Separado por responsabilidades o controladores. El servidor de autenticación openID conservaría los componentes UI de autenticación*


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

