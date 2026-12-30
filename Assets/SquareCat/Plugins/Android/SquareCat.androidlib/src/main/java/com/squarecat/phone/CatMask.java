package com.squarecat.phone;

import com.google.mlkit.vision.segmentation.subject.Subject;

import java.nio.FloatBuffer;
import java.util.List;

/** 물체마다 따로 나온 마스크를 사진 한 장 크기의 투명도로 합친다. */
final class CatMask {
    /** ML Kit은 0.5를 물체의 경계로 본다. 그 둘레만 부드럽게 이어지게 한다. */
    private static final float EMPTY = 0.35f, SOLID = 0.65f;

    private CatMask() {}

    static byte[] merge(List<Subject> subjects, int width, int height) {
        byte[] alpha = new byte[width * height];
        for (Subject subject : subjects) {
            FloatBuffer mask = subject.getConfidenceMask();
            if (mask == null) continue;
            mask.rewind();
            for (int y = subject.getStartY(); y < subject.getStartY() + subject.getHeight(); y++) {
                for (int x = subject.getStartX(); x < subject.getStartX() + subject.getWidth(); x++) {
                    int value = toAlpha(mask.get());
                    if (x < 0 || y < 0 || x >= width || y >= height) continue;
                    int at = y * width + x;
                    if (value > (alpha[at] & 0xFF)) alpha[at] = (byte) value;
                }
            }
        }
        return alpha;
    }

    private static int toAlpha(float confidence) {
        float value = (confidence - EMPTY) / (SOLID - EMPTY);
        return Math.round(255 * Math.min(1f, Math.max(0f, value)));
    }
}
