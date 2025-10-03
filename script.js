const API_URL = "http://localhost:5113/api/Imagens"; // ajuste a porta da sua API

async function cadastrarImagem() {
    const imagem = {
        descricao: document.getElementById("descricao").value,
        url: document.getElementById("url").value
    };

    const res = await fetch(API_URL, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(imagem)
    });

    if (res.ok) {
        alert("Imagem cadastrada!");
        listarImagens();
    } else {
        alert("Erro ao cadastrar imagem.");
    }
}

async function buscarImagem() {
    const id = document.getElementById("buscarId").value;
    const res = await fetch(`${API_URL}/${id}`);
    
    if (res.ok) {
        document.getElementById("resultadoBusca").innerText = JSON.stringify(await res.json(), null, 2);
    } else {
        document.getElementById("resultadoBusca").innerText = "Imagem não encontrada!";
    }
}

async function atualizarImagem() {
    const id = document.getElementById("atualizarId").value;
    const imagem = {
        descricao: document.getElementById("novaDescricao").value,
        url: document.getElementById("novaUrl").value
    };

    const res = await fetch(`${API_URL}/${id}`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(imagem)
    });

    if (res.ok) {
        alert("Imagem atualizada!");
        listarImagens();
    } else {
        alert("Erro ao atualizar imagem.");
    }
}

async function deletarImagem() {
    const id = document.getElementById("deletarId").value;
    const res = await fetch(`${API_URL}/${id}`, { method: "DELETE" });

    if (res.ok) {
        alert("Imagem deletada!");
        listarImagens();
    } else {
        alert("Erro ao deletar imagem.");
    }
}

async function listarImagens() {
    const res = await fetch(API_URL);
    if (!res.ok) {
        alert("Erro ao carregar imagens.");
        return;
    }
    const imagens = await res.json();

    const galeria = document.getElementById("galeria");
    galeria.innerHTML = "";

    imagens.forEach(img => {
        const div = document.createElement("div");
        div.classList.add("item");
        div.innerHTML = `
            <img src="${img.url}" alt="${img.descricao}">
            <p><b>${img.id}</b> - ${img.descricao}</p>
        `;
        galeria.appendChild(div);
    });
}
