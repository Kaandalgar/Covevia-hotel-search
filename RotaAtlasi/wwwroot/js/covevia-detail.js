const roomButtons = document.querySelectorAll(".hotel-detail .pick");
for (const button of roomButtons) {
    button.addEventListener("click", () => {
        for (const choice of roomButtons) {
            const selected = choice === button;
            choice.setAttribute("aria-pressed", String(selected));
            choice.textContent = selected ? "Seçildi" : "Odayı seç";
        }
        document.querySelector("#chosen").textContent = button.dataset.count + " oda · " + button.dataset.name;
        document.querySelector("#total").textContent = button.dataset.total;
    });
}

const photos = Array.from(document.querySelectorAll(".mosaic img"));
const gallery = document.querySelector("#gallery");
let current = 0;
function showPhoto(index) {
    current = (index + photos.length) % photos.length;
    const full = document.querySelector("#large-photo");
    full.src = photos[current].src;
    full.alt = photos[current].alt;
    document.querySelector("#caption").textContent = (current + 1) + " / " + photos.length + " · " + full.alt;
}
for (const opener of document.querySelectorAll("[data-photo]")) {
    opener.addEventListener("click", () => {
        showPhoto(Number(opener.dataset.photo));
        gallery.showModal();
    });
}
document.querySelector("#close-gallery").onclick = () => gallery.close();
document.querySelector("#prev").onclick = () => showPhoto(current - 1);
document.querySelector("#next").onclick = () => showPhoto(current + 1);
gallery.addEventListener("keydown", event => {
    if (event.key === "ArrowLeft") showPhoto(current - 1);
    if (event.key === "ArrowRight") showPhoto(current + 1);
});
