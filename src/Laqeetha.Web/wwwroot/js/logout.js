// Logout control in the navigation bar (US-04).
(function () {
    const button = document.getElementById("logout-button");
    if (!button) {
        return; // not logged in: the navigation has no Logout control
    }

    button.addEventListener("click", async function () {
        button.disabled = true;
        const result = await api.post("/api/auth/logout");

        if (result.ok) {
            // 204: the cookie is cleared; go to the login page.
            window.location.href = "/Account/Login";
            return;
        }

        // 401 (the session already ended) is handled by api.js: it goes to the login page.
        button.disabled = false;
        if (result.status !== 401) {
            alert(result.error.message);
        }
    });
})();
