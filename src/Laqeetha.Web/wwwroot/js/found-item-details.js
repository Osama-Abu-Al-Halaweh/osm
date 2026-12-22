// Found Item details page (PG-04, US-17) with the Claim form.
// The item comes from EP-14. A Student sees only Item Name, Description, Location, Date Found and Status (US-12 AC-3);
// a missing item, or one that is no longer Available, gives 404 and the page says so.
// The form sends { foundItemId, proofDetails } to EP-17: 201 -> the Claim is saved as Pending (AC-1);
// 400 -> the message next to Proof details (AC-3); 409 CLAIM_ALREADY_PENDING or ITEM_NOT_AVAILABLE -> the API message.
// API data is put on the page as text only (api.setText), never as HTML (NFR-04).
(function () {
    const details = document.getElementById("item-details");
    const itemId = Number(details.dataset.itemId);
    const loading = document.getElementById("loading");
    const detailsList = document.getElementById("details-list");
    const form = document.getElementById("claim-form");

    async function loadItem() {
        const result = await api.get("/api/found-items/" + itemId);
        loading.hidden = true;

        if (!result.ok) {
            // 404: the item does not exist or is no longer Available. No claim form in that case.
            const message = result.status === 404
                ? "This found item is not available. It may have been claimed or removed."
                : result.error.message;
            api.showMessage(details, message, "error");
            return;
        }

        const item = result.data;
        ["itemName", "description", "location", "dateFound", "status"].forEach(function (name) {
            api.setText(details.querySelector('[data-detail="' + name + '"]'), item[name]);
        });

        detailsList.hidden = false;
        form.hidden = false;
    }

    form.addEventListener("submit", async function (event) {
        event.preventDefault();

        // Convenience check only; the server checks again (AC-3: empty proof is not saved).
        if (!api.checkRequired(form)) {
            return;
        }

        api.setLoading(form, true);
        const result = await api.post("/api/claims", {
            foundItemId: itemId,
            proofDetails: form.elements["proofDetails"].value
        });
        api.setLoading(form, false);

        if (result.ok) {
            form.reset();
            api.showMessage(form, "Your claim was submitted. Its status is " + result.data.claimStatus +
                ". You can follow it on the My Claims page.", "success");
            return;
        }

        // 400 -> next to Proof details; 409 (errors is null) -> the API message above the form field.
        api.showErrors(form, result.error);
    });

    loadItem();
})();
