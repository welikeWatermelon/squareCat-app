package com.squarecat.phone;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertNull;
import static org.junit.Assert.assertThrows;
import static org.junit.Assert.assertTrue;

import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.graphics.Color;
import android.net.Uri;
import android.util.Size;

import androidx.exifinterface.media.ExifInterface;

import org.junit.Rule;
import org.junit.Test;
import org.junit.rules.TemporaryFolder;
import org.junit.runner.RunWith;
import org.robolectric.RobolectricTestRunner;
import org.robolectric.RuntimeEnvironment;

import java.io.File;
import java.io.FileOutputStream;
import java.io.IOException;
import java.nio.file.Files;

@RunWith(RobolectricTestRunner.class)
public class PhotoFileTest {
    @Rule public final TemporaryFolder folder = new TemporaryFolder();

    /** 왼쪽 절반은 빨갛고 오른쪽 절반은 파란 사진. */
    private File newPhoto(int width, int height) throws IOException {
        Bitmap picture = Bitmap.createBitmap(width, height, Bitmap.Config.ARGB_8888);
        int[] row = new int[width];
        for (int x = 0; x < width; x++) row[x] = x < width / 2 ? Color.RED : Color.BLUE;
        for (int y = 0; y < height; y++) picture.setPixels(row, 0, width, 0, y, width, 1);
        File file = folder.newFile();
        try (FileOutputStream output = new FileOutputStream(file)) {
            picture.compress(Bitmap.CompressFormat.JPEG, 95, output);
        }
        return file;
    }

    private File save(File photo) throws IOException {
        File output = new File(folder.getRoot(), "picked.jpg");
        PhotoFile.save(RuntimeEnvironment.getApplication().getContentResolver(), Uri.fromFile(photo), output);
        return output;
    }

    @Test
    public void 큰_사진은_비율을_지켜_줄인다() throws IOException {
        Bitmap saved = BitmapFactory.decodeFile(save(newPhoto(4096, 1024)).getPath());

        assertEquals(new Size(2048, 512), new Size(saved.getWidth(), saved.getHeight()));
    }

    @Test
    public void 작은_사진은_그대로_둔다() throws IOException {
        Bitmap saved = BitmapFactory.decodeFile(save(newPhoto(300, 200)).getPath());

        assertEquals(new Size(300, 200), new Size(saved.getWidth(), saved.getHeight()));
    }

    @Test
    public void 날짜와_위치를_남긴다() throws IOException {
        File photo = newPhoto(300, 200);
        ExifInterface info = new ExifInterface(photo);
        info.setAttribute(ExifInterface.TAG_DATETIME_ORIGINAL, "2026:12:30 09:41:00");
        info.setLatLong(37.5663, 126.9779);
        info.saveAttributes();

        File output = save(photo);

        ExifInterface saved = new ExifInterface(output);
        assertEquals("2026:12:30 09:41:00", saved.getAttribute(ExifInterface.TAG_DATETIME_ORIGINAL));
        assertEquals(37.5663, saved.getLatLong()[0], 1e-4);
        assertEquals(126.9779, saved.getLatLong()[1], 1e-4);
    }

    @Test
    public void 정보가_없는_사진도_저장한다() throws IOException {
        assertNull(new ExifInterface(save(newPhoto(300, 200))).getLatLong());
    }

    @Test
    public void 누운_사진은_바로_세우고_방향을_다시_적지_않는다() throws IOException {
        File photo = newPhoto(300, 200);
        ExifInterface info = new ExifInterface(photo);
        info.setAttribute(ExifInterface.TAG_ORIENTATION, String.valueOf(ExifInterface.ORIENTATION_ROTATE_90));
        info.saveAttributes();

        File output = save(photo);

        Bitmap saved = BitmapFactory.decodeFile(output.getPath());
        assertEquals(new Size(200, 300), new Size(saved.getWidth(), saved.getHeight()));
        assertTrue("왼쪽이 위로 온다", Color.red(saved.getPixel(100, 50)) > 200);
        assertEquals(0, new ExifInterface(output).getRotationDegrees());
    }

    @Test
    public void 사진이_아니면_예외를_던진다() throws IOException {
        File text = folder.newFile();
        Files.write(text.toPath(), "고양이".getBytes("UTF-8"));

        assertThrows(IOException.class, () -> save(text));
    }
}
