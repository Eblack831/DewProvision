document.addEventListener("DOMContentLoaded", () => {
    const btn = document.getElementById("sidebarToggle");
    const sidebar = document.querySelector(".aurora-sidebar");
    if(btn && sidebar){
        btn.addEventListener("click", () => {
            sidebar.classList.toggle("collapsed");
        });
    }
});
