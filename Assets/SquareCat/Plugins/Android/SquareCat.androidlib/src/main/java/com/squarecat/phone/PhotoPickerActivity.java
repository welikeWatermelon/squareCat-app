package com.squarecat.phone;

import android.app.Activity;
import android.content.ActivityNotFoundException;
import android.content.Intent;
import android.net.Uri;
import android.os.Bundle;
import android.util.Log;

import androidx.activity.ComponentActivity;
import androidx.activity.result.ActivityResultLauncher;
import androidx.activity.result.PickVisualMediaRequest;
import androidx.activity.result.contract.ActivityResultContracts.PickVisualMedia;

import java.io.File;
import java.io.IOException;

/**
 * 폰의 사진 고르기 창을 띄우고 고른 사진을 파일로 넘긴다. 사진첩 권한을 묻지 않는다.
 * 고른 결과는 Activity만 받을 수 있어서, 보이지 않는 Activity를 Unity 화면 위에 잠깐 띄운다.
 */
public final class PhotoPickerActivity extends ComponentActivity {
    private static final String TAG = "SquareCat";
    private static final String OUTPUT = "output";

    /** 고르는 사이에 폰이 앱을 껐다 켜면 null이다. */
    private static Answer waiting;

    private final ActivityResultLauncher<PickVisualMediaRequest> picker =
            registerForActivityResult(new PickVisualMedia(), this::onPicked);

    /** 결과는 OK, CANCELLED, FAILED 중 하나다. */
    public static void open(Activity activity, String outputPath, Answer answer) {
        answer(Answer.CANCELLED); // 끝나지 않은 부탁이 남아 있으면 그쪽은 취소한다.
        synchronized (PhotoPickerActivity.class) {
            waiting = answer;
        }
        activity.startActivity(new Intent(activity, PhotoPickerActivity.class).putExtra(OUTPUT, outputPath));
    }

    @Override
    protected void onCreate(Bundle savedState) {
        super.onCreate(savedState);
        if (!isWaiting()) {
            finish();
            return;
        }
        if (savedState != null) return; // 고르기 창이 이미 떠 있다.
        try {
            picker.launch(new PickVisualMediaRequest.Builder()
                    .setMediaType(PickVisualMedia.ImageOnly.INSTANCE)
                    .build());
        } catch (ActivityNotFoundException error) {
            Log.e(TAG, "사진을 고르는 앱이 없다", error);
            finishWith(Answer.FAILED);
        }
    }

    private void onPicked(Uri photo) {
        if (photo == null) {
            finishWith(Answer.CANCELLED);
            return;
        }
        File output = new File(getIntent().getStringExtra(OUTPUT));
        // 사진을 읽을 권한은 이 Activity가 떠 있는 동안만 있다. 다 쓴 다음에 닫는다.
        new Thread(() -> {
            String result = save(photo, output);
            runOnUiThread(() -> finishWith(result));
        }).start();
    }

    private String save(Uri photo, File output) {
        try {
            PhotoFile.save(getContentResolver(), photo, output);
            return Answer.OK;
        } catch (IOException | RuntimeException error) {
            // 다른 앱이 주는 파일이라 어떤 오류가 날지 알 수 없다.
            Log.e(TAG, "고른 사진을 읽지 못했다", error);
            return Answer.FAILED;
        }
    }

    private void finishWith(String result) {
        answer(result);
        finish();
    }

    private static synchronized boolean isWaiting() {
        return waiting != null;
    }

    private static void answer(String result) {
        Answer receiver;
        synchronized (PhotoPickerActivity.class) {
            receiver = waiting;
            waiting = null;
        }
        if (receiver != null) receiver.onAnswer(result);
    }
}
