document.addEventListener("DOMContentLoaded",()=>{

    const cards=document.querySelectorAll(".integration-card");

    cards.forEach(card=>{

        card.addEventListener("click",()=>{

            card.classList.toggle("active");

        });

    });

});
