package com.squarecat.phone;

import android.app.Activity;
import android.content.Context;
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.util.Log;

import com.google.android.gms.common.moduleinstall.InstallStatusListener;
import com.google.android.gms.common.moduleinstall.ModuleInstall;
import com.google.android.gms.common.moduleinstall.ModuleInstallClient;
import com.google.android.gms.common.moduleinstall.ModuleInstallRequest;
import com.google.android.gms.common.moduleinstall.ModuleInstallStatusUpdate.InstallState;
import com.google.android.gms.tasks.Tasks;
import com.google.mlkit.vision.common.InputImage;
import com.google.mlkit.vision.label.ImageLabel;
import com.google.mlkit.vision.label.ImageLabeler;
import com.google.mlkit.vision.label.ImageLabeling;
import com.google.mlkit.vision.label.defaults.ImageLabelerOptions;
import com.google.mlkit.vision.segmentation.subject.Subject;
import com.google.mlkit.vision.segmentation.subject.SubjectSegmentation;
import com.google.mlkit.vision.segmentation.subject.SubjectSegmenter;
import com.google.mlkit.vision.segmentation.subject.SubjectSegmenterOptions;
import com.google.mlkit.vision.segmentation.subject.SubjectSegmenterOptions.SubjectResultOptions;

import java.io.File;
import java.io.FileOutputStream;
import java.io.IOException;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.ExecutionException;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;
import java.util.concurrent.LinkedBlockingQueue;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.TimeoutException;

/** Google ML Kit으로 사진에서 고양이만 남긴다. 사진은 폰 밖으로 나가지 않는다. */
public final class CatFinder {
    private static final String TAG = "SquareCat";
    private static final String CAT = "Cat";
    private static final float SURE_ENOUGH = 0.5f;
    private static final int DOWNLOAD_SECONDS = 60, WORK_SECONDS = 20;

    private static final ExecutorService WORKER = Executors.newSingleThreadExecutor();

    private CatFinder() {}

    /** 처음 고른 사진에서 오래 기다리지 않게, 앱을 켤 때 모델을 미리 내려받는다. 실패하면 find가 다시 받는다. */
    public static void prepare(Activity activity) {
        Context context = activity.getApplicationContext();
        WORKER.execute(() -> {
            try (SubjectSegmenter segmenter = newSegmenter(); ImageLabeler labeler = newLabeler()) {
                ModuleInstall.getClient(context).installModules(
                        new ModuleInstallRequest.Builder().addApi(segmenter).addApi(labeler).build());
            } catch (RuntimeException error) {
                Log.w(TAG, "누끼 기능을 미리 내려받지 못했다", error);
            }
        });
    }

    /**
     * 사진과 같은 크기의 투명도를 맨 위 줄부터 한 픽셀에 1바이트씩 적는다.
     * 결과는 OK, NOT_FOUND, NOT_READY(기능을 아직 내려받지 못했다) 중 하나다.
     */
    public static void find(Activity activity, String photoPath, String outputPath, Answer answer) {
        Context context = activity.getApplicationContext();
        WORKER.execute(() -> answer.onAnswer(find(context, photoPath, outputPath)));
    }

    private static String find(Context context, String photoPath, String outputPath) {
        try (SubjectSegmenter segmenter = newSegmenter(); ImageLabeler labeler = newLabeler()) {
            if (!download(context, segmenter, labeler)) return Answer.NOT_READY;

            Bitmap photo = BitmapFactory.decodeFile(photoPath);
            if (photo == null) return Answer.NOT_FOUND;
            List<Subject> found = Tasks.await(
                    segmenter.process(InputImage.fromBitmap(photo, 0)), WORK_SECONDS, TimeUnit.SECONDS).getSubjects();
            if (found.isEmpty()) return Answer.NOT_FOUND;
            byte[] alpha = CatMask.merge(chooseCats(photo, found, labeler), photo.getWidth(), photo.getHeight());
            try (FileOutputStream file = new FileOutputStream(new File(outputPath))) {
                file.write(alpha);
            }
            return Answer.OK;
        } catch (ExecutionException | TimeoutException | IOException | RuntimeException error) {
            Log.e(TAG, "누끼 실패", error);
            return Answer.NOT_FOUND;
        } catch (InterruptedException error) {
            Thread.currentThread().interrupt();
            return Answer.NOT_FOUND;
        }
    }

    private static SubjectSegmenter newSegmenter() {
        SubjectResultOptions masks = new SubjectResultOptions.Builder().enableConfidenceMask().build();
        return SubjectSegmentation.getClient(
                new SubjectSegmenterOptions.Builder().enableMultipleSubjects(masks).build());
    }

    private static ImageLabeler newLabeler() {
        return ImageLabeling.getClient(
                new ImageLabelerOptions.Builder().setConfidenceThreshold(SURE_ENOUGH).build());
    }

    /**
     * 여러 물체 중 고양이만 고른다.
     * 고양이를 알아보지 못했으면 모두 고른다. 진짜 고양이인지는 빔을 쏠 때 서버가 다시 확인한다.
     */
    private static List<Subject> chooseCats(Bitmap photo, List<Subject> found, ImageLabeler labeler)
            throws ExecutionException, InterruptedException, TimeoutException {
        if (found.size() == 1) return found;
        List<Subject> cats = new ArrayList<>();
        for (Subject subject : found) {
            Bitmap piece = Bitmap.createBitmap(
                    photo, subject.getStartX(), subject.getStartY(), subject.getWidth(), subject.getHeight());
            List<ImageLabel> labels = Tasks.await(
                    labeler.process(InputImage.fromBitmap(piece, 0)), WORK_SECONDS, TimeUnit.SECONDS);
            for (ImageLabel label : labels) {
                if (label.getText().equals(CAT)) cats.add(subject);
            }
        }
        return cats.isEmpty() ? found : cats;
    }

    /** 모델은 앱에 들어 있지 않고 Google Play 서비스가 내려받는다. 이미 있으면 바로 끝난다. */
    private static boolean download(Context context, SubjectSegmenter segmenter, ImageLabeler labeler)
            throws InterruptedException {
        ModuleInstallClient installer = ModuleInstall.getClient(context);
        LinkedBlockingQueue<Boolean> finished = new LinkedBlockingQueue<>();
        InstallStatusListener listener = update -> {
            int state = update.getInstallState();
            if (state == InstallState.STATE_COMPLETED) finished.add(true);
            if (state == InstallState.STATE_FAILED || state == InstallState.STATE_CANCELED) finished.add(false);
        };
        ModuleInstallRequest request = new ModuleInstallRequest.Builder()
                .addApi(segmenter).addApi(labeler).setListener(listener, Runnable::run).build();
        try {
            boolean isReady = Tasks.await(installer.installModules(request), WORK_SECONDS, TimeUnit.SECONDS)
                    .areModulesAlreadyInstalled();
            if (isReady) return true;
            return Boolean.TRUE.equals(finished.poll(DOWNLOAD_SECONDS, TimeUnit.SECONDS));
        } catch (ExecutionException | TimeoutException error) {
            Log.e(TAG, "누끼 기능을 내려받지 못했다", error); // 인터넷이나 Google Play 서비스가 없다.
            return false;
        } finally {
            installer.unregisterListener(listener);
        }
    }
}
