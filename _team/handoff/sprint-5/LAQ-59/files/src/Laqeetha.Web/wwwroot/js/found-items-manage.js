// Found Items Management page (PG-10, US-16): every found item in any status (Available, Reserved, Returned),
// with keyword, location and date-range filters (EP-13 as Officer). Only Available items can be edited (US-13)
// or deleted after a confirmation (US-14, EP-16).
// API data is put on the page as text only (api.setText), never as HTML (NFR-04).
(function () {
    const filterForm = document.getElementById("filter-form");
    const clearButton = document.getElementById("clear-filters");
    const loading = document.getElementById("loading");
    const emptyState = document.getElementById("empty-state");
    const table = document.getElementById("items-table");
    const tableBody = document.getElementById("items-body");
    const pageMessages = document.getElementById("page-messages");

    filterForm.addEventListener("submit", function (event) {
        event.preventDefault();
        api.showMessage(pageMessages, "", "");
        loadItems();
    });

    clearButton.addEventListener("click", function () {
        filterForm.reset();
        api.showMessage(pageMessages, "", "");
        loadItems();
    });

    // Sends only the filters that have a value, for example /api/found-items?keyword=phone&dateFrom=2026-12-01
    async function loadItems() {
        api.clearErrors(filterForm);
        api.setLoading(filterForm, true);
        loading.hidden = false;

        const query = new URLSearchParams();
        ["keyword", "location", "dateFrom", "dateTo"].forEach(function (name) {
            const value = filterForm.elements[name].value.trim();
            if (value) {
                query.append(name, value);
            }
        });

        const queryText = query.toString();
        const result = await api.get("/api/found-items" + (queryText ? "?" + queryText : ""));

        api.setLoading(filterForm, false);
        loading.hidden = true;
        tableBody.replaceChildren();

        if (!result.ok) {
            // 400: for example "Date to must be the same as or after Date from." next to the Date To field.
            api.showErrors(filterForm, result.error);
            table.hidden = true;
            emptyState.hidden = true;
            return;
        }

        const items = result.data.items;
        items.forEach(function (item) {
            tableBody.appendChild(buildRow(item));
        });

        emptyState.hidden = items.length > 0;
        table.hidden = items.length === 0;
    }

    function buildRow(item) {
        const row = document.createElement("tr");
        addCell(row, item.itemName);
        addCell(row, item.description);
        addCell(row, item.location);
        addCell(row, item.dateFound);

        const status = addCell(row, item.status);
        status.className = "status status-" + item.status.toLowerCase();

        addCell(row, new Date(item.createdAt).toLocaleDateString());

        // Only an Available item can be edited (FR-13) or deleted (FR-14). Reserved and Returned items get no controls.
        const actions = addCell(row, "");
        actions.className = "row-actions";
        if (item.status === "Available") {
            const editLink = document.createElement("a");
            editLink.className = "btn btn-small";
            editLink.href = "/FoundItems/Edit/" + item.id;
            api.setText(editLink, "Edit");
            actions.appendChild(editLink);

            const deleteButton = document.createElement("button");
            deleteButton.type = "button";
            deleteButton.className = "btn btn-small btn-danger";
            api.setText(deleteButton, "Delete");
            deleteButton.addEventListener("click", function () {
                deleteItem(item);
            });
            actions.appendChild(deleteButton);
        }

        return row;
    }

    // US-14: delete only after the officer confirms (EP-16).
    // 204 -> the item is removed (AC-1). 409 ITEM_HAS_CLAIMS (AC-2) or ITEM_NOT_AVAILABLE (AC-3) -> the API message
    // is shown and the item remains. The list is loaded again in both cases.
    async function deleteItem(item) {
        const confirmed = window.confirm("Delete the found item \"" + item.itemName + "\"? This cannot be undone.");
        if (!confirmed) {
            return;
        }

        const result = await api.delete("/api/found-items/" + item.id);
        if (result.ok) {
            api.showMessage(pageMessages, "The found item was deleted.", "success");
        } else {
            api.showMessage(pageMessages, result.error.message, "error");
        }

        loadItems();
    }

    function addCell(row, value) {
        const cell = document.createElement("td");
        api.setText(cell, value);
        row.appendChild(cell);
        return cell;
    }

    loadItems();
})();
