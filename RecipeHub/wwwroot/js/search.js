// search.js
// AJAX feature 2: live search. Typing, picking a chip, or changing a filter asks the server for
// matching recipes and swaps in just the results grid - no page reload.

(function () {
    "use strict";

    const form = document.querySelector("[data-search-form]");
    const results = document.getElementById("search-results");
    if (!form || !results) {
        return;
    }

    const termInput = form.querySelector("#search-term");
    const categorySelect = form.querySelector("#search-category");
    const ingredientSelect = form.querySelector("#search-ingredient");
    const chips = Array.from(form.querySelectorAll("[data-chip]"));
    let timer = null;
    let lastRequest = 0;

    /**
     * Builds the query string from the current filters, leaving out empty ones.
     * @returns {string} For example "term=chicken&category=3".
     */
    function query() {
        const params = new URLSearchParams();
        if (termInput.value.trim()) params.set("term", termInput.value.trim());
        if (categorySelect.value !== "0") params.set("category", categorySelect.value);
        if (ingredientSelect.value !== "0") params.set("ingredient", ingredientSelect.value);
        return params.toString();
    }

    /**
     * Highlights the chip that matches the category dropdown, so the two always agree.
     */
    function syncChips() {
        chips.forEach(function (chip) {
            const on = chip.dataset.chip === categorySelect.value;
            chip.classList.toggle("is-selected", on);
            chip.setAttribute("aria-pressed", on ? "true" : "false");
        });
    }

    /**
     * Shows an error with a Retry button when the request fails.
     */
    function showError() {
        results.innerHTML =
            '<div class="rh-empty-inline"><p class="rh-empty-title">We couldn\'t load recipes.</p>' +
            '<p class="rh-lead">Check your connection and try again.</p>' +
            '<button type="button" class="rh-btn rh-btn-secondary" data-retry>Retry</button></div>';
    }

    /**
     * Sends GET /recipe/search with the current filters and replaces the results.
     * Older responses that arrive late are ignored, so fast typing can't show stale results.
     */
    async function runSearch() {
        const qs = query();
        const requestId = ++lastRequest;
        results.setAttribute("aria-busy", "true");
        results.classList.add("is-loading");
        try {
            const response = await fetch("/recipe/search" + (qs ? "?" + qs : ""), {
                headers: { "X-Requested-With": "XMLHttpRequest" }
            });
            if (!response.ok) {
                throw new Error("HTTP " + response.status);
            }
            const html = await response.text();
            if (requestId !== lastRequest) {
                return; // a newer search has started
            }
            results.innerHTML = html;
            // Keep the filters in the address bar so the page can be bookmarked or refreshed.
            // Always the search page: the home page ignores these values on reload.
            history.replaceState(null, "", "/recipe/search" + (qs ? "?" + qs : ""));
        } catch (error) {
            if (requestId === lastRequest) {
                showError();
            }
        } finally {
            if (requestId === lastRequest) {
                results.removeAttribute("aria-busy");
                results.classList.remove("is-loading");
            }
        }
    }

    /**
     * Waits until the user stops typing for 300 ms before searching, so we don't send a request per key.
     */
    function searchSoon() {
        clearTimeout(timer);
        timer = setTimeout(runSearch, 300);
    }

    termInput.addEventListener("input", searchSoon);

    categorySelect.addEventListener("change", function () {
        syncChips();
        runSearch();
    });

    ingredientSelect.addEventListener("change", runSearch);

    chips.forEach(function (chip) {
        chip.addEventListener("click", function () {
            categorySelect.value = chip.dataset.chip;
            syncChips();
            runSearch();
        });
    });

    // The Search button still works, but without reloading the page.
    form.addEventListener("submit", function (event) {
        event.preventDefault();
        clearTimeout(timer);
        runSearch();
    });

    results.addEventListener("click", function (event) {
        if (event.target.closest("[data-retry]")) {
            runSearch();
        }
    });
})();
