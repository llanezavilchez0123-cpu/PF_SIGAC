(() => {
    "use strict";

    const contenedor = document.getElementById("notificaciones");
    if (!contenedor || !window.signalR) return;

    const estado = document.getElementById("estado-notificaciones");
    const lista = document.getElementById("lista-notificaciones");
    const conexion = new signalR.HubConnectionBuilder()
        .withUrl(contenedor.dataset.url)
        .withAutomaticReconnect([0, 2000, 10000, 30000])
        .build();
    let detenido = false;
    let reintento;

    function mostrarEstado(mensaje) {
        estado.textContent = mensaje;
        estado.hidden = !mensaje;
    }

    function mostrarNotificacion(notificacion) {
        const aviso = document.createElement("div");
        aviso.className = "alert alert-info alert-dismissible fade show mb-2";
        aviso.setAttribute("role", "status");
        const texto = document.createElement("span");
        texto.textContent = notificacion.mensaje;
        const cerrar = document.createElement("button");
        cerrar.type = "button";
        cerrar.className = "btn-close";
        cerrar.dataset.bsDismiss = "alert";
        cerrar.setAttribute("aria-label", "Cerrar notificación");
        aviso.append(texto, cerrar);
        lista.prepend(aviso);
        while (lista.children.length > 5) lista.lastElementChild.remove();
    }

    conexion.on("PagoRegistrado", mostrarNotificacion);
    conexion.on("DeudasGeneradas", mostrarNotificacion);
    conexion.onreconnecting(() => mostrarEstado("Reconectando las notificaciones…"));
    conexion.onreconnected(() => mostrarEstado(""));
    conexion.onclose(() => {
        if (detenido) return;
        mostrarEstado("Las notificaciones están desconectadas. Intentando reconectar…");
        reintento = window.setTimeout(iniciar, 30000);
    });

    async function iniciar() {
        if (detenido) return;
        try {
            await conexion.start();
            mostrarEstado("");
        } catch {
            if (detenido) return;
            mostrarEstado("Las notificaciones no están disponibles. Intentando reconectar…");
            reintento = window.setTimeout(iniciar, 30000);
        }
    }

    async function detener() {
        detenido = true;
        window.clearTimeout(reintento);
        await conexion.stop();
    }

    document.querySelector("form[data-cerrar-sesion]")?.addEventListener("submit", detener);
    window.addEventListener("pagehide", detener);
    window.addEventListener("pageshow", evento => {
        if (evento.persisted) {
            detenido = false;
            iniciar();
        }
    });
    iniciar();
})();
