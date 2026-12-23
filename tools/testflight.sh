#!/bin/bash
# Builds the TestFlight package of Catship: a signed Xcode archive and an .ipa, in Builds/TestFlight.
#
#   tools/testflight.sh <TEAM_ID> <BUILD_NUMBER> [--upload]
#
# Needs an Apple ID signed in to Xcode (Settings > Accounts); a free one is enough for the package.
# --upload also sends the archive to App Store Connect. That needs a paid Apple Developer Program team
# and the app already created there, see docs/TESTFLIGHT.md. Every upload needs a new build number.
set -euo pipefail

TEAM="${1:?usage: tools/testflight.sh TEAM_ID BUILD_NUMBER [--upload]}"
NUMBER="${2:?usage: tools/testflight.sh TEAM_ID BUILD_NUMBER [--upload]}"
UPLOAD="${3:-}"
[ -z "$UPLOAD" ] || [ "$UPLOAD" = "--upload" ] || { echo "unknown option: $UPLOAD"; exit 1; }
cd "$(dirname "$0")/.."
VERSION=$(awk '/m_EditorVersion:/ {print $2}' ProjectSettings/ProjectVersion.txt)
UNITY="${UNITY:-/Applications/Unity/Hub/Editor/$VERSION/Unity.app/Contents/MacOS/Unity}"
SETTINGS=ProjectSettings/ProjectSettings.asset
OUT=Builds/TestFlight
ARCHIVE="$OUT/Catship.xcarchive"

[ -f Assets/GoogleService-Info.plist ] || { echo "Assets/GoogleService-Info.plist is missing (README, Firebase)"; exit 1; }
git diff --quiet -- "$SETTINGS" || { echo "$SETTINGS has uncommitted changes: commit or undo them first"; exit 1; }
# Unity writes the team and the build number into the project settings: put the file back at the end.
trap 'git checkout -q -- "$SETTINGS"' EXIT

# export_archive METHOD DESTINATION LOG: signs the archive for METHOD, then saves or uploads it.
export_archive() {
  cat > "$OUT/ExportOptions.plist" <<PLIST
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0"><dict>
  <key>method</key><string>$1</string>
  <key>destination</key><string>$2</string>
  <key>teamID</key><string>$TEAM</string>
  <key>signingStyle</key><string>automatic</string>
  <key>manageAppVersionAndBuildNumber</key><false/>
</dict></plist>
PLIST
  xcodebuild -exportArchive -archivePath "$ARCHIVE" -exportOptionsPlist "$OUT/ExportOptions.plist" \
    -exportPath "$OUT/export" -allowProvisioningUpdates > "$OUT/$3" 2>&1 || { grep "error:" "$OUT/$3" | head; exit 1; }
}

rm -rf "$OUT"
mkdir -p "$OUT"
echo "1/3 Unity: exporting the Xcode project (log: $OUT/unity.log)"
"$UNITY" -batchmode -quit -projectPath "$PWD" -buildTarget iOS -executeMethod MeoShip.EditorTools.BuildTools.BuildIOS \
  -release -teamId "$TEAM" -buildNumber "$NUMBER" -logFile "$OUT/unity.log"

echo "2/3 Xcode: archiving (log: $OUT/archive.log)"
xcodebuild -workspace Builds/iOS/Unity-iPhone.xcworkspace -scheme Unity-iPhone -configuration Release \
  -destination generic/platform=iOS -archivePath "$ARCHIVE" -allowProvisioningUpdates archive > "$OUT/archive.log" 2>&1 \
  || { grep "error:" "$OUT/archive.log" | head; exit 1; }
[ -f "$ARCHIVE/Products/Applications/Catship.app/Firebase_FirebaseCrashlytics.bundle/PrivacyInfo.xcprivacy" ] \
  || { echo "The Firebase privacy manifests are not in the app (BuildTools.CopyPrivacyManifests)"; exit 1; }

echo "3/3 Xcode: packing the .ipa (log: $OUT/ipa.log)"
export_archive debugging export ipa.log
mv "$OUT"/export/*.ipa "$OUT/Catship-$NUMBER.ipa"
rm -rf "$OUT/export"
echo "Package ready: $ARCHIVE and $OUT/Catship-$NUMBER.ipa"

[ "$UPLOAD" = "--upload" ] || exit 0
echo "Uploading to App Store Connect (log: $OUT/upload.log)"
export_archive app-store-connect upload upload.log
echo "Uploaded build $NUMBER. Open App Store Connect > Catship > TestFlight and wait until it is processed."
