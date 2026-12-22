// Claim details page for Security Officers (PG-13, US-19).
// Shows the proof details, the claimant's name and Student ID (EP-20, Officer view) and the found item (EP-14) (AC-2).
// US-20 / US-21: while the claim is Pending, the Officer can approve it (EP-21) or reject it (EP-22) after a confirmation.
// US-23: an Approved claim links to the handover page (PG-14) while its item is still Reserved.
// API data and API messages are put on the page as text only (api.setText / api.showMessage), never as HTML (NFR-04).
(function () {
    const page = document.getElementById("claim-page");
    const claimId = Number(page.dataset.claimId);
    const loading = document.getElementById("loading");
    const claimSection = document.getElementById("claim-section");
    const claimantSection = document.getElementById("claimant-section");
    const itemSection = document.getElementById("item-section");
    const actionsSection = document.getElementById("claim-actions");
    const approveButton = document.getElementById("approve-button");
    const rejectButton = document.getElementById("reject-button");
    const handoverSection = document.getElementById("handover-section");
    const handoverText = document.getElementById("handover-text");
    const handoverLinkPlace = document.getElementById("handover-link-place");

    async function loadClaim() {
        const result = await api.get("/api/claims/" + claimId);
        if (!result.ok) {
            loading.hidden = true;
            api.showMessage(page, result.error.message, "error");
            return;
        }

        const claim = result.data;
        setField(claimSection, "claim", "claimStatus", claim.claimStatus);
        setField(claimSection, "claim", "proofDetails", claim.proofDetails);
        setField(claimSection, "claim", "createdAt", new Date(claim.createdAt).toLocaleString());
        setField(claimSection, "claim", "reviewedAt",
            claim.reviewedAt ? new Date(claim.reviewedAt).toLocaleString() : "Not reviewed yet");
        setField(claimantSection, "claimant", "name", claim.claimant.firstName + " " + claim.claimant.lastName);
        setField(claimantSection, "claimant", "studentId", claim.claimant.studentId);
        claimSection.hidden = false;
        claimantSection.hidden = false;

        // The Claim shape has only the item name and status, so the full found item comes from EP-14
        // (Officers can read items in every status).
        const itemResult = await api.get("/api/found-items/" + claim.foundItemId);
        loading.hidden = true;
        if (!itemResult.ok) {
            api.showMessage(page, itemResult.error.message, "error");
            return;
        }

        const item = itemResult.data;
        ["itemName", "description", "location", "dateFound", "status"].forEach(function (name) {
            setField(itemSection, "item", name, item[name]);
        });
        itemSection.hidden = false;

        // The decision actions are only for a Pending claim.
        actionsSection.hidden = claim.claimStatus !== "Pending";

        // The handover is only for an Approved claim. The link is shown while the item is still Reserved.
        const isApproved = claim.claimStatus === "Approved";
        const canHandOver = isApproved && claim.itemStatus === "Reserved";
        handoverSection.hidden = !isApproved;
        handoverLinkPlace.hidden = !canHandOver;
        api.setText(handoverText, canHandOver
            ? "Give the item to the student after checking the student card."
            : "The item was handed over to the student.");
    }

    // US-20: approve after a confirmation. AC-1 Pending + Available -> Approved and the item Reserved.
    // Success: a message and the refreshed details. A conflict (409) shows the API message, also with refreshed details.
    async function approveClaim() {
        const confirmed = window.confirm(
            "Approve this claim? The item will be Reserved for this student and every other pending claim on it will be closed.");
        if (!confirmed) {
            return;
        }

        setActionsDisabled(true);
        const result = await api.post("/api/claims/" + claimId + "/approve");
        setActionsDisabled(false);

        await loadClaim();
        if (result.ok) {
            api.showMessage(page, "Claim approved. The item is now Reserved for this student.", "success");
        } else {
            api.showMessage(page, result.error.message, "error");
        }
    }

    // US-21: reject after a confirmation. AC-1 Pending -> Rejected (the item does not change).
    // Success: a message and the refreshed details. Not Pending (409) shows the API message, with refreshed details.
    async function rejectClaim() {
        const confirmed = window.confirm(
            "Reject this claim? The student will be told that the proof was not enough.");
        if (!confirmed) {
            return;
        }

        setActionsDisabled(true);
        const result = await api.post("/api/claims/" + claimId + "/reject");
        setActionsDisabled(false);

        await loadClaim();
        if (result.ok) {
            api.showMessage(page, "Claim rejected. The student has been notified.", "success");
        } else {
            api.showMessage(page, result.error.message, "error");
        }
    }

    // While a decision is being sent, its buttons cannot be pressed again.
    function setActionsDisabled(disabled) {
        actionsSection.querySelectorAll("button").forEach(function (button) {
            button.disabled = disabled;
        });
    }

    // Puts one value in <dd data-{group}="{name}"> as text.
    function setField(section, group, name, value) {
        api.setText(section.querySelector("[data-" + group + "=\"" + name + "\"]"), value);
    }

    approveButton.addEventListener("click", approveClaim);
    rejectButton.addEventListener("click", rejectClaim);
    loadClaim();
})();
