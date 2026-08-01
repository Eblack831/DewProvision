document.addEventListener("DOMContentLoaded",()=>{

    const policies=document.querySelectorAll(".policy-item");

    policies.forEach(policy=>{

        policy.addEventListener("click",()=>{

            policy.classList.toggle("active");

        });

    });

});
