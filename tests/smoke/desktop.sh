#!/usr/bin/env bash
# Opens the published app on a virtual display and rolls by keyboard. Needs xvfb and xdotool.
# Run it from the repository root, after publishing the app to publish/desktop.
set -euo pipefail

app=publish/desktop/roll-model

if [[ "${1:-}" != --on-virtual-display ]]; then
  exec xvfb-run --auto-servernum bash "$0" --on-virtual-display
fi

errors=$(mktemp)
"$app" 2> "$errors" &
pid=$!
trap 'kill "$pid" 2> /dev/null || true; rm -f "$errors"' EXIT

fail() {
  echo "$1" >&2
  echo "The app's standard error:" >&2
  cat "$errors" >&2
  exit 1
}

window=$(timeout 30 xdotool search --sync --onlyvisible --name '^Roll Model$') \
  || fail 'The window did not open.'

# There is no window manager here to give the window the keyboard.
timeout 10 xdotool windowfocus --sync "$window" || fail 'The window did not take the keyboard.'
xdotool key Return
sleep 1
kill -0 "$pid" 2> /dev/null || fail 'The app closed after pressing Enter.'

xdotool windowclose "$window"
timeout 10 tail --pid="$pid" -f /dev/null || fail 'The app did not close.'
wait "$pid" || fail "The app closed with exit code $?."
[[ ! -s "$errors" ]] || fail 'The app wrote to standard error.'

echo 'The app opened, accepted a key press, and closed.'
