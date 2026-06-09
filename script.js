
// Quiz

function calcularQuiz(){

    let pontos = 0;

    const respostas = document.querySelectorAll(
        'input[type="radio"]:checked'
    );

    respostas.forEach(resposta=>{
        pontos += Number(resposta.value);
    });

    document.getElementById("resultado").innerHTML =
        `Você acertou ${pontos} de 3 questões!`;
}

// Animação ao rolar

const reveals = document.querySelectorAll(".reveal");

function mostrarElementos(){

    reveals.forEach(elemento=>{

        const topo = elemento.getBoundingClientRect().top;
        const visivel = window.innerHeight - 100;

        if(topo < visivel){
            elemento.classList.add("active");
        }

    });
}

window.addEventListener("scroll", mostrarElementos);

mostrarElementos();