# E03-HU06 — Corregir el nombre y los apellidos de un alumno

| Campo | Valor |
|---|---|
| Épica | [E03 — Clases](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Baja |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** corregir el nombre y los apellidos de mis alumnos **para** arreglar un error al darlos de
alta sin tener que pedírselo al administrador.

## Descripción

Las personas no pueden editar sus propios datos (E01-HU05). Si el profesor se equivoca al escribir el nombre de un
alumno al invitarlo, puede corregirlo él mismo, igual que el administrador (E01-HU14), pero solo para los alumnos que
tiene en sus clases activas. El correo solo lo cambia el administrador.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El profesor puede corregir el nombre y los apellidos de un alumno de una de sus clases activas. |
| R2 | Los dos son obligatorios y admiten como máximo 200 caracteres cada uno (E01-HU14 R3). |
| R3 | El cambio se ve en toda la plataforma: en la lista de la clase y en la gestión de usuarios del administrador. |
| R4 | No se avisa al alumno y sus sesiones abiertas no se cierran. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | El profesor no puede corregir los datos de una cuenta con el perfil de profesor o de administrador, aunque esté como alumno en su clase, ni los de su propia cuenta. |
| RN2 | No puede corregir los datos de los alumnos dados de baja ni de los de sus clases finalizadas. |
| RN3 | El profesor no puede cambiar el correo de sus alumnos: lo hace el administrador (E01-HU14). |

## Criterios de aceptación

### CA1: Corregir el nombre

- **Dado** un alumno de mi clase activa con el nombre mal escrito
- **Cuando** corrijo su nombre y sus apellidos
- **Entonces** la lista de la clase muestra los datos corregidos, y el administrador también los ve así

### CA2: Datos no válidos

- **Dado** que estoy corrigiendo los datos de un alumno
- **Cuando** dejo el nombre o los apellidos sin rellenar o escribo uno de más de 200 caracteres
- **Entonces** veo un mensaje junto al dato que falla y no se guarda

### CA3: Sin cambiar el correo

- **Dado** que estoy corrigiendo los datos de un alumno
- **Cuando** veo lo que puedo cambiar
- **Entonces** puedo cambiar el nombre y los apellidos, pero no el correo

### CA4: Cuenta de un profesor o administrador

- **Dado** que un profesor está como alumno en mi clase
- **Cuando** busco la opción de corregir sus datos
- **Entonces** no la tengo disponible

### CA5: Alumno dado de baja o clase finalizada

- **Dado** un alumno dado de baja de mi clase, o un alumno de una clase mía finalizada
- **Cuando** busco la opción de corregir sus datos
- **Entonces** no la tengo disponible

## Fuera de alcance

- Cambiar el correo, restablecer la contraseña o exigir su cambio: lo hace el administrador (E01).

## Decisiones relacionadas

- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué puede editar el profesor de las cuentas de sus alumnos? | Responsable de producto | El nombre y los apellidos de los alumnos de sus clases activas, salvo las cuentas de profesores y administradores (R1, RN1). El correo, no. |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
