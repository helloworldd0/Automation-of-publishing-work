document.getElementById("registerForm").addEventListener("submit", async function(e) {
    e.preventDefault();

    const roleValue = document.getElementById("role").value;
    let userRole;

    if (roleValue === "Author") {
        userRole = 1;
    } else if (roleValue === "Client") {
        userRole = 2;
    }

    const user = {
        firstName: document.getElementById("firstName").value,
        lastName: document.getElementById("lastName").value,
        patronymic: document.getElementById("patronymic").value,
        login: document.getElementById("login").value,
        password: document.getElementById("password").value,
        role: userRole
    };

    try {
        const response = await fetch("http://localhost:5019/api/authorization/register", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(user)
        });

        if (response.ok) {
            const data = await response.json();
            sessionStorage.setItem("userId", data.userId);
            sessionStorage.setItem("userRole", data.role);
            sessionStorage.setItem("userLogin", data.login);
            sessionStorage.setItem("firstName", data.firstName);
            sessionStorage.setItem("lastName", data.lastName);
            sessionStorage.setItem("patronymic", data.patronymic);
            window.location.href = "main.html";
        } else {
            const error = await response.text();
            alert("Ошибка: " + error);
        }
    } catch (err) {
        alert("Ошибка соединения с сервером: " + err.message);
    }
});