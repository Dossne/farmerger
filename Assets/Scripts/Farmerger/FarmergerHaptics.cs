using System;
using UnityEngine;

namespace Farmerger
{
    public static class FarmergerHaptics
    {
        private const long SpawnLandingDurationMs = 24L;
        private const int SpawnLandingAmplitude = 88;
        private const long MergeDurationMs = 22L;
        private const int MergeAmplitude = 84;
        private const long DragonFeedDurationMs = 34L;
        private const int DragonFeedAmplitude = 124;
        private const long DragonLevelUpPulseDurationMs = 18L;
        private const int DragonLevelUpPulseAmplitude = 82;
        private const long BoardExpansionLandingDurationMs = 28L;
        private const int BoardExpansionLandingAmplitude = 148;
        private const int DefaultAmplitude = -1;

#if UNITY_ANDROID && !UNITY_EDITOR
        private static bool _initialized;
        private static bool _isSupported;
        private static bool _hasAmplitudeControl;
        private static AndroidJavaObject _vibrator;
        private static AndroidJavaClass _vibrationEffectClass;
#endif

        public static void Initialize()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            EnsureInitialized();
#endif
        }

        public static void PlaySpawnLanding()
        {
            PlayOneShot(SpawnLandingDurationMs, SpawnLandingAmplitude);
        }

        public static void PlayMerge()
        {
            PlayOneShot(MergeDurationMs, MergeAmplitude);
        }

        public static void PlayDragonFeed()
        {
            PlayOneShot(DragonFeedDurationMs, DragonFeedAmplitude);
        }

        public static void PlayDragonLevelUp()
        {
            PlayDragonLevelUpPulse();
        }

        public static void PlayDragonLevelUpPulse()
        {
            PlayOneShot(DragonLevelUpPulseDurationMs, DragonLevelUpPulseAmplitude);
        }

        public static void PlayBoardExpansionLanding()
        {
            PlayOneShot(BoardExpansionLandingDurationMs, BoardExpansionLandingAmplitude);
        }

        private static void PlayOneShot(long durationMs, int amplitude)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (!EnsureInitialized())
            {
                FallbackVibrate();
                return;
            }

            try
            {
                if (_vibrationEffectClass != null)
                {
                    int targetAmplitude = _hasAmplitudeControl
                        ? Mathf.Clamp(amplitude, 1, 255)
                        : DefaultAmplitude;

                    using (AndroidJavaObject effect = _vibrationEffectClass.CallStatic<AndroidJavaObject>(
                        "createOneShot",
                        durationMs,
                        targetAmplitude))
                    {
                        _vibrator.Call("vibrate", effect);
                    }

                    return;
                }

                _vibrator.Call("vibrate", durationMs);
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Farmerger haptics one-shot failed: {exception.Message}");
                FallbackVibrate();
            }
#else
            FallbackVibrate();
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private static bool EnsureInitialized()
        {
            if (_initialized)
            {
                return _isSupported;
            }

            _initialized = true;

            try
            {
                using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                using (AndroidJavaClass contextClass = new AndroidJavaClass("android.content.Context"))
                using (AndroidJavaClass buildVersion = new AndroidJavaClass("android.os.Build$VERSION"))
                {
                    if (activity == null)
                    {
                        _isSupported = false;
                        return false;
                    }

                    string vibratorService = contextClass.GetStatic<string>("VIBRATOR_SERVICE");
                    _vibrator = activity.Call<AndroidJavaObject>("getSystemService", vibratorService);
                    if (_vibrator == null)
                    {
                        _isSupported = false;
                        return false;
                    }

                    _isSupported = _vibrator.Call<bool>("hasVibrator");
                    if (!_isSupported)
                    {
                        return false;
                    }

                    int sdkInt = buildVersion.GetStatic<int>("SDK_INT");
                    if (sdkInt >= 26)
                    {
                        _hasAmplitudeControl = _vibrator.Call<bool>("hasAmplitudeControl");
                        _vibrationEffectClass = new AndroidJavaClass("android.os.VibrationEffect");
                    }
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Farmerger haptics initialization failed: {exception.Message}");
                _isSupported = false;
            }

            return _isSupported;
        }
#endif

        private static void FallbackVibrate()
        {
            if (Application.isMobilePlatform)
            {
                Handheld.Vibrate();
            }
        }
    }
}
