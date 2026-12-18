// Set only text and language metadata. The host can fail before Blazor starts.
window.worldGovShell = (language, direction, message, reload, dismiss) => {
    const panel = document.getElementById("blazor-error-ui");
    panel.lang = language;
    panel.dir = direction;
    panel.querySelector(".error-message").textContent = message;
    panel.querySelector(".reload").textContent = reload;
    panel.querySelector(".dismiss").setAttribute("aria-label", dismiss);
};
