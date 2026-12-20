// Registration page (PG-01): the Student form (US-01).
// The data goes to the API through the shared helper (api.js); the server checks every rule.
(function () {
    const studentForm = document.getElementById("student-form");

    studentForm.addEventListener("submit", async function (event) {
        event.preventDefault();

        // Convenience check only: empty mandatory fields are highlighted before sending.
        if (!api.checkRequired(studentForm)) {
            return;
        }

        const fields = studentForm.elements;
        const body = {
            firstName: fields.firstName.value.trim(),
            lastName: fields.lastName.value.trim(),
            studentId: fields.studentId.value.trim(),
            email: fields.email.value.trim(),
            password: fields.password.value
        };

        api.setLoading(studentForm, true);
        const result = await api.post("/api/auth/register/student", body);

        if (result.ok) {
            accountCreated(studentForm);
        } else {
            // 400 / 409: the messages appear next to the fields (for example a duplicate Student ID or Email).
            api.setLoading(studentForm, false);
            api.showErrors(studentForm, result.error);
        }
    });

    // 201: no automatic login (API-D10). Show the message, then go to the login page.
    function accountCreated(form) {
        api.showMessage(form, "Account created. Taking you to the login page...", "success");
        setTimeout(function () {
            window.location.href = "/Account/Login";
        }, 1500);
    }
})();
