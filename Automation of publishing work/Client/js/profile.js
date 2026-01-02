document.addEventListener("DOMContentLoaded", () => {
    const role = sessionStorage.getItem("userRole");
    const login = sessionStorage.getItem("userLogin");
    const firstName = sessionStorage.getItem("firstName");
    const lastName = sessionStorage.getItem("lastName");
    const patronymic = sessionStorage.getItem("patronymic");
    const userId = sessionStorage.getItem("userId");

    const content = document.getElementById("profileContent");

    content.innerHTML = `
        <p><strong>ФИО:</strong> ${lastName || ""} ${firstName || ""} ${patronymic || ""}</p>
        <p><strong>Логин:</strong> ${login}</p>
    `;

    if (role === "Client" || role === "Author") {
        content.innerHTML += `
            <h2>Мои заказы</h2>
            <div id="orders"></div>
        `;
        loadOrders(userId);
    }

    if (role === "Author") {
        content.innerHTML += `
            <h2>Мои работы</h2>
            <div id="works"></div>
        `;
        loadAuthorWorks(login);
    }

    if (role === "Admin") {
        content.innerHTML += `
            <h2>Администрирование</h2>
            <p>У вас есть доступ к управлению книгами, работами и заказами.</p>
        `;
    }

    const logoutButton = document.getElementById("logoutButton");
    if (logoutButton) {
        logoutButton.addEventListener("click", () => {
            sessionStorage.clear();
            window.location.href = "main.html";
        });
    }
});

function loadOrders(userId) {
    fetch("http://localhost:5019/api/order/user/" + userId)
        .then(r => r.json())
        .then(orders => {
            const ordersDiv = document.getElementById("orders");
            ordersDiv.innerHTML = "";

            if (!orders.length) {
                ordersDiv.innerHTML = "<p>Заказов нет.</p>";
                return;
            }

            orders.forEach(o => {
                ordersDiv.innerHTML += `
                    <div class="order-card">
        <p><strong>Книга:</strong> ${o.bookTitle}</p>
        <p><strong>Цена:</strong> ${o.priceAtPurchase} руб.</p>
        <p><strong>Адрес:</strong> ${o.deliveryAddress}</p>
        <p><strong>Дата:</strong> ${new Date(o.date).toLocaleString()}</p>
    </div>
                `;
            });
        })
        .catch(() => {
            document.getElementById("orders").innerHTML = "Ошибка загрузки заказов";
        });
}

function loadAuthorWorks(login) {
    fetch("http://localhost:5019/api/work?login=" + login)
        .then(r => r.json())
        .then(works => {
                const worksDiv = document.getElementById("works");

                worksDiv.innerHTML = `
                <table class="works-table">
                    <thead>
                        <tr>
                            <th>Название</th>
                            <th>Статус</th>
                            <th>Причина отклонения</th>
                        </tr>
                    </thead>
                    <tbody>
                        ${works.map(w => `
                            <tr>
                                <td>${w.title}</td>
                                <td>${w.status}</td>
                                <td>${w.rejectReason || ""}</td>
                            </tr>
                        `).join("")}
                    </tbody>
                </table>
            `;
        })
        .catch(() => {
            document.getElementById("works").innerHTML = "Ошибка загрузки работ";
        });
}