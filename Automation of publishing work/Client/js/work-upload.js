document.getElementById("uploadForm").addEventListener("submit", async(e) => {
    e.preventDefault();

    const authorId = sessionStorage.getItem("userId");
    const formData = new FormData();
    formData.append("title", document.getElementById("workTitle").value);
    formData.append("description", document.getElementById("workDescription").value);
    formData.append("file", document.getElementById("workFile").files[0]);
    formData.append("authorId", authorId);

    try {
        const response = await fetch("http://localhost:5019/api/work", {
            method: "POST",
            body: formData
        });

        if (response.ok) {
            alert("Работа отправлена на проверку!");
            window.location.href = "profile.html";
        } else {
            const errorText = await response.text();
            alert("Ошибка при отправке работы" + errorText);
        }
    } catch (err) {
        alert("Ошибка соединения: " + err.message);
    }
});