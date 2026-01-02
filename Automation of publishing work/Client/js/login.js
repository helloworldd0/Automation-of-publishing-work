document.getElementById("loginForm").addEventListener("submit", async function(e) {
    e.preventDefault();

    const loginData = {
        login: document.getElementById("login").value,
        password: document.getElementById("password").value
    };

    try {
        const response = await fetch("http://localhost:5019/api/authorization/login", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(loginData)
        });

        if (response.ok) {
            const data = await response.json();
            sessionStorage.setItem("userId", data.userId);
            sessionStorage.setItem("userRole", data.role);
            sessionStorage.setItem("userLogin", loginData.login);
            sessionStorage.setItem("userRole", data.role);
            sessionStorage.setItem("userLogin", loginData.login);
            sessionStorage.setItem("firstName", data.firstName);
            sessionStorage.setItem("lastName", data.lastName);
            sessionStorage.setItem("patronymic", data.patronymic);
            window.location.href = "main.html";
        } else {
            alert("Ошибка входа: неверный логин или пароль");
        }
    } catch (err) {
        alert("Ошибка соединения с сервером: " + err.message);
    }
});