mkdir -p out
adb shell dumpsys package com.google.android.gms | grep -m1 versionName
adb install -r AndroidTests/build/app/outputs/apk/debug/app-debug.apk
adb install -r AndroidTests/build/app/outputs/apk/androidTest/debug/app-debug-androidTest.apk
adb logcat -c
adb shell am instrument -w com.squarecat.tests.test/androidx.test.runner.AndroidJUnitRunner | tee out/result.txt
adb logcat -d > out/logcat.txt
grep -E "SquareCat" out/logcat.txt | head -60
adb pull /sdcard/Android/data/com.squarecat.tests/files/cutout.png out/ || true
