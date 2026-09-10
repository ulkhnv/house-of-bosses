using UnityEngine;

namespace HouseOfBosses.Bootstrap
{
    public sealed class MobileFrameRate : MonoBehaviour
    {
        private float nextCheck;
        private void OnEnable() => Apply();
        private void OnApplicationFocus(bool focused) { if (focused) Apply(); }
        private void Update()
        {
            if (Time.unscaledTime < nextCheck) return;
            nextCheck = Time.unscaledTime + 1f;
            Apply();
        }
        private static void Apply()
        {
            // 60 on a 90 Hz mobile display is rounded down to 45 by Unity.
            int refresh = Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value);
            int target = Application.isMobilePlatform && refresh == 90 ? 90 : 60;
            if (Application.targetFrameRate == target) return;
            Application.targetFrameRate = target;
            if (Debug.isDebugBuild) Debug.Log($"[HOB-DISPLAY] refreshHz={refresh} targetFPS={target}");
        }
    }
}
