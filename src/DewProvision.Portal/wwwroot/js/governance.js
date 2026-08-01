document.addEventListener("DOMContentLoaded",()=>{

    const requests=document.querySelectorAll(".request-item");

    requests.forEach(request=>{

        request.addEventListener("click",()=>{

            request.classList.toggle("active");

        });

    });

});
