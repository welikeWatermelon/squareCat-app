package com.squarecat.phone;

import android.content.ContentResolver;
import android.graphics.Bitmap;
import android.graphics.ColorSpace;
import android.graphics.ImageDecoder;
import android.net.Uri;
import android.util.Log;
import android.util.Size;

import androidx.exifinterface.media.ExifInterface;

import java.io.File;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.io.OutputStream;

/** 고른 사진을 앱이 읽을 수 있는 JPEG으로 바꾼다. HEIC처럼 Unity가 열지 못하는 사진도 된다. */
final class PhotoFile {
    private static final int MAX_SIDE = 2048; // Plugins/iOS/SquareCatPhotos.mm의 kMaxPhotoSide와 같다.
    private static final int JPEG_QUALITY = 90;

    /** C#의 JpegExif가 읽는 것. 방향은 옮기지 않는다. 사진을 바로 세워서 저장하기 때문이다. */
    private static final String[] KEPT_TAGS = {
        ExifInterface.TAG_DATETIME_ORIGINAL,
        ExifInterface.TAG_GPS_LATITUDE, ExifInterface.TAG_GPS_LATITUDE_REF,
        ExifInterface.TAG_GPS_LONGITUDE, ExifInterface.TAG_GPS_LONGITUDE_REF,
    };

    private PhotoFile() {}

    static void save(ContentResolver resolver, Uri photo, File output) throws IOException {
        Bitmap picture = ImageDecoder.decodeBitmap(
                ImageDecoder.createSource(resolver, photo),
                (decoder, info, source) -> {
                    decoder.setAllocator(ImageDecoder.ALLOCATOR_SOFTWARE);
                    decoder.setTargetColorSpace(ColorSpace.get(ColorSpace.Named.SRGB));
                    Size size = shrink(info.getSize());
                    decoder.setTargetSize(size.getWidth(), size.getHeight());
                });
        try (OutputStream file = new FileOutputStream(output)) {
            if (!picture.compress(Bitmap.CompressFormat.JPEG, JPEG_QUALITY, file)) {
                throw new IOException("JPEG으로 저장하지 못했다");
            }
        } finally {
            picture.recycle();
        }
        copyInfo(resolver, photo, output);
    }

    static Size shrink(Size size) {
        int longSide = Math.max(size.getWidth(), size.getHeight());
        if (longSide <= MAX_SIDE) return size;
        float scale = (float) MAX_SIDE / longSide;
        return new Size(
                Math.max(1, Math.round(size.getWidth() * scale)),
                Math.max(1, Math.round(size.getHeight() * scale)));
    }

    /** 날짜와 위치는 없어도 되는 정보라서, 읽지 못하면 사진만 남긴다. */
    private static void copyInfo(ContentResolver resolver, Uri photo, File output) {
        try (InputStream original = resolver.openInputStream(photo)) {
            if (original == null) return;
            ExifInterface from = new ExifInterface(original);
            ExifInterface to = new ExifInterface(output);
            for (String tag : KEPT_TAGS) {
                String value = from.getAttribute(tag);
                if (value != null) to.setAttribute(tag, value);
            }
            to.saveAttributes();
        } catch (IOException | RuntimeException error) {
            Log.w("SquareCat", "사진 정보를 옮기지 못했다", error);
        }
    }
}
