// -------------------------------------------------------------
// Utilidades globales del sitio
// - ajaxSetup: + token antiforgery a toda petición jQuery que no sea GET.
// - escapeHtml / mostrarMensaje / confirmar: helpers compartidos por todas las pantallas.
// -------------------------------------------------------------


$.ajaxSetup({
    beforeSend: function (xhr, settings) {
        let metodo = (settings.type || 'GET').toUpperCase();

        if (metodo === 'GET') {
            return;
        }

        let token = $("input[name='__RequestVerificationToken']").first().val();

        if (token) {
            xhr.setRequestHeader('X-CSRF-TOKEN', token);
        }
    }
});

function escapeHtml(texto) {
    return $('<div>').text(texto ?? '').html();
}

// escapeHtml no escapa comillas: para valores dentro de atributos se usa esta
function escapeAttr(texto) {
    return escapeHtml(texto).replace(/"/g, '&quot;').replace(/'/g, '&#39;');
}

// "2026-11-09" -> "09/11/2026" sin pasar por Date (evita el desfase de zona horaria)
function fechaCorta(iso) {
    if (!iso) return '';
    const [anio, mes, dia] = String(iso).substring(0, 10).split('-');
    return `${dia}/${mes}/${anio}`;
}

// Fecha local en formato yyyy-MM-dd (para los <input type="date">)
function fechaIso(d) {
    return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`;
}

// Monto en colones: 125000 -> "₡125 000,00"
const formatoColones = new Intl.NumberFormat('es-CR', { style: 'currency', currency: 'CRC' });

function formatoMonto(monto) {
    return formatoColones.format(Number(monto) || 0);
}


/**
 * Notificación tipo "toast" en la esquina superior derecha.
 * @param {string} mensaje
 * @param {'success'|'danger'|'warning'|'info'} tipo
 */
function mostrarMensaje(mensaje, tipo = 'success') {
    let $contenedor = $('#toastContainer');

    if ($contenedor.length === 0) {
        $contenedor = $('<div id="toastContainer" class="toast-container position-fixed top-0 end-0 p-3"></div>')
            .css('z-index', 1090)
            .appendTo('body');
    }

    const iconos = {
        success: 'bi-check-circle-fill',
        danger: 'bi-exclamation-triangle-fill',
        warning: 'bi-exclamation-circle-fill',
        info: 'bi-info-circle-fill'
    };

    let $toast = $(`
        <div class="toast align-items-center text-bg-${tipo} border-0" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="d-flex">
                <div class="toast-body d-flex align-items-center gap-2">
                    <i class="bi ${iconos[tipo] ?? iconos.info}"></i>
                    <span class="toast-texto"></span>
                </div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Cerrar"></button>
            </div>
        </div>`);

    $toast.find('.toast-texto').text(mensaje ?? '');

    $contenedor.append($toast);

    let toast = new bootstrap.Toast($toast[0], { delay: tipo === 'danger' ? 6000 : 3500 });

    $toast.on('hidden.bs.toast', function () { $toast.remove(); });

    toast.show();
}

/**
 * Confirmación con modal de Bootstrap.
 */
function confirmar(mensaje, textoBoton = 'Confirmar', tipoBoton = 'danger') {
    return new Promise(function (resolve) {
        let $modal = $(`
            <div class="modal fade" tabindex="-1" aria-hidden="true">
                <div class="modal-dialog modal-dialog-centered">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title">
                                <i class="bi bi-question-circle"></i> Confirmar acción
                            </h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
                        </div>
                        <div class="modal-body"></div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancelar</button>
                            <button type="button" class="btn btn-${tipoBoton} btn-confirmar"></button>
                        </div>
                    </div>
                </div>
            </div>`);

        $modal.find('.modal-body').text(mensaje);
        $modal.find('.btn-confirmar').text(textoBoton);

        let confirmado = false;
        let modal = new bootstrap.Modal($modal[0]);

        $modal.find('.btn-confirmar').on('click', function () {
            confirmado = true;
            modal.hide();
        });

        $modal.on('hidden.bs.modal', function () {
            $modal.remove();
            resolve(confirmado);
        });

        $modal.appendTo('body');
        modal.show();
    });
}

// Fechas UTC renderizadas en servidor, navegador convierte fecha UTC a la hora local del usuario.

$(function ()
{
    $("[data-fecha-utc]").each(function ()
    {
        let fecha = new Date($(this).attr("data-fecha-utc"));

        if (isNaN(fecha))
        {
            return;
        }

        let opciones = $(this).attr("data-formato") === "fecha-hora"
            ? { dateStyle: 'medium', timeStyle: 'short' }
            : { dateStyle: 'medium' };

        $(this).text(fecha.toLocaleString('es-CR', opciones));
    });
});

// Menú lateral

(function () {
    const CLAVE = 'lnsd.menu.abiertas';

    function guardar() {
        const abiertas = Array.from(document.querySelectorAll('[data-menu-grupo].show')).map(el => el.id);
        try { localStorage.setItem(CLAVE, JSON.stringify(abiertas)); } catch (e) { /* almacenamiento bloqueado: no se recuerda */ }
    }

    document.querySelectorAll('[data-menu-grupo]').forEach(function (panel) {
        panel.addEventListener('shown.bs.collapse', guardar);
        panel.addEventListener('hidden.bs.collapse', guardar);
    });
})();
