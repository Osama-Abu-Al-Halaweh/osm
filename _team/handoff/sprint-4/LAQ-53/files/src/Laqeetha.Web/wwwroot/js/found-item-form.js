// Found Item form (PG-11): register a found item (US-12) or edit an Available item (US-13).
// The edit page has data-item-id on the form; the register page does not.
// The data goes to the API through the shared helper (api.js); the server checks every rule.
(function () {
    const form = document.getElementById("found-item-form");
    const itemId = form.dataset.itemId;
    const notAvailableMessage = "This found item is no longer available and cannot be changed.";

    if (itemId) {
        loadItem();
    }

    form.addEventListener("submit", async function (event) {
        event.preventDefault();

        // Convenience check only: empty mandatory fields are highlighted before sending.
        if (!api.checkRequired(form)) {
            return;
        }

        api.setLoading(form, true);
        const result = itemId
            ? await api.put("/api/found-items/" + itemId, readForm())
            : await api.post("/api/found-items", readForm());
        api.setLoading(form, false);

        if (result.ok && itemId) {
            // 200: the changes are saved; back to the management list.
            window.location.href = "/FoundItems/Manage";
            return;
        }

        if (result.ok) {
            // 201: the item is saved with status Available. The form is cleared for the next item.
            form.reset();
            api.showMessage(form, "The found item was registered with status Available.", "success");
            return;
        }

        // 400: messages next to the fields. 409 ITEM_NOT_AVAILABLE: the API message (the item is unchanged).
        api.showErrors(form, result.error);
    });

    // Edit page: fills the form with the item (GET /api/found-items/{id}).
    async function loadItem() {
        setFormEnabled(false);
        const result = await api.get("/api/found-items/" + itemId);

        if (!result.ok) {
            // 404: the item does not exist. Show the API message and keep the form disabled.
            api.showMessage(form, result.error.message, "error");
            return;
        }

        const item = result.data;
        const fields = form.elements;
        fields.itemName.value = item.itemName;
        fields.description.value = item.description;
        fields.location.value = item.location;
        fields.dateFound.value = item.dateFound;

        if (item.status !== "Available") {
            // AC-2: a Reserved or Returned item cannot be edited.
            api.showMessage(form, notAvailableMessage, "error");
            return;
        }

        setFormEnabled(true);
    }

    function setFormEnabled(enabled) {
        form.querySelectorAll("input, textarea, button").forEach(function (element) {
            element.disabled = !enabled;
        });
    }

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
