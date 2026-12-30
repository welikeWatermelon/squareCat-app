package com.squarecat.phone;

import static org.junit.Assert.assertEquals;

import android.content.ContentValues;
import android.content.Context;
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.graphics.Color;
import android.net.Uri;
import android.provider.MediaStore;
import android.util.Log;
import androidx.exifinterface.media.ExifInterface;
import androidx.test.ext.junit.runners.AndroidJUnit4;
import androidx.test.platform.app.InstrumentationRegistry;
import java.io.*;
import java.lang.reflect.Method;
import java.nio.file.Files;
import org.junit.Test;
import org.junit.runner.RunWith;

@RunWith(AndroidJUnit4.class)
public class RealPhoneTest {
    private final Context app = InstrumentationRegistry.getInstrumentation().getTargetContext();
    private final Context test = InstrumentationRegistry.getInstrumentation().getContext();

    private File cat() throws IOException {
        File file = new File(app.getCacheDir(), "cat.jpg");
        try (InputStream in = test.getAssets().open("cat.bin"); OutputStream out = new FileOutputStream(file)) {
            byte[] b = new byte[8192]; int n; while ((n = in.read(b)) > 0) out.write(b, 0, n);
        }
        return file;
    }

    private String find(File photo, File output) throws Exception {
        Method find = CatFinder.class.getDeclaredMethod("find", Context.class, String.class, String.class);
        find.setAccessible(true);
        long start = System.currentTimeMillis();
        String result = (String) find.invoke(null, app, photo.getPath(), output.getPath());
        Log.i("SquareCatCheck", "find=" + result + " ms=" + (System.currentTimeMillis() - start));
        return result;
    }

    @Test
    public void cutsOutCat() throws Exception {
        File photo = cat(), output = new File(app.getCacheDir(), "alpha");
        String result = Answer.NOT_READY;
        for (int i = 0; i < 6 && result.equals(Answer.NOT_READY); i++) result = find(photo, output);
        assertEquals(Answer.OK, result);
        find(photo, output);
        Bitmap p = BitmapFactory.decodeFile(photo.getPath()).copy(Bitmap.Config.ARGB_8888, true);
        byte[] alpha = Files.readAllBytes(output.toPath());
        assertEquals(p.getWidth() * p.getHeight(), alpha.length);
        for (int i = 0; i < alpha.length; i++) {
            int x = i % p.getWidth(), y = i / p.getWidth(), c = p.getPixel(x, y); float a = (alpha[i] & 255) / 255f;
            p.setPixel(x, y, Color.rgb((int) (Color.red(c) * a + 255 * (1 - a)), (int) (Color.green(c) * a), (int) (Color.blue(c) * a + 255 * (1 - a))));
        }
        File png = new File(app.getExternalFilesDir(null), "cutout.png");
        try (OutputStream out = new FileOutputStream(png)) { p.compress(Bitmap.CompressFormat.PNG, 100, out); }
    }

    @Test
    public void readsPhotoFromMediaStore() throws Exception {
        File photo = cat();
        ExifInterface info = new ExifInterface(photo);
        info.setAttribute(ExifInterface.TAG_DATETIME_ORIGINAL, "2026:12:30 09:41:00");
        info.setAttribute(ExifInterface.TAG_ORIENTATION, "6");
        info.setLatLong(37.5663, 126.9779);
        info.saveAttributes();
        ContentValues v = new ContentValues();
        v.put(MediaStore.Images.Media.DISPLAY_NAME, "cat" + System.nanoTime() + ".jpg");
        v.put(MediaStore.Images.Media.MIME_TYPE, "image/jpeg");
        Uri uri = app.getContentResolver().insert(MediaStore.Images.Media.EXTERNAL_CONTENT_URI, v);
        try (OutputStream out = app.getContentResolver().openOutputStream(uri)) { out.write(Files.readAllBytes(photo.toPath())); }
        File saved = new File(app.getCacheDir(), "saved.jpg");
        PhotoFile.save(app.getContentResolver(), uri, saved);
        Bitmap p = BitmapFactory.decodeFile(saved.getPath());
        ExifInterface e = new ExifInterface(saved);
        double[] at = e.getLatLong();
        Log.i("SquareCatCheck", "size=" + p.getWidth() + "x" + p.getHeight() + " date=" + e.getAttribute(ExifInterface.TAG_DATETIME_ORIGINAL) + " gps=" + (at == null ? "null" : at[0] + "," + at[1]));
        assertEquals(300, p.getWidth());
        assertEquals("2026:12:30 09:41:00", e.getAttribute(ExifInterface.TAG_DATETIME_ORIGINAL));
    }
}
