// Officer Lost Reports page (PG-15, US-11): every report with its owner and status, read-only.
// This page only reads data (GET): it has no edit, delete or resolve actions (AC-2).
// API data is put on the page as text only (api.setText), never as HTML (NFR-04).
(function () {
    const container = document.getElementById("all-reports");
    const loading = document.getElementById("loading");
    const emptyState = document.getElementById("empty-state");
    const table = document.getElementById("all-reports-table");
    const tableBody = document.getElementById("all-reports-body");
    const details = document.getElementById("report-details");

    // EP-07: every report with its owner, newest first.
    async function loadReports() {
        const result = await api.get("/api/lost-reports");
        loading.hidden = true;

        if (!result.ok) {
            api.showMessage(container, result.error.message, "error");
            return;
        }

        const reports = result.data.items;
        reports.forEach(function (report) {
            tableBody.appendChild(buildRow(report));
        });

        emptyState.hidden = reports.length > 0;
        table.hidden = reports.length === 0;
    }

    function buildRow(report) {
        const row = document.createElement("tr");
        addCell(row, report.itemName);
        addCell(row, report.location);
        addCell(row, report.dateLost);

        const status = addCell(row, report.status);
        status.className = "status status-" + report.status.toLowerCase();

        addCell(row, ownerName(report.owner));

        const viewCell = addCell(row, "");
        const viewButton = document.createElement("button");
        viewButton.type = "button";
        viewButton.className = "btn btn-small";
        api.setText(viewButton, "View");
        viewButton.addEventListener("click", function () {
            showDetails(report.id);
        });
        viewCell.appendChild(viewButton);

        return row;
    }

    // EP-08: one report with its owner, shown in the read-only details panel.
    async function showDetails(reportId) {
        const result = await api.get("/api/lost-reports/" + reportId);
        if (!result.ok) {
            api.showMessage(container, result.error.message, "error");
            return;
        }

        const report = result.data;
        setDetail("itemName", report.itemName);
        setDetail("description", report.description);
        setDetail("location", report.location);
        setDetail("dateLost", report.dateLost);
        setDetail("status", report.status);
        setDetail("owner", ownerName(report.owner));
        setDetail("studentId", report.owner ? report.owner.studentId : "");
        setDetail("createdAt", new Date(report.createdAt).toLocaleString());

        details.hidden = false;
        details.scrollIntoView({ behavior: "smooth" });
    }

    function setDetail(name, value) {
        api.setText(details.querySelector('[data-detail="' + name + '"]'), value);
    }

    function ownerName(owner) {
        return owner ? owner.firstName + " " + owner.lastName + " (" + owner.studentId + ")" : "";
    }

    function addCell(row, value) {
        const cell = document.createElement("td");
        api.setText(cell, value);
        row.appendChild(cell);
        return cell;
    }

    loadReports();
})();
