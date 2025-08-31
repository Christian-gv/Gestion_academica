/// Animación simple en las tablas (resaltar fila seleccionada)
document.addEventListener("DOMContentLoaded", function () {
    let rows = document.querySelectorAll("table tbody tr");
    rows.forEach(row => {
        row.addEventListener("click", () => {
            rows.forEach(r => r.classList.remove("table-active"));
            row.classList.add("table-active");
        });
    });
});

// Confirmación antes de eliminar
function confirmarEliminacion(event) {
    if (!confirm("¿Estás seguro de eliminar este registro?")) {
        event.preventDefault();
    }
}
