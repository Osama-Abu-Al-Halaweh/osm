// My Claims page (PG-05, US-18): the logged-in student's claims (EP-18), newest first.
// Each row shows the item name, the claim status and the item's CURRENT status (AC-1);
// items that are Reserved or Returned still show their name and status (AC-2).
// API data is put on the page as text only (api.setText), never as HTML (NFR-04).
(function () {
    const container = document.getElementById("my-claims");
    const loading = document.getElementById("loading");
    const emptyState = document.getElementById("empty-state");
    const table = document.getElementById("claims-table");
    const tableBody = document.getElementById("claims-body");

    async function loadClaims() {
        loading.hidden = false;
        const result = await api.get("/api/claims/my");
        loading.hidden = true;

        if (!result.ok) {
            api.showMessage(container, result.error.message, "error");
            return;
        }

        const claims = result.data.items;
        tableBody.replaceChildren();
        claims.forEach(function (claim) {
            tableBody.appendChild(buildRow(claim));
        });

        // No claims -> the empty state instead of the table.
        emptyState.hidden = claims.length > 0;
        table.hidden = claims.length === 0;
    }

    function buildRow(claim) {
        const row = document.createElement("tr");

        // Plain text, not a link: the details page is only for Available items.
        addCell(row, claim.itemName);
        addCell(row, claim.proofDetails);

        const claimStatus = addCell(row, claim.claimStatus);
        claimStatus.className = "status status-" + claim.claimStatus.toLowerCase();

        const itemStatus = addCell(row, claim.itemStatus);
        itemStatus.className = "status status-" + claim.itemStatus.toLowerCase();

        addCell(row, new Date(claim.createdAt).toLocaleDateString());
        return row;
    }

    function addCell(row, value) {
        const cell = document.createElement("td");
        api.setText(cell, value);
        row.appendChild(cell);
        return cell;
    }

    loadClaims();
})();
