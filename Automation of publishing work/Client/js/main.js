document.addEventListener("DOMContentLoaded", async function() {
    await loadNavigation();
    await loadCatalog();
});

let allBooks = [];

async function loadNavigation() {
    const nav = document.getElementById("navBar");
    if (!nav) return;

    const role = sessionStorage.getItem("userRole");
    const login = sessionStorage.getItem("userLogin");

    if (!role || !login) {
        nav.innerHTML = `
            <a href="login.html" class="btn">Войти</a>
            <a href="register.html" class="btn">Регистрация</a>
        `;
        return;
    }

    if (role === "Admin") {
        nav.innerHTML = `
        <a href="add-book.html" class="btn">Добавить книгу</a>
        <a href="works-list.html" class="btn">Работы авторов</a>
            <a href="orders-list.html" class="btn">Все заказы</a>
            <a href="profile.html" class="btn">Профиль</a>
        `;
    } else if (role === "Author") {
        nav.innerHTML = `
            <a href="work-upload.html" class="btn">Отправить работу</a>
            <a href="profile.html" class="btn">Профиль</a>
        `;
        return;
    } else {
        nav.innerHTML = `
        <a href="profile.html" class="btn">Профиль</a>
    `;
    }
}

async function loadCatalog() {
    const catalog = document.getElementById("catalog");
    const role = sessionStorage.getItem("userRole");
    if (!catalog) return;

    try {
        const response = await fetch("http://localhost:5019/api/book");
        if (!response.ok) {
            catalog.innerHTML = "<p>Не удалось загрузить каталог.</p>";
            return;
        }
        allBooks = await response.json();
        renderCatalog(allBooks, role);
    } catch (err) {
        catalog.innerHTML = "<p>Ошибка соединения с сервером.</p>";
    }
}

function renderCatalog(books, role) {
    const catalog = document.getElementById("catalog");
    catalog.innerHTML = "";

    books.forEach(book => {
        const card = document.createElement("div");
        card.className = "book-card";

        card.innerHTML = `
            <h3>${book.title}</h3>
            <p><strong>Автор:</strong> ${book.author}</p>
            <p>${book.description}</p>
            <p><strong>Цена:</strong> ${book.price} руб.</p>
            <p><strong>Количество:</strong> ${book.count}</p>
        `;

        if (role === "Client" || role === "Author") {
            const btn = document.createElement("button");
            btn.textContent = "Заказать";
            btn.onclick = async() => {
                const address = prompt("Введите адрес доставки:");
                if (!address) return;

                const userId = sessionStorage.getItem("userId");

                const orderLoad = {
                    clientId: Number(userId),
                    bookId: book.bookId,
                    price: book.price,
                    deliveryAddress: address
                };

                const res = await fetch("http://localhost:5019/api/order", {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify(orderLoad)
                });

                if (res.ok) {
                    alert("Заказ оформлен!");
                    loadCatalog();
                } else {
                    const text = await res.text();
                    alert("Ошибка оформления заказа: " + text);
                }
            };
            card.appendChild(btn);

        } else if (role === "Admin") {
            const buttonEdit = document.createElement("button");
            buttonEdit.textContent = "Редактировать";
            buttonEdit.onclick = () => window.location.href = `edit-book.html?id=${book.bookId}`;
            card.appendChild(buttonEdit);

            const buttonPrint = document.createElement("button");
            buttonPrint.textContent = "Добавить тираж";
            buttonPrint.onclick = async() => {
                const count = prompt("Введите количество:");
                if (!count) return;

                const res = await fetch(`http://localhost:5019/api/book/${book.bookId}/addPrintRun`, {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify({ count: Number(count) })
                });

                if (res.ok) {
                    alert("Тираж обновлён");
                    loadCatalog();
                } else {
                    alert("Ошибка обновления тиража");
                }
            };

            card.appendChild(buttonPrint);

            const buttonDel = document.createElement("button");
            buttonDel.textContent = "Удалить";
            buttonDel.classList.add("delete-btn");
            buttonDel.onclick = async() => {
                if (!confirm(`Удалить книгу "${book.title}"?`)) return;

                const res = await fetch(`http://localhost:5019/api/book/${book.bookId}`, {
                    method: "DELETE"
                });

                if (res.ok) {
                    alert("Книга удалена");
                    loadCatalog();
                } else {
                    alert("Ошибка удаления");
                }
            };
            card.appendChild(buttonDel);
        }

        catalog.appendChild(card);
    });
}

document.getElementById("searchInput").addEventListener("input", function() {
    const input = this.value.toLowerCase();

    const filtered = allBooks.filter(book =>
        book.title.toLowerCase().includes(input) ||
        book.author.toLowerCase().includes(input) ||
        (book.description && book.description.toLowerCase().includes(input))
    );

    const role = sessionStorage.getItem("userRole");
    renderCatalog(filtered, role);
});