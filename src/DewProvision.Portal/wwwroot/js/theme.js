document.addEventListener("DOMContentLoaded", () => {
    const button = document.getElementById("themeButton");
    if(!button) return;

    button.addEventListener("click", () => {
        const html = document.documentElement;
        const current = html.dataset.theme || "dark";
        html.dataset.theme = current === "dark" ? "light" : "dark";
        localStorage.setItem("aurora-theme", html.dataset.theme);
    });

    const saved = localStorage.getItem("aurora-theme");
    if(saved){
        document.documentElement.dataset.theme = saved;
    }
});
