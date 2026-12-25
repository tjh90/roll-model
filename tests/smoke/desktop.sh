#!/usr/bin/env bash
# Opens the published app on a virtual display and rolls by keyboard. Needs xvfb, xdotool, and xclip.
# Run it from the repository root, after publishing the app to publish/desktop.
set -euo pipefail

app=publish/desktop/roll-model

if [[ "${1:-}" != --on-virtual-display ]]; then
  exec xvfb-run --auto-servernum bash "$0" --on-virtual-display
fi

temp=$(mktemp -d)
errors="$temp/errors"
"$app" 2> "$errors" &
pid=$!
trap 'kill "$pid" 2> /dev/null || true; rm -rf "$temp"' EXIT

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

# Tab three times to reach Copy as text, then press it.
xdotool key Tab Tab Tab space
sleep 1
copied=$(timeout 10 xclip -selection clipboard -out) || fail 'Nothing was copied.'
layout='^Total: ([0-9]+)( \(natural (1|20)\))?
  Main: d20 \[([0-9]+)\]
  Modifier: \+0$'
[[ "$copied" =~ $layout && "${BASH_REMATCH[1]}" == "${BASH_REMATCH[4]}" ]] \
  || fail "The clipboard does not have the roll in the CLI's layout: $copied"

xdotool windowclose "$window"
timeout 10 tail --pid="$pid" -f /dev/null || fail 'The app did not close.'
wait "$pid" || fail "The app closed with exit code $?."
[[ ! -s "$errors" ]] || fail 'The app wrote to standard error.'

for file in LICENSE THIRD-PARTY-NOTICES.txt licences/dotnet.txt licences/SkiaSharp.txt; do
  [[ -s "publish/desktop/$file" ]] || fail "$file is missing."
done

# Without the files beside it, the app must say what is missing. A stand-in for zenity, which shows
# messages on Linux, writes down what it was asked to show.
mkdir "$temp/alone" "$temp/bin"
cp "$app" "$temp/alone/"
printf '#!/usr/bin/env bash\nprintf "%%s\\n" "$@" > "%s"\n' "$temp/shown" > "$temp/bin/zenity"
chmod +x "$temp/bin/zenity"
exit_code=0
PATH="$temp/bin:$PATH" timeout 30 "$temp/alone/roll-model" 2> "$errors" || exit_code=$?
[[ "$exit_code" == 1 ]] || fail "Without its files, the app closed with exit code $exit_code, not 1."
for output in "$errors" "$temp/shown"; do
  grep -q libSkiaSharp "$output" || fail 'The app did not say which file is missing.'
  grep -q 'Extract the whole download again' "$output" || fail 'The app did not say what to do.'
done

echo 'The app opened, rolled, copied the result, closed, and explained a missing file.'
