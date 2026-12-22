// Student catalog page (PG-03, US-15): the found items a Student can claim (EP-13 as Student).
// The API returns only Available items to Students (AC-1). Keyword matches Item Name or Description (AC-2);
// Location and the Date Found range narrow the list (AC-3). Each item links to its details page (PG-04).
// API data is put on the page as text only (api.setText), never as HTML (NFR-04).
(function () {
    const filterForm = document.getElementById("filter-form");
    const clearButton = document.getElementById("clear-filters");
    const loading = document.getElementById("loading");
    const emptyState = document.getElementById("empty-state");
    const table = document.getElementById("items-table");
    const tableBody = document.getElementById("items-body");

    filterForm.addEventListener("submit", function (event) {
        event.preventDefault();
        loadItems();
    });

    clearButton.addEventListener("click", function () {
        filterForm.reset();
        loadItems();
    });

    // Sends only the filters that have a value, for example /api/found-items?keyword=wallet&location=library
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

        // Each item links to its details page, where the Student can claim it (US-17).
        const actions = addCell(row, "");
        actions.className = "row-actions";
        const detailsLink = document.createElement("a");
        detailsLink.className = "btn btn-small";
        detailsLink.href = "/FoundItems/Details/" + item.id;
        api.setText(detailsLink, "View details");
        actions.appendChild(detailsLink);

        return row;
    }

    function addCell(row, value) {
        const cell = document.createElement("td");
        api.setText(cell, value);
        row.appendChild(cell);
        return cell;
    }

    loadItems();
})();
