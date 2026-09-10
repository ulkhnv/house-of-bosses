using HouseOfBosses.Bootstrap;
using HouseOfBosses.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HouseOfBosses.Editor
{
    public static class CombatFeedbackSetup
    {
        [MenuItem("House of Bosses/Apply Combat Feedback")]
        public static void Apply()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(ProjectSetup.ScenePath);
            var boss = Object.FindFirstObjectByType<TrainingBoss>();
            var bootstrap = Object.FindFirstObjectByType<BattleBootstrap>();
            var root = GameObject.Find("Combat Feedback") ?? new GameObject("Combat Feedback");
            var feedback = root.GetComponent<CombatFeedback>() ?? root.AddComponent<CombatFeedback>();
            var hit = Sound(root.transform, "Boss Hit", "BossHit", .38f);
            var launch = Sound(root.transform, "Boss Throw", "BossThrow", .5f);
            var impact = Sound(root.transform, "Ground Impact", "GroundImpact", .6f);
            var child = root.transform.Find("Impact Particles");
            var particles = child != null ? child.GetComponent<ParticleSystem>()
                : new GameObject("Impact Particles", typeof(ParticleSystem)).GetComponent<ParticleSystem>();
            particles.transform.SetParent(root.transform, false);
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            particles.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            var main = particles.main;
            main.playOnAwake = false; main.loop = false; main.duration = .4f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(.18f, .32f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.5f, 3f);
            main.startSize = new ParticleSystem.MinMaxCurve(.07f, .14f);
            main.gravityModifier = 1.4f; main.maxParticles = 18;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = particles.emission; emission.enabled = false;
            var shape = particles.shape;
            shape.enabled = true; shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 65f; shape.radius = .16f;
            var size = particles.sizeOverLifetime;
            size.enabled = true; size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));
            var renderer = particles.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/HouseOfBosses/Art/Materials/Shot.mat");
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            // Keep projectile presentation independent of the boss's recoil and wind-up scale.
            var payload = boss.transform.Find("Throw Payload");
            if (payload != null) { payload.SetParent(null, true); payload.localScale = Vector3.one * .25f; }
            feedback.Configure(boss, boss.GetComponent<Renderer>(), hit, launch, impact, particles);
            bootstrap.ConfigureCombatFeedback(feedback);
            PlayerSettings.bundleVersion = "0.1.3";
            PlayerSettings.Android.bundleVersionCode = 4;
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("Combat feedback saved: audio, boss recoil, landing particles; APK 0.1.3.");
        }

        private static AudioSource Sound(Transform parent, string name, string clipName, float volume)
        {
            var child = parent.Find(name);
            var source = child != null ? child.GetComponent<AudioSource>()
                : new GameObject(name, typeof(AudioSource)).GetComponent<AudioSource>();
            source.transform.SetParent(parent, false);
            source.playOnAwake = false; source.loop = false; source.spatialBlend = 0f; source.volume = volume;
            source.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/HouseOfBosses/Art/Audio/" + clipName + ".wav");
            if (source.clip == null) throw new System.InvalidOperationException("Missing feedback clip: " + clipName);
            return source;
        }

        public static void ApplyAndBuild()
        {
            Apply();
            AndroidBuild.BuildDevelopment();
        }
    }
}
