document.addEventListener("DOMContentLoaded",()=>{

    const metrics=document.querySelectorAll(".reporting-card");

    metrics.forEach(metric=>{

        metric.addEventListener("click",()=>{

            metric.classList.toggle("active");

        });

    });

});
