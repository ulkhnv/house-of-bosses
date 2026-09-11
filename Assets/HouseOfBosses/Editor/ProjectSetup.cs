using System.IO;
using HouseOfBosses.Bootstrap;
using HouseOfBosses.Configuration;
using HouseOfBosses.Gameplay;
using HouseOfBosses.Input;
using HouseOfBosses.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace HouseOfBosses.Editor
{
    public static class ProjectSetup
    {
        public const string ScenePath = "Assets/HouseOfBosses/Scenes/BattleSandbox.unity";
        private const string Root = "Assets/HouseOfBosses";

        [MenuItem("House of Bosses/Create Initial Sandbox (if missing)")]
        public static void CreateInitialSandbox()
        {
            if (File.Exists(ScenePath))
            {
                Debug.Log("BattleSandbox already exists. Existing scene and configuration were preserved.");
                return;
            }
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Directory.CreateDirectory(Root + "/Scenes");
            Directory.CreateDirectory(Root + "/Data");
            Directory.CreateDirectory(Root + "/Art/Materials");
            AssetDatabase.Refresh();

            PlayerSettings.companyName = "HouseOfBosses";
            PlayerSettings.productName = "House of Bosses";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.defaultScreenWidth = 540;
            PlayerSettings.defaultScreenHeight = 960;
            PlayerSettings.defaultIsNativeResolution = false;
            PlayerSettings.runInBackground = false;
            PlayerSettings.colorSpace = ColorSpace.Linear;
            EditorSettings.serializationMode = SerializationMode.ForceText;
            // We use explicit actions and the package's UI actions, not the template's missing asset.
            EditorBuildSettings.RemoveConfigObject("com.unity.input.settings.actions");

            var mobilePipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
            if (mobilePipeline == null) throw new System.InvalidOperationException("Bundled mobile URP settings are missing.");
            GraphicsSettings.defaultRenderPipeline = mobilePipeline;
            int previousQuality = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = mobilePipeline;
            }
            QualitySettings.SetQualityLevel(previousQuality, false);
            QualitySettings.vSyncCount = 0;

            var settings = AssetDatabase.LoadAssetAtPath<SandboxConfig>(Root + "/Data/SandboxConfig.asset");
            if (settings == null)
            {
                settings = ScriptableObject.CreateInstance<SandboxConfig>();
                AssetDatabase.CreateAsset(settings, Root + "/Data/SandboxConfig.asset");
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Material floor = Material("Floor", new Color(0.28f, 0.23f, 0.38f));
            Material playerMaterial = Material("Player", new Color(0.20f, 0.78f, 0.75f));
            Material bossMaterial = Material("TrainingBoss", new Color(0.63f, 0.78f, 0.26f));
            Material warningMaterial = Material("Warning", new Color(1f, 0.34f, 0.13f), true);
            Material shotMaterial = Material("Shot", new Color(1f, 0.85f, 0.40f), true);

            Primitive("Arena", PrimitiveType.Cube, new Vector3(0f, -0.2f, 0f), new Vector3(9f, 0.4f, 14f), floor);
            var player = Primitive("Player", PrimitiveType.Capsule, settings.PlayerSpawn, new Vector3(0.6f, 0.6f, 0.6f), playerMaterial);
            var motor = player.AddComponent<PlayerMotor>();
            var weapon = player.AddComponent<PlayerAutoAttack>();
            var line = player.GetComponent<LineRenderer>();
            line.sharedMaterial = shotMaterial;
            line.positionCount = 2;
            line.startWidth = line.endWidth = 0.07f;
            line.useWorldSpace = true;
            line.enabled = false;

            var boss = Primitive("TrainingBoss", PrimitiveType.Sphere, new Vector3(0f, 1f, 4f), Vector3.one * 1.8f, bossMaterial);
            var bossController = boss.AddComponent<TrainingBoss>();
            var disc = Primitive("DangerArea", PrimitiveType.Cylinder, Vector3.zero, Vector3.one, warningMaterial);
            bossController.Configure(disc.transform);
            disc.SetActive(false);

            var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(ArenaCamera));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 15f, -10f);
            cameraObject.transform.LookAt(Vector3.zero);
            var camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 9f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 60f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.10f, 0.09f, 0.17f);

            var light = new GameObject("Key Light", typeof(Light)).GetComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.4f;
            light.transform.rotation = Quaternion.Euler(45f, -30f, 0f);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.55f, 0.65f);

            var events = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
            var canvasObject = new GameObject("HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(540f, 960f);
            scaler.matchWidthOrHeight = 0.5f;

            var inputArea = Rect("Movement Surface", canvasObject.transform, Vector2.zero, Vector2.one);
            var inputImage = inputArea.gameObject.AddComponent<Image>();
            inputImage.color = Color.clear;
            var movementInput = inputArea.gameObject.AddComponent<PointerMovementInput>();

            var safe = Rect("Safe Area", canvasObject.transform, Vector2.zero, Vector2.one);
            safe.gameObject.AddComponent<HouseOfBosses.UI.SafeArea>();
            Label("Title", safe, "HOUSE OF BOSSES", new Vector2(0.05f, 0.93f), new Vector2(0.95f, 0.98f), 28);
            Label("Prototype", safe, "Техническая арена · временная графика", new Vector2(0.05f, 0.89f), new Vector2(0.95f, 0.93f), 17);
            Text health = Label("Health", safe, "", new Vector2(0.03f, 0.84f), new Vector2(0.97f, 0.89f), 22);
            Text state = Label("Status", safe, "", new Vector2(0.04f, 0.14f), new Vector2(0.96f, 0.21f), 20);
            Label("Controls", safe, "Тяни пальцем или мышью · WASD / стрелки", new Vector2(0.03f, 0.10f), new Vector2(0.97f, 0.14f), 16);
            Button pause = Button("Pause", safe, "Пауза", new Vector2(0.06f, 0.025f), new Vector2(0.48f, 0.09f));
            Button restart = Button("Restart", safe, "Заново", new Vector2(0.52f, 0.025f), new Vector2(0.94f, 0.09f));
            var hud = canvasObject.AddComponent<BattleHud>();
            hud.Configure(health, state, pause.GetComponentInChildren<Text>(), pause, restart);
            var bootstrap = new GameObject("Battle Bootstrap").AddComponent<BattleBootstrap>();
            bootstrap.Configure(settings, motor, weapon, bossController, movementInput, hud);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            MobileSandboxSetup.Apply();
            BossAttackSetup.Apply();
            CombatFeedbackSetup.Apply();
            CharacterVisualSetup.Apply();
            ChargeSetup.Apply();
            Debug.Log("House of Bosses sandbox created: " + ScenePath);
        }

        private static Material Material(string name, Color color, bool unlit = false)
        {
            string path = Root + "/Art/Materials/" + name + ".mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;
            Shader shader = Shader.Find(unlit ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit");
            if (shader == null) throw new System.InvalidOperationException("URP shader is not available.");
            var material = new Material(shader) { name = name };
            material.SetColor("_BaseColor", color);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static GameObject Primitive(string name, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
        {
            var obj = GameObject.CreatePrimitive(type);
            obj.name = name;
            obj.transform.position = position;
            obj.transform.localScale = scale;
            obj.GetComponent<Renderer>().sharedMaterial = material;
            // Sandbox movement and circle damage are explicit; no competing physics simulation.
            Object.DestroyImmediate(obj.GetComponent<Collider>());
            return obj;
        }

        private static RectTransform Rect(string name, Transform parent, Vector2 min, Vector2 max)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }

        private static Text Label(string name, Transform parent, string value, Vector2 min, Vector2 max, int size)
        {
            var label = Rect(name, parent, min, max).gameObject.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.text = value;
            label.fontSize = size;
            label.color = new Color(0.97f, 0.96f, 0.91f);
            label.alignment = TextAnchor.MiddleCenter;
            label.raycastTarget = false;
            return label;
        }

        private static Button Button(string name, Transform parent, string value, Vector2 min, Vector2 max)
        {
            var rect = Rect(name, parent, min, max);
            var background = rect.gameObject.AddComponent<Image>();
            background.color = new Color(0.65f, 0.23f, 0.16f);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            Label("Label", rect, value, Vector2.zero, Vector2.one, 23);
            return button;
        }
    }
}
