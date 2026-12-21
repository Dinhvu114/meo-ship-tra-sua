#!/bin/bash
# Renders the chosen app icon (concept A in docs/aso/icon-concepts.html) to a 1024x1024 PNG.
set -euo pipefail
cd "$(dirname "$0")/.."
CHROME="/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"
OUT="$PWD/Assets/_Game/Icon/AppIcon.png"
"$CHROME" --headless=new --disable-gpu --hide-scrollbars --force-device-scale-factor=1 --window-size=1024,1024 \
  --virtual-time-budget=5000 --screenshot="$OUT" "file://$PWD/docs/aso/icon-concepts.html#export" 2>/dev/null
# App Store icons must not have transparency.
sips -s format png -s formatOptions default "$OUT" >/dev/null
python3 - "$OUT" <<'PY'
import sys, struct, zlib
p = sys.argv[1]
d = open(p, 'rb').read()
w, h = struct.unpack('>II', d[16:24]); print(f"wrote {p.split('/')[-1]} {w}x{h}, color type {d[25]}")
PY
