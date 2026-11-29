#import <UIKit/UIKit.h>

// Taptic Engine feedback (UIImpactFeedbackGenerator / UISelectionFeedbackGenerator /
// UINotificationFeedbackGenerator). Requires a device with the Taptic Engine (iPhone 7+);
// on older devices these calls are silently ignored.

extern "C" {

void TapticImpact(int style) {
    UIImpactFeedbackStyle s = UIImpactFeedbackStyleMedium;
    if (style == 0) {
        s = UIImpactFeedbackStyleLight;
    } else if (style == 1) {
        s = UIImpactFeedbackStyleMedium;
    } else if (style == 2) {
        s = UIImpactFeedbackStyleHeavy;
    }
    UIImpactFeedbackGenerator *gen = [[UIImpactFeedbackGenerator alloc] initWithStyle:s];
    [gen prepare];
    [gen impactOccurred];
}

void TapticSelection() {
    UISelectionFeedbackGenerator *gen = [[UISelectionFeedbackGenerator alloc] init];
    [gen prepare];
    [gen selectionChanged];
}

void TapticNotification(int type) {
    UINotificationFeedbackType t = UINotificationFeedbackTypeSuccess;
    if (type == 1) {
        t = UINotificationFeedbackTypeWarning;
    } else if (type == 2) {
        t = UINotificationFeedbackTypeError;
    }
    UINotificationFeedbackGenerator *gen = [[UINotificationFeedbackGenerator alloc] init];
    [gen prepare];
    [gen notificationOccurred:t];
}

}