const key = "worldgov.studio.v1";
export function focus(id) { document.getElementById(id)?.focus(); }
export function save(text) { localStorage.setItem(key, text); }
export function occupied() { return localStorage.getItem(key) !== null; }
export function clear() { localStorage.removeItem(key); }
export function restore() {
    const text = localStorage.getItem(key);
    return text && text.length <= 32768 ? text : "";
}
export function copy(text) { return navigator.clipboard.writeText(text); }
export function download(text, proposal, filename) {
    const url = URL.createObjectURL(new Blob([text], {type: "application/json"}));
    const a = document.createElement("a");
    a.href = url;
    a.download = filename ?? (proposal ? "worldgov-proposal.json" : "worldgov-draft.json");
    a.click();
    setTimeout(() => URL.revokeObjectURL(url), 10000);
}
