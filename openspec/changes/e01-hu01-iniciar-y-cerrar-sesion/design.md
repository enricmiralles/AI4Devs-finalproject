# Design

Reglas de código aplicables: [backend.md](../../../docs/dev-standards/backend.md),
[autenticacion.md](../../../docs/dev-standards/autenticacion.md), [localizacion.md](../../../docs/dev-standards/localizacion.md),
[frontend.md](../../../docs/dev-standards/frontend.md) y [tests.md](../../../docs/dev-standards/tests.md).

## Context

- El acceso ya existe: `Login.razor` (página estática de Identity) envía `LoginCommand`; `LoginHandler` usa `SignInManager`
  con bloqueo por intentos, cambio de contraseña exigido y cuenta sin confirmar (token a `CorreoSinConfirmar`). El cierre es
  `POST /Account/Logout` → `LogoutCommand` (botón en `NavMenu`, visible desde cualquier pantalla).
- `Login.razor` muestra el enlace de registro si `Autenticacion:UserRegistration` (por defecto `false`, ADR-T-0004) y el
  selector de login externo (sin proveedores configurados, no se ve nada).
- **No existe el estado «inactiva»**: `BloquearUsuarioCommand` fija `LockoutEnd = MaxValue`, que hoy se muestra como bloqueo
  temporal (`/Account/Lockout`). La historia distingue ambas cosas (RN6, CA11) y su gestión es de E01-HU13.
- No hay cabeceras `Cache-Control: no-store` en el servidor.
- No hay `SignInManager` propio: `AddSignInManager()` por defecto.

## Goals / Non-Goals

**Goals:** cumplir R1–R10, RN1, RN4, RN6 y CA1–CA12, reutilizando la base existente.
**Non-Goals:** gestionar el estado inactivo (HU13), el bloqueo temporal (HU02), el cambio obligatorio (HU03), la página de
cuenta pendiente (HU17), el acceso con Google (E10).

## Decisions

1. **Registro: se mantiene el enlace de `Login.razor` condicionado a `Autenticacion:UserRegistration`** (por defecto `false`,
   ADR-T-0004). Decisión del usuario. Alternativa: quitarlo sin condición — descartada por el usuario. **Aviso:** con el
   ajuste activado la página ofrece registro, lo que se aparta de R4 de la historia (que pide «ninguna opción»); se acepta
   porque el ajuste es de la instalación y viene desactivado. Si se quiere reflejar en la historia, se corrige en
   `docs/funcional/` (fuera de OpenSpec). Las páginas `Register*` y `RegisterUserCommand` no se tocan. No hay cambio de
   código en este punto: solo tests que fijen el comportamiento.
2. **Estado «inactiva» como propiedad propia de `Usuario` (`Activa`, por defecto `true`), no como `LockoutEnd`.** Se añade solo
   el estado y su comprobación en el acceso; el desactivar/reactivar es de HU13. Alternativa: reutilizar `LockoutEnd = MaxValue`
   — descartada: no se distingue de un bloqueo temporal y rompe RN6/CA11. Requiere migración de `DbContext`
   (`defaultValue: true`, así las cuentas existentes siguen entrando). **Propuesta de ADR-T** (pendiente del usuario):
   «Estado de la cuenta (activa/inactiva) separado del bloqueo de Identity». Impacto sobre `BloquearUsuarioCommand`
   (comportamiento actual del bloqueo manual): se deja como está y lo reconcilia HU13 (**pregunta abierta para el usuario**).
3. **Mensajes de rechazo solo con la contraseña correcta (RN6) en `LoginHandler`:** se localiza la cuenta por el correo ya
   recortado y se comprueba la contraseña con `CheckPasswordAsync` (no toca el contador). Si es **incorrecta** → siempre
   `LoginResult` de acceso no válido (sin `IsLockedOut`, sin `CuentaInactiva`, sin token), y el intento fallido se cuenta
   (`AccessFailedAsync`) salvo si la cuenta ya está bloqueada. Si es **correcta**, se aplica el orden: 1) inactiva →
   `CuentaInactiva`; 2) sin confirmar → token a `CorreoSinConfirmar` (CA12: antes que el bloqueo); 3) bloqueada →
   `IsLockedOut`; 4) en otro caso, entra (o 2FA / cambio obligatorio, que ya existen). Cuenta inexistente: acceso no válido.
   Esto reemplaza el uso directo de `PasswordSignInAsync` para el rechazo; la sesión se sigue iniciando con `SignInManager`.
   `LoginResult` gana `CuentaInactiva`. Se mantiene el tiempo de respuesta comparable entre cuenta inexistente y existente
   (ver Riesgos).
4. **Correo recortado en el command** (`Email.Trim()`); la comparación sin mayúsculas ya la hace Identity con el nombre
   normalizado. El DTO `LoginInputModel` no cambia (un `[EmailAddress]` con espacios rechazaría ` Laura@Centro.org `: se
   comprueba y, si falla, se recorta en la página antes de validar; ver tarea 2.3).
5. **Cuenta inactiva también fuera del formulario:** `CanSignIn` del `SignInManager` (subclase registrada con
   `AddSignInManager<T>`) rechaza las inactivas, de modo que lo respetan la revalidación de la cookie (sesión abierta cerrada
   en ≤1 min), `Exchange` de refresh token y «recordarme» (R10). Alternativa: solo comprobar en `LoginHandler` — descartada
   porque «recordarme» no pasa por él.
6. **«Recordarme» (R10):** la cookie persistente ya se revalida (`SecurityStampValidatorOptions`) y `CustomClaimsPrincipalFactory`
   relee los perfiles al regenerar la identidad. Se verifica con un test de integración (CA10) y solo se actúa si falla.
7. **Cierre de sesión y Atrás (R7, CA7):** middleware que añade `Cache-Control: no-store` a las respuestas de páginas
   autenticadas (HTML), para que el navegador no las sirva de su caché al pulsar Atrás; otra pestaña ya cae por la
   revalidación de la cookie/circuito. Alternativa: confiar en el comportamiento por defecto — descartada (el HTML sí se
   cachea en bfcache). Se limita a respuestas con usuario autenticado para no penalizar los recursos estáticos.
8. **Mensaje de inactiva dentro del propio login** (como `errorMessage` con clave nueva en `Textos`/`Auth`), sin página
   nueva: no hay flujo posterior. El texto exacto es una duda abierta de la historia; se usa uno provisional.
9. Sin cambios en `/api/*`: no se sube `VersionCliente.Actual` ni `Version` (api-cliente.md).

## Risks / Trade-offs

- [Documentos funcionales alineados] → E01-HU02 y E01-HU13 se ajustaron y ADR-N-0024 sustituye el punto de ADR-N-0012; este diseño sigue la nueva RN6 de HU01 sin excepciones pendientes.
- [Enumeración de cuentas por tiempo de respuesta] → con la nueva regla ya no se revela el estado con contraseña incorrecta;
  se evita saltarse la comprobación de contraseña con cuentas inexistentes en lo razonable, sin añadir esperas artificiales.
- [Mensaje de inactiva/bloqueo revela que el correo tiene cuenta] → aceptado en RN5, solo a quien conoce la contraseña.
- [Migración con default `true`] → ninguna cuenta existente queda inactiva; `docker compose down -v` no hace falta.
- [Reordenar el bloqueo] → los tests de `BloqueoCuentaTests` y `CorreoSinConfirmarTests` deben seguir en verde.
- [`no-store` en páginas autenticadas] → pierde caché del navegador en esas páginas; el WASM/estáticos no se tocan.

## Migration Plan

Migración EF `AnadirCuentaActiva` (`DbContext`); la aplica `DatabaseInitializer` al arrancar. Rollback: `migrations remove`
antes de desplegar, o migración inversa.

## Open Questions

- Texto definitivo del mensaje de cuenta inactiva (duda abierta de la historia; responde producto).
- Reconciliar `BloquearUsuarioCommand` con el estado inactiva (HU13).
