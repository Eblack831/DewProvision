document.addEventListener("DOMContentLoaded",()=>{

    const notifications=document.querySelectorAll(".notification-item");

    notifications.forEach(notification=>{

        notification.addEventListener("click",()=>{

            notification.classList.toggle("active");

        });

    });

});
