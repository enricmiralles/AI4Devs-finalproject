# E02 — Catálogo de verbos

| Campo | Valor |
|---|---|
| Estado | Borrador |
| Prioridad | Alta |
| Responsable de negocio | Enric Miralles |
| Última actualización | 2026-12-04 |

## Objetivo de negocio

Disponer de un único catálogo de verbos irregulares, común a toda la plataforma, con lo necesario para practicar y
corregir: las tres formas de cada verbo, sus traducciones válidas y una imagen que ayude a recordarlo.

## Perfiles implicados

- Administrador (lo mantiene)
- Profesor (lo usa para preparar las rondas, sin modificarlo)

## Alcance

### Incluido

- Cada verbo tiene su infinitivo, su pasado simple, su participio, una o varias traducciones válidas y una imagen de
  uso libre.
- La primera traducción es la que se muestra como respuesta correcta; se acepta cualquiera de ellas. No se indica a
  qué idioma pertenece cada una.
- Una forma puede tener dos palabras que hay que dar las dos (p. ej. *was / were*), o dos alternativas de las que vale
  cualquiera (p. ej. *learnt / learned*), marcadas como opcionales.
- El administrador da de alta, modifica y retira verbos del catálogo.

### Fuera de alcance

- Que cada profesor tenga su propio catálogo.
- Distinguir las traducciones por idioma.
- Vocabulario que no sean verbos irregulares.

## Historias de usuario

Pendientes de redactar.

## Decisiones relacionadas

- [ADR-N-0001: Traducción válida en cualquier idioma de la plataforma](../../adr-negocio.md#adr-n-0001-traducción-válida-en-cualquier-idioma-de-la-plataforma)

## Dudas abiertas

- Qué pasa con las rondas que ya incluyen un verbo cuando el administrador lo retira del catálogo.
