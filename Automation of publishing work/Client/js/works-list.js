document.addEventListener("DOMContentLoaded", loadWorks);

async function loadWorks() {
    const container = document.getElementById("worksContainer");

    try {
        const response = await fetch("http://localhost:5019/api/work");
        if (!response.ok) {
            container.innerHTML = "Ошибка загрузки работ";
            return;
        }
        let works = await response.json();
        const priority = {
            "На проверке": 1,
            "Одобрена": 2,
            "Отклонена": 2
        };

        works.sort((a, b) => priority[a.status] - priority[b.status]);
        renderWorks(works);
    } catch (err) {
        container.innerHTML = "Ошибка соединения с сервером";
    }
}

function renderWorks(works) {
    const container = document.getElementById("worksContainer");
    container.innerHTML = "";

    works.forEach(work => {
                const card = document.createElement("div");
                card.className = "work-card";

                card.innerHTML = `
            <h3>${work.title}</h3>
            <p class="work-meta"><strong>Автор:</strong> ${work.authorName}</p>
            <p class="work-meta"><strong>Описание:</strong> ${work.description || "—"}</p>
            ${work.rejectReason ? `<p><strong>Причина отклонения:</strong> ${work.rejectReason}</p>` : ""}
            ${work.filePath ? `<p><a href="http://localhost:5019${work.filePath}">Скачать файл</a></p>` : ""}
            <div class="work-actions"></div>
        `;

        const actions = card.querySelector(".work-actions");

        if (work.status === "На проверке") {
            const approveButton = document.createElement("button");
            approveButton.textContent = "Одобрить";
            approveButton.onclick = () => approveWork(work);
            actions.appendChild(approveButton);

            const rejectButton = document.createElement("button");
            rejectButton.textContent = "Отклонить";
            rejectButton.classList.add("reject");
            rejectButton.onclick = () => rejectWork(work);
            actions.appendChild(rejectButton);
        }

        container.appendChild(card);
    });
}

function approveWork(work) {
    const price = prompt("Введите цену книги:");
    if (!price) return;

    const count = prompt("Введите количество экземпляров:");
    if (!count) return;

    const payload = {
        title: work.title,
        author: work.authorName,
        description: work.description,
        price: Number(price),
        count: Number(count)
    };

    fetch(`http://localhost:5019/api/work/${work.workId}/approve`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(payload)
    })
        .then(r => {
            if (r.ok) {
                alert("Работа одобрена и добавлена как книга");
                loadWorks();
            } else {
                alert("Ошибка при одобрении");
            }
        });
}

function rejectWork(work) {
    const reason = prompt("Укажите причину отклонения:");
    if (!reason) return;

    fetch(`http://localhost:5019/api/work/${work.workId}/reject`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ reason })
    })
        .then(r => {
            if (r.ok) {
                alert("Работа отклонена");
                loadWorks();
            } else {
                alert("Ошибка при отклонении");
            }
        });
}