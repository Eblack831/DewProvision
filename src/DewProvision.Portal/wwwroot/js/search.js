document.addEventListener("DOMContentLoaded", () => {
    const search = document.querySelector(".search-box input");
    if(search){
        search.addEventListener("focus", () => console.log("Search ready."));
    }
});
