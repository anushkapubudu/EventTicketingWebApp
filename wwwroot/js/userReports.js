document.addEventListener("DOMContentLoaded", function () {
    const filterButtons = document.querySelectorAll(".filter-btn");
    const rows = document.querySelectorAll("#userTable tbody tr");

    filterButtons.forEach(btn => {
        btn.addEventListener("click", () => {
            const role = btn.getAttribute("data-role");

            rows.forEach(row => {
                const userRole = row.cells[2].textContent.trim();
                row.style.display = (role === "All" || userRole === role) ? "" : "none";
            });
        });
    });
});
