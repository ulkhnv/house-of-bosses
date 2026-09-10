using HouseOfBosses.Bootstrap;
using HouseOfBosses.Gameplay;
using HouseOfBosses.Input;
using HouseOfBosses.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace HouseOfBosses.Editor
{
    public static class MobileSandboxSetup
    {
        [MenuItem("House of Bosses/Apply HOB-002 Mobile Layout")]
        public static void Apply()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(ProjectSetup.ScenePath);
            Transform hud = Object.FindFirstObjectByType<BattleHud>().transform;
            Transform safe = hud.Find("Safe Area");
            Layout(safe.Find("Title"), .04f, .93f, .71f, .99f, 22);
            safe.Find("Title").GetComponent<Text>().alignment = TextAnchor.MiddleLeft;
            Layout(safe.Find("Prototype"), .04f, .89f, .96f, .925f, 15);
            Layout(safe.Find("Health"), .04f, .835f, .96f, .89f, 20);
            Layout(safe.Find("Pause"), .74f, .93f, .96f, .99f);
            safe.Find("Pause/Label").GetComponent<Text>().fontSize = 15;
            Layout(safe.Find("Status"), .05f, .14f, .95f, .205f, 19);
            Layout(safe.Find("Controls"), .05f, .035f, .95f, .12f, 18);
            Layout(safe.Find("Restart"), .25f, .025f, .75f, .095f);
            hud.GetComponent<BattleHud>().ConfigureControls(safe.Find("Controls").GetComponent<Text>());

            RectTransform area = GetRect("Arena Viewport", safe);
            Layout(area, 0f, .22f, 1f, .82f);
            Object.FindFirstObjectByType<ArenaCamera>().Configure(area);
            RectTransform footer = GetRect("Touch Zone", safe);
            Layout(footer, .02f, .01f, .98f, .215f);
            footer.SetAsFirstSibling();
            Image panel = footer.GetComponent<Image>() ?? footer.gameObject.AddComponent<Image>();
            panel.color = new Color(.16f, .15f, .23f, 1f);
            panel.raycastTarget = false;
            RectTransform background = GetRect("Backdrop", hud);
            Layout(background, 0f, 0f, 1f, 1f);
            background.SetAsFirstSibling();
            var backdrop = background.GetComponent<ArenaBackdrop>() ?? background.gameObject.AddComponent<ArenaBackdrop>();
            backdrop.color = new Color(.1f, .09f, .17f, 1f);
            backdrop.raycastTarget = false;
            backdrop.Configure(area);
            RectTransform stickRect = GetRect("Floating Stick", safe);
            Layout(stickRect, .5f, .5f, .5f, .5f);
            stickRect.sizeDelta = new Vector2(260f, 260f);
            var stick = stickRect.GetComponent<JoystickGraphic>() ?? stickRect.gameObject.AddComponent<JoystickGraphic>();
            stick.raycastTarget = false;
            stick.Configure(safe.Find("Controls").GetComponent<Text>());
            stick.Hide();
            var input = Object.FindFirstObjectByType<PointerMovementInput>();
            input.transform.SetParent(safe, false);
            input.transform.SetAsFirstSibling();
            Layout(input.transform, 0f, 0f, 1f, .82f);
            input.Configure(stick);
            var bootstrap = Object.FindFirstObjectByType<BattleBootstrap>();
            if (bootstrap.GetComponent<MobileFrameRate>() == null) bootstrap.gameObject.AddComponent<MobileFrameRate>();
            PlayerSettings.bundleVersion = "0.1.1";
            PlayerSettings.Android.bundleVersionCode = 2;
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("HOB-002 mobile layout saved.");
        }

        private static RectTransform GetRect(string name, Transform parent)
        {
            Transform found = parent.Find(name);
            if (found != null) return (RectTransform)found;
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            return rect;
        }
        private static void Layout(Transform target, float x0, float y0, float x1, float y1, int fontSize = 0)
        {
            var rect = (RectTransform)target;
            rect.anchorMin = new Vector2(x0, y0);
            rect.anchorMax = new Vector2(x1, y1);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            if (fontSize > 0) target.GetComponent<Text>().fontSize = fontSize;
        }
    }
}
