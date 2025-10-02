const box = document.querySelector(".rolagem")
const imagens = document.querySelectorAll(".rolagem img")

let cont = 0

function carrossel() {
    cont++

    if (cont > imagens.length - 1) {
        cont = 0
    }
    box.style.transform = `translateX(${-cont * 100}%)`
}

setInterval(carrossel, 1800)