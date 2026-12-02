// Cierra el menú colapsado del navbar (vista móvil) al pulsar un enlace de navegación.
// No se usa data-bs-toggle="collapse" en los enlaces porque Bootstrap cancela el click de los <a>
// y Blazor no llegaría a interceptar la navegación.
document.addEventListener("click", (event) => {
    const enlace = event.target.closest(".navbar .nav-link:not(.dropdown-toggle), .navbar .dropdown-item");
    if (!enlace) {
        return;
    }

    const menu = document.getElementById("menuPrincipal");
    if (menu && menu.classList.contains("show")) {
        bootstrap.Collapse.getOrCreateInstance(menu, { toggle: false }).hide();
    }
});
