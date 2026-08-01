document.addEventListener("DOMContentLoaded",()=>{

    const events=document.querySelectorAll(".audit-event");

    events.forEach(event=>{

        event.addEventListener("click",()=>{

            event.classList.toggle("active");

        });

    });

});
