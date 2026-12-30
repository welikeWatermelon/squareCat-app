// 폰의 설정을 읽는다. 짝이 되는 C# 코드는 Runtime/Device/IosPhoneSettings.cs이다.

#if !__has_feature(objc_arc)
#error "이 파일은 -fobjc-arc로 컴파일해야 한다. Editor/IosBuildSettings.cs가 설정한다."
#endif

#import <UIKit/UIKit.h>

extern "C" UIViewController *UnityGetGLViewController(void);

extern "C" int SquareCat_IsDark(void) {
    return UnityGetGLViewController().traitCollection.userInterfaceStyle == UIUserInterfaceStyleDark ? 1 : 0;
}

extern "C" int SquareCat_IsCalm(void) {
    return UIAccessibilityIsReduceMotionEnabled() ? 1 : 0;
}

extern "C" void SquareCat_OpenSettings(void) {
    NSURL *settings = [NSURL URLWithString:UIApplicationOpenSettingsURLString];
    [UIApplication.sharedApplication openURL:settings options:@{} completionHandler:nil];
}
