# Épicas

<!-- Índice de las épicas del producto. Cada épica tiene su carpeta E<nn>-<nombre> creada a partir de
docs/funcional/plantillas/epica.md. Reglas en docs/documentacion.md. -->

Las épicas se agrupan por capacidades del producto. Orden de dependencia: E01 → E02 → E03 → E04 → E05 → E06 y E07 →
E08 → E09 → E12 → E13 → E10 → E11. E09 (corrección con IA), E12 (mantenimiento del catálogo), E13 (gestión de cursos)
y E10 (acceso con Google) son las últimas en implementarse, en ese orden: hasta E12 el catálogo de verbos es fijo y
llega precargado
([ADR-N-0025](../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)),
hasta E13 solo hay un curso de pruebas con alumnos de pruebas
([ADR-N-0026](../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)),
y hasta E10 solo hay cuentas locales
([ADR-N-0013](../adr-negocio.md#adr-n-0013-el-acceso-con-google-pasa-a-una-épica-propia-la-última-en-implementarse)). El idioma (castellano y catalán) y el uso en el móvil, la tableta y el ordenador no son una épica: los cumple
cada historia.

| Épica | Objetivo | Historias | Estado |
|---|---|---|---|
| [E01 — Acceso y cuentas](E01-acceso-y-cuentas/epica.md) | Que solo entren las personas dadas de alta por un administrador o un profesor, con cuentas locales | 14 | Completada |
| [E02 — Catálogo de verbos](E02-catalogo-de-verbos/epica.md) | Un catálogo común, fijo y precargado, con las formas y las traducciones de los verbos | 1 | Completada |
| [E03 — Cursos](E03-cursos/epica.md) | Un curso de pruebas con alumnos de pruebas, sin gestión de cursos | 1 | Completada |
| [E04 — Rondas](E04-rondas/epica.md) | Que el profesor planifique el estudio en rondas | 8 | Completada |
| [E05 — Corrección y puntuación](E05-correccion-y-puntuacion/epica.md) | Decidir si una respuesta es correcta y cuánto vale | 6 | Completada |
| [E06 — Práctica](E06-practica/epica.md) | Que el alumno estudie con corrección inmediata | 4 | Borrador |
| [E07 — Prueba](E07-prueba/epica.md) | Que el alumno se autoevalúe como en el aula | 4 | Borrador |
| [E08 — Seguimiento e historial](E08-seguimiento-e-historial/epica.md) | Que el alumno vea su progreso y el profesor el uso | 3 | Borrador |
| [E09 — Corrección con IA](E09-correccion-con-ia/epica.md) | Que las traducciones válidas que el catálogo no recoge no penalicen, con IA solo para lo incorrecto | 1 | Borrador |
| [E10 — Acceso con Google](E10-acceso-con-google/epica.md) | Que quien ya tiene cuenta entre con la cuenta de Google de su centro | 4 | Borrador |
| [E11 — Avisos en tiempo real](E11-avisos-en-tiempo-real/epica.md) | Que los alumnos conectados sepan al momento que una ronda deja de estar activa. Fuera del MVP | 1 | Borrador |
| [E12 — Mantenimiento del catálogo](E12-mantenimiento-del-catalogo/epica.md) | Que el administrador mantenga el catálogo (consulta, edición e imágenes) y el profesor lo consulte. Va después de E09 y antes de E10 | 10 | Borrador |
| [E13 — Gestión de cursos](E13-gestion-de-cursos/epica.md) | Que el profesor organice a sus alumnos en cursos desde la plataforma y el alumno conserve sus cursos pasados. Va después de E12 y antes de E10 | 16 | Borrador |
