document.addEventListener("DOMContentLoaded",()=>{

    const search=document.getElementById("employeeSearch");
    const rows=document.querySelectorAll("#employeeTable tbody tr");

    if(search){

        search.addEventListener("keyup",()=>{

            const term=search.value.toLowerCase();

            rows.forEach(row=>{

                const text=row.innerText.toLowerCase();

                row.style.display =
                    text.includes(term)
                    ? ""
                    : "none";

            });

        });

    }

    const refresh=document.getElementById("employeeRefresh");

    if(refresh){

        refresh.addEventListener("click",()=>{

            window.location.reload();

        });

    }

});
