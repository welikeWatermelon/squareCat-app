package com.squarecat.phone;

import android.animation.ValueAnimator;
import android.app.Activity;
import android.content.Intent;
import android.content.res.Configuration;
import android.graphics.Rect;
import android.net.Uri;
import android.os.Build;
import android.provider.Settings;
import android.view.View;
import android.view.WindowInsets;

/** 폰의 상태를 묻고 폰에 시킨다. 짝이 되는 코드는 Runtime/Device/AndroidDevice.cs이다. */
public final class Device {
    private Device() {}

    public static boolean isDark(Activity activity) {
        int mode = activity.getResources().getConfiguration().uiMode & Configuration.UI_MODE_NIGHT_MASK;
        return mode == Configuration.UI_MODE_NIGHT_YES;
    }

    /** 접근성의 '애니메이션 삭제'가 켜져 있는지. */
    public static boolean isCalm() {
        return !ValueAnimator.areAnimatorsEnabled();
    }

    /** 글자판이 화면 아래를 가린 높이(px). Unity의 TouchScreenKeyboard.area는 안드로이드에서 0이다. */
    public static int keyboardHeight(Activity activity) {
        View screen = activity.getWindow().getDecorView();
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.R) {
            WindowInsets insets = screen.getRootWindowInsets();
            return insets == null ? 0 : insets.getInsets(WindowInsets.Type.ime()).bottom;
        }
        Rect visible = new Rect();
        screen.getWindowVisibleDisplayFrame(visible);
        return Math.max(0, screen.getHeight() - visible.bottom);
    }

    /** 이 앱의 권한을 바꾸는 화면을 연다. */
    public static void openSettings(Activity activity) {
        Uri app = Uri.fromParts("package", activity.getPackageName(), null);
        activity.startActivity(new Intent(Settings.ACTION_APPLICATION_DETAILS_SETTINGS, app));
    }

    /** 앱을 끄지 않고 뒤로 내린다. */
    public static void leave(Activity activity) {
        activity.runOnUiThread(() -> activity.moveTaskToBack(true));
    }
}
