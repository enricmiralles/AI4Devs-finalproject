# Proposal

> Historia de origen: [E03-HU14 — Curso de pruebas precargado](../../../docs/funcional/epicas/E03-cursos/E03-HU14-curso-de-pruebas-precargado.md).
> La historia está `Validada` (2026-12-24).

## Why

Las rondas, la práctica, la prueba y el seguimiento (E04 a E08) necesitan un curso con un profesor y un alumno, y la
plataforma todavía no tiene cursos. Su gestión se aplaza a E13 (ADR-N-0026), así que en la primera fase el curso llega con la
propia versión.

## What Changes

- **Cursos y sus alumnos** (R3, RN2): la plataforma guarda los cursos, con su profesor, y qué alumnos están en cada uno.
- **Curso de pruebas** (R1, R2; CA1): al arrancar una instalación sin ningún curso se crea «Curso de pruebas», activo. Su
  profesor es la cuenta administradora inicial, que recibe el perfil de profesor.
- **Alumno de pruebas** (R1, R3, R6; CA2): se crea una única cuenta, sin perfiles, con el usuario y la contraseña de la
  configuración, y se añade al curso.
- **Una sola vez** (RN1, RN3): con el curso ya creado, los arranques siguientes no cambian el curso, las cuentas ni sus perfiles.
- **BREAKING (despliegue)**: la configuración exige dos valores nuevos, el usuario y la contraseña del alumno de pruebas; sin
  ellos la aplicación no arranca.

## Capabilities

### New Capabilities
- `cursos`: qué es un curso, quién es su profesor y quiénes sus alumnos, y el curso de pruebas con el que nace una instalación.

### Modified Capabilities
- Ninguna. Que se pueda quitar un perfil al administrador inicial y que no se le devuelva al reiniciar ya es compatible con
  `perfiles-de-cuenta`.

## Impact

- **Dominio**: agregado `Curso` nuevo.
- **Aplicación e infraestructura**: repositorio de cursos y, en `DbContext`, dos tablas nuevas con su migración.
- **Host**: precarga en el arranque y comprobación de la configuración obligatoria.
- **Configuración**: dos claves nuevas en `appsettings.json` (vacías), `.env.example` y `.env.tests.example`. Cada persona del
  equipo y cada despliegue tiene que informarlas.
- **Idioma**: claves de error de las reglas del curso (es, ca).
- **API y cliente**: sin cambios; no se sube la versión del cliente.
- **Tests**: unit de Domain e integración.
- **Docs**: `AGENTS.md` y `backend.md`, con confirmación del usuario.

### Fuera de alcance

De la historia:
- La comprobación en pantalla de CA1 (preparar rondas, E04-HU01) y de CA2 (entrar directamente en el curso, E08-HU01), y de R4
  (rondas y resultados, E04 y E08). Aquí se garantizan el perfil, el curso, la cuenta y la pertenencia.
- RN4 (conservar el curso y el alumno al llegar E13): no requiere nada en este cambio; lo cumple E13.

Además: pantallas, endpoints y servicios del cliente de cursos (los añade la primera historia que los use) y toda la gestión de
cursos (E13), incluidas las reglas de baja, finalización y nombre repetido.

### Punto pendiente en la documentación funcional

La historia pasa a tener un único alumno de pruebas, pero el PRD (4.1, Cursos) todavía habla de «un conjunto de alumnos de
pruebas». Su corrección la decide el responsable de producto. La historia conserva abierta la duda de si el alumno del piloto
usará esta cuenta; no afecta a este cambio.
