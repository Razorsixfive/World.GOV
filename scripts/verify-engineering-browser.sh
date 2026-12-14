#!/usr/bin/env bash
set -euo pipefail
version=159.0.8154.59
archive="$RUNNER_TEMP/engineering-chrome.zip"
curl --fail --silent --show-error --max-time 100 --max-filesize 200000000 \
  "https://storage.googleapis.com/chrome-for-testing-public/$version/linux64/chrome-headless-shell-linux64.zip" -o "$archive"
echo "175781202ddace36fc99c5f7ea3d610bb43a6e0bebe318ac61fd4480b0d3f693  $archive" | sha256sum --check
unzip -q "$archive" -d "$RUNNER_TEMP/engineering-chrome"
python3 -B scripts/engineering.py --finalize-site "$1" \
  --browser "$RUNNER_TEMP/engineering-chrome/chrome-headless-shell-linux64/chrome-headless-shell"
