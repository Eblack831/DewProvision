document.addEventListener("DOMContentLoaded", function () {

    const buttons = document.querySelectorAll("[data-tab-target]");

    buttons.forEach(button => {

        button.addEventListener("click", function () {

            const target = button.getAttribute("data-tab-target");

            document.querySelectorAll(".tab-pane")
                .forEach(tab => {
                    tab.classList.remove("active");
                });

            document.querySelectorAll(".nav-link")
                .forEach(link => {
                    link.classList.remove("active");
                });

            const pane = document.querySelector(target);

            if (pane) {
                pane.classList.add("active");
            }

            button.classList.add("active");

        });

    });

});
