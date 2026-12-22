// Lost Report form (PG-07): create a report (US-06) or edit an Open report (US-08).
// The edit page has data-report-id on the form; the create page does not.
// The data goes to the API through the shared helper (api.js); the server checks every rule.
(function () {
    const form = document.getElementById("lost-report-form");
    const reportId = form.dataset.reportId;
    const resolvedMessage = "This lost report is resolved and can no longer be changed.";

    if (reportId) {
        loadReport();
    }

    form.addEventListener("submit", async function (event) {
        event.preventDefault();

        // Convenience check only: empty mandatory fields are highlighted before sending.
        if (!api.checkRequired(form)) {
            return;
        }

        api.setLoading(form, true);
        const result = reportId
            ? await api.put("/api/lost-reports/" + reportId, readForm())
            : await api.post("/api/lost-reports", readForm());
        api.setLoading(form, false);

        if (result.ok && reportId) {
            // 200: the changes are saved; back to the list.
            window.location.href = "/LostReports/My";
            return;
        }

        if (result.ok) {
            // 201: the report is saved with status Open and belongs to the logged-in student.
            form.reset();
            api.showMessage(form, "Your lost report was saved with status Open.", "success");
            return;
        }

        // 400: messages next to the fields. 409 REPORT_RESOLVED: the API message (the report is unchanged).
        api.showErrors(form, result.error);
    });

    // Edit page: fills the form with the report (GET /api/lost-reports/{id}).
    async function loadReport() {
        setFormEnabled(false);
        const result = await api.get("/api/lost-reports/" + reportId);

        if (!result.ok) {
            // 404 missing or 403 another student's report: show the API message, keep the form disabled.
            api.showMessage(form, result.error.message, "error");
            return;
        }

        const report = result.data;
        const fields = form.elements;
        fields.itemName.value = report.itemName;
        fields.description.value = report.description;
        fields.location.value = report.location;
        fields.dateLost.value = report.dateLost;

        if (report.status === "Resolved") {
            // AC-2: a Resolved report cannot be edited.
            api.showMessage(form, resolvedMessage, "error");
            return;
        }

        setFormEnabled(true);
    }

    function setFormEnabled(enabled) {
        form.querySelectorAll("input, textarea, button").forEach(function (element) {
            element.disabled = !enabled;
        });
    }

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
