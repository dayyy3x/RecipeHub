// favorite.js
// AJAX feature 3: save or unsave a recipe with one click, without reloading the page.
// Works for the bookmark button on recipe cards (.rh-save) and on the details page (.rh-save-detail).

(function () {
    "use strict";

    const token = document.querySelector("meta[name='request-verification-token']")?.content || "";

    /**
     * Shows a short message at the bottom of the screen. It is a live region,
     * so screen readers announce it too.
     * @param {string} text - The message.
     * @param {string} [linkUrl] - Optional link shown after the message (used for "Log in").
     * @param {string} [linkText] - The link's text.
     */
    function toast(text, linkUrl, linkText) {
        let box = document.getElementById("rh-toast");
        if (!box) {
            box = document.createElement("div");
            box.id = "rh-toast";
            box.className = "rh-toast";
            box.setAttribute("role", "status");
            box.setAttribute("aria-live", "polite");
            document.body.appendChild(box);
        }
        box.textContent = text + " ";
        if (linkUrl) {
            const link = document.createElement("a");
            link.href = linkUrl;
            link.textContent = linkText;
            box.appendChild(link);
        }
        box.classList.add("is-visible");
        clearTimeout(box._timer);
        box._timer = setTimeout(function () { box.classList.remove("is-visible"); }, linkUrl ? 7000 : 3500);
    }

    /**
     * Updates every save button for a recipe (a card and the details page can show the same recipe).
     * @param {string} recipeId - The recipe's id.
     * @param {boolean} saved - True if the recipe is now saved.
     */
    function setState(recipeId, saved) {
        document.querySelectorAll("[data-recipe-id='" + recipeId + "']").forEach(function (button) {
            button.classList.toggle("is-saved", saved);
            button.setAttribute("aria-pressed", saved ? "true" : "false");
            const label = button.querySelector(".rh-save-label");
            if (label) {
                label.textContent = saved ? "Saved" : "Save recipe";
            }
        });
    }

    /**
     * Sends POST /favorite/toggle/{id} and updates the button from the JSON answer.
     * @param {HTMLButtonElement} button - The save button that was clicked.
     */
    async function toggle(button) {
        const recipeId = button.dataset.recipeId;
        button.disabled = true;
        button.setAttribute("aria-busy", "true");
        try {
            const response = await fetch("/favorite/toggle/" + recipeId, {
                method: "POST",
                headers: { "RequestVerificationToken": token, "X-Requested-With": "XMLHttpRequest" }
            });
            if (response.status === 401) {
                // Visitors: offer a login link that comes back to this page.
                const back = encodeURIComponent(location.pathname + location.search);
                toast("Log in to save recipes.", "/account/login?returnUrl=" + back, "Log in");
                return;
            }
            const data = await response.json();
            if (!response.ok) {
                toast(data.message || "Something went wrong. Please try again.");
                return;
            }
            setState(recipeId, data.isFavorite);
            toast(data.message);
        } catch (error) {
            // Network failure: nothing changed, so the user can simply try again.
            toast("Couldn't reach RecipeHub. Check your connection and try again.");
        } finally {
            button.disabled = false;
            button.removeAttribute("aria-busy");
        }
    }

    // One click listener for the whole page handles every save button, even ones added by search.
    document.addEventListener("click", function (event) {
        const button = event.target.closest(".rh-save, .rh-save-detail");
        if (button) {
            event.preventDefault();
            toggle(button);
        }
    });
})();
