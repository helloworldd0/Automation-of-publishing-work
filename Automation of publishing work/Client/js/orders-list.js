document.addEventListener("DOMContentLoaded", loadOrders);

async function loadOrders() {
    const container = document.getElementById("ordersContainer");

    try {
        const response = await fetch("http://localhost:5019/api/order");
        if (!response.ok) {
            container.innerHTML = "Ошибка загрузки заказов";
            return;
        }

        const orders = await response.json();
        orders.sort((a, b) => new Date(b.date) - new Date(a.date));
        renderOrders(orders);

    } catch (err) {
        container.innerHTML = "Ошибка соединения с сервером";
    }
}

function renderOrders(orders) {
    const container = document.getElementById("ordersContainer");
    container.innerHTML = "";

    if (orders.length === 0) {
        container.innerHTML = "<p>Заказов пока нет.</p>";
        return;
    }

    orders.forEach(order => {
        const card = document.createElement("div");
        card.className = "order-card";

        card.innerHTML = `
    <h3>Заказ №${order.orderId}</h3>
    <p><strong>Клиент:</strong> ${order.clientName}</p>
    <p><strong>Книга:</strong> ${order.bookTitle}</p>
    <p><strong>Цена:</strong> ${order.priceAtPurchase} руб.</p>
    <p><strong>Адрес доставки:</strong> ${order.deliveryAddress}</p>
    <p><strong>Дата:</strong> ${new Date(order.date).toLocaleString()}</p>
`;

        container.appendChild(card);
    });
}