#!/bin/bash
# Renders every picture of ArtSource/game-art.html with headless Chrome and writes the PNGs
# into Assets/_Game/Resources/GameArt.
#   ArtSource/export.sh          all pictures
#   ArtSource/export.sh cat      only the pictures with "cat" in their name
set -euo pipefail
cd "$(dirname "$0")/.."
CHROME="/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"
PROFILE=$(mktemp -d)
trap 'rm -rf "$PROFILE"' EXIT
URL=$(python3 -c 'import os, sys, urllib.parse; print("file://" + urllib.parse.quote(os.path.abspath("ArtSource/game-art.html")) + "#export=" + sys.argv[1])' "${1:-}")
# --allow-file-access-from-files: the page reads the two fonts to put them inside the pictures with letters.
"$CHROME" --headless=new --disable-gpu --user-data-dir="$PROFILE" --allow-file-access-from-files \
  --virtual-time-budget=60000 --dump-dom "$URL" 2>/dev/null |
python3 -c '
import base64, html, json, re, sys
match = re.search(r"<pre id=\"out\">(.+?)</pre>", sys.stdin.read(), re.S)
if not match: sys.exit("no pictures: open ArtSource/game-art.html in a browser and look at the console")
pictures = json.loads(html.unescape(match.group(1)))
for name, png in pictures.items():
    with open(f"Assets/_Game/Resources/GameArt/{name}.png", "wb") as f: f.write(base64.b64decode(png))
print(f"wrote {len(pictures)} pictures")
'
