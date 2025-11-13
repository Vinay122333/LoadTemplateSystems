// Loader — Show only on REAL navigation (links + submit buttons)

// Buttons that should NOT trigger loader
const noLoadSelectors = [
    "button[type='button']",
    "[data-noload]",
    "[onclick='openModal()']",
    "[onclick='closeModal()']"
];

function shouldSkipLoader(el) {
    return noLoadSelectors.some(sel => el.matches(sel));
}

document.addEventListener("click", (e) => {
    const el = e.target.closest("a,button");
    if (!el) return;

    // Skip loader for UI-only buttons
    if (shouldSkipLoader(el)) return;

    // Skip loader for internal anchors (#)
    if (el.tagName === "A") {
        const href = el.getAttribute("href") || "";
        if (href === "" || href.startsWith("#")) return;
    }

    // Show loader
    document.getElementById("uiLoader").classList.remove("d-none");

}, true);

// Hide loader when page finishes loading
window.addEventListener("load", () => {
    document.getElementById("uiLoader").classList.add("d-none");
});

// Modal Controls
function openModal() {
    document.getElementById("addModal").style.display = "block";
}
function closeModal() {
    document.getElementById("addModal").style.display = "none";
}
