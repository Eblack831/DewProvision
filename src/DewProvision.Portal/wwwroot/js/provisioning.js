document.addEventListener("DOMContentLoaded",()=>{

    const cards=document.querySelectorAll(".provision-card");

    cards.forEach(card=>{

        card.addEventListener("click",()=>{

            card.classList.toggle("active");

        });

    });

});
