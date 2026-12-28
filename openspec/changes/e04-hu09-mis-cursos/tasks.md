## 1. Application (docs/dev-standards/backend.md)

- [x] 1.1 `IRepositoryCurso.ObtenerAsync(id)` y su implementación; verificar con test de integración
- [x] 1.2 `ListarMisCursosQuery` `[RequiereUsuario]` (unión sin duplicados, recuento de alumnos sin baja, curso al que saltar) y `MisCursosDTO`; unit tests de R2, R4, R5 y RN2
- [x] 1.3 `ObtenerCursoQuery` `[RequiereUsuario]`, con `CursoNoEncontrado` para el curso ajeno; unit tests de RN1

## 2. API (docs/dev-standards/api-cliente.md)

- [x] 2.1 `CursosController` (`mios`, `{id}`); tests de integración: 401, curso ajeno, administrador y cuenta del curso de pruebas
- [x] 2.2 Subir `VersionCliente.Actual` y añadirla a `Version`; verificar que la app arranca

## 3. Cliente (docs/dev-standards/frontend.md, localizacion.md)

- [x] 3.1 `ICursosService`/`CursosService` y su registro; compila en host y WebAssembly
- [x] 3.2 Página `/mis-cursos` según el prototipo, con estado vacío y salto directo; comprobar en móvil y escritorio
- [x] 3.3 Página `/mis-cursos/{id}` con la pestaña «Rondas», vacía para el alumno
- [x] 3.4 Enlace «Mis cursos» en `NavMenu` e icono; claves en `Textos.resx`, `Textos.ca.resx` y `Textos.Designer.cs` (`RecursoTextosTests`)

## 4. Inicio de sesión (docs/dev-standards/autenticacion.md)

- [x] 4.1 Destino por defecto `mis-cursos` en `Login` y `CambioPasswordObligatorio`; tests de integración con y sin `ReturnUrl`

## 5. Verificación

- [x] 5.1 E2E: el profesor pasa por la lista y el alumno salta a su curso; los E2E existentes siguen pasando
