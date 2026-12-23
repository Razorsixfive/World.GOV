#!/usr/bin/env bash
set -euo pipefail

[[ "$(uname -sm)" == "Linux x86_64" && "$EUID" != 0 ]] || { echo "Requires non-root Linux x64" >&2; exit 1; }
version=159.0.8154.59
digest=175781202ddace36fc99c5f7ea3d610bb43a6e0bebe318ac61fd4480b0d3f693
work=$(mktemp -d "${RUNNER_TEMP:?}/worldgov-browser.XXXXXXXXXX")
stage=
policy=
cleanup() {
  local status=$?
  trap - EXIT
  if [[ -n "$policy" ]]; then
    sudo -n /usr/sbin/apparmor_parser -R -K <<< "$policy" || status=1
  fi
  if [[ "$stage" =~ ^/var/tmp/worldgov-chrome\.[[:alnum:]]{10}$ ]]; then
    sudo -n /usr/bin/rm -r -- "$stage" || status=1
  fi
  rm -r -- "$work" || status=1
  exit "$status"
}
trap cleanup EXIT
trap 'exit 130' INT
trap 'exit 143' TERM

# Bound each download within the existing 13-minute gate.
archive="$work/chrome.zip"
curl --fail --silent --show-error --max-time 100 --max-filesize 200000000 \
  "https://storage.googleapis.com/chrome-for-testing-public/$version/linux64/chrome-headless-shell-linux64.zip" -o "$archive"
echo "$digest  $archive" | sha256sum --check
node_version=24.22.3
if [[ "$(node -v 2>/dev/null || true)" != "v$node_version" ]]; then
  curl --fail --silent --show-error --max-time 40 --max-filesize 50000000 \
    "https://nodejs.org/dist/v$node_version/node-v$node_version-linux-x64.tar.xz" -o "$work/node.tar.xz"
  echo "4f2b175a6d53a5c617a80dba2676238a0688cef28c6da4eba35c7d844e66fcfb  $work/node.tar.xz" | sha256sum --check
  tar -xJf "$work/node.tar.xz" -C "$work"
  export PATH="$work/node-v$node_version-linux-x64/bin:$PATH"
fi
[[ "$(node -v)" == "v$node_version" ]]
node --test scripts/Test-BrowserPipe.mjs

relative=chrome-headless-shell-linux64/chrome-headless-shell
restriction=/proc/sys/kernel/apparmor_restrict_unprivileged_userns
if [[ -r "$restriction" && "$(< "$restriction")" == 1 ]]; then
  # Only the disposable GitHub-hosted VM may load this transient path rule.
  # The runner cannot replace the verified executable or its containing folder.
  [[ "${GITHUB_ACTIONS:-}" == true && "${WORLDGOV_RUNNER:-}" == github-hosted && "${RUNNER_OS:-}" == Linux ]] ||
    { echo "This host restricts user namespaces. Provision a sandboxed browser locally." >&2; exit 1; }
  stage=$(sudo -n /usr/bin/mktemp -d /var/tmp/worldgov-chrome.XXXXXXXXXX)
  [[ "$stage" =~ ^/var/tmp/worldgov-chrome\.[[:alnum:]]{10}$ ]]
  sudo -n /usr/bin/install -m 0644 "$archive" "$stage/chrome.zip"
  sudo -n /usr/bin/chmod 0755 "$stage"
  echo "$digest  $stage/chrome.zip" | sha256sum --check
  sudo -n /usr/bin/unzip -q "$stage/chrome.zip" -d "$stage"
  browser="$stage/$relative"
  [[ -x "$browser" && ! -w "$browser" && ! -w "$stage" ]]
  profile="abi <abi/4.0>,
profile ${stage##*/} $browser flags=(unconfined) {
  userns,
}"
  echo "AppArmor restricts user namespaces. Loading a transient profile for pinned Chrome only."
  sudo -n /usr/sbin/apparmor_parser -a -K <<< "$profile"
  policy=$profile
else
  unzip -q "$archive" -d "$work"
  browser="$work/$relative"
fi

[[ -x "$browser" ]] || { echo "Chrome is not executable" >&2; exit 1; }
libraries=$(LC_ALL=C ldd "$browser")
if grep -q 'not found' <<< "$libraries"; then
  awk '/not found/ {print "Missing Chrome dependency: " $1}' <<< "$libraries" >&2
  exit 1
fi
actual=$(timeout 10 "$browser" --version)
[[ "$actual" == *" $version" ]]
echo "Node $(node -v), Chrome $actual"
export WORLDGOV_EXPECTED_CHROME="$version"
WORLDGOV_BROWSER_RESEARCH=1 WORLDGOV_BROWSER_CANONICAL_PAGES=1 node scripts/Test-InstitutionalPortal.mjs "$1" "$browser"
python3 -B scripts/engineering.py --finalize-site "$1" --browser "$browser"
