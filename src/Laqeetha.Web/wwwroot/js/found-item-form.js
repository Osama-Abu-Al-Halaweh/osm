// Found Item form (PG-11): register a found item (US-12).
// The data goes to the API through the shared helper (api.js); the server checks every rule.
(function () {
    const form = document.getElementById("found-item-form");

    form.addEventListener("submit", async function (event) {
        event.preventDefault();

        // Convenience check only: empty mandatory fields are highlighted before sending.
        if (!api.checkRequired(form)) {
            return;
        }

        api.setLoading(form, true);
        const result = await api.post("/api/found-items", readForm());
        api.setLoading(form, false);

        if (result.ok) {
            // 201: the item is saved with status Available. The form is cleared for the next item.
            form.reset();
            api.showMessage(form, "The found item was registered with status Available.", "success");
            return;
        }

        // 400: messages next to the fields (for example "Date found cannot be in the future.").
        api.showErrors(form, result.error);
    });

    // The request body { itemName, description, location, dateFound }. An empty date is sent as null.
    function readForm() {
        const fields = form.elements;
        return {
            itemName: fields.itemName.value.trim(),
            description: fields.description.value.trim(),
            location: fields.location.value.trim(),
            dateFound: fields.dateFound.value || null
        };
    }
})();
