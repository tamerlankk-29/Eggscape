using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Только редактор. Eggscape -> Juice -> Build Juice Assets собирает:
// 1) два материала для частиц (Additive - светящиеся искры, Alpha - пыль и конфетти),
// 2) шесть префабов частиц с настройками из лекции (Looping off, Burst, fade, Stop Action Destroy),
// 3) Volume Profile с Bloom, Color Adjustments, Vignette (если его ещё нет - твои правки не трогает),
// 4) префаб Assets/Resources/Juice.prefab со всеми ссылками.
// Материал вспышки HitFlash ты делаешь сам из Shader Graph; если он уже есть - подставится сам.
public static class JuiceTools
{
    const string Folder = "Assets/FX";
    const string ProfilePath = Folder + "/JuiceProfile.asset";
    const string JuicePrefabPath = "Assets/Resources/Juice.prefab";

    class Fx
    {
        public string name;
        public bool additive;
        public float duration = 0.5f;
        public Vector2 life, speed, size;
        public int min, max;
        public Color a, b;
        public float gravity;
        public ParticleSystemShapeType shape = ParticleSystemShapeType.Sphere;
        public float radius = 0.2f;
        public float angle = 25f;
        public Vector3 shapeRotation;
        public bool grow;       // пыль растёт, искры сжимаются
        public bool confetti;   // случайный цвет из радуги
    }

    [MenuItem("Eggscape/Juice/Build Juice Assets")]
    static void Build()
    {
        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets", "FX");
        if (!AssetDatabase.IsValidFolder("Assets/Resources")) AssetDatabase.CreateFolder("Assets", "Resources");

        Material additive = MakeMaterial(Folder + "/FX_Additive.mat", true);
        Material alpha = MakeMaterial(Folder + "/FX_Alpha.mat", false);

        Fx[] list =
        {
            new Fx { name = "FX_Hit", additive = true, duration = 0.3f, life = new Vector2(0.15f, 0.35f), speed = new Vector2(4f, 8f),
                     size = new Vector2(0.05f, 0.12f), min = 12, max = 18, a = new Color(2f, 1.8f, 0.9f), b = new Color(2f, 1.1f, 0.3f), gravity = 0.5f, radius = 0.1f },
            new Fx { name = "FX_EnemyDeath", additive = true, life = new Vector2(0.3f, 0.5f), speed = new Vector2(3f, 7f),
                     size = new Vector2(0.1f, 0.25f), min = 25, max = 30, a = new Color(2f, 1.2f, 0.3f), b = new Color(1.8f, 0.4f, 0.2f), gravity = 1f, radius = 0.3f },
            new Fx { name = "FX_Hurt", additive = false, life = new Vector2(0.3f, 0.5f), speed = new Vector2(3f, 6f),
                     size = new Vector2(0.08f, 0.18f), min = 12, max = 16, a = new Color(1f, 0.97f, 0.88f), b = new Color(1f, 0.8f, 0.15f), gravity = 2f, radius = 0.3f },
            new Fx { name = "FX_Pickup", additive = true, duration = 0.4f, life = new Vector2(0.2f, 0.45f), speed = new Vector2(1.5f, 3.5f),
                     size = new Vector2(0.06f, 0.14f), min = 12, max = 16, a = new Color(2f, 1.7f, 0.4f), b = new Color(1.6f, 1.2f, 0.2f), gravity = -0.3f, radius = 0.2f },
            new Fx { name = "FX_Dust", additive = false, life = new Vector2(0.3f, 0.5f), speed = new Vector2(1f, 2.5f),
                     size = new Vector2(0.15f, 0.35f), min = 8, max = 12, a = new Color(0.85f, 0.8f, 0.7f, 0.6f), b = new Color(0.7f, 0.65f, 0.55f, 0.5f), gravity = 0f,
                     shape = ParticleSystemShapeType.Circle, radius = 0.3f, shapeRotation = new Vector3(90f, 0f, 0f), grow = true },
            new Fx { name = "FX_Win", additive = false, duration = 1f, life = new Vector2(0.8f, 1.2f), speed = new Vector2(5f, 9f),
                     size = new Vector2(0.1f, 0.2f), min = 30, max = 40, gravity = 1.2f,
                     shape = ParticleSystemShapeType.Cone, angle = 35f, radius = 0.3f, shapeRotation = new Vector3(-90f, 0f, 0f), confetti = true },
        };

        foreach (Fx fx in list) MakeParticles(fx, fx.additive ? additive : alpha);

        VolumeProfile profile = MakeProfile();
        MakeJuicePrefab(profile);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Juice assets ready: Assets/FX (6 particle prefabs, 2 materials, JuiceProfile) and " + JuicePrefabPath);
    }

    // URP Particles Unlit, Transparent. Additive: цвет прибавляется к кадру -> искры светятся
    static Material MakeMaterial(string path, bool add)
    {
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m != null) return m;
        m = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
        m.SetFloat("_Surface", 1f);                       // Transparent
        m.SetFloat("_Blend", add ? 2f : 0f);              // 2 = Additive, 0 = Alpha
        m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", (float)(add ? BlendMode.One : BlendMode.OneMinusSrcAlpha));
        m.SetFloat("_ZWrite", 0f);
        m.SetOverrideTag("RenderType", "Transparent");
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = (int)RenderQueue.Transparent;
        Texture2D dot = AssetDatabase.GetBuiltinExtraResource<Texture2D>("Default-Particle.psd");   // мягкий круг
        if (dot != null) m.SetTexture("_BaseMap", dot);
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    static void MakeParticles(Fx fx, Material mat)
    {
        GameObject go = new GameObject(fx.name);
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule main = ps.main;
        main.duration = fx.duration;
        main.loop = false;
        main.playOnAwake = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(fx.life.x, fx.life.y);
        main.startSpeed = new ParticleSystem.MinMaxCurve(fx.speed.x, fx.speed.y);
        main.startSize = new ParticleSystem.MinMaxCurve(fx.size.x, fx.size.y);
        main.gravityModifier = fx.gravity;
        main.maxParticles = 50;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.stopAction = ParticleSystemStopAction.Destroy;
        if (fx.confetti)
        {
            Gradient rainbow = new Gradient();
            rainbow.mode = GradientMode.Fixed;
            rainbow.SetKeys(
                new[] { new GradientColorKey(new Color(1f, 0.3f, 0.3f), 0.25f), new GradientColorKey(new Color(1f, 0.85f, 0.2f), 0.5f),
                        new GradientColorKey(new Color(0.3f, 0.9f, 0.4f), 0.75f), new GradientColorKey(new Color(0.3f, 0.6f, 1f), 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            ParticleSystem.MinMaxGradient random = new ParticleSystem.MinMaxGradient(rainbow);
            random.mode = ParticleSystemGradientMode.RandomColor;
            main.startColor = random;
        }
        else main.startColor = new ParticleSystem.MinMaxGradient(fx.a, fx.b);

        ParticleSystem.EmissionModule emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)fx.min, (short)fx.max) });   // всё в момент удара

        ParticleSystem.ShapeModule shape = ps.shape;
        shape.shapeType = fx.shape;
        shape.radius = fx.radius;
        shape.angle = fx.angle;
        shape.rotation = fx.shapeRotation;

        Gradient fade = new Gradient();
        fade.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                     new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });   // alpha 255 -> 0
        ParticleSystem.ColorOverLifetimeModule col = ps.colorOverLifetime;
        col.enabled = true;
        col.color = new ParticleSystem.MinMaxGradient(fade);

        ParticleSystem.SizeOverLifetimeModule size = ps.sizeOverLifetime;
        size.enabled = true;
        AnimationCurve curve = fx.grow ? AnimationCurve.Linear(0f, 0.6f, 1f, 1f) : AnimationCurve.Linear(0f, 1f, 1f, 0f);
        size.size = new ParticleSystem.MinMaxCurve(1f, curve);

        ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Billboard;
        r.sharedMaterial = mat;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;

        PrefabUtility.SaveAsPrefabAsset(go, Folder + "/" + fx.name + ".prefab");
        Object.DestroyImmediate(go);
    }

    // Лёгкий для телефона набор из лекции. Если профиль уже есть - не трогаем (там твои настройки)
    static VolumeProfile MakeProfile()
    {
        VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
        if (profile != null) return profile;
        profile = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(profile, ProfilePath);

        Bloom bloom = profile.Add<Bloom>(false);
        bloom.threshold.Override(1f);                 // светятся только искры и вспышка, не уровень
        bloom.intensity.Override(0.5f);
        bloom.highQualityFiltering.Override(false);   // дорого для телефона
        AddToAsset(bloom, profile);

        ColorAdjustments color = profile.Add<ColorAdjustments>(false);
        color.contrast.Override(12f);
        color.saturation.Override(8f);
        color.colorFilter.Override(new Color(1f, 0.97f, 0.92f));   // чуть тёплый, ферма
        AddToAsset(color, profile);

        Vignette vignette = profile.Add<Vignette>(false);
        vignette.intensity.Override(0.25f);
        vignette.smoothness.Override(0.4f);
        AddToAsset(vignette, profile);

        EditorUtility.SetDirty(profile);
        return profile;
    }

    static void AddToAsset(VolumeComponent component, VolumeProfile profile)
    {
        component.name = component.GetType().Name;
        component.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
        AssetDatabase.AddObjectToAsset(component, profile);
    }

    static void MakeJuicePrefab(VolumeProfile profile)
    {
        // материал вспышки: из старого префаба или любой материал с именем HitFlash
        Material flash = null;
        GameObject old = AssetDatabase.LoadAssetAtPath<GameObject>(JuicePrefabPath);
        if (old != null && old.GetComponent<Juice>() != null) flash = old.GetComponent<Juice>().FlashMaterial;
        if (flash == null)
            foreach (string guid in AssetDatabase.FindAssets("HitFlash t:Material"))
            {
                flash = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
                if (flash != null) break;
            }

        GameObject root = new GameObject("Juice");
        Juice juice = root.AddComponent<Juice>();
        root.AddComponent<CameraShake>();
        root.AddComponent<HitStop>();
        root.AddComponent<FpsCounter>();

        GameObject volumeGo = new GameObject("PostVolume");
        volumeGo.transform.SetParent(root.transform, false);
        Volume volume = volumeGo.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 10f;
        volume.sharedProfile = profile;

        SerializedObject so = new SerializedObject(juice);
        Set(so, "hitFx", Folder + "/FX_Hit.prefab");
        Set(so, "enemyDeathFx", Folder + "/FX_EnemyDeath.prefab");
        Set(so, "hurtFx", Folder + "/FX_Hurt.prefab");
        Set(so, "pickupFx", Folder + "/FX_Pickup.prefab");
        Set(so, "dustFx", Folder + "/FX_Dust.prefab");
        Set(so, "winFx", Folder + "/FX_Win.prefab");
        so.FindProperty("flashMaterial").objectReferenceValue = flash;
        so.FindProperty("postVolume").objectReferenceValue = volume;
        so.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(root, JuicePrefabPath);
        Object.DestroyImmediate(root);
        if (flash == null) Debug.LogWarning("Juice: no HitFlash material yet. Make it from the Shader Graph and run Build Juice Assets again");
    }

    static void Set(SerializedObject so, string field, string prefabPath)
    {
        so.FindProperty(field).objectReferenceValue = AssetDatabase.LoadAssetAtPath<ParticleSystem>(prefabPath);
    }
}
