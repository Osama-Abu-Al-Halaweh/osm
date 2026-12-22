// My Lost Reports page (PG-06, US-07): the logged-in student's reports with their statuses.
// Open reports can be deleted (US-09) or marked Resolved (US-10) after a confirmation.
// Resolved reports are final: they get no edit, delete or resolve controls.
// API data is put on the page as text only (api.setText), never as HTML (NFR-04).
(function () {
    const container = document.getElementById("my-reports");
    const loading = document.getElementById("loading");
    const emptyState = document.getElementById("empty-state");
    const table = document.getElementById("reports-table");
    const tableBody = document.getElementById("reports-body");

    // Loads the reports again and redraws the table (newest first, as the API returns them).
    async function loadReports() {
        loading.hidden = false;
        const result = await api.get("/api/lost-reports/my");
        loading.hidden = true;

        if (!result.ok) {
            api.showMessage(container, result.error.message, "error");
            return;
        }

        const reports = result.data.items;
        tableBody.replaceChildren();
        reports.forEach(function (report) {
            tableBody.appendChild(buildRow(report));
        });

        // AC-2: no reports -> the empty state instead of the table.
        emptyState.hidden = reports.length > 0;
        table.hidden = reports.length === 0;
    }

    function buildRow(report) {
        const row = document.createElement("tr");
        addCell(row, report.itemName);
        addCell(row, report.description);
        addCell(row, report.location);
        addCell(row, report.dateLost);

        const status = addCell(row, report.status);
        status.className = "status status-" + report.status.toLowerCase();

        // Only an Open report can be changed (BR-04): Resolved reports get no controls.
        const actions = addCell(row, "");
        actions.className = "row-actions";
        if (report.status === "Open") {
            actions.appendChild(buildLink("Edit", "/LostReports/Edit/" + report.id));
            actions.appendChild(buildButton("Delete", "btn btn-small btn-danger", function () {
                deleteReport(report);
            }));
            actions.appendChild(buildButton("Mark Resolved", "btn btn-small btn-secondary", function () {
                resolveReport(report);
            }));
        } else {
            api.setText(actions, "No changes allowed");
        }

        return row;
    }

    function buildLink(text, url) {
        const link = document.createElement("a");
        link.className = "btn btn-small";
        link.href = url;
        api.setText(link, text);
        return link;
    }

    function buildButton(text, className, onClick) {
        const button = document.createElement("button");
        button.type = "button";
        button.className = className;
        api.setText(button, text);
        button.addEventListener("click", onClick);
        return button;
    }

    // US-09: delete only after the student confirms (EP-10). 204 -> the report is gone;
    // 409 REPORT_RESOLVED -> the API message is shown and the report remains.
    async function deleteReport(report) {
        const confirmed = window.confirm("Delete the lost report \"" + report.itemName + "\"? This cannot be undone.");
        if (!confirmed) {
            return;
        }

        const result = await api.delete("/api/lost-reports/" + report.id);
        if (result.ok) {
            api.showMessage(container, "The lost report was deleted.", "success");
        } else {
            api.showMessage(container, result.error.message, "error");
        }

        loadReports();
    }

    // US-10: Open -> Resolved after the student confirms (EP-11). Resolved is final, so the list is
    // redrawn without controls for that report. 409 REPORT_RESOLVED -> the API message is shown.
    async function resolveReport(report) {
        const confirmed = window.confirm("Mark the lost report \"" + report.itemName +
            "\" as resolved? After this it cannot be edited or deleted.");
        if (!confirmed) {
            return;
        }

        const result = await api.post("/api/lost-reports/" + report.id + "/resolve");
        if (result.ok) {
            api.showMessage(container, "The lost report is now resolved.", "success");
        } else {
            api.showMessage(container, result.error.message, "error");
        }

        loadReports();
    }

    function addCell(row, value) {
        const cell = document.createElement("td");
        api.setText(cell, value);
        row.appendChild(cell);
        return cell;
    }

    loadReports();
})();
