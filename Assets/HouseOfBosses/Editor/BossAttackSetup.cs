using HouseOfBosses.Bootstrap;
using HouseOfBosses.Configuration;
using HouseOfBosses.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace HouseOfBosses.Editor
{
    public static class BossAttackSetup
    {
        [MenuItem("House of Bosses/Apply HOB-003 Boss Throw")]
        public static void Apply()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(ProjectSetup.ScenePath);
            var boss = Object.FindFirstObjectByType<TrainingBoss>();
            var player = Object.FindFirstObjectByType<PlayerMotor>();
            var feedback = player.GetComponent<PlayerHitFeedback>() ?? player.gameObject.AddComponent<PlayerHitFeedback>();
            var config = AssetDatabase.LoadAssetAtPath<SandboxConfig>("Assets/HouseOfBosses/Data/SandboxConfig.asset");
            var serialized = new SerializedObject(config);
            serialized.FindProperty("warningDuration").floatValue = .65f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            Material warning = AssetDatabase.LoadAssetAtPath<Material>("Assets/HouseOfBosses/Art/Materials/Warning.mat");
            Material shot = AssetDatabase.LoadAssetAtPath<Material>("Assets/HouseOfBosses/Art/Materials/Shot.mat");
            var ring = Ring("Throw Boundary", null, config.DangerRadius, warning);
            var payload = new SerializedObject(boss).FindProperty("projectile").objectReferenceValue as Transform;
            if (payload == null) payload = boss.transform.Find("Throw Payload");
            if (payload == null)
            {
                var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
                obj.name = "Throw Payload";
                obj.transform.SetParent(boss.transform, false);
                Object.DestroyImmediate(obj.GetComponent<Collider>());
                payload = obj.transform;
            }
            payload.localScale = Vector3.one * .25f;
            payload.GetComponent<Renderer>().sharedMaterial = shot;
            payload.gameObject.SetActive(false);
            boss.ConfigureThrow(ring, payload, feedback);
            var marker = Ring("Ground Center", player.transform, .38f, shot);
            marker.transform.localPosition = new Vector3(0f, -.99f, 0f);
            marker.enabled = true;
            Object.FindFirstObjectByType<BattleBootstrap>().ConfigureHitFeedback(feedback);
            var hud = Object.FindFirstObjectByType<HouseOfBosses.UI.BattleHud>();
            hud.ConfigureBoss(boss);
            hud.transform.Find("Safe Area/Prototype").GetComponent<Text>().text = "Бросок · выйди центром героя за контур";
            PlayerSettings.bundleVersion = "0.1.2";
            PlayerSettings.Android.bundleVersionCode = 3;
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("HOB-003 throw scene saved.");
        }
        private static LineRenderer Ring(string name, Transform parent, float radius, Material material)
        {
            var child = parent != null ? parent.Find(name) : GameObject.Find(name)?.transform;
            if (child == null)
            {
                child = new GameObject(name, typeof(LineRenderer)).transform;
                child.SetParent(parent, false);
            }
            // Cancel parent scale so the telegraph radius is expressed in world units.
            child.localScale = parent == null ? Vector3.one
                : new Vector3(1f / parent.lossyScale.x, 1f / parent.lossyScale.y, 1f / parent.lossyScale.z);
            var line = child.GetComponent<LineRenderer>();
            line.sharedMaterial = material;
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = 96;
            line.startWidth = line.endWidth = .045f;
            for (int i = 0; i < line.positionCount; i++)
            {
                float angle = i * Mathf.PI * 2f / line.positionCount;
                line.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius));
            }
            line.enabled = false;
            return line;
        }
    }
}
