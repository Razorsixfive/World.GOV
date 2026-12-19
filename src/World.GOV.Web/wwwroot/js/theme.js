(() => {
    const key = "worldgov.theme";
    const media = window.matchMedia("(prefers-color-scheme: dark)");
    let preference = "system";
    try { preference = localStorage.getItem(key) || preference; } catch {}
    function apply() {
        if (!["light", "dark", "system"].includes(preference)) preference = "system";
        const dark = preference === "dark" || (preference === "system" && media.matches);
        document.documentElement.dataset.theme = dark ? "dark" : "light";
        document.querySelector('meta[name="theme-color"]').content = dark ? "#0b1824" : "#102b43";
    }
    apply();
    media.addEventListener("change", () => { if (preference === "system") apply(); });
    window.worldGovTheme = {
        get: () => preference,
        set(value) {
            preference = value;
            apply();
            try { localStorage.setItem(key, preference); } catch {}
        }
    };
})();
