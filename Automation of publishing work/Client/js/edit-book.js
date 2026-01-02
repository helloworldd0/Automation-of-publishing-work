document.addEventListener("DOMContentLoaded", async() => {
    const form = document.getElementById("editBookForm");

    const params = new URLSearchParams(window.location.search);
    const bookId = params.get("id");

    if (!bookId) {
        alert("ID книги не найден");
        window.location.href = "main.html";
        return;
    }

    try {
        const response = await fetch(`http://localhost:5019/api/book/${bookId}`);
        if (!response.ok) {
            alert("Ошибка загрузки данных книги");
            return;
        }

        const book = await response.json();

        document.getElementById("title").value = book.title;
        document.getElementById("author").value = book.author;
        document.getElementById("description").value = book.description;
        document.getElementById("price").value = book.price;
        document.getElementById("count").value = book.count;

    } catch (err) {
        alert("Ошибка соединения с сервером");
    }

    form.addEventListener("submit", async(e) => {
        e.preventDefault();

        const updatedBook = {
            title: document.getElementById("title").value.trim(),
            author: document.getElementById("author").value.trim(),
            description: document.getElementById("description").value.trim(),
            price: parseFloat(document.getElementById("price").value),
            count: parseInt(document.getElementById("count").value)
        };

        try {
            const response = await fetch(`http://localhost:5019/api/book/${bookId}`, {
                method: "PUT",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(updatedBook)
            });

            if (response.ok) {
                alert("Книга успешно обновлена!");
                window.location.href = "main.html";
            } else {
                alert("Ошибка при обновлении книги");
            }
        } catch (err) {
            alert("Ошибка соединения с сервером");
        }
    });
});