## 1. Preparación

- [x] 1.1 Leer `backend.md` (administración de usuarios y roles, EF y transacciones), `api-cliente.md` (DTO y versión del cliente), `frontend.md` (modales y pestañas) y `localizacion.md`; localizar los tests unitarios, de integración y E2E que usan `EditarUsuarioCommand`, `ActualizarRolesUsuarioCommand`, `PUT /roles` o los botones de la fila.
- [x] 1.2 Confirmar con la persona responsable que HU09, HU14 y HU18 (ajustes de redacción) quedan revalidadas y anotadas en su historial; sin eso, no archivar.

## 2. Servidor

- [x] 2.1 Extraer la lógica de perfiles de `ActualizarRolesUsuarioCommand` (normalizar, retirar y asignar, `RolAdministradorPropio`, HU18 RN7) a una clase de apoyo reutilizable.
- [x] 2.2 Añadir los perfiles a `EditarUsuarioRequest` y aplicarlos en `EditarUsuarioCommand`, con todas las comprobaciones antes de escribir, nivel `Serializable` y una sola renovación del sello de seguridad si cambia un perfil o el correo.
- [x] 2.3 Permitir la edición de la cuenta propia: rechazar solo el cambio de su correo (`UsuarioNoPuedeGestionarSuCuenta`) y quitarse el perfil de administrador; ajustar `RechazarCuentaPropiaAsync` donde corresponda.
- [x] 2.4 Eliminar `ActualizarRolesUsuarioCommand`, su endpoint `PUT /api/usuarios/{id}/roles`, el DTO si queda sin uso y su método en `IUsuariosService`/`UsuariosService`.
- [x] 2.5 Tests unitarios y de integración: datos y perfiles en una acción (también si uno falla), cuenta propia (nombre y apellidos, perfil de profesor, correo rechazado, administrador no se quita), último administrador, cierre de sesiones y guardar sin cambios.

## 3. Cliente

- [x] 3.1 Convertir el contenido de `RolesUsuarioModal.razor` en una sección sin modal ni guardado propio, enlazada al formulario de edición.
- [x] 3.2 Rehacer el modal de edición con pestañas Cuenta, Situación y Contraseña (`Grande`), con las condiciones de visibilidad actuales y la cuenta propia solo con Cuenta (correo y switch de administrador desactivados).
- [x] 3.3 Mover a Situación desbloquear, reactivar, desactivar y reenviar la confirmación, y a Contraseña fijar (formulario), exigir el cambio y restablecer (confirmación en dos pasos).
- [x] 3.4 Reducir la fila del listado al botón de edición (también en la cuenta propia) y retirar de la página los modales de fijar contraseña y de perfiles.
- [x] 3.5 Refrescar la fila y la cuenta del modal tras cada acción; éxito en la página, errores dentro del modal.
- [x] 3.6 Añadir los textos nuevos a `Textos.resx`, `Textos.ca.resx` y `Textos.Designer.cs`, con `nameof`.
- [x] 3.7 Subir `VersionCliente.Actual`, añadirla a `Version` (y a las variables de Docker/tests si procede) y retirar la anterior, según «Versión del cliente».

## 4. Documentación y specs

- [x] 4.1 Actualizar `docs/dev-standards/backend.md` (sección «Roles»: ya no hay `PUT /roles` ni modal de roles; los perfiles se guardan con la edición) y la mención obsoleta de `EliminarUsuarioCommand`.
- [ ] 4.2 Al archivar, sincronizar los deltas de `perfiles-de-cuenta` y `datos-de-cuentas` con las specs vivas (`openspec-archive-change`).

## 5. Verificación

- [x] 5.1 Actualizar los E2E que localizan los botones de la fila o el modal de perfiles.
- [x] 5.2 Comprobar a mano con la app en marcha: cuenta propia, otra administradora, inactiva, bloqueada, pendiente de confirmar y sin correo configurado, en español y catalán.
- [x] 5.3 Ejecutar los unit tests (`--filter "Category!=Integration&Category!=E2E"`) y los de integración.
