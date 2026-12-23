#!/bin/bash
# Builds Catship, signs it and uploads it to App Store Connect for TestFlight.
#
#   tools/testflight.sh <TEAM_ID> <BUILD_NUMBER> [--archive-only]
#
# Needs a paid Apple Developer Program team signed in to Xcode (Settings > Accounts) and the app
# already created in App Store Connect: see docs/TESTFLIGHT.md. Every upload needs a new build number.
# --archive-only stops after the signed archive, nothing is uploaded (works with a free team too).
set -euo pipefail

TEAM="${1:?usage: tools/testflight.sh TEAM_ID BUILD_NUMBER [--archive-only]}"
NUMBER="${2:?usage: tools/testflight.sh TEAM_ID BUILD_NUMBER [--archive-only]}"
ONLY="${3:-}"
cd "$(dirname "$0")/.."
VERSION=$(awk '/m_EditorVersion:/ {print $2}' ProjectSettings/ProjectVersion.txt)
UNITY="${UNITY:-/Applications/Unity/Hub/Editor/$VERSION/Unity.app/Contents/MacOS/Unity}"
SETTINGS=ProjectSettings/ProjectSettings.asset
OUT=Builds/TestFlight

[ -f Assets/GoogleService-Info.plist ] || { echo "Assets/GoogleService-Info.plist is missing (README, Firebase)"; exit 1; }
git diff --quiet -- "$SETTINGS" || { echo "$SETTINGS has uncommitted changes: commit or undo them first"; exit 1; }
# Unity writes the team and the build number into the project settings: put the file back at the end.
trap 'git checkout -q -- "$SETTINGS"' EXIT

mkdir -p "$OUT"
echo "1/3 Unity: exporting the Xcode project (log: $OUT/unity.log)"
"$UNITY" -batchmode -quit -projectPath "$PWD" -buildTarget iOS -executeMethod MeoShip.EditorTools.BuildTools.BuildIOS \
  -release -teamId "$TEAM" -buildNumber "$NUMBER" -logFile "$OUT/unity.log"

echo "2/3 Xcode: archiving (log: $OUT/archive.log)"
xcodebuild -workspace Builds/iOS/Unity-iPhone.xcworkspace -scheme Unity-iPhone -configuration Release \
  -destination generic/platform=iOS -archivePath "$OUT/Catship.xcarchive" -allowProvisioningUpdates archive > "$OUT/archive.log" 2>&1 \
  || { grep "error:" "$OUT/archive.log" | head; exit 1; }
[ "$ONLY" = "--archive-only" ] && { echo "Archive ready: $OUT/Catship.xcarchive"; exit 0; }

cat > "$OUT/ExportOptions.plist" <<PLIST
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0"><dict>
  <key>method</key><string>app-store-connect</string>
  <key>destination</key><string>upload</string>
  <key>teamID</key><string>$TEAM</string>
  <key>signingStyle</key><string>automatic</string>
  <key>manageAppVersionAndBuildNumber</key><false/>
  <key>uploadSymbols</key><true/>
</dict></plist>
PLIST
echo "3/3 Xcode: signing for the App Store and uploading (log: $OUT/upload.log)"
xcodebuild -exportArchive -archivePath "$OUT/Catship.xcarchive" -exportOptionsPlist "$OUT/ExportOptions.plist" \
  -exportPath "$OUT" -allowProvisioningUpdates > "$OUT/upload.log" 2>&1 || { grep "error:" "$OUT/upload.log" | head; exit 1; }
echo "Uploaded build $NUMBER. Open App Store Connect > Catship > TestFlight and wait until it is processed."
