const mobileMenu = document.querySelector(".cv-mobile");
mobileMenu.addEventListener("click", event => {
    if (event.target.closest("a")) mobileMenu.open = false;
});
document.addEventListener("keydown", event => {
    if (event.key === "Escape" && mobileMenu.open) {
        mobileMenu.open = false;
        mobileMenu.querySelector("summary").focus();
    }
});
