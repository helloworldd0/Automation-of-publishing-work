document.addEventListener("DOMContentLoaded", () => {
    const form = document.getElementById("addBookForm");

    form.addEventListener("submit", async(e) => {
        e.preventDefault();

        const title = document.getElementById("title").value.trim();
        const author = document.getElementById("author").value.trim();
        const description = document.getElementById("description").value.trim();
        const price = parseFloat(document.getElementById("price").value);
        const count = parseInt(document.getElementById("count").value);

        const bookData = {
            title,
            author,
            description,
            price,
            count
        };

        try {
            const response = await fetch("http://localhost:5019/api/book", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(bookData)
            });

            if (response.ok) {
                alert("Книга успешно добавлена!");
                window.location.href = "main.html";
            } else {
                alert("Ошибка при добавлении книги");
            }
        } catch (err) {
            alert("Ошибка соединения с сервером");
        }
    });
});