using HouseOfBosses.Bootstrap;
using HouseOfBosses.Configuration;
using HouseOfBosses.Gameplay;
using HouseOfBosses.Input;
using HouseOfBosses.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace HouseOfBosses.Editor
{
    public static class ChargeSetup
    {
        [MenuItem("House of Bosses/Apply HOB-004 Charge Shot")]
        public static void Apply()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(ProjectSetup.ScenePath);
            var config = AssetDatabase.LoadAssetAtPath<SandboxConfig>("Assets/HouseOfBosses/Data/SandboxConfig.asset");
            var serialized = new SerializedObject(config);
            serialized.FindProperty("chargeEnabled").boolValue = true;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            var weapon = Object.FindAnyObjectByType<PlayerAutoAttack>();
            weapon.ConfigureInput(Object.FindAnyObjectByType<PointerMovementInput>());
            var battle = Object.FindAnyObjectByType<BattleBootstrap>();
            var hud = Object.FindAnyObjectByType<BattleHud>();
            var safe = hud.transform.Find("Safe Area");
            var root = Rect("Charge UI", safe, Vector2.zero, Vector2.one);
            var toggleRect = Rect("Toggle", root, new Vector2(.23f, .105f), new Vector2(.77f, .14f));
            var background = Component<Image>(toggleRect); background.color = new Color(.12f, .36f, .4f);
            var toggle = Component<Button>(toggleRect); toggle.targetGraphic = background;
            var toggleLabel = Label("Label", toggleRect, Vector2.zero, Vector2.one, 15);
            var label = Label("Hint", root, new Vector2(.1f, .103f), new Vector2(.9f, .135f), 14);
            var bar = Rect("Bar", root, new Vector2(.23f, .095f), new Vector2(.77f, .101f));
            var barImage = Component<Image>(bar); barImage.color = new Color(.2f, .24f, .32f); barImage.raycastTarget = false;
            var fill = Rect("Fill", bar, Vector2.zero, new Vector2(0f, 1f));
            var fillImage = Component<Image>(fill); fillImage.color = new Color(.2f, .95f, 1f); fillImage.raycastTarget = false;
            // Keep movement instructions below the charge status.
            var controls = (RectTransform)safe.Find("Controls");
            controls.anchorMin = new Vector2(.05f, .025f); controls.anchorMax = new Vector2(.95f, .09f);
            var ringObject = GameObject.Find("Charge Ring") ?? new GameObject("Charge Ring", typeof(LineRenderer));
            var ring = ringObject.GetComponent<LineRenderer>();
            const string materialPath = "Assets/HouseOfBosses/Art/Materials/Charge.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                material.SetColor("_BaseColor", new Color(.15f, .9f, 1f));
                AssetDatabase.CreateAsset(material, materialPath);
            }
            ring.sharedMaterial = material; ring.useWorldSpace = false; ring.loop = false;
            ring.startWidth = ring.endWidth = .055f; ring.enabled = false;
            Component<ChargeHud>(root).Configure(battle, weapon, toggle, toggleLabel, label, fill, bar.gameObject, ring);
            PlayerSettings.bundleVersion = "0.1.5"; PlayerSettings.Android.bundleVersionCode = 6;
            EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
        }
        private static T Component<T>(Transform target) where T : UnityEngine.Component
            => target.GetComponent<T>() ?? target.gameObject.AddComponent<T>();
        private static RectTransform Rect(string name, Transform parent, Vector2 min, Vector2 max)
        {
            var existing = parent.Find(name);
            var rect = existing != null ? (RectTransform)existing : new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false); rect.anchorMin = min; rect.anchorMax = max;
            rect.offsetMin = rect.offsetMax = Vector2.zero; return rect;
        }
        private static Text Label(string name, Transform parent, Vector2 min, Vector2 max, int size)
        {
            var text = Component<Text>(Rect(name, parent, min, max));
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter; text.color = Color.white; text.raycastTarget = false; return text;
        }
        public static void ApplyAndBuild() { Apply(); AndroidBuild.BuildDevelopment(); }
    }
}
