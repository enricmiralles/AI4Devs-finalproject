# E01-HU06 — Crear una cuenta por invitación

| Campo | Valor |
|---|---|
| Épica | [E01 — Acceso y cuentas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** crear una cuenta por invitación **para** que la persona reciba por correo una
contraseña temporal y la cambie al entrar, sin que yo tenga que inventarla ni comunicarla.

## Descripción

Es la forma habitual de crear una cuenta. La plataforma ya permite crear cuentas con la contraseña enviada por correo;
esta historia fija cómo funciona la invitación. El profesor usará la misma invitación para dar de alta a sus alumnos
desde su clase (E03). Que la cuenta sea de un profesor se decide al crearla (E01-HU08).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Desde la gestión de usuarios, el administrador crea una cuenta indicando el correo, el nombre y los apellidos, y elige crearla por invitación. |
| R2 | La plataforma genera al azar una contraseña temporal; nadie, tampoco el administrador, la ve en pantalla. |
| R3 | La cuenta queda con la marca de cambio obligatorio de contraseña (E01-HU03). |
| R4 | La plataforma envía al correo de la cuenta un mensaje con la contraseña temporal y cómo entrar. |
| R5 | El correo se envía en el idioma configurado en la instalación. |
| R6 | La cuenta nueva aparece en el listado de usuarios. |
| R7 | No se pide confirmar el correo. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Si el correo ya tiene cuenta y no se ha elegido el perfil de profesor, se muestra una advertencia, no se crea otra cuenta, no cambia nada y no se envía ningún correo. |
| RN2 | La cuenta creada no tiene ningún perfil: será alumno cuando tenga una clase asignada ([ADR-N-0007](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)). |
| RN3 | La invitación solo está disponible si la plataforma tiene el envío de correo activado. |
| RN4 | El correo tiene que tener un formato válido y solo admite letras sin acentos, números y los signos habituales de una dirección de correo. |
| RN5 | Si el correo es de un dominio de Google del centro, la cuenta se crea sin contraseña (E01-HU10). |

## Criterios de aceptación

### CA1: Creación correcta

- **Dado** un correo que no tiene cuenta
- **Cuando** creo una cuenta por invitación con ese correo, un nombre y unos apellidos
- **Entonces** la cuenta aparece en el listado de usuarios y la persona recibe un correo con una contraseña temporal

### CA2: Primer acceso

- **Dado** que he recibido el correo de invitación
- **Cuando** inicio sesión con la contraseña temporal
- **Entonces** se me pide una contraseña nueva antes de usar la plataforma

### CA3: Correo que ya tiene cuenta

- **Dado** un correo que ya tiene cuenta
- **Cuando** intento crear una cuenta por invitación con él, sin elegir el perfil de profesor
- **Entonces** veo una advertencia de que ya existe una cuenta con ese correo, no se crea otra, la existente no cambia y no se envía ningún correo

### CA4: Datos incompletos o no válidos

- **Dado** que estoy creando una cuenta
- **Cuando** dejo el correo o el nombre sin rellenar, o escribo un correo no válido
- **Entonces** veo un mensaje junto al dato que falla y no se crea la cuenta

### CA5: Sin envío de correo

- **Dado** que la plataforma no tiene el envío de correo activado
- **Cuando** voy a crear una cuenta
- **Entonces** no se ofrece la creación por invitación

## Fuera de alcance

- La invitación de alumnos por el profesor desde su clase (E03).
- Reenviar la invitación: si no llega, el administrador restablece la contraseña (E01-HU15).

## Decisiones relacionadas

- [ADR-N-0006: Alta de cuentas por invitación o con contraseña permanente](../../adr-negocio.md#adr-n-0006-alta-de-cuentas-por-invitación-o-con-contraseña-permanente)
- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Son obligatorios los apellidos? | Responsable de producto | |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-09 | Creación | Enric Miralles (redacción asistida por IA) |
