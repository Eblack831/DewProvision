document.addEventListener("DOMContentLoaded",()=>{

    const chips=document.querySelectorAll(".group-chip");

    chips.forEach(chip=>{

        chip.addEventListener("click",()=>{

            chip.classList.toggle("active");

        });

    });

});
