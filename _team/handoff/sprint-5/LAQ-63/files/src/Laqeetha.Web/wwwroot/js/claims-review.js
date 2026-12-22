// Claims Review page (PG-12, US-19): every claim for Security Officers (EP-19), newest first,
// with a status filter (AC-1). Each row links to the claim details page (PG-13).
// API data is put on the page as text only (api.setText), never as HTML (NFR-04).
(function () {
    const filterForm = document.getElementById("filter-form");
    const statusSelect = document.getElementById("filter-status");
    const loading = document.getElementById("loading");
    const emptyState = document.getElementById("empty-state");
    const table = document.getElementById("claims-table");
    const tableBody = document.getElementById("claims-body");

    filterForm.addEventListener("submit", function (event) {
        event.preventDefault();
        loadClaims();
    });

    statusSelect.addEventListener("change", loadClaims);

    // "All statuses" sends no filter: /api/claims; otherwise for example /api/claims?status=Pending
    async function loadClaims() {
        api.clearErrors(filterForm);
        api.setLoading(filterForm, true);
        loading.hidden = false;

        const status = statusSelect.value;
        const url = "/api/claims" + (status ? "?status=" + encodeURIComponent(status) : "");
        const result = await api.get(url);

        api.setLoading(filterForm, false);
        loading.hidden = true;
        tableBody.replaceChildren();

        if (!result.ok) {
            // 400 for an unknown status: the message appears next to the Claim Status field.
            api.showErrors(filterForm, result.error);
            table.hidden = true;
            emptyState.hidden = true;
            return;
        }

        const claims = result.data.items;
        claims.forEach(function (claim) {
            tableBody.appendChild(buildRow(claim));
        });

        emptyState.hidden = claims.length > 0;
        table.hidden = claims.length === 0;
    }

    function buildRow(claim) {
        const row = document.createElement("tr");
        addCell(row, claim.itemName);
        addCell(row, claim.claimant.firstName + " " + claim.claimant.lastName);
        addCell(row, claim.claimant.studentId);

        const claimStatus = addCell(row, claim.claimStatus);
        claimStatus.className = "status status-" + claim.claimStatus.toLowerCase();

        const itemStatus = addCell(row, claim.itemStatus);
        itemStatus.className = "status status-" + claim.itemStatus.toLowerCase();

        addCell(row, new Date(claim.createdAt).toLocaleDateString());

        const actions = addCell(row, "");
        actions.className = "row-actions";
        const viewLink = document.createElement("a");
        viewLink.className = "btn btn-small";
        viewLink.href = "/Claims/Review/" + claim.id;
        api.setText(viewLink, "View");
        actions.appendChild(viewLink);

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
