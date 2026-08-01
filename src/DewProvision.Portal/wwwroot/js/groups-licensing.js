document.addEventListener("DOMContentLoaded",()=>{

    const groups=document.querySelectorAll(".group-chip");

    groups.forEach(group=>{

        group.addEventListener("click",()=>{

            group.classList.toggle("active");

        });

    });

});
