// Login page (PG-02, US-03). Sends the credentials to the API through the shared helper (api.js).
(function () {
    const form = document.getElementById("login-form");

    form.addEventListener("submit", async function (event) {
        event.preventDefault();

        // Convenience check only: empty mandatory fields are highlighted before sending.
        if (!api.checkRequired(form)) {
            return;
        }

        api.setLoading(form, true);
        const result = await api.post("/api/auth/login", {
            email: form.elements.email.value.trim(),
            password: form.elements.password.value
        });

        if (result.ok) {
            // 200: the API returns the role (API-D11); a full page navigation loads the landing page
            // with the new cookie and a new anti-forgery token.
            window.location.href = landingPage(result.data.role);
            return;
        }

        // 401 INVALID_CREDENTIALS: one generic message. 400: messages next to the fields.
        api.setLoading(form, false);
        api.showErrors(form, result.error);
    });

    function landingPage(role) {
        return role === "SecurityOfficer" ? "/FoundItems/Manage" : "/FoundItems";
    }
})();
