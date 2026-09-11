using System.IO;
using HouseOfBosses.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace HouseOfBosses.Editor
{
    public static class CharacterVisualSetup
    {
        private const string Art = "Assets/HouseOfBosses/Art/Characters";
        private static Material green, rib, clay, rim, dark, cream, pink, yellow, teal, navy;

        [MenuItem("House of Bosses/Apply Cactus and Gardener Visuals")]
        public static void Apply()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(ProjectSetup.ScenePath);
            Directory.CreateDirectory(Art);
            AssetDatabase.Refresh();
            green = Material("Cactus Green", new Color(.27f, .66f, .29f));
            rib = Material("Cactus Ribs", new Color(.44f, .8f, .35f));
            clay = Material("Terracotta", new Color(.72f, .27f, .15f));
            rim = Material("Pot Rim", new Color(.97f, .49f, .24f));
            dark = Material("Face Ink", new Color(.035f, .07f, .09f));
            cream = Material("Warm White", new Color(1f, .95f, .77f));
            pink = Material("Flower Pink", new Color(.98f, .25f, .49f));
            yellow = Material("Raincoat Yellow", new Color(1f, .68f, .12f));
            teal = Material("Helmet Teal", new Color(.12f, .63f, .66f));
            navy = Material("Visor Navy", new Color(.045f, .15f, .23f));
            var boss = Object.FindAnyObjectByType<TrainingBoss>();
            var player = Object.FindAnyObjectByType<PlayerMotor>();
            var cactus = Attach(boss.transform, Cactus(), "Cactus Visual");
            var hero = Attach(player.transform, Hero(), "Gardener Visual");
            Object.FindAnyObjectByType<CombatFeedback>().ConfigureBossBody(cactus.Find("Body").GetComponent<Renderer>());
            player.GetComponent<PlayerHitFeedback>().ConfigureBody(hero.Find("Coat").GetComponent<Renderer>());
            player.GetComponent<PlayerAutoAttack>().ConfigureMuzzle(hero.Find("Muzzle"));
            var hud = Object.FindAnyObjectByType<HouseOfBosses.UI.BattleHud>();
            hud.transform.Find("Safe Area/Prototype").GetComponent<Text>().text = "Колючий сосед · берегись броска";
            PlayerSettings.bundleVersion = "0.1.4";
            PlayerSettings.Android.bundleVersionCode = 5;
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("Cactus and gardener prefabs saved; APK 0.1.4.");
        }

        private static GameObject Cactus()
        {
            var root = new GameObject("Cactus Visual");
            Part(root, "Pot", PrimitiveType.Cylinder, new Vector3(0, -.68f, 0), new Vector3(1.32f, .29f, 1.12f), clay);
            Part(root, "Pot Lip", PrimitiveType.Cylinder, new Vector3(0, -.4f, 0), new Vector3(1.47f, .105f, 1.25f), rim);
            Part(root, "Soil", PrimitiveType.Cylinder, new Vector3(0, -.29f, 0), new Vector3(1.23f, .03f, 1.05f), dark);
            Part(root, "Body", PrimitiveType.Capsule, new Vector3(0, .5f, 0), new Vector3(1.15f, .98f, .94f), green);
            for (int i = -2; i <= 2; i++)
                Part(root, "Rib " + i, PrimitiveType.Capsule, new Vector3(i * .18f, .56f, -.44f + Mathf.Abs(i) * .04f),
                    new Vector3(.075f, .65f - Mathf.Abs(i) * .05f, .065f), rib);
            for (int side = -1; side <= 1; side += 2)
            {
                float y = side == -1 ? .28f : .58f;
                Part(root, "Arm Bridge " + side, PrimitiveType.Capsule, new Vector3(side * .67f, y, .02f),
                    new Vector3(.37f, .32f, .37f), green, new Vector3(0, 0, 90));
                Part(root, "Raised Arm " + side, PrimitiveType.Capsule, new Vector3(side * .98f, y + .28f, .02f),
                    new Vector3(.43f, .4f, .43f), green);
                Part(root, "Eye " + side, PrimitiveType.Sphere, new Vector3(side * .245f, .77f, -.445f), new Vector3(.34f, .39f, .17f), cream);
                Part(root, "Pupil " + side, PrimitiveType.Sphere, new Vector3(side * .215f, .74f, -.535f), new Vector3(.145f, .21f, .065f), dark);
                Part(root, "Eye Glint " + side, PrimitiveType.Sphere, new Vector3(side * .215f - .035f, .79f, -.568f), Vector3.one * .055f, cream);
                Part(root, "Brow " + side, PrimitiveType.Capsule, new Vector3(side * .25f, 1.01f, -.46f),
                    new Vector3(.085f, .21f, .09f), dark, new Vector3(0, 0, side * -65));
                for (int n = 0; n < 3; n++)
                {
                    var thorn = new GameObject("Thorn " + side + " " + n, typeof(MeshFilter), typeof(MeshRenderer));
                    thorn.transform.SetParent(root.transform, false);
                    thorn.transform.localPosition = new Vector3(side * .52f, -.03f + n * .37f, -.15f);
                    thorn.transform.localRotation = Quaternion.FromToRotation(Vector3.up, new Vector3(side, .32f, -.25f));
                    thorn.transform.localScale = new Vector3(.11f, .24f, .11f);
                    thorn.GetComponent<MeshFilter>().sharedMesh = ThornMesh();
                    thorn.GetComponent<Renderer>().sharedMaterial = cream;
                }
            }
            Part(root, "Mouth", PrimitiveType.Sphere, new Vector3(0, .32f, -.476f), new Vector3(.25f, .12f, .055f), dark);
            Part(root, "Tooth", PrimitiveType.Cube, new Vector3(.035f, .35f, -.51f), new Vector3(.065f, .07f, .035f), cream);
            for (int i = 0; i < 5; i++)
            {
                float a = i * Mathf.PI * 2f / 5;
                Part(root, "Petal " + i, PrimitiveType.Sphere,
                    new Vector3(.35f + Mathf.Cos(a) * .16f, 1.43f + Mathf.Sin(a) * .13f, -.04f),
                    new Vector3(.25f, .22f, .13f), pink);
            }
            Part(root, "Flower Center", PrimitiveType.Sphere, new Vector3(.35f, 1.43f, -.12f), Vector3.one * .18f, yellow);
            return Save(root, "CactusVisual");
        }

        private static GameObject Hero()
        {
            var root = new GameObject("Gardener Visual");
            Part(root, "Coat", PrimitiveType.Capsule, new Vector3(0, -.03f, 0), new Vector3(.57f, .32f, .43f), yellow);
            Part(root, "Helmet", PrimitiveType.Sphere, new Vector3(0, .46f, 0), new Vector3(.77f, .73f, .66f), teal);
            Part(root, "Visor Rim", PrimitiveType.Sphere, new Vector3(0, .44f, -.25f), new Vector3(.64f, .46f, .2f), cream);
            Part(root, "Visor", PrimitiveType.Sphere, new Vector3(0, .45f, -.34f), new Vector3(.54f, .36f, .1f), navy);
            for (int side = -1; side <= 1; side += 2)
            {
                Part(root, "Boot " + side, PrimitiveType.Capsule, new Vector3(side * .18f, -.47f, -.035f), new Vector3(.22f, .16f, .3f), navy);
                Part(root, "Sleeve " + side, PrimitiveType.Capsule, new Vector3(side * .34f, -.05f, 0),
                    new Vector3(.2f, .22f, .2f), yellow, new Vector3(0, 0, side * 18));
                Part(root, "Glove " + side, PrimitiveType.Sphere, new Vector3(side * .37f, -.23f, .025f), Vector3.one * .23f, teal);
                Part(root, "Eye " + side, PrimitiveType.Capsule, new Vector3(side * .115f, .46f, -.391f), new Vector3(.055f, .06f, .03f), cream);
            }
            Part(root, "Helmet Stripe", PrimitiveType.Cube, new Vector3(0, .775f, -.02f), new Vector3(.14f, .04f, .25f), yellow);
            Part(root, "Backpack", PrimitiveType.Cube, new Vector3(0, .02f, .27f), new Vector3(.4f, .48f, .2f), teal);
            Part(root, "Blaster", PrimitiveType.Capsule, new Vector3(.4f, -.14f, .27f), new Vector3(.2f, .25f, .2f), rim, new Vector3(90, 0, 0));
            Part(root, "Barrel", PrimitiveType.Cylinder, new Vector3(.4f, -.14f, .53f), new Vector3(.16f, .09f, .16f), navy, new Vector3(90, 0, 0));
            var muzzle = new GameObject("Muzzle").transform;
            muzzle.SetParent(root.transform, false); muzzle.localPosition = new Vector3(.4f, -.14f, .63f);
            return Save(root, "GardenerVisual");
        }

        private static Transform Attach(Transform actor, GameObject prefab, string name)
        {
            var previous = actor.Find(name);
            if (previous != null) Object.DestroyImmediate(previous.gameObject);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, actor);
            instance.name = name;
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;
            Vector3 scale = actor.lossyScale;
            instance.transform.localScale = new Vector3(1f / scale.x, 1f / scale.y, 1f / scale.z);
            actor.GetComponent<Renderer>().enabled = false;
            return instance.transform;
        }

        private static GameObject Save(GameObject root, string name)
        {
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, Art + "/" + name + ".prefab");
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static void Part(GameObject root, string name, PrimitiveType type, Vector3 position,
            Vector3 scale, Material material, Vector3 angles = default)
        {
            var part = GameObject.CreatePrimitive(type);
            part.name = name;
            Object.DestroyImmediate(part.GetComponent<Collider>());
            part.transform.SetParent(root.transform, false);
            part.transform.localPosition = position; part.transform.localScale = scale;
            part.transform.localRotation = Quaternion.Euler(angles);
            part.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static Material Material(string name, Color color)
        {
            string path = Art + "/" + name + ".mat";
            var result = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (result == null)
            {
                result = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(result, path);
            }
            result.SetColor("_BaseColor", color); result.SetFloat("_Smoothness", .28f);
            EditorUtility.SetDirty(result);
            return result;
        }

        private static Mesh ThornMesh()
        {
            string path = Art + "/Thorn.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh != null) return mesh;
            mesh = new Mesh { name = "Thorn" };
            var vertices = new Vector3[18]; var triangles = new int[18];
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI / 3, b = (i + 1) * Mathf.PI / 3;
                vertices[i * 3] = new Vector3(Mathf.Cos(a) * .5f, 0, Mathf.Sin(a) * .5f);
                vertices[i * 3 + 1] = Vector3.up;
                vertices[i * 3 + 2] = new Vector3(Mathf.Cos(b) * .5f, 0, Mathf.Sin(b) * .5f);
                for (int j = 0; j < 3; j++) triangles[i * 3 + j] = i * 3 + j;
            }
            mesh.vertices = vertices; mesh.triangles = triangles; mesh.RecalculateNormals(); mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh, path); return mesh;
        }

        public static void ApplyAndBuild()
        {
            Apply();
            AndroidBuild.BuildDevelopment();
        }
    }
}
