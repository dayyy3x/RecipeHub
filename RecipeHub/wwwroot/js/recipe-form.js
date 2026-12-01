// recipe-form.js
// AJAX feature 1: add and remove ingredient rows on the recipe form without reloading the page.
// Rows are numbered Ingredients[0], Ingredients[1] ... so MVC's model binding reads them as a list.

(function () {
    "use strict";

    const form = document.getElementById("recipe-form");
    if (!form) {
        return;
    }

    const rowsBox = document.getElementById("ingredient-rows");
    const template = document.getElementById("ingredient-row-template");
    const addButton = document.getElementById("add-ingredient");
    const status = document.getElementById("ingredient-status");

    /**
     * Shows a short message in the live region so screen readers announce it.
     * @param {string} text - The message to show (an empty string clears it).
     */
    function say(text) {
        status.textContent = text;
    }

    /**
     * Gets the current ingredient rows in page order.
     * @returns {HTMLElement[]} The row elements.
     */
    function rows() {
        return Array.from(rowsBox.querySelectorAll("[data-row]"));
    }

    /**
     * Renames every field so the rows are numbered 0, 1, 2 ... with no gaps.
     * Without this, removing a middle row would leave a gap and MVC would stop reading the list there.
     */
    function renumber() {
        rows().forEach(function (row, index) {
            row.querySelectorAll("[data-field]").forEach(function (field) {
                const name = field.dataset.field;
                const newId = "Ingredients_" + index + "__" + name;
                const label = row.querySelector("label[for='" + field.id + "']");
                field.name = "Ingredients[" + index + "]." + name;
                field.id = newId;
                if (label) {
                    label.htmlFor = newId;
                }
            });
        });
    }

    /**
     * Shows the selected ingredient's unit (for example "cups") next to the quantity box.
     * @param {HTMLElement} row - The row whose dropdown changed.
     */
    function updateUnit(row) {
        const select = row.querySelector("select[data-field='IngredientId']");
        const unitLabel = row.querySelector("[data-unit-label]");
        const option = select.options[select.selectedIndex];
        unitLabel.textContent = option && option.dataset.unit ? option.dataset.unit : "—";
    }

    /**
     * Copies the hidden template row, gives it the next index and adds it to the end.
     */
    function addRow() {
        const index = rows().length;
        // The template uses __index__ as a placeholder for the row number.
        const html = template.innerHTML.replace(/__index__/g, String(index));
        rowsBox.insertAdjacentHTML("beforeend", html);
        const newRow = rows()[index];
        newRow.querySelector("select").focus();
        say("Ingredient row " + (index + 1) + " added.");
    }

    /**
     * Removes a row, but always keeps at least one.
     * @param {HTMLElement} row - The row to remove.
     */
    function removeRow(row) {
        if (rows().length === 1) {
            say("A recipe needs at least one ingredient, so the last row can't be removed.");
            return;
        }
        row.remove();
        renumber();
        say("Ingredient row removed.");
    }

    /**
     * Checks the rows in the browser before sending the form, so obvious mistakes are
     * caught without a round trip. The server checks everything again.
     * @returns {boolean} True when every row has an ingredient and an amount above 0.
     */
    function rowsAreValid() {
        let valid = true;
        const seen = new Set();
        rows().forEach(function (row) {
            const select = row.querySelector("select[data-field='IngredientId']");
            const qty = row.querySelector("input[data-field='Quantity']");
            const badIngredient = select.value === "0" || seen.has(select.value);
            const badQty = !(parseFloat(qty.value) > 0);
            seen.add(select.value);
            select.setAttribute("aria-invalid", badIngredient ? "true" : "false");
            qty.setAttribute("aria-invalid", badQty ? "true" : "false");
            if (badIngredient || badQty) {
                valid = false;
            }
        });
        if (!valid) {
            say("Check the ingredient rows: each needs a different ingredient and an amount above 0.");
        }
        return valid;
    }

    addButton.addEventListener("click", addRow);

    // One listener on the container handles every row, including rows added later.
    rowsBox.addEventListener("click", function (event) {
        const button = event.target.closest("[data-remove-row]");
        if (button) {
            removeRow(button.closest("[data-row]"));
        }
    });

    rowsBox.addEventListener("change", function (event) {
        if (event.target.matches("select[data-field='IngredientId']")) {
            updateUnit(event.target.closest("[data-row]"));
        }
    });

    // ---- Photo upload preview ----
    const photoInput = document.getElementById("Photo");
    const preview = document.getElementById("photo-preview");
    const previewImg = document.getElementById("photo-preview-img");
    const previewLabel = document.getElementById("photo-preview-label");
    const photoStatus = document.getElementById("photo-status");
    const MAX_BYTES = 5 * 1024 * 1024;
    const ALLOWED = ["image/jpeg", "image/png", "image/webp", "image/gif"];

    /**
     * Checks the chosen file in the browser and shows it in the preview box.
     * The server checks the file again when the form is sent.
     * @returns {boolean} True when there is no file or the file is an allowed image under 5 MB.
     */
    function checkPhoto() {
        const file = photoInput && photoInput.files[0];
        if (!file) {
            return true;
        }
        if (!ALLOWED.includes(file.type) || file.size > MAX_BYTES) {
            photoStatus.textContent = file.size > MAX_BYTES ? "That photo is too big. Please use one under 5 MB." : "Please choose a JPG, PNG, WEBP or GIF image.";
            photoInput.setAttribute("aria-invalid", "true");
            return false;
        }
        photoInput.setAttribute("aria-invalid", "false");
        // Show the picked file right away without uploading it yet.
        previewImg.src = URL.createObjectURL(file);
        previewLabel.textContent = "New photo: " + file.name;
        preview.hidden = false;
        photoStatus.textContent = "Photo selected: " + file.name;
        return true;
    }

    if (photoInput) {
        photoInput.addEventListener("change", checkPhoto);
    }

    form.addEventListener("submit", function (event) {
        if (!rowsAreValid() || !checkPhoto()) {
            event.preventDefault();
            return;
        }
        // Stop a double click from creating the recipe twice.
        const submit = document.getElementById("recipe-submit");
        submit.disabled = true;
        submit.setAttribute("aria-busy", "true");
    });
})();
