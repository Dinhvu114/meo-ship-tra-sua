#!/bin/bash
# Renders ArtSource/game-art.html with headless Chrome and writes every sprite as a PNG
# into Assets/_Game/Resources/GameArt (loaded at runtime by MeoShip.World.GameArt).
set -euo pipefail
cd "$(dirname "$0")/.."
CHROME="/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"
OUT=Assets/_Game/Resources/GameArt
mkdir -p "$OUT"
"$CHROME" --headless=new --disable-gpu --virtual-time-budget=10000 --dump-dom "file://$PWD/ArtSource/game-art.html" 2>/dev/null |
python3 -c '
import sys, json, base64, re, html
dom = sys.stdin.read()
m = re.search(r"<pre id=\"out\">(.*?)</pre>", dom, re.S)
data = json.loads(html.unescape(m.group(1)))
for name, b64 in data.items():
    open(f"'"$OUT"'/{name}.png", "wb").write(base64.b64decode(b64))
print(f"wrote {len(data)} sprites")
'
