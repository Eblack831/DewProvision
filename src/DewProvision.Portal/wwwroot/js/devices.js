document.addEventListener("DOMContentLoaded",()=>{

    const devices=document.querySelectorAll(".device-card");

    devices.forEach(device=>{

        device.addEventListener("click",()=>{

            device.classList.toggle("active");

        });

    });

});
