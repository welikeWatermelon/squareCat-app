package com.squarecat.phone;

import static org.junit.Assert.assertArrayEquals;

import com.google.mlkit.vision.segmentation.subject.Subject;

import org.junit.Test;
import org.junit.runner.RunWith;
import org.robolectric.RobolectricTestRunner;

import java.nio.FloatBuffer;
import java.util.Arrays;

@RunWith(RobolectricTestRunner.class)
public class CatMaskTest {
    private static final byte FULL = (byte) 255;

    private static Subject subject(int x, int y, int width, int height, float... confidence) {
        return new Subject(FloatBuffer.wrap(confidence), null, width, height, x, y);
    }

    @Test
    public void 물체의_자리에만_투명도를_적는다() {
        byte[] alpha = CatMask.merge(Arrays.asList(subject(1, 1, 2, 1, 1f, 0.5f)), 3, 2);

        assertArrayEquals(new byte[] {0, 0, 0, 0, FULL, (byte) 128}, alpha);
    }

    @Test
    public void 겹친_물체는_더_또렷한_쪽을_남긴다() {
        byte[] alpha = CatMask.merge(
                Arrays.asList(subject(0, 0, 2, 1, 1f, 0f), subject(0, 0, 2, 1, 0f, 1f)), 2, 1);

        assertArrayEquals(new byte[] {FULL, FULL}, alpha);
    }

    @Test
    public void 사진_밖으로_나간_부분은_버린다() {
        byte[] alpha = CatMask.merge(Arrays.asList(subject(1, 0, 2, 1, 1f, 1f)), 2, 1);

        assertArrayEquals(new byte[] {0, FULL}, alpha);
    }
}
