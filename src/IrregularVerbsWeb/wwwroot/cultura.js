// Cultura de la petición que cargó la página: el servidor la declara en <html lang>. WebAssembly la lee de aquí antes
// de arrancar para usar la misma que el prerender, sin un segundo almacén (localStorage) que pueda divergir de la cookie.
window.culturaDeLaPagina = () => document.documentElement.lang;
