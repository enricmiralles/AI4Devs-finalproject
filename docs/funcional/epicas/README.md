# Épicas

<!-- Índice de las épicas del producto. Cada épica tiene su carpeta E<nn>-<nombre> creada a partir de
docs/funcional/plantillas/epica.md. Reglas en docs/documentacion.md. -->

Las épicas se agrupan por capacidades del producto. Orden de dependencia: E01 → E02 → E03 → E04 → E05 → E06 y E07 →
E08 → E09 → E10 → E11. E09 (corrección con IA) y E10 (acceso con Google) son las últimas en implementarse, en ese orden:
hasta E10 solo hay cuentas locales
([ADR-N-0013](../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)). El idioma (castellano y catalán) y el uso en el móvil, la tableta y el ordenador no son una épica: los cumple
cada historia.

| Épica | Objetivo | Historias | Estado |
|---|---|---|---|
| [E01 — Acceso y cuentas](E01-acceso-y-cuentas/epica.md) | Que solo entren las personas dadas de alta por un administrador o un profesor, con cuentas locales | 14 | Completada |
| [E02 — Catálogo de verbos](E02-catalogo-de-verbos/epica.md) | Un catálogo común con formas, traducciones e imágenes | 9 | Borrador |
| [E03 — Cursos](E03-cursos/epica.md) | Que el profesor organice a sus alumnos en cursos | 13 | Borrador |
| [E04 — Rondas](E04-rondas/epica.md) | Que el profesor planifique el estudio en rondas | 8 | Borrador |
| [E05 — Corrección y puntuación](E05-correccion-y-puntuacion/epica.md) | Decidir si una respuesta es correcta y cuánto vale | 6 | Borrador |
| [E06 — Práctica](E06-practica/epica.md) | Que el alumno estudie con corrección inmediata | 4 | Borrador |
| [E07 — Prueba](E07-prueba/epica.md) | Que el alumno se autoevalúe como en el aula | 5 | Borrador |
| [E08 — Seguimiento e historial](E08-seguimiento-e-historial/epica.md) | Que el alumno vea su progreso y el profesor el uso | 6 | Borrador |
| [E09 — Corrección con IA](E09-correccion-con-ia/epica.md) | Que las traducciones válidas que el catálogo no recoge no penalicen, con IA solo para lo incorrecto | 1 | Borrador |
| [E10 — Acceso con Google](E10-acceso-con-google/epica.md) | Que quien ya tiene cuenta entre con la cuenta de Google de su centro | 4 | Borrador |
| [E11 — Avisos en tiempo real](E11-avisos-en-tiempo-real/epica.md) | Que los alumnos conectados sepan al momento que una ronda deja de estar activa. Fuera del MVP | 1 | Borrador |
