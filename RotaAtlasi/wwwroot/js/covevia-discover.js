(() => {
    const byId = id => document.getElementById(id);
    const list = byId("hotel-list");
    const hotels = Array.from(list.children);
    const area = byId("area"), score = byId("score"), sort = byId("sort");
    const url = new URL(location.href);
    for (const field of [area, score, sort]) {
        const value = url.searchParams.get(field.id);
        if (Array.from(field.options).some(option => option.value === value)) field.value = value;
        field.addEventListener("change", refresh);
    }
    function refresh() {
        const ordered = hotels.slice();
        if (sort.value === "price") ordered.sort((a,b) => a.dataset.price - b.dataset.price);
        if (sort.value === "rating") ordered.sort((a,b) => b.dataset.score - a.dataset.score);
        let count = 0;
        for (const hotel of ordered) {
            hotel.hidden = Boolean(area.value && area.value !== hotel.dataset.area) || Number(hotel.dataset.score) < Number(score.value);
            if (!hotel.hidden) count++;
            list.append(hotel);
        }
        byId("empty").hidden = count !== 0;
        byId("result-count").textContent = count + " otel";
        for (const field of [area, score, sort]) {
            if (field.selectedIndex) url.searchParams.set(field.id, field.value);
            else url.searchParams.delete(field.id);
        }
        history.replaceState(null, "", url);
        for (const link of list.querySelectorAll("a")) {
            const target = new URL(link.href);
            for (const field of [area, score, sort]) {
                if (field.selectedIndex) target.searchParams.set(field.id, field.value);
                else target.searchParams.delete(field.id);
            }
            link.href = target.href;
        }
    }
    byId("clear-filters").onclick = () => { area.selectedIndex = score.selectedIndex = 0; refresh(); };
    refresh();
    const selected = () => hotels.filter(h => h.querySelector("input").checked);
    function updateSelection() {
        const count = selected().length;
        document.querySelector(".compare-bar").hidden = count === 0;
        byId("selected-count").textContent = count === 1 ? "Karşılaştırmak için bir otel daha seç." : count + " otel seçildi";
        byId("open-compare").disabled = count < 2;
    }
    list.addEventListener("change", updateSelection);
    updateSelection();
    const dialog = byId("compare-dialog");
    byId("open-compare").onclick = () => {
        const group = selected();
        const head = dialog.querySelector("thead"), body = dialog.querySelector("tbody");
        head.replaceChildren(); body.replaceChildren();
        function row(parent, label, read, heading = false) {
            const tr = parent.insertRow();
            const title = document.createElement("th");
            title.scope = heading ? "col" : "row"; title.textContent = label; tr.append(title);
            for (const hotel of group) {
                const cell = document.createElement(heading ? "th" : "td");
                if (heading) cell.scope = "col";
                cell.textContent = read(hotel); tr.append(cell);
            }
        }
        row(head, "Otel", h => h.querySelector("h3").textContent, true);
        row(body, "Bölge", h => h.dataset.area);
        row(body, "Gecelik fiyat", h => h.querySelector(".night-price").textContent);
        row(body, "Misafir puanı", h => h.querySelector(".score").textContent);
        row(body, "Olanaklar", h => h.querySelector(".benefits").textContent);
        dialog.showModal();
    };
    byId("close-compare").onclick = () => dialog.close();
})();
