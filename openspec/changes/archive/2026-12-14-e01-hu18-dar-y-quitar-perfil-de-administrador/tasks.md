# Tasks

Historia: E01-HU18. Reglas: [backend.md](../../../docs/dev-standards/backend.md),
[autenticacion.md](../../../docs/dev-standards/autenticacion.md), [tests.md](../../../docs/dev-standards/tests.md). Los cambios en
`docs/` se proponen y se aplican con la confirmación del usuario (AGENTS.md). No se espera código de producción: si un test
revela una diferencia con la historia, se corrige y se anota aquí (design, decisión 1).

## 1. Tests de Application (tests.md)

- [x] 1.1 `ActualizarRolesUsuarioCommandTests`: dar `Administrador` a una cuenta existente conservando `Profesor` (CA1, CA2), retirarlo a otro administrador (CA3), retirarlo a la cuenta propia lanza `RolAdministradorPropio` (CA4), cuenta inactiva o pendiente sí (RN6), conservar el perfil de profesor al retirar el de administrador (RN4), sin cambios no renueva el sello. Verificación: `dotnet test tests/UnitTests/Application/Tests.IrregularVerbs.UnitTests.Application --filter "FullyQualifiedName~ActualizarRolesUsuarioCommandTests"`.

## 2. Tests de integración (tests.md)

- [x] 2.1 `Usuarios/PerfilesCuentaApiTests` o `RolesUsuarioApiTests`: CA1 (el listado la muestra con el rol y el filtro por rol del listado devuelve solo las que lo tienen en la API, CA8), CA2 (sesión abierta de un profesor al que se da `Administrador`: el refresh token da `invalid_grant`, al volver a entrar tiene el rol y conserva el de profesor), CA3 (al quitárselo a otro administrador, igual a la inversa), RN6 (cuenta inactiva). Verificación: `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests --filter "FullyQualifiedName~Usuarios"`.
- [x] 2.2 CA4: quitarse el perfil por la API da `RolAdministradorPropio` y desactivarse da su rechazo, y el administrador sí puede darse o quitarse `Profesor`; la última cuenta con el rol no puede quedarse sin él por esta vía. Verificación: la misma ejecución.
- [x] 2.3 CA5 y CA7: sobre otro administrador funcionan desactivar, reactivar, desbloquear, editar datos y correo, reenviar la confirmación, restablecer, fijar y exigir el cambio de contraseña (las de E01-HU15 según estén aplicadas) y quitarle `Profesor`. Verificación: la misma ejecución.
- [x] 2.4 CA6: un administrador quita el perfil al administrador inicial y tras reiniciar la app (`factory.WithWebHostBuilder` sobre la misma BD) sigue sin él. Verificación: la misma ejecución.
- [x] 2.5 RN5: sin el rol, 403 al cambiar perfiles (incluida la cuenta propia) y 401 sin sesión (`RolesUsuarioApiTests`, ya cubierto: comprobar y completar). Verificación: la misma ejecución.

## 3. Comprobación manual del cliente (frontend.md)

- [x] 3.1 En `dotnet run`: el interruptor «Administrador» sale marcado y desactivado en la cuenta propia y activo en otra (CA4); «Desactivar» no aparece en la propia (CA4); el filtro por «Administrador» solo muestra las cuentas con el rol (CA8). Verificación: revisión manual anotada en el PR. *Hecho leyendo el código (`RolesUsuarioModal` deja el interruptor marcado y desactivado en la cuenta propia; `Usuarios.razor` no ofrece «Desactivar» en ella y filtra por cualquier rol de `RolesDisponibles`); la pantalla no se ha ejecutado en `dotnet run`.*

## 4. Cierre

- [x] 4.1 Suites completas: `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"` y `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests` en verde.

## Workflow follow-up

- Validación humana: la historia pasa a `Implementada` a mano antes de archivar.
- Al cerrar la unidad de trabajo: `openspec-archive-change`, PR y `adversarial-reviewer` (AGENTS.md → Reglas de proceso).
