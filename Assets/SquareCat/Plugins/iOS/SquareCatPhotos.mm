// 사진첩에서 고르기(PhotosUI)와 누끼(Vision). 짝이 되는 C# 코드는 Runtime/Capture/IosPhotos.cs이다.
// 누끼는 iOS 17부터 되고, 시뮬레이터에서는 되지 않는다.

#if !__has_feature(objc_arc)
#error "이 파일은 -fobjc-arc로 컴파일해야 한다. Editor/IosBuildSettings.cs가 설정한다."
#endif

#import <CoreVideo/CoreVideo.h>
#import <ImageIO/ImageIO.h>
#import <PhotosUI/PhotosUI.h>
#import <UIKit/UIKit.h>
#import <UniformTypeIdentifiers/UniformTypeIdentifiers.h>
#import <Vision/Vision.h>

extern "C" UIViewController *UnityGetGLViewController(void);
extern "C" void UnitySendMessage(const char *object, const char *method, const char *message);

static const int kMaxPhotoSide = 2048;
static const float kSmallestOverlap = 0.3f;

static void Reply(NSString *receiver, const char *method, const char *result) {
    dispatch_async(dispatch_get_main_queue(), ^{
        UnitySendMessage(receiver.UTF8String, method, result);
    });
}

// HEIC도 JPEG으로 바꿔 저장한다. 방향과 촬영 위치는 그대로 남기고 C#에서 읽는다.
static BOOL WriteAsJpeg(NSData *photo, NSString *path) {
    CGImageSourceRef source = CGImageSourceCreateWithData((__bridge CFDataRef)photo, NULL);
    if (source == NULL) return NO;
    CGImageDestinationRef destination = CGImageDestinationCreateWithURL(
        (__bridge CFURLRef)[NSURL fileURLWithPath:path], (__bridge CFStringRef)UTTypeJPEG.identifier, 1, NULL);
    BOOL written = NO;
    if (destination != NULL) {
        NSDictionary *options = @{
            (__bridge NSString *)kCGImageDestinationImageMaxPixelSize : @(kMaxPhotoSide),
            (__bridge NSString *)kCGImageDestinationLossyCompressionQuality : @0.9,
        };
        CGImageDestinationAddImageFromSource(destination, source, 0, (__bridge CFDictionaryRef)options);
        written = CGImageDestinationFinalize(destination);
        CFRelease(destination);
    }
    CFRelease(source);
    return written;
}

#pragma mark - 사진첩

@interface SquareCatPhotoPicker : NSObject <PHPickerViewControllerDelegate, UIAdaptivePresentationControllerDelegate>
@property(nonatomic, copy) NSString *receiver;
@property(nonatomic, copy) NSString *outputPath;
@end

@implementation SquareCatPhotoPicker

// 델리게이트는 약한 참조라서 창이 떠 있는 동안 여기서 붙잡아 둔다.
static SquareCatPhotoPicker *sCurrent;

- (void)picker:(PHPickerViewController *)picker didFinishPicking:(NSArray<PHPickerResult *> *)results {
    [picker dismissViewControllerAnimated:YES completion:nil];
    sCurrent = nil;

    NSString *receiver = self.receiver, *path = self.outputPath;
    NSItemProvider *provider = results.firstObject.itemProvider;
    if (provider == nil) {
        Reply(receiver, "OnPhotoPicked", "CANCELLED");
        return;
    }
    [provider loadDataRepresentationForTypeIdentifier:UTTypeImage.identifier
                                    completionHandler:^(NSData *data, NSError *error) {
                                        BOOL written = data != nil && WriteAsJpeg(data, path);
                                        Reply(receiver, "OnPhotoPicked", written ? "OK" : "FAILED");
                                    }];
}

// 아래로 쓸어내려 닫으면 didFinishPicking이 불리지 않는다.
- (void)presentationControllerDidDismiss:(UIPresentationController *)presentationController {
    sCurrent = nil;
    Reply(self.receiver, "OnPhotoPicked", "CANCELLED");
}

@end

extern "C" void SquareCat_PickPhoto(const char *receiver, const char *outputPath) {
    NSString *receiverName = @(receiver), *path = @(outputPath);
    dispatch_async(dispatch_get_main_queue(), ^{
        PHPickerConfiguration *configuration = [[PHPickerConfiguration alloc] init];
        configuration.filter = PHPickerFilter.imagesFilter;
        configuration.selectionLimit = 1;

        sCurrent = [[SquareCatPhotoPicker alloc] init];
        sCurrent.receiver = receiverName;
        sCurrent.outputPath = path;
        PHPickerViewController *picker = [[PHPickerViewController alloc] initWithConfiguration:configuration];
        picker.delegate = sCurrent;
        [UnityGetGLViewController() presentViewController:picker animated:YES completion:nil];
        picker.presentationController.delegate = sCurrent;
    });
}

#pragma mark - 누끼

// 앞에 있는 것들 중 고양이 상자와 많이 겹치는 것만 고른다.
// 고양이를 알아보지 못했으면 모두 고른다. 진짜 고양이인지는 입양할 때 서버가 다시 확인한다.
static NSIndexSet *ChooseInstances(VNInstanceMaskObservation *found, NSArray<VNRecognizedObjectObservation *> *animals) {
    CGRect cat = CGRectNull;
    for (VNRecognizedObjectObservation *animal in animals) {
        if ([animal.labels.firstObject.identifier isEqualToString:VNAnimalIdentifierCat]) {
            cat = animal.boundingBox;
            break;
        }
    }
    if (CGRectIsNull(cat)) return found.allInstances;

    CVPixelBufferRef mask = found.instanceMask; // 칸마다 몇 번째 물체인지 적혀 있다. 0은 배경.
    CVPixelBufferLockBaseAddress(mask, kCVPixelBufferLock_ReadOnly);
    size_t width = CVPixelBufferGetWidth(mask), height = CVPixelBufferGetHeight(mask);
    size_t stride = CVPixelBufferGetBytesPerRow(mask);
    const uint8_t *pixels = (const uint8_t *)CVPixelBufferGetBaseAddress(mask);
    int total[256] = {0}, inside[256] = {0};
    for (size_t y = 0; y < height; y++) {
        for (size_t x = 0; x < width; x++) {
            uint8_t instance = pixels[y * stride + x];
            total[instance]++;
            CGPoint point = CGPointMake((x + 0.5) / width, 1.0 - (y + 0.5) / height); // Vision은 아래가 0이다.
            if (CGRectContainsPoint(cat, point)) inside[instance]++;
        }
    }
    CVPixelBufferUnlockBaseAddress(mask, kCVPixelBufferLock_ReadOnly);

    NSMutableIndexSet *chosen = [NSMutableIndexSet indexSet];
    for (NSUInteger instance = 1; instance < 256; instance++) {
        if (total[instance] > 0 && (float)inside[instance] / total[instance] >= kSmallestOverlap) {
            [chosen addIndex:instance];
        }
    }
    return chosen.count > 0 ? chosen : found.allInstances;
}

// 맨 위 줄부터 한 픽셀에 1바이트씩 적는다.
static BOOL WriteAlpha(CVPixelBufferRef mask, NSString *path) {
    CVPixelBufferLockBaseAddress(mask, kCVPixelBufferLock_ReadOnly);
    size_t width = CVPixelBufferGetWidth(mask), height = CVPixelBufferGetHeight(mask);
    size_t stride = CVPixelBufferGetBytesPerRow(mask);
    const uint8_t *base = (const uint8_t *)CVPixelBufferGetBaseAddress(mask);
    OSType format = CVPixelBufferGetPixelFormatType(mask);
    BOOL isFloat = format == kCVPixelFormatType_OneComponent32Float;
    BOOL supported = isFloat || format == kCVPixelFormatType_OneComponent8;
    if (!supported) NSLog(@"[네모냥이] 모르는 마스크 형식: %u", (unsigned int)format);
    NSMutableData *alpha = [NSMutableData dataWithLength:width * height];
    uint8_t *output = (uint8_t *)alpha.mutableBytes;
    for (size_t y = 0; supported && y < height; y++) {
        const uint8_t *row = base + y * stride;
        for (size_t x = 0; x < width; x++) {
            float value = isFloat ? ((const float *)row)[x] : row[x] / 255.0f;
            output[y * width + x] = (uint8_t)(255.0f * MIN(1.0f, MAX(0.0f, value)));
        }
    }
    CVPixelBufferUnlockBaseAddress(mask, kCVPixelBufferLock_ReadOnly);
    return supported && [alpha writeToFile:path atomically:YES];
}

static BOOL FindCat(NSString *photoPath, NSString *outputPath) {
    if (@available(iOS 17.0, *)) {
        NSURL *photo = [NSURL fileURLWithPath:photoPath];
        VNImageRequestHandler *handler = [[VNImageRequestHandler alloc] initWithURL:photo options:@{}];
        VNGenerateForegroundInstanceMaskRequest *foreground = [[VNGenerateForegroundInstanceMaskRequest alloc] init];
        VNRecognizeAnimalsRequest *animals = [[VNRecognizeAnimalsRequest alloc] init];

        NSError *error = nil;
        if (![handler performRequests:@[ foreground, animals ] error:&error]) {
            NSLog(@"[네모냥이] 누끼 실패: %@", error);
            return NO;
        }
        VNInstanceMaskObservation *found = foreground.results.firstObject;
        if (found == nil || found.allInstances.count == 0) return NO;

        CVPixelBufferRef mask = [found generateScaledMaskForImageForInstances:ChooseInstances(found, animals.results)
                                                           fromRequestHandler:handler
                                                                        error:&error];
        if (mask == NULL) {
            NSLog(@"[네모냥이] 누끼 실패: %@", error);
            return NO;
        }
        BOOL written = WriteAlpha(mask, outputPath);
        CVPixelBufferRelease(mask);
        return written;
    }
    return NO;
}

extern "C" void SquareCat_FindCat(const char *receiver, const char *photoPath, const char *outputPath) {
    NSString *receiverName = @(receiver), *photo = @(photoPath), *output = @(outputPath);
    dispatch_async(dispatch_get_global_queue(QOS_CLASS_USER_INITIATED, 0), ^{
        @autoreleasepool {
            Reply(receiverName, "OnCatFound", FindCat(photo, output) ? "OK" : "NOT_FOUND");
        }
    });
}
