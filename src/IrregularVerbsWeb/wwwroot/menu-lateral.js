// Menú lateral en pantallas pequeñas (NavMenu y MainLayout): el botón con data-menu-abrir lo abre y los elementos con
// data-menu-cerrar (botón de cierre y velo), la tecla Escape o un enlace del menú lo cierran. El estado es el atributo
// data-menu-abierto de <html>, fuera del árbol de Blazor, así que funciona igual en las páginas interactivas y en las
// estáticas (Identity, «Mi cuenta») y no lo deshace un nuevo render. Desde lg el menú está siempre visible (CSS).
(() => {
    const raiz = document.documentElement;
    const ATRIBUTO = "data-menu-abierto";

    const marcarBotones = (abierto) => {
        document.querySelectorAll("[data-menu-abrir]").forEach((boton) => boton.setAttribute("aria-expanded", String(abierto)));
    };

    const abrir = () => {
        raiz.setAttribute(ATRIBUTO, "");
        marcarBotones(true);
    };

    const cerrar = () => {
        if (!raiz.hasAttribute(ATRIBUTO)) {
            return;
        }
        raiz.removeAttribute(ATRIBUTO);
        marcarBotones(false);
    };

    document.addEventListener("click", (event) => {
        if (event.target.closest("[data-menu-abrir]")) {
            abrir();
        } else if (event.target.closest("[data-menu-cerrar], .menu-lateral a")) {
            cerrar();
        }
    });

    document.addEventListener("keydown", (event) => {
        if (event.key === "Escape") {
            cerrar();
        }
    });
})();
