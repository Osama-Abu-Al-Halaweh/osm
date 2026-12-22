// Handover page for Security Officers (PG-14, US-23).
// Shows the recipient (the claimant's name and Student ID from EP-20) as read-only text.
// AC-1: after "Confirm Recipient Identity", "Complete Handover" records the handover (EP-26) and the item becomes Returned.
// AC-2: without the confirmation nothing is recorded: the complete button stays disabled
// (and the API still refuses a request without identityConfirmed: true).
// API data and API messages are put on the page as text only (api.setText / api.showMessage), never as HTML (NFR-04).
(function () {
    const page = document.getElementById("handover-page");
    const claimId = Number(page.dataset.claimId);
    const loading = document.getElementById("loading");
    const recipientSection = document.getElementById("recipient-section");
    const actionsSection = document.getElementById("handover-actions");
    const identityState = document.getElementById("identity-state");
    const confirmButton = document.getElementById("confirm-identity-button");
    const completeButton = document.getElementById("complete-handover-button");

    let identityConfirmed = false;

    async function loadClaim() {
        const result = await api.get("/api/claims/" + claimId);
        loading.hidden = true;
        if (!result.ok) {
            api.showMessage(page, result.error.message, "error");
            return;
        }

        const claim = result.data;
        setField("name", claim.claimant.firstName + " " + claim.claimant.lastName);
        setField("studentId", claim.claimant.studentId);
        setField("itemName", claim.itemName);
        setField("claimStatus", claim.claimStatus);
        setField("itemStatus", claim.itemStatus);
        recipientSection.hidden = false;

        // Only an Approved claim whose item is still Reserved can be handed over.
        const canHandOver = claim.claimStatus === "Approved" && claim.itemStatus === "Reserved";
        actionsSection.hidden = !canHandOver;
        if (!canHandOver) {
            api.showMessage(page, claim.itemStatus === "Returned"
                ? "This item was already handed over."
                : "Only an approved claim whose item is Reserved can be handed over.", "error");
        }
    }

    // Step 1: the Officer has checked the student card. Only now can the handover be completed.
    function confirmIdentity() {
        identityConfirmed = true;
        confirmButton.disabled = true;
        completeButton.disabled = false;
        api.setText(identityState, "The recipient's identity is confirmed.");
    }

    // Step 2: record the handover. The Officer comes from the session; no Student ID is sent.
    async function completeHandover() {
        if (!identityConfirmed) {
            return;
        }

        completeButton.disabled = true;
        const result = await api.post("/api/handovers", { claimId: claimId, identityConfirmed: true });

        await loadClaim();
        if (result.ok) {
            api.showMessage(page, "Handover recorded. The item is now Returned.", "success");
        } else {
            completeButton.disabled = false;
            api.showMessage(page, result.error.message, "error");
        }
    }

    // Puts one value in <dd data-recipient="{name}"> as text.
    function setField(name, value) {
        api.setText(recipientSection.querySelector("[data-recipient=\"" + name + "\"]"), value);
    }

    confirmButton.addEventListener("click", confirmIdentity);
    completeButton.addEventListener("click", completeHandover);
    loadClaim();
})();
