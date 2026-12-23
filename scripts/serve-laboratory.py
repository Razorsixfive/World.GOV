"""Loopback-only server for the isolated Blazor Laboratory preview."""
import argparse
from functools import partial
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
import webbrowser


class Portal(SimpleHTTPRequestHandler):
    extensions_map = {**SimpleHTTPRequestHandler.extensions_map, ".wasm": "application/wasm",
                      ".js": "text/javascript", ".mjs": "text/javascript"}

    def send_head(self):
        # Blazor owns navigation. Missing data and asset requests must still fail.
        if "text/html" in self.headers.get("Accept", "") and not Path(self.translate_path(self.path)).is_file():
            self.path = "/index.html"
        return super().send_head()

    def list_directory(self, path):
        self.send_error(404)

    def end_headers(self):
        self.send_header("Cache-Control", "no-store")
        super().end_headers()


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("site", type=Path)
    parser.add_argument("port", type=int)
    parser.add_argument("--no-browser", action="store_true")
    args = parser.parse_args()
    site = args.site.resolve()
    if not (site / "data/research-v1.json").is_file() or not (site / "index.html").is_file():
        parser.error("Expected an assembled Laboratory preview")
    with ThreadingHTTPServer(("127.0.0.1", args.port), partial(Portal, directory=str(site))) as server:
        origin = f"http://127.0.0.1:{args.port}"
        print(f"Local preview only. Press Ctrl+C to stop.\n{origin}/laboratory\n{origin}/engineering#research", flush=True)
        if not args.no_browser:
            webbrowser.open(origin + "/laboratory")
        try:
            server.serve_forever()
        except KeyboardInterrupt:
            pass
