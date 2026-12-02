// ---------- Torn paper ----------
// Any element with data-torn="<number>" gets a jagged top and bottom edge.
// The number seeds the pattern, so the same card tears the same way on every load.
function tornPath(seed) {
    let s = Math.abs(seed) % 233280;
    const rand = () => (s = (s * 9301 + 49297) % 233280) / 233280;
    const top = [], bottom = [];
    for (let x = 0; x <= 100; x += 2.5) top.push(`${x}% ${(rand() * 6).toFixed(1)}px`);
    for (let x = 100; x >= 0; x -= 2.5) bottom.push(`${x}% calc(100% - ${(rand() * 6).toFixed(1)}px)`);
    return `polygon(${top.join(",")},${bottom.join(",")})`;
}

function tearAll(root) {
    root.querySelectorAll("[data-torn]").forEach(el => el.style.clipPath = tornPath(+el.dataset.torn));
}

document.addEventListener("DOMContentLoaded", () => tearAll(document));

// ---------- Shopping list drawer ----------
// No argument flips it; true/false forces that state.
function toggleDrawer(open) {
    const drawer = document.getElementById("drawer");
    if (!drawer) return;
    const backdrop = document.getElementById("drawer-backdrop");
    const isOpen = open ?? drawer.dataset.open !== "true";

    drawer.dataset.open = isOpen;
    drawer.classList.toggle("translate-x-full", !isOpen);
    backdrop.classList.toggle("opacity-0", !isOpen);
    backdrop.classList.toggle("pointer-events-none", !isOpen);
    document.getElementById("list-button")?.setAttribute("aria-expanded", isOpen);
}

// ---------- Recipe close-up ----------
// Each recipe's large version is rendered by the server into a hidden <template id="recipe-{id}">;
// opening copies it into the dialog, so no data has to live in JavaScript.
function openRecipe(id) {
    const template = document.getElementById(`recipe-${id}`);
    const body = document.getElementById("zoom-body");
    if (!template || !body) return;

    body.replaceChildren(template.content.cloneNode(true));
    tearAll(body);

    document.getElementById("zoom").classList.remove("opacity-0", "pointer-events-none");
    document.getElementById("zoom-card").classList.remove("scale-90");
}

function closeRecipe() {
    document.getElementById("zoom")?.classList.add("opacity-0", "pointer-events-none");
    document.getElementById("zoom-card")?.classList.add("scale-90");
}

document.addEventListener("keydown", e => {
    if (e.key === "Escape") {
        closeRecipe();
        toggleDrawer(false);
    }
});
