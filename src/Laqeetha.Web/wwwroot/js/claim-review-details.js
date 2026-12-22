// Claim details page for Security Officers (PG-13, US-19).
// Shows the proof details, the claimant's name and Student ID (EP-20, Officer view) and the found item (EP-14) (AC-2).
// The Approve (US-20) and Reject (US-21) actions are added in Sprint 6 at the marked place below.
// API data is put on the page as text only (api.setText), never as HTML (NFR-04).
(function () {
    const page = document.getElementById("claim-page");
    const claimId = Number(page.dataset.claimId);
    const loading = document.getElementById("loading");
    const claimSection = document.getElementById("claim-section");
    const claimantSection = document.getElementById("claimant-section");
    const itemSection = document.getElementById("item-section");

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

        // ===== PLACE FOR SPRINT 6 (US-20 Approve, US-21 Reject) — not implemented in US-19 =====
        // When claim.claimStatus is "Pending", show the #claim-actions section and connect its buttons here.
    }

    // Puts one value in <dd data-{group}="{name}"> as text.
    function setField(section, group, name, value) {
        api.setText(section.querySelector("[data-" + group + "=\"" + name + "\"]"), value);
    }

    loadClaim();
})();
