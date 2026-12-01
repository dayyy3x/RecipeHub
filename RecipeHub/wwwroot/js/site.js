// site.js
// Small behaviors shared by every page.

(function () {
    "use strict";

    const toggle = document.querySelector("[data-menu-toggle]");
    const nav = document.getElementById("rh-nav");

    /**
     * Opens or closes the mobile navigation menu and keeps aria-expanded in sync.
     * @param {boolean} open - True to open the menu, false to close it.
     */
    function setMenu(open) {
        toggle.setAttribute("aria-expanded", open ? "true" : "false");
        nav.classList.toggle("is-open", open);
    }

    if (toggle && nav) {
        toggle.addEventListener("click", function () {
            setMenu(toggle.getAttribute("aria-expanded") !== "true");
        });
        // Escape closes the menu and puts focus back on the button.
        document.addEventListener("keydown", function (event) {
            if (event.key === "Escape" && nav.classList.contains("is-open")) {
                setMenu(false);
                toggle.focus();
            }
        });
    }
})();
