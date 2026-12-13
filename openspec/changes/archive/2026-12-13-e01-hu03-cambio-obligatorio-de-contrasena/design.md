# Design

Reglas de código aplicables: [backend.md](../../../docs/dev-standards/backend.md),
[autenticacion.md](../../../docs/dev-standards/autenticacion.md) ("Revocación de sesiones", "Cuenta inactiva y orden de los
mensajes de acceso"), [localizacion.md](../../../docs/dev-standards/localizacion.md),
[api-cliente.md](../../../docs/dev-standards/api-cliente.md) (DTO como modelo del formulario) y
[tests.md](../../../docs/dev-standards/tests.md).

## Context

- La marca es `Usuario.DebeCambiarPassword`. La ponen hoy `CrearUsuarioCommand` (opción de exigir el cambio o envío de
  credenciales por correo), `RestablecerPasswordUsuarioCommand` y `ExigirCambioPasswordCommand`; estos dos últimos renuevan
  además el sello de seguridad.
- `LoginHandler` (E01-HU01): con la contraseña correcta y la cuenta activa, confirmada y sin bloqueo, si tiene la marca reinicia
  el recuento de intentos y devuelve un `TokenCambioPassword` (token cifrado de 30 minutos) **sin iniciar la sesión**.
  `Login.razor` redirige a `/Account/CambioPasswordObligatorio?t=...`.
- `CambioPasswordObligatorio.razor` (página estática de Identity) valida el token con `ValidarTokenCambioPasswordQuery` y envía
  `CambiarPasswordObligatorioCommand`. El formulario usa `SetPasswordInputModel` (`StringLength` mínimo 6 y `Compare` con la
  confirmación). Identity exige `RequiredLength = 6` sin otras reglas (`Program.cs`).
- `CambiarPasswordObligatorioHandler`:
  1. lee el token y la cuenta (sin marca o token inválido → `TokenValido = false`);
  2. **rechaza una contraseña igual a la actual** (`MismaPassword`, clave `CambioPasswordIgualALaActual`);
  3. `ResetPasswordAsync`, que aplica las reglas y renueva el sello (los refresh tokens caen al instante y las cookies en la
     siguiente revalidación, ≤ 1 minuto);
  4. `PasswordCambiada()` + `UpdateAsync`;
  5. `PasswordSignInAsync` (sesión nueva o 2FA).
- `SignInManagerPlataforma.CanSignInAsync` rechaza cuentas inactivas, pero el paso 5 llega **después** de cambiar la
  contraseña: una cuenta desactivada mientras tenía el token cambia la contraseña y no entra (hallazgo B3 de la revisión del
  PR #10).
- Tests existentes del flujo: `UsuariosApiTests` (exigir el cambio → cambio → entra con la nueva; alta con cambio exigido;
  contraseña incorrecta no llega a la página) y `CredencialesPorCorreoTests` (alta y restablecimiento por correo).

## Goals / Non-Goals

**Goals:** cumplir R1–R5, R8 y CA1–CA5, CA8 con la base existente; retirar la regla que la historia excluye; no cambiar la
contraseña de una cuenta que ya no puede entrar.

**Non-Goals:** poner o quitar la marca desde otros flujos (E01-HU05, E01-HU06, E01-HU15), entrar con Google con la marca
(E10-HU01), revocar access tokens ya emitidos.

## Decisions

1. **CA2: «sin sesión hasta cambiarla».** Decisión del usuario, ya reflejada en CA2 de la historia. La sesión no existe
   mientras se pide el cambio, de modo que ninguna pantalla protegida se puede usar (R2) y volver a entrar con contraseña lleva
   otra vez a la página de cambio. Alternativa descartada por el usuario: abrir una sesión restringida o guardar el token en
   una cookie y redirigir cualquier pantalla a la de cambio (otra cookie y un middleware). No hay cambio de código: se fija con
   un test de integración (pantalla protegida → login → página de cambio).
2. **CA8: «al momento» = revalidación de ≤ 1 minuto.** Decisión del usuario. `ResetPasswordAsync` ya renueva el sello: los
   refresh tokens se rechazan al instante y la cookie de otro dispositivo cae en la siguiente revalidación
   (`IdentityRevalidatingAuthenticationStateProvider.Intervalo`). Los access tokens ya emitidos siguen hasta caducar, como en
   el resto de revocaciones (autenticacion.md). Alternativa descartada: intervalo de revalidación 0 (una consulta por
   petición). Como los flujos que ponen la marca hoy ya renuevan el sello, el test prepara la cuenta con la marca puesta
   directamente con `UserManager` (sin renovar el sello) y una sesión abierta, y comprueba que el cambio la cierra.
3. **Se retira la regla «distinta de la actual».** R3 y el «Fuera de alcance» de la historia la excluyen. Se quitan la
   comprobación del handler, `MismaPassword` de `CambiarPasswordObligatorioResult`, su rama en la página y la clave
   `CambioPasswordIgualALaActual` (es, ca, `Designer.cs`), que queda sin uso. El cambio a la misma contraseña quita la marca
   igualmente (R4).
4. **Una cuenta que ya no puede entrar no cambia la contraseña.** El handler comprueba `SignInManager.CanSignInAsync` (cuenta
   activa y, si se exige, correo confirmado) y que no esté bloqueada **antes** de `ResetPasswordAsync`; si no, responde como un
   token no válido (`TokenValido = false`, la página ofrece volver a iniciar sesión, donde el login muestra el mensaje que
   corresponda por el orden de E01-HU01). `ValidarTokenCambioPasswordQuery` aplica la misma condición para no mostrar el
   formulario. Alternativa: dejarlo como está — descartada, porque modifica la contraseña de una cuenta que no debe tocarse
   (B3). No es un requisito funcional nuevo: aplica R5 de E01-HU01 a este flujo.
5. **El formulario no cambia.** `SetPasswordInputModel` ya pide la confirmación y 6 caracteres; el servidor lo repite con las
   reglas de Identity (`RequiredLength = 6`). El handler no recibe la confirmación: la comprobación de que coinciden es del
   formulario (DataAnnotations), como en el resto de páginas de cuenta.
6. Sin cambios en `/api/*`: no se sube `VersionCliente.Actual` ni `Version`. Sin migraciones.

Ninguna decisión merece ADR técnico: las dos interpretaciones (1 y 2) aplican comportamientos ya documentados.

## Risks / Trade-offs

- [CA8 admite hasta 1 minuto y los access tokens siguen hasta caducar] → aceptado; igual que el resto de revocaciones.
- [Permitir repetir la contraseña temporal] → lo pide la historia (R3); la marca se quita igualmente.
- [Cambiar la respuesta a cuentas que no pueden entrar] → la página muestra «enlace no válido» y vuelve al login, que da el
  mensaje correcto; no revela nada que el login no revele ya con la contraseña correcta.
