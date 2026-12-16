// Menü-Schalter für kleine Bildschirme:
// Öffnet und schließt die Hauptnavigation und aktualisiert aria-expanded.
(function () {
    const schalter = document.querySelector(".menue-schalter");
    const navigation = document.getElementById("hauptnavigation");

    if (!schalter || !navigation) {
        return;
    }

    schalter.addEventListener("click", function () {
        const istOffen = schalter.getAttribute("aria-expanded") === "true";
        schalter.setAttribute("aria-expanded", String(!istOffen));
        navigation.classList.toggle("ist-offen", !istOffen);
    });
})();
