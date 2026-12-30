// 만난 곳의 지도를 그림 한 장으로 저장한다. 짝이 되는 C# 코드는 Runtime/Map/IosMapPainter.cs이다.
// 그림에 찍혀 나오는 Apple 지도 표시는 약관에 따라 가리거나 지우지 않는다.

#if !__has_feature(objc_arc)
#error "이 파일은 -fobjc-arc로 컴파일해야 한다. Editor/IosBuildSettings.cs가 설정한다."
#endif

#import <MapKit/MapKit.h>
#import <UIKit/UIKit.h>

extern "C" void UnitySendMessage(const char *object, const char *method, const char *message);

static const CLLocationDistance kShownMeters = 450; // 그림의 너비에 담기는 거리

extern "C" void SquareCat_DrawMap(const char *receiver, double latitude, double longitude, int width, int height,
                                  int isDark, const char *outputPath) {
    NSString *receiverName = @(receiver), *path = @(outputPath);
    MKMapSnapshotOptions *options = [[MKMapSnapshotOptions alloc] init];
    CLLocationCoordinate2D center = CLLocationCoordinate2DMake(latitude, longitude);
    options.region = MKCoordinateRegionMakeWithDistance(center, kShownMeters * height / width, kShownMeters);
    options.size = CGSizeMake(width, height);
    options.traitCollection = [UITraitCollection
        traitCollectionWithUserInterfaceStyle:isDark ? UIUserInterfaceStyleDark : UIUserInterfaceStyleLight];

    MKMapSnapshotter *snapshotter = [[MKMapSnapshotter alloc] initWithOptions:options];
    [snapshotter startWithCompletionHandler:^(MKMapSnapshot *snapshot, NSError *error) {
        if (snapshot == nil) NSLog(@"[네모냥이] 지도를 그리지 못했다: %@", error);
        NSData *png = snapshot == nil ? nil : UIImagePNGRepresentation(snapshot.image);
        BOOL written = [png writeToFile:path atomically:YES];
        UnitySendMessage(receiverName.UTF8String, "OnMapDrawn", written ? "OK" : "FAILED");
    }];
}
