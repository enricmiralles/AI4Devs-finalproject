## Context

Existen `Curso`, `CursoAlumno` y `IRepositoryCurso` (lecturas por profesor y curso activo del alumno). No hay API ni páginas
de cursos. El inicio de sesión sin `ReturnUrl` lleva a `/`. Prototipo de Stitch: pantalla «Mis cursos».

## Goals / Non-Goals

**Goals:** lista y página de curso de solo lectura; salto del alumno.
**Non-Goals:** gestión de cursos (E13), rondas del alumno (E04-HU08), cursos pasados (E13-HU14).

## Decisions

- **Lista propia, `GET /api/cursos/mios`.** `readme.md` reserva `GET /api/cursos` para «Prof: sus cursos; Adm: todos»
  (E13-HU11), que no es «mis cursos». Alternativa descartada: reutilizarlo y filtrar en el cliente.
- **`GET /api/cursos/{id}` también para el alumno** (`readme.md` lo da solo a Prof y Adm). Devuelve nombre, si está
  finalizado y si quien consulta es su profesor. Un curso ajeno da `CursoNoEncontrado`, como uno inexistente.
  Las dos diferencias con `readme.md` se proponen al usuario para actualizarlo.
- **Autorización** `[RequiereUsuario]`: el filtro es por la persona. El perfil se evalúa con
  `ICurrentUser.CumplePoliticaAsync`; sin el perfil de profesor, sus cursos como profesora no cuentan.
- **El salto lo decide el servidor:** `MisCursosDTO { Cursos, EntrarEnCursoId }`. Así la regla se prueba en Application. El
  cliente navega sustituyendo la entrada del historial, para que «Atrás» no vuelva a saltar.
- **Destino tras iniciar sesión:** `Login` y `CambioPasswordObligatorio` usan `mis-cursos` cuando `ReturnUrl` falta o es
  `/`. La página de inicio no cambia. Una `ReturnUrl` concreta se respeta.
- **Rutas del cliente:** `/mis-cursos` y `/mis-cursos/{CursoId:int}` (apartado «Rondas» como pestaña). Datos de la página
  con `[PersistentState]` y `[StreamRendering]`; sin caché de servicio. Ver `docs/dev-standards/frontend.md`.

## Risks / Trade-offs

- [Los E2E esperan llegar a `/` tras entrar] → revisar `InicioSesionTests` y los que navegan tras el acceso.
- [`NumeroRondas` no existe todavía] → lo añade el cambio de E04-HU01, que se implementa a continuación.
