#!/usr/bin/env bash
set -euo pipefail

APK=$(find src/Pilldue.UI.MobileHost/bin/Release/net10.0-android -name '*-Signed.apk' | head -n 1)
if [[ -z "${APK}" ]]; then
  echo "Signed APK not found"
  find src/Pilldue.UI.MobileHost/bin -name '*.apk' || true
  exit 1
fi

adb install -r "$APK"
adb shell monkey -p com.pilldue.app -c android.intent.category.LAUNCHER 1
sleep 20

pid=$(adb shell pidof com.pilldue.app | tr -d '\r')
echo "pid=$pid"
test -n "$pid"

adb shell dumpsys activity activities | tee /tmp/activities.txt
grep -F com.pilldue.app /tmp/activities.txt

adb logcat -d > /tmp/logcat.txt
if grep -E "FATAL EXCEPTION" /tmp/logcat.txt; then
  echo "Crash detected"
  cat /tmp/logcat.txt
  exit 1
fi
