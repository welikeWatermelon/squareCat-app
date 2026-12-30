package com.squarecat.phone;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertTrue;
import static org.robolectric.Shadows.shadowOf;

import android.app.Activity;
import android.content.Intent;
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.net.Uri;
import android.os.Looper;

import org.junit.Rule;
import org.junit.Test;
import org.junit.rules.TemporaryFolder;
import org.junit.runner.RunWith;
import org.robolectric.Robolectric;
import org.robolectric.RobolectricTestRunner;
import org.robolectric.android.controller.ActivityController;
import org.robolectric.shadows.ShadowActivity;

import java.io.File;
import java.io.FileOutputStream;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

@RunWith(RobolectricTestRunner.class)
public class PhotoPickerActivityTest {
    private final List<String> answers = new ArrayList<>();
    private final Activity game = Robolectric.buildActivity(Activity.class).setup().get();

    @Rule public final TemporaryFolder folder = new TemporaryFolder();
    private File output;

    private ActivityController<PhotoPickerActivity> open() {
        output = new File(folder.getRoot(), "picked.jpg");
        PhotoPickerActivity.open(game, output.getPath(), answers::add);
        Intent intent = shadowOf(game).getNextStartedActivity();
        return Robolectric.buildActivity(PhotoPickerActivity.class, intent).setup();
    }

    /** 저장은 다른 스레드에서 하므로 끝날 때까지 기다린다. */
    private void choose(PhotoPickerActivity picker, Uri photo) throws InterruptedException {
        Intent asked = shadowOf(picker).getNextStartedActivityForResult().intent;
        shadowOf(picker).receiveResult(asked, Activity.RESULT_OK, new Intent().setData(photo));
        for (int i = 0; i < 250 && answers.isEmpty(); i++) {
            Thread.sleep(20);
            shadowOf(Looper.getMainLooper()).idle();
        }
    }

    @Test
    public void 고르지_않고_닫으면_취소라고_알리고_사라진다() {
        PhotoPickerActivity picker = open().get();
        ShadowActivity.IntentForResult asked = shadowOf(picker).getNextStartedActivityForResult();
        shadowOf(picker).receiveResult(asked.intent, Activity.RESULT_CANCELED, null);

        assertEquals(Arrays.asList(Answer.CANCELLED), answers);
        assertTrue(picker.isFinishing());
    }

    @Test
    public void 고른_사진을_파일로_남기고_알린다() throws Exception {
        File photo = folder.newFile();
        try (FileOutputStream file = new FileOutputStream(photo)) {
            Bitmap.createBitmap(30, 20, Bitmap.Config.ARGB_8888).compress(Bitmap.CompressFormat.PNG, 100, file);
        }
        PhotoPickerActivity picker = open().get();
        choose(picker, Uri.fromFile(photo));

        assertEquals(Arrays.asList(Answer.OK), answers);
        assertEquals(30, BitmapFactory.decodeFile(output.getPath()).getWidth());
        assertTrue(picker.isFinishing());
    }

    @Test
    public void 읽을_수_없는_사진이면_실패라고_알린다() throws Exception {
        PhotoPickerActivity picker = open().get();
        choose(picker, Uri.fromFile(folder.newFile()));

        assertEquals(Arrays.asList(Answer.FAILED), answers);
        assertTrue(picker.isFinishing());
    }

    @Test
    public void 다시_부탁하면_앞의_것은_취소한다() {
        open();
        PhotoPickerActivity.open(game, output.getPath(), answer -> { });

        assertEquals(Arrays.asList(Answer.CANCELLED), answers);
    }
}
