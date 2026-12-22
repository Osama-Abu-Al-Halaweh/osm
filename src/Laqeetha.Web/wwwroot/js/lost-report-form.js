// Lost Report form (PG-07): create a report (US-06).
// The data goes to the API through the shared helper (api.js); the server checks every rule.
(function () {
    const form = document.getElementById("lost-report-form");

    form.addEventListener("submit", async function (event) {
        event.preventDefault();

        // Convenience check only: empty mandatory fields are highlighted before sending.
        if (!api.checkRequired(form)) {
            return;
        }

        api.setLoading(form, true);
        const result = await api.post("/api/lost-reports", readForm());
        api.setLoading(form, false);

        if (result.ok) {
            // 201: the report is saved with status Open and belongs to the logged-in student.
            form.reset();
            api.showMessage(form, "Your lost report was saved with status Open.", "success");
            return;
        }

        // 400: messages next to the fields (for example "Date lost cannot be in the future.").
        api.showErrors(form, result.error);
    });

    // The request body { itemName, description, location, dateLost }. An empty date is sent as null.
    function readForm() {
        const fields = form.elements;
        return {
            itemName: fields.itemName.value.trim(),
            description: fields.description.value.trim(),
            location: fields.location.value.trim(),
            dateLost: fields.dateLost.value || null
        };
    }
})();
