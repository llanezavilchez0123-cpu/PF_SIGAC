(() => {
    "use strict";

    const formulario = document.getElementById("form-reporte-deudas");
    if (!formulario || !window.SigacReportesGrpc) return;

    const { ReportesClient, DeudasPorSocioSolicitud } = window.SigacReportesGrpc;
    const cliente = new ReportesClient(formulario.dataset.grpcUrl.replace(/\/$/, ""),
        null, { withCredentials: true });
    const seleccion = formulario.querySelector("[name='SocioId']");
    const boton = formulario.querySelector("button[type='submit']");
    const resultado = document.getElementById("resultado-reporte");
    const estado = document.getElementById("estado-reporte");
    const error = document.getElementById("error-reporte");
    const fechaPeru = new Intl.DateTimeFormat("es-PE", {
        timeZone: "America/Lima", day: "2-digit", month: "2-digit", year: "numeric",
        hour: "2-digit", minute: "2-digit", hourCycle: "h23"
    });
    let llamada;
    let version = 0;

    function elemento(etiqueta, texto, clases) {
        const nodo = document.createElement(etiqueta);
        if (texto !== undefined) nodo.textContent = texto;
        if (clases) nodo.className = clases;
        return nodo;
    }

    // Conservar los decimales del servidor sin operar con coma flotante.
    function moneda(importe) {
        const [entero, decimales] = importe.split(".");
        return `S/ ${entero.replace(/\B(?=(\d{3})+(?!\d))/g, ",")}.${decimales}`;
    }

    function fecha(timestamp) {
        return timestamp ? fechaPeru.format(timestamp.toDate()) : "";
    }

    function tarjetaResumen(titulo, valor, clases) {
        const columna = elemento("div", undefined, "col-md-4");
        const tarjeta = elemento("div", undefined, `card ${clases}`);
        const cuerpo = elemento("div", undefined, "card-body");
        cuerpo.append(elemento("h6", titulo), elemento("h3", valor));
        tarjeta.append(cuerpo);
        columna.append(tarjeta);
        return columna;
    }

    function tabla(titulo, encabezados, filas, mensajeVacio, pie, descripcion) {
        const tarjeta = elemento("div", undefined, "card mb-4");
        tarjeta.append(elemento("div", titulo, "card-header bg-dark text-white"));
        const cuerpo = elemento("div", undefined, "card-body table-responsive");
        if (descripcion) cuerpo.append(elemento("p", descripcion, "text-muted"));
        const tabla = elemento("table", undefined, "table table-bordered table-hover");
        const cabecera = elemento("thead", undefined, "table-dark");
        const encabezado = elemento("tr");
        for (const texto of encabezados) {
            const celda = elemento("th", texto);
            celda.scope = "col";
            encabezado.append(celda);
        }
        cabecera.append(encabezado);
        const datos = elemento("tbody");
        if (filas.length === 0) {
            const fila = elemento("tr");
            const celda = elemento("td", mensajeVacio, "text-center text-muted");
            celda.colSpan = encabezados.length;
            fila.append(celda);
            datos.append(fila);
        }
        for (const valores of filas) {
            const fila = elemento("tr");
            for (const valor of valores) fila.append(elemento("td", valor));
            datos.append(fila);
        }
        tabla.append(cabecera, datos);
        if (pie) {
            const total = elemento("tfoot", undefined, pie.clases);
            const fila = elemento("tr");
            const etiqueta = elemento("th", pie.titulo);
            etiqueta.colSpan = encabezados.length - 1;
            fila.append(etiqueta, elemento("th", moneda(pie.importe)));
            total.append(fila);
            tabla.append(total);
        }
        cuerpo.append(tabla);
        tarjeta.append(cuerpo);
        return tarjeta;
    }

    function mostrarReporte(reporte) {
        const puestos = reporte.getPuestosList();
        const cargos = reporte.getCargosList();
        const pendientes = cargos.filter(c => c.getEstado() === "PENDIENTE");
        const pagos = cargos.filter(c => c.hasPagoId()).sort((a, b) =>
            (b.getFechaPagoUtc()?.getSeconds() ?? 0) - (a.getFechaPagoUtc()?.getSeconds() ?? 0)
            || b.getPagoId() - a.getPagoId()
            || b.getDetalleDeudaId() - a.getDetalleDeudaId());
        const contenido = document.createDocumentFragment();
        const socio = elemento("div", undefined, "alert alert-info");
        socio.append(elemento("strong", reporte.getNombreSocio()),
            document.createTextNode(` — Documento: ${reporte.getDocumento()} `),
            elemento("span", reporte.getActivo() ? "Activo" : "Inactivo",
                `badge ${reporte.getActivo() ? "bg-success" : "bg-secondary"}`));
        const resumen = elemento("div", undefined, "row g-3 mb-4");
        resumen.append(
            tarjetaResumen("Puestos actuales", puestos.filter(p => p.getEsPropietarioActual()).length,
                "bg-dark text-white"),
            tarjetaResumen(`Total pendiente (${pendientes.length} cargos)`,
                moneda(reporte.getTotalPendiente()), "bg-warning"),
            tarjetaResumen(`Total pagado (${pagos.length} cargos)`,
                moneda(reporte.getTotalPagado()), "bg-success text-white"));
        contenido.append(socio, resumen);
        contenido.append(tabla("Puestos del socio",
            ["Código", "Descripción", "Estado", "Relación con el socio"],
            puestos.map(p => [p.getCodigo(), p.hasDescripcion() ? p.getDescripcion() : "Sin descripción",
                p.getActivo() ? "Activo" : "Inactivo",
                p.getEsPropietarioActual() ? "Propietario actual" : "Historial de deudas"]),
            "El socio no tiene puestos actuales ni historial de deudas.", null,
            "Se incluyen los puestos actuales, aunque no tengan cargos, y los puestos con deudas generadas a nombre de este socio."));
        contenido.append(tabla("Cargos pendientes",
            ["ID Cargo", "N.º Deuda", "Puesto", "Concepto", "Fecha de generación (Perú)", "Importe"],
            pendientes.map(c => [c.getDetalleDeudaId(), c.getDeudaId(), c.getCodigoPuesto(),
                c.getConceptoNombre(), fecha(c.getFechaGeneracionUtc()), moneda(c.getImporte())]),
            "No tiene cargos pendientes.",
            { titulo: "TOTAL PENDIENTE", importe: reporte.getTotalPendiente(), clases: "table-warning" }));
        contenido.append(tabla("Pagos aplicados a los cargos del socio",
            ["N.º Pago", "ID Cargo", "Puesto", "Concepto", "Fecha de pago (Perú)", "Cajero", "Importe aplicado"],
            pagos.map(c => [c.getPagoId(), c.getDetalleDeudaId(), c.getCodigoPuesto(),
                c.getConceptoNombre(), fecha(c.getFechaPagoUtc()), c.getCajero(),
                c.hasImportePagado() ? moneda(c.getImportePagado()) : ""]),
            "No tiene pagos aplicados.",
            { titulo: "TOTAL PAGADO POR EL SOCIO", importe: reporte.getTotalPagado(), clases: "table-success" }));
        resultado.replaceChildren(contenido);
        resultado.hidden = false;
    }

    function mensajeError(fallo) {
        switch (fallo.code) {
            case 3: return fallo.message;
            case 5: return "El socio no existe.";
            case 7: return "No tiene permiso para consultar este reporte.";
            case 16: return "Su sesión ha caducado. Inicie sesión nuevamente.";
            case 4: return "La consulta tardó demasiado. Inténtelo nuevamente.";
            default: return "No se pudo consultar el reporte. Inténtelo nuevamente.";
        }
    }

    seleccion.addEventListener("change", () => {
        version++;
        llamada?.cancel();
        boton.disabled = false;
        estado.hidden = true;
        error.hidden = true;
        resultado.replaceChildren();
        resultado.removeAttribute("aria-busy");
    });

    formulario.addEventListener("submit", evento => {
        evento.preventDefault();
        if (!formulario.reportValidity()) return;
        const socioId = Number(seleccion.value);
        if (!Number.isInteger(socioId) || socioId <= 0 || socioId > 2147483647) return;

        const actual = ++version;
        llamada?.cancel();
        error.hidden = true;
        resultado.hidden = true;
        resultado.setAttribute("aria-busy", "true");
        estado.textContent = "Consultando el reporte…";
        estado.hidden = false;
        boton.disabled = true;
        const solicitud = new DeudasPorSocioSolicitud();
        solicitud.setSocioId(socioId);
        llamada = cliente.obtenerDeudasPorSocio(solicitud,
            { deadline: String(Date.now() + 15000) }, (fallo, reporte) => {
                if (actual !== version) return;
                boton.disabled = false;
                estado.hidden = true;
                resultado.removeAttribute("aria-busy");
                if (fallo) {
                    resultado.replaceChildren();
                    error.textContent = mensajeError(fallo);
                    error.hidden = false;
                    return;
                }
                mostrarReporte(reporte);
                const url = new URL(formulario.action);
                url.searchParams.set("SocioId", socioId);
                window.history.replaceState(null, "", url);
            });
    });
})();
