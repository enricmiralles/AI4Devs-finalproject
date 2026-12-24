# Proposal

> Historia de origen: [E02-HU09 — Catálogo inicial precargado](../../../docs/funcional/epicas/E02-catalogo-de-verbos/E02-HU09-catalogo-precargado.md).
> La historia está `Validada` (2026-12-24).

## Why

Las rondas, la corrección, la práctica y la prueba (E04 a E08) necesitan un catálogo de verbos y la plataforma no tiene
ninguno. En la primera fase es fijo y llega con cada versión (ADR-N-0025), así que lo primero es guardarlo, cargarlo y poder
leerlo.

## What Changes

- **Catálogo de verbos** (R2, R3, R4, R7; RN1, RN3): cada verbo guarda sus tres formas (una palabra, dos obligatorias o dos
  alternativas), sus traducciones con una marcada como principal, su imagen opcional y si está activo, con las reglas que debe cumplir.
- **Consultas para las épicas que lo usan** (CA1, CA2, CA6, CA9 a CA11): los verbos activos entre los que elige el profesor y los
  datos de unos verbos concretos, que necesitarán las rondas, la práctica y la corrección.
- **Carga con la versión** (R1, R8; CA1, CA7): una migración de datos carga el catálogo una sola vez, al crear o actualizar la
  base de datos; no hay ninguna carga en cada arranque. Una corrección posterior llega con otra migración de datos, sin perder
  la identidad del verbo.
- **Imágenes con la versión** (R3, CA9): las trae la propia versión, asociadas a su verbo.

### Requisitos previos que aporta el responsable de producto (RN2)

- **El listado de verbos.** Sigue abierta en la historia la duda de cuál se precarga. El resto del cambio no depende de él: el
  seed con los datos reales es una tarea propia, bloqueada hasta tener el listado.
- **Las imágenes**, de uso libre y en PNG. También en una tarea propia. Un verbo sin imagen es válido.

Sin el listado no se cumplen R1 ni CA1, así que la historia no puede pasar a `Implementada`.

## Capabilities

### New Capabilities
- `catalogo-de-verbos`: qué contiene el catálogo común de verbos irregulares y qué reglas cumple cada verbo, cómo llega y se
  corrige con cada versión de la plataforma, y qué ofrece al resto de la plataforma.

### Modified Capabilities
- Ninguna.

## Impact

- **Dominio y Shared**: agregado `Verbo` nuevo y las enumeraciones de sus formas.
- **Aplicación y DTO**: repositorio de lectura, consulta de los verbos activos y sus DTO.
- **Infraestructura**: en `DbContext`, tres tablas nuevas con su migración y otra migración con los datos del catálogo.
- **Host**: carpeta de imágenes en los ficheros estáticos.
- **Idioma**: claves de error de las reglas del verbo (es, ca).
- **API y cliente**: sin cambios; no se sube la versión del cliente.
- **Tests**: unit de Domain y Application, e integración.
- **Docs**: `backend.md` y `AGENTS.md`, con confirmación del usuario.

### Fuera de alcance

De la historia:
- La comprobación en pantalla de CA1 (elegir los verbos de una ronda, E04-HU01) y de CA2, CA6 y CA9 a CA11 (tarjetas de la práctica,
  E06-HU01). Este cambio los cumple en los datos que ofrece el catálogo; la pantalla llega con esas historias.
- De CA7, que la ronda muestre el verbo corregido (E04): aquí se garantiza que el verbo se corrige y sigue siendo el mismo.
- De CA8 y RN4, la conservación de la nota (E07): todavía no hay pruebas. Aquí se garantiza que corregir el catálogo no
  modifica nada más.
- R5, R6, CA3, CA4 y CA5, movidos a E12-HU01.

Además: pantalla, endpoint y servicio del cliente para consultar el catálogo (los añade la primera historia que los use,
E04-HU01) y todo el mantenimiento del catálogo (E12).
