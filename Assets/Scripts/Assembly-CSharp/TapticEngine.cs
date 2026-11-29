using UnityEngine;
#if UNITY_IOS
using System.Runtime.InteropServices;
#endif

// Thin wrapper around the iOS Taptic Engine (UIImpactFeedbackGenerator).
// Falls back to the legacy Handheld.Vibrate() on Android; no-op elsewhere.
public static class TapticEngine
{
#if UNITY_IOS
    [DllImport("__Internal")] private static extern void _TapticImpact(int style);
    [DllImport("__Internal")] private static extern void _TapticSelection();
    [DllImport("__Internal")] private static extern void _TapticNotification(int type);
#endif

    private static float _lastImpact = -1f;
    private const float _minInterval = 0.08f;

    // style: 0 = light, 1 = medium, 2 = heavy. Throttled to avoid spamming.
    public static void Impact(int style)
    {
        if (Time.unscaledTime - _lastImpact < _minInterval) return;
        _lastImpact = Time.unscaledTime;
        ImpactNow(style);
    }

    // Bypasses the throttle (use for deliberate, spaced-out feedback).
    public static void ImpactNow(int style)
    {
        _lastImpact = Time.unscaledTime;
#if UNITY_IOS
        _TapticImpact(style);
#elif UNITY_ANDROID
        Handheld.Vibrate();
#endif
    }

    public static void Selection()
    {
#if UNITY_IOS
        _TapticSelection();
#endif
    }

    // type: 0 = success, 1 = warning, 2 = error
    public static void Notification(int type)
    {
#if UNITY_IOS
        _TapticNotification(type);
#endif
    }
}