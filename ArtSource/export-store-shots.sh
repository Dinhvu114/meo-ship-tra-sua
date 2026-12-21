#!/bin/bash
# Renders the 5 App Store screenshots in Vietnamese and English to docs/aso/screenshots (1290x2796 JPG).
set -euo pipefail
cd "$(dirname "$0")/.."
CHROME="/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"
OUT="$PWD/docs/aso/screenshots"
TMP="$(mktemp -d)"
mkdir -p "$OUT"
for lang in vi en; do
  for n in 1 2 3 4 5; do
    "$CHROME" --headless=new --disable-gpu --hide-scrollbars --force-device-scale-factor=1 --allow-file-access-from-files \
      --window-size=1290,2796 --virtual-time-budget=5000 --screenshot="$TMP/$lang-$n.png" \
      "file://$PWD/ArtSource/store-shots.html#$n-$lang" 2>/dev/null
    sips -s format jpeg -s formatOptions 88 "$TMP/$lang-$n.png" --out "$OUT/${lang}_$n.jpg" >/dev/null
  done
done
rm -rf "$TMP"
ls "$OUT"
