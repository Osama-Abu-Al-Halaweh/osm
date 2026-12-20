// Registration page (PG-01): the Student form (US-01) and the Security Officer form (US-02).
// The data goes to the API through the shared helper (api.js); the server checks every rule.
(function () {
    const studentForm = document.getElementById("student-form");
    const officerForm = document.getElementById("officer-form");

    // Role selector: show only the form of the selected role.
    document.querySelectorAll('input[name="role"]').forEach(function (radio) {
        radio.addEventListener("change", function () {
            studentForm.hidden = radio.value !== "Student";
            officerForm.hidden = radio.value !== "SecurityOfficer";
        });
    });

    studentForm.addEventListener("submit", function (event) {
        event.preventDefault();
        const fields = studentForm.elements;
        submitForm(studentForm, "/api/auth/register/student", {
            firstName: fields.firstName.value.trim(),
            lastName: fields.lastName.value.trim(),
            studentId: fields.studentId.value.trim(),
            email: fields.email.value.trim(),
            password: fields.password.value
        });
    });

    officerForm.addEventListener("submit", function (event) {
        event.preventDefault();
        const fields = officerForm.elements;
        submitForm(officerForm, "/api/auth/register/officer", {
            firstName: fields.firstName.value.trim(),
            lastName: fields.lastName.value.trim(),
            email: fields.email.value.trim(),
            employeeNumber: fields.employeeNumber.value.trim(),
            password: fields.password.value
        });
    });

    async function submitForm(form, url, body) {
        // Convenience check only: empty mandatory fields are highlighted before sending.
        if (!api.checkRequired(form)) {
            return;
        }

        api.setLoading(form, true);
        const result = await api.post(url, body);

        if (result.ok) {
            accountCreated(form);
            return;
        }

        // 400 / 409 field errors appear next to the fields (for example a duplicate Email).
        // 400 REGISTRATION_REJECTED has no field errors, so its one generic API message is shown
        // (it never tells which Employee Number check failed).
        api.setLoading(form, false);
        api.showErrors(form, result.error);
    }

    // 201: no automatic login (API-D10). Show the message, then go to the login page.
    function accountCreated(form) {
        api.showMessage(form, "Account created. Taking you to the login page...", "success");
        setTimeout(function () {
            window.location.href = "/Account/Login";
        }, 1500);
    }
})();
