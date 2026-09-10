using System.Globalization;
using HouseOfBosses.Core;
using UnityEngine;
using UnityEngine.Profiling;

namespace HouseOfBosses.Bootstrap
{
    // Local development logs only: no device identifiers, files or network requests.
    public sealed class DevelopmentDiagnostics : MonoBehaviour
    {
        private const float SampleSeconds = 5f;
        private BattleSession session;
        private float elapsed;
        private float worstFrame;
        private int frames;
        private int framesOver33ms;
        private bool wasRunning;

        public void Initialize(BattleSession battle)
        {
            session = battle;
            Debug.Log($"[HOB-DEVICE] version={Application.version}; unity={Application.unityVersion}; " +
                $"model={SystemInfo.deviceModel}; os={SystemInfo.operatingSystem}; " +
                $"gpu={SystemInfo.graphicsDeviceName}; api={SystemInfo.graphicsDeviceType}; " +
                $"ramMB={SystemInfo.systemMemorySize}; screen={Screen.width}x{Screen.height}; " +
                $"safeArea={Screen.safeArea}; targetFPS={Application.targetFrameRate}");
        }

        private void Update()
        {
            bool running = session != null && session.IsRunning && Application.isFocused;
            if (!running || !wasRunning)
            {
                ResetSample();
                wasRunning = running;
                return;
            }

            float delta = Time.unscaledDeltaTime;
            if (delta <= 0f) return;
            elapsed += delta;
            frames++;
            worstFrame = Mathf.Max(worstFrame, delta);
            if (delta > 1f / 30f) framesOver33ms++;
            if (elapsed < SampleSeconds) return;

            Debug.Log(string.Format(CultureInfo.InvariantCulture,
                "[HOB-PERF] activeSeconds={0:F2}; frames={1}; avgFPS={2:F1}; worstFrameMs={3:F1}; " +
                "framesOver33ms={4}; unityAllocatedMB={5:F1}",
                elapsed, frames, frames / elapsed, worstFrame * 1000f, framesOver33ms,
                Profiler.GetTotalAllocatedMemoryLong() / (1024f * 1024f)));
            ResetSample();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) ResetAfterInterruption();
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused) ResetAfterInterruption();
        }

        private void ResetAfterInterruption()
        {
            ResetSample();
            wasRunning = false;
        }

        private void ResetSample()
        {
            elapsed = 0f;
            worstFrame = 0f;
            frames = 0;
            framesOver33ms = 0;
        }
    }
}
