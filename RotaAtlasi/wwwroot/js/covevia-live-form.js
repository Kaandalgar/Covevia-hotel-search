(() => {
    const form = document.querySelector("#arama");
    const children = form.elements.Children;
    const field = form.querySelector(".age-field");
    function sync() {
        const active = Number(children.value) > 0;
        field.hidden = !active;
        field.style.display = active ? "grid" : "none";
        field.style.gridColumn = "1 / -1";
        form.elements.childAges.disabled = !active;
        form.elements.childAges.required = active;
    }
    children.addEventListener("input", sync);
    sync();
    form.addEventListener("submit", () => form.querySelector(".search-status").textContent = "Oteller aranıyor…");
    window.addEventListener("pageshow", () => form.querySelector(".search-status").textContent = "");
})();
