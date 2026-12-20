// Shared Fetch helper used by every page (TT-10).
// - Sends and reads JSON and adds the anti-forgery token on POST, PUT and DELETE.
// - Every call returns { ok, status, data, error }; the page decides what to show.
// - 401 UNAUTHENTICATED (not logged in or the session ended) -> go to the login page.
// - Messages are inserted with textContent only, never as HTML (NFR-04).
const api = (function () {
    const generalErrorMessage = "Something went wrong. Please try again.";

    // The token is written by _Layout in <meta name="RequestVerificationToken">.
    function getToken() {
        const meta = document.querySelector('meta[name="RequestVerificationToken"]');
        return meta ? meta.content : "";
    }

    async function send(method, url, body) {
        const options = {
            method: method,
            headers: { "Accept": "application/json" },
            credentials: "same-origin"
        };

        if (method !== "GET") {
            options.headers["RequestVerificationToken"] = getToken();
        }

        if (body !== undefined) {
            options.headers["Content-Type"] = "application/json";
            options.body = JSON.stringify(body);
        }

        let response;
        try {
            response = await fetch(url, options);
        } catch {
            return failure(0, { code: "NETWORK_ERROR", message: "Could not reach the server. Please check your connection.", errors: null });
        }

        const data = await readJson(response);
        if (response.ok) {
            return { ok: true, status: response.status, data: data, error: null };
        }

        // Every API error has the body { code, message, errors }.
        const error = data && data.code ? data : { code: "UNKNOWN_ERROR", message: generalErrorMessage, errors: null };

        if (response.status === 401 && error.code === "UNAUTHENTICATED") {
            window.location.href = "/Account/Login";
        }

        return failure(response.status, error);
    }

    function failure(status, error) {
        return { ok: false, status: status, data: null, error: error };
    }

    // Some responses have no body (for example 204 No Content).
    async function readJson(response) {
        const text = await response.text();
        if (!text) {
            return null;
        }

        try {
            return JSON.parse(text);
        } catch {
            return null;
        }
    }

    // Loading state: disables the form's buttons and shows "Please wait..." on the submit button.
    function setLoading(form, isLoading) {
        form.setAttribute("aria-busy", isLoading ? "true" : "false");
        form.querySelectorAll("button").forEach(function (button) {
            button.disabled = isLoading;
        });

        const submit = form.querySelector('button[type="submit"]');
        if (!submit) {
            return;
        }

        if (isLoading) {
            submit.dataset.label = submit.textContent;
            submit.textContent = "Please wait...";
        } else if (submit.dataset.label) {
            submit.textContent = submit.dataset.label;
        }
    }

    // Removes the field errors and the general message of a form.
    function clearErrors(form) {
        form.querySelectorAll("[data-error-for]").forEach(function (place) {
            place.textContent = "";
        });
        form.querySelectorAll(".input-invalid").forEach(function (input) {
            input.classList.remove("input-invalid");
        });
        showMessage(form, "", "");
    }

    // Shows one message next to a field: <span data-error-for="email"> and highlights <input name="email">.
    function showFieldError(form, field, message) {
        const place = form.querySelector('[data-error-for="' + CSS.escape(field) + '"]');
        if (place) {
            place.textContent = message;
        }

        const input = form.querySelector('[name="' + CSS.escape(field) + '"]');
        if (input) {
            input.classList.add("input-invalid");
        }

        return place !== null;
    }

    // Shows an API error: field errors next to the matching inputs, otherwise the general message.
    function showErrors(form, error) {
        clearErrors(form);

        let shownNextToAField = false;
        if (error.errors) {
            Object.keys(error.errors).forEach(function (field) {
                if (showFieldError(form, field, error.errors[field].join(" "))) {
                    shownNextToAField = true;
                }
            });
        }

        if (!shownNextToAField) {
            showMessage(form, error.message || generalErrorMessage, "error");
        }
    }

    // The general message of a form: <p data-form-message>. type is "error", "success" or "" (hide).
    function showMessage(form, text, type) {
        const place = form.querySelector("[data-form-message]");
        if (!place) {
            return;
        }

        place.textContent = text;
        place.className = type ? "form-message " + type : "form-message";
        place.hidden = !text;
    }

    // Convenience check before sending: every visible [required] field must have a value.
    // The server is still the authority (it checks everything again).
    function checkRequired(form) {
        clearErrors(form);

        let valid = true;
        form.querySelectorAll("[required]").forEach(function (input) {
            if (input.offsetParent !== null && input.value.trim() === "") {
                showFieldError(form, input.name, "This field is required.");
                valid = false;
            }
        });

        return valid;
    }

    // Puts any value on the page as plain text (never as HTML).
    function setText(element, value) {
        element.textContent = value === null || value === undefined ? "" : String(value);
    }

    return {
        get: function (url) { return send("GET", url); },
        post: function (url, body) { return send("POST", url, body); },
        put: function (url, body) { return send("PUT", url, body); },
        delete: function (url) { return send("DELETE", url); },
        setLoading: setLoading,
        clearErrors: clearErrors,
        showErrors: showErrors,
        showMessage: showMessage,
        checkRequired: checkRequired,
        setText: setText
    };
})();
