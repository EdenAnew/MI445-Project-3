
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;


[DisallowMultipleComponent]
public class ExplosionFX : MonoBehaviour
{
    [Header("General")]
    [Min(0.01f)] public float scale = 1f;
    [Tooltip("Multiplies particle counts. Lower this on mobile/Quest.")]
    [Range(0.1f, 3f)] public float density = 1f;
    [Tooltip("True = explosion on the ground (debris/sparks go up, ring lies flat). False = mid-air sphere.")]
    public bool groundBurst = true;
    public bool buildOnAwake = true;
    public bool playOnStart = true;
    public bool destroyWhenFinished = false;

    [Header("Preview")]
    [Tooltip("Replays the explosion every interval. Handy while tuning.")]
    public bool loopForPreview = false;
    [Min(0.5f)] public float previewInterval = 3f;

    [Header("Layers")]
    public bool flash = true;
    public bool fireball = true;
    public bool smoke = true;
    public bool sparks = true;
    public bool embers = true;
    public bool debris = true;
    public bool shockwave = true;

    [Header("Physics")]
    [Tooltip("Sparks and debris bounce off world colliders.")]
    public bool worldCollision = true;

    [Header("Light")]
    public bool useLight = true;
    public Color lightColor = new Color(1f, 0.62f, 0.3f);
    [Min(0f)] public float lightIntensity = 8f;
    [Min(0f)] public float lightRange = 14f;
    [Min(0.01f)] public float lightDuration = 0.6f;

    const string RootName = "_ExplosionLayers";
    const string LightName = "Flash Light";

    Transform layerRoot;
    ParticleSystem[] systems = new ParticleSystem[0];
    Light flashLight;
    Coroutine lightRoutine;

    // Shared generated resources (reused across every explosion instance).
    static Texture2D s_softTex, s_ringTex, s_smokeTex;
    static Material s_additiveSoft, s_additiveRing, s_smokeMat, s_debrisMat;
    static Mesh s_cubeMesh;
    
    public static ExplosionFX Spawn(Vector3 position, float scale = 1f, bool groundBurst = true)
    {
        var go = new GameObject("Explosion");
        go.SetActive(false); // defer Awake until fields are set
        go.transform.position = position;
        var fx = go.AddComponent<ExplosionFX>();
        fx.scale = scale;
        fx.groundBurst = groundBurst;
        fx.playOnStart = true;
        fx.destroyWhenFinished = true;
        go.SetActive(true);
        return fx;
    }

    /// <summary>Restarts every layer from the beginning.</summary>
    public void Play()
    {
        if (layerRoot == null && !CacheRefs()) Build();

        foreach (var s in systems)
        {
            if (!s) continue;
            s.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            s.Play(true);
        }

        if (useLight && flashLight != null && Application.isPlaying)
        {
            flashLight.color = lightColor;
            flashLight.range = lightRange * scale;
            if (lightRoutine != null) StopCoroutine(lightRoutine);
            lightRoutine = StartCoroutine(LightFlash());
        }
    }

    public bool IsPlaying => AnyAlive() || lightRoutine != null;

    [ContextMenu("Build Layers")]
    public void Build()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying && PrefabUtility.IsPartOfPrefabInstance(gameObject))
        {
            Debug.LogWarning("ExplosionFX: unpack the prefab instance (or open the prefab) before rebuilding in edit mode.", this);
            return;
        }
#endif
        var old = transform.Find(RootName);
        if (old != null)
        {
            if (Application.isPlaying)
            {
                old.name = RootName + "_old";
                old.SetParent(null, false);
                Destroy(old.gameObject);
            }
            else
            {
                DestroyImmediate(old.gameObject);
            }
        }

        layerRoot = new GameObject(RootName).transform;
        layerRoot.SetParent(transform, false);

        if (smoke) BuildSmoke();
        if (debris) BuildDebris();
        if (shockwave) BuildShockwave();
        if (fireball) BuildFireball();
        if (flash) BuildFlash();
        if (embers) BuildEmbers();
        if (sparks) BuildSparks();
        if (useLight) BuildLight();

        CacheRefs();
        if (Application.isPlaying && playOnStart) Play();
    }

    // ------------------------------------------------------------------ Lifecycle

    void Awake()
    {
        if (!CacheRefs() && buildOnAwake) Build();
    }

    IEnumerator Start()
    {
        if (loopForPreview)
        {
            while (true)
            {
                Play();
                yield return new WaitForSeconds(previewInterval);
            }
        }

        if (!playOnStart) yield break;
        Play();

        if (!destroyWhenFinished) yield break;
        yield return null;
        while (IsPlaying) yield return null;
        Destroy(gameObject);
    }

    // ------------------------------------------------------------------ Layers

    void BuildFlash()
    {
        var ps = CreateLayer("Flash", AdditiveSoftMat, 3, out _);
        ps.transform.localPosition = new Vector3(0f, groundBurst ? 0.5f * scale : 0f, 0f);

        var main = ps.main;
        main.duration = 0.5f;
        main.startLifetime = 0.15f;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(4f * scale, 6f * scale);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startColor = new Color(1f, 0.93f, 0.78f, 1f);
        SetBurst(ps, 0f, 2, 2);

        var col = ps.colorOverLifetime;
        col.enabled = true;
        col.color = Grad(
            new[] { (Color.white, 0f), (new Color(1f, 0.7f, 0.3f), 1f) },
            new[] { (1f, 0f), (0f, 1f) });

        var sol = ps.sizeOverLifetime;
        sol.enabled = true;
        sol.size = Curve((0f, 0.6f), (0.25f, 1f), (1f, 0.2f));
    }

    void BuildFireball()
    {
        var ps = CreateLayer("Fireball", AdditiveSoftMat, 2, out _);

        var main = ps.main;
        main.duration = 1f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 1.0f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.5f * scale, 5f * scale);
        main.startSize = new ParticleSystem.MinMaxCurve(1.2f * scale, 2.6f * scale);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startColor = Color.white;
        main.gravityModifier = -0.05f * scale;
        SetBurst(ps, 0f, N(28));

        ConfigureBurstShape(ps.shape, 0.35f * scale);

        var rot = ps.rotationOverLifetime;
        rot.enabled = true;
        rot.z = new ParticleSystem.MinMaxCurve(-60f * Mathf.Deg2Rad, 60f * Mathf.Deg2Rad);

        var limit = ps.limitVelocityOverLifetime;
        limit.enabled = true;
        limit.limit = 0.6f * scale;
        limit.dampen = 0.15f;

        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = 0.6f * scale;
        noise.frequency = 0.8f / scale;
        noise.scrollSpeed = 0.6f;
        noise.octaveCount = 2;
        noise.quality = ParticleSystemNoiseQuality.Medium;

        var col = ps.colorOverLifetime;
        col.enabled = true;
        col.color = Grad(
            new[]
            {
                (Color.white, 0f),
                (new Color(1f, 0.85f, 0.45f), 0.12f),
                (new Color(1f, 0.45f, 0.1f), 0.4f),
                (new Color(0.55f, 0.12f, 0.03f), 0.75f),
                (new Color(0.15f, 0.04f, 0.02f), 1f)
            },
            new[] { (1f, 0f), (0.9f, 0.5f), (0f, 1f) });

        var sol = ps.sizeOverLifetime;
        sol.enabled = true;
        sol.size = Curve((0f, 0.35f), (0.35f, 1f), (1f, 1.25f));
    }

    void BuildSmoke()
    {
        var ps = CreateLayer("Smoke", SmokeMat, 0, out _);

        var main = ps.main;
        main.duration = 1f;
        main.startDelay = 0.06f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(2.2f, 3.8f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1f * scale, 3.5f * scale);
        main.startSize = new ParticleSystem.MinMaxCurve(1.8f * scale, 3.4f * scale);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(0.16f, 0.15f, 0.14f, 1f),
            new Color(0.32f, 0.30f, 0.28f, 1f));
        main.gravityModifier = -0.04f * scale; // slowly rises
        SetBurst(ps, 0f, N(18));

        ConfigureBurstShape(ps.shape, 0.5f * scale);

        var rot = ps.rotationOverLifetime;
        rot.enabled = true;
        rot.z = new ParticleSystem.MinMaxCurve(-20f * Mathf.Deg2Rad, 20f * Mathf.Deg2Rad);

        var limit = ps.limitVelocityOverLifetime;
        limit.enabled = true;
        limit.limit = 0.35f * scale;
        limit.dampen = 0.08f;

        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = 0.35f * scale;
        noise.frequency = 0.35f / scale;
        noise.scrollSpeed = 0.2f;
        noise.quality = ParticleSystemNoiseQuality.Medium;

        // Orange tint at birth = smoke lit from below by the fireball.
        var col = ps.colorOverLifetime;
        col.enabled = true;
        col.color = Grad(
            new[] { (new Color(1f, 0.55f, 0.3f), 0f), (Color.white, 0.25f), (Color.white, 1f) },
            new[] { (0f, 0f), (0.85f, 0.08f), (0.55f, 0.55f), (0f, 1f) });

        var sol = ps.sizeOverLifetime;
        sol.enabled = true;
        sol.size = Curve((0f, 0.45f), (0.3f, 0.9f), (1f, 1.7f));
    }

    void BuildSparks()
    {
        var ps = CreateLayer("Sparks", AdditiveSoftMat, 5, out var r);
        r.renderMode = ParticleSystemRenderMode.Stretch;
        r.velocityScale = 0.04f;
        r.lengthScale = 2f;

        var main = ps.main;
        main.duration = 1f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.4f, 1.1f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(8f * scale, 22f * scale);
        main.startSize = new ParticleSystem.MinMaxCurve(0.04f * scale, 0.09f * scale);
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(1f, 0.9f, 0.6f, 1f),
            new Color(1f, 0.55f, 0.15f, 1f));
        main.gravityModifier = 0.9f * scale;
        SetBurst(ps, 0f, N(60));

        ConfigureBurstShape(ps.shape, 0.2f * scale);

        var limit = ps.limitVelocityOverLifetime;
        limit.enabled = true;
        limit.limit = 3f * scale;
        limit.dampen = 0.05f;

        var col = ps.colorOverLifetime;
        col.enabled = true;
        col.color = Grad(
            new[] { (Color.white, 0f), (new Color(1f, 0.6f, 0.2f), 0.5f), (new Color(0.8f, 0.2f, 0.05f), 1f) },
            new[] { (1f, 0f), (1f, 0.7f), (0f, 1f) });

        var sol = ps.sizeOverLifetime;
        sol.enabled = true;
        sol.size = Curve((0f, 1f), (1f, 0.3f));

        if (worldCollision) ConfigureCollision(ps, 0.35f, 0.3f, 0.25f, 1f);
    }

    void BuildEmbers()
    {
        var ps = CreateLayer("Embers", AdditiveSoftMat, 4, out _);

        var main = ps.main;
        main.duration = 1f;
        main.startDelay = 0.05f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(1.5f, 3f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(2f * scale, 7f * scale);
        main.startSize = new ParticleSystem.MinMaxCurve(0.05f * scale, 0.12f * scale);
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(1f, 0.6f, 0.2f, 1f),
            new Color(1f, 0.35f, 0.08f, 1f));
        main.gravityModifier = -0.03f * scale;
        SetBurst(ps, 0f, N(30));

        ConfigureBurstShape(ps.shape, 0.4f * scale);

        var limit = ps.limitVelocityOverLifetime;
        limit.enabled = true;
        limit.limit = 0.5f * scale;
        limit.dampen = 0.06f;

        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = 1.2f * scale;
        noise.frequency = 1.5f / scale;
        noise.scrollSpeed = 1f;
        noise.quality = ParticleSystemNoiseQuality.Medium;

        var col = ps.colorOverLifetime;
        col.enabled = true;
        col.color = Grad(
            new[] { (Color.white, 0f), (Color.white, 1f) },
            new[] { (0f, 0f), (1f, 0.1f), (0.8f, 0.7f), (0f, 1f) });

        var sol = ps.sizeOverLifetime;
        sol.enabled = true;
        sol.size = Curve((0f, 1f), (1f, 0.4f));
    }

    void BuildDebris()
    {
        var ps = CreateLayer("Debris", DebrisMat, 0, out var r);
        r.renderMode = ParticleSystemRenderMode.Mesh;
        r.mesh = CubeMesh;
        r.alignment = ParticleSystemRenderSpace.World;
        r.shadowCastingMode = ShadowCastingMode.On;
        r.receiveShadows = true;

        var main = ps.main;
        main.duration = 1f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(1.6f, 2.8f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(5f * scale, 12f * scale);
        main.startSize3D = true;
        main.startSizeX = new ParticleSystem.MinMaxCurve(0.06f * scale, 0.25f * scale);
        main.startSizeY = new ParticleSystem.MinMaxCurve(0.06f * scale, 0.2f * scale);
        main.startSizeZ = new ParticleSystem.MinMaxCurve(0.06f * scale, 0.25f * scale);
        main.startRotation3D = true;
        main.startRotationX = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startRotationY = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startRotationZ = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(0.12f, 0.10f, 0.09f, 1f),
            new Color(0.30f, 0.26f, 0.22f, 1f));
        main.gravityModifier = 1.2f * scale;
        SetBurst(ps, 0f, N(14));

        ConfigureBurstShape(ps.shape, 0.3f * scale);

        float spin = 540f * Mathf.Deg2Rad;
        var rot = ps.rotationOverLifetime;
        rot.enabled = true;
        rot.separateAxes = true;
        rot.x = new ParticleSystem.MinMaxCurve(-spin, spin);
        rot.y = new ParticleSystem.MinMaxCurve(-spin, spin);
        rot.z = new ParticleSystem.MinMaxCurve(-spin, spin);

        var sol = ps.sizeOverLifetime;
        sol.enabled = true;
        sol.size = Curve((0f, 1f), (0.85f, 1f), (1f, 0f));

        if (worldCollision) ConfigureCollision(ps, 0.35f, 0.35f, 0f, 0.5f);
    }

    void BuildShockwave()
    {
        var ps = CreateLayer("Shockwave", AdditiveRingMat, 1, out var r);
        r.renderMode = groundBurst ? ParticleSystemRenderMode.HorizontalBillboard : ParticleSystemRenderMode.Billboard;
        r.maxParticleSize = 10f;
        ps.transform.localPosition = new Vector3(0f, groundBurst ? 0.05f * scale : 0f, 0f);

        var main = ps.main;
        main.duration = 0.5f;
        main.startLifetime = 0.4f;
        main.startSpeed = 0f;
        main.startSize = 9f * scale;
        main.startColor = new Color(1f, 0.8f, 0.6f, 0.7f);
        SetBurst(ps, 0f, 1, 1);

        var col = ps.colorOverLifetime;
        col.enabled = true;
        col.color = Grad(
            new[] { (Color.white, 0f), (new Color(1f, 0.6f, 0.3f), 1f) },
            new[] { (1f, 0f), (0f, 1f) });

        var sol = ps.sizeOverLifetime;
        sol.enabled = true;
        sol.size = Curve((0f, 0.05f), (0.3f, 0.7f), (1f, 1f));
    }

    void BuildLight()
    {
        var go = new GameObject(LightName);
        go.transform.SetParent(layerRoot, false);
        go.transform.localPosition = new Vector3(0f, groundBurst ? 0.6f * scale : 0f, 0f);
        var l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.shadows = LightShadows.None;
        l.color = lightColor;
        l.range = lightRange * scale;
        l.intensity = 0f;
        l.enabled = false;
    }

    IEnumerator LightFlash()
    {
        flashLight.enabled = true;
        float t = 0f;
        while (t < lightDuration)
        {
            float k = 1f - t / lightDuration;
            float flicker = 0.85f + 0.15f * Mathf.PerlinNoise(Time.time * 25f, 0.37f);
            flashLight.intensity = lightIntensity * k * k * flicker;
            t += Time.deltaTime;
            yield return null;
        }
        flashLight.intensity = 0f;
        flashLight.enabled = false;
        lightRoutine = null;
    }

    // ------------------------------------------------------------------ Layer helpers

    ParticleSystem CreateLayer(string name, Material mat, int sortingOrder, out ParticleSystemRenderer r)
    {
        var go = new GameObject(name);
        go.transform.SetParent(layerRoot, false);

        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); // must be stopped to set duration

        var main = ps.main;
        main.playOnAwake = false;
        main.loop = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World; // smoke stays put if the root moves
        main.scalingMode = ParticleSystemScalingMode.Local;
        main.stopAction = ParticleSystemStopAction.None;

        var em = ps.emission;
        em.enabled = true;
        em.rateOverTime = 0f;

        var shape = ps.shape;
        shape.enabled = false;

        r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = mat;
        r.renderMode = ParticleSystemRenderMode.Billboard;
        r.alignment = ParticleSystemRenderSpace.Facing; // faces camera position - better in VR
        r.sortingOrder = sortingOrder;
        r.maxParticleSize = 3f; // default 0.5 clamps big particles when the camera is close
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.receiveShadows = false;
        return ps;
    }

    void ConfigureBurstShape(ParticleSystem.ShapeModule shape, float radius)
    {
        shape.enabled = true;
        shape.radius = radius;
        shape.radiusThickness = 1f;
        if (groundBurst)
        {
            shape.shapeType = ParticleSystemShapeType.Hemisphere;
            shape.rotation = new Vector3(-90f, 0f, 0f); // hemisphere +Z -> world up
        }
        else
        {
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.rotation = Vector3.zero;
        }
    }

    static void ConfigureCollision(ParticleSystem ps, float bounce, float dampen, float lifetimeLoss, float radiusScale)
    {
        var c = ps.collision;
        c.enabled = true;
        c.type = ParticleSystemCollisionType.World;
        c.mode = ParticleSystemCollisionMode.Collision3D;
        c.quality = ParticleSystemCollisionQuality.Medium;
        c.bounce = bounce;
        c.dampen = dampen;
        c.lifetimeLoss = lifetimeLoss;
        c.radiusScale = radiusScale;
    }

    int N(int baseCount) => Mathf.Max(1, Mathf.RoundToInt(baseCount * density));

    static void SetBurst(ParticleSystem ps, float time, int count) =>
        SetBurst(ps, time, Mathf.Max(1, Mathf.RoundToInt(count * 0.8f)), count);

    static void SetBurst(ParticleSystem ps, float time, int min, int max)
    {
        var em = ps.emission;
        em.SetBursts(new[] { new ParticleSystem.Burst(time, (short)min, (short)max) });
    }

    static ParticleSystem.MinMaxGradient Grad((Color c, float t)[] colors, (float a, float t)[] alphas)
    {
        var ck = new GradientColorKey[colors.Length];
        for (int i = 0; i < colors.Length; i++) ck[i] = new GradientColorKey(colors[i].c, colors[i].t);
        var ak = new GradientAlphaKey[alphas.Length];
        for (int i = 0; i < alphas.Length; i++) ak[i] = new GradientAlphaKey(alphas[i].a, alphas[i].t);
        var g = new Gradient();
        g.SetKeys(ck, ak);
        return new ParticleSystem.MinMaxGradient(g);
    }

    static ParticleSystem.MinMaxCurve Curve(params (float t, float v)[] keys)
    {
        var kf = new Keyframe[keys.Length];
        for (int i = 0; i < keys.Length; i++) kf[i] = new Keyframe(keys[i].t, keys[i].v);
        var curve = new AnimationCurve(kf);
        for (int i = 0; i < curve.length; i++) curve.SmoothTangents(i, 0f);
        return new ParticleSystem.MinMaxCurve(1f, curve);
    }

    bool CacheRefs()
    {
        layerRoot = transform.Find(RootName);
        if (layerRoot == null)
        {
            systems = new ParticleSystem[0];
            flashLight = null;
            return false;
        }
        systems = layerRoot.GetComponentsInChildren<ParticleSystem>(true);
        var lt = layerRoot.Find(LightName);
        flashLight = lt != null ? lt.GetComponent<Light>() : null;
        return true;
    }

    bool AnyAlive()
    {
        foreach (var s in systems)
            if (s && s.IsAlive(true)) return true;
        return false;
    }

    // ------------------------------------------------------------------ Generated resources

    static Texture2D SoftTex => s_softTex ? s_softTex : (s_softTex = MakeTexture("FX_SoftGlow", 64, (u, v) =>
    {
        float a = Mathf.Clamp01(1f - Mathf.Sqrt(u * u + v * v));
        return a * a * (3f - 2f * a); // smoothstep falloff
    }));

    static Texture2D RingTex => s_ringTex ? s_ringTex : (s_ringTex = MakeTexture("FX_Ring", 128, (u, v) =>
    {
        float r = Mathf.Sqrt(u * u + v * v);
        if (r >= 1f) return 0f;
        float band = Mathf.Exp(-Mathf.Pow((r - 0.78f) / 0.1f, 2f));
        float inner = r < 0.78f ? 0.15f * Mathf.Pow(r / 0.78f, 3f) : 0f;
        return Mathf.Clamp01(band + inner);
    }));

    static Texture2D SmokeTex => s_smokeTex ? s_smokeTex : (s_smokeTex = MakeTexture("FX_SmokePuff", 128, (u, v) =>
    {
        float r = Mathf.Sqrt(u * u + v * v);
        if (r >= 1f) return 0f;
        float n = Fbm(u * 2.2f + 11.3f, v * 2.2f + 7.9f);
        float falloff = Mathf.Pow(1f - r, 1.2f);
        return Mathf.Clamp01(falloff * (0.35f + 1.1f * n));
    }));

    static Material AdditiveSoftMat => s_additiveSoft ? s_additiveSoft : (s_additiveSoft = MakeParticleMaterial("FX_AdditiveSoft", true, SoftTex));
    static Material AdditiveRingMat => s_additiveRing ? s_additiveRing : (s_additiveRing = MakeParticleMaterial("FX_AdditiveRing", true, RingTex));
    static Material SmokeMat => s_smokeMat ? s_smokeMat : (s_smokeMat = MakeParticleMaterial("FX_Smoke", false, SmokeTex));
    static Material DebrisMat => s_debrisMat ? s_debrisMat : (s_debrisMat = MakeDebrisMaterial());

    static Mesh CubeMesh
    {
        get
        {
            if (s_cubeMesh) return s_cubeMesh;
            var tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            s_cubeMesh = tmp.GetComponent<MeshFilter>().sharedMesh;
            DestroyImmediate(tmp); // immediate so its collider never touches the debris
            return s_cubeMesh;
        }
    }

    static Texture2D MakeTexture(string name, int size, System.Func<float, float, float> alpha)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, true)
        {
            name = name,
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };
        var px = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            float v = (y + 0.5f) / size * 2f - 1f;
            for (int x = 0; x < size; x++)
            {
                float u = (x + 0.5f) / size * 2f - 1f;
                byte a = (byte)Mathf.RoundToInt(Mathf.Clamp01(alpha(u, v)) * 255f);
                px[y * size + x] = new Color32(255, 255, 255, a);
            }
        }
        tex.SetPixels32(px);
        tex.Apply(true, false);
        return tex;
    }

    static float Fbm(float x, float y)
    {
        float sum = 0f, amp = 0.5f, freq = 1f, norm = 0f;
        for (int i = 0; i < 4; i++)
        {
            sum += amp * Mathf.PerlinNoise(x * freq, y * freq);
            norm += amp;
            amp *= 0.5f;
            freq *= 2.03f;
        }
        return sum / norm;
    }

    static bool UsingSRP => GraphicsSettings.currentRenderPipeline != null;

    static Material MakeParticleMaterial(string name, bool additive, Texture2D tex)
    {
        Material m;
        Shader urp = UsingSRP ? Shader.Find("Universal Render Pipeline/Particles/Unlit") : null;

        if (urp != null)
        {
            m = new Material(urp);
            m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", Color.white);
            m.SetFloat("_Surface", 1f);                 // Transparent
            m.SetFloat("_Blend", additive ? 2f : 0f);   // 2 = Additive, 0 = Alpha
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)(additive ? BlendMode.One : BlendMode.OneMinusSrcAlpha));
            SetFloatIfHas(m, "_SrcBlendAlpha", (float)BlendMode.One);
            SetFloatIfHas(m, "_DstBlendAlpha", (float)(additive ? BlendMode.One : BlendMode.OneMinusSrcAlpha));
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)RenderQueue.Transparent;
        }
        else
        {
            Shader legacy = Shader.Find(additive ? "Legacy Shaders/Particles/Additive" : "Legacy Shaders/Particles/Alpha Blended");
            if (legacy == null)
            {
                Debug.LogWarning($"ExplosionFX: particle shader not found for {name}; falling back to Sprites/Default. Bake to prefab in the editor for builds.");
                legacy = Shader.Find("Sprites/Default");
            }
            m = new Material(legacy) { mainTexture = tex };
            if (m.HasProperty("_TintColor")) m.SetColor("_TintColor", new Color(0.5f, 0.5f, 0.5f, 0.5f));
        }

        m.name = name;
        return m;
    }

    static Material MakeDebrisMaterial()
    {
        Shader sh = UsingSRP
            ? FindFirst("Universal Render Pipeline/Particles/Lit", "Universal Render Pipeline/Lit")
            : FindFirst("Particles/Standard Surface", "Standard");
        if (sh == null) sh = Shader.Find("Sprites/Default");

        var m = new Material(sh) { name = "FX_Debris" };
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", Color.white);
        if (m.HasProperty("_Color")) m.SetColor("_Color", Color.white);
        SetFloatIfHas(m, "_Smoothness", 0.15f);
        SetFloatIfHas(m, "_Glossiness", 0.15f);
        return m;
    }

    static Shader FindFirst(params string[] names)
    {
        foreach (var n in names)
        {
            var s = Shader.Find(n);
            if (s != null) return s;
        }
        return null;
    }

    static void SetFloatIfHas(Material m, string prop, float value)
    {
        if (m.HasProperty(prop)) m.SetFloat(prop, value);
    }

    // ------------------------------------------------------------------ Editor baking

#if UNITY_EDITOR
    [ContextMenu("Bake To Prefab Asset")]
    void BakeToPrefab()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("ExplosionFX: exit Play Mode before baking.", this);
            return;
        }

        Build();
        if (transform.Find(RootName) == null) return;

        const string folder = "Assets/ExplosionFX";
        if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets", "ExplosionFX");

        var renderers = GetComponentsInChildren<ParticleSystemRenderer>(true);

        // Textures first, so the materials reference saved assets.
        foreach (var r in renderers)
            foreach (var m in r.sharedMaterials)
            {
                if (!m) continue;
                foreach (var prop in m.GetTexturePropertyNames())
                    SaveAssetIfNeeded(m.GetTexture(prop), folder, ".asset");
            }

        foreach (var r in renderers)
            foreach (var m in r.sharedMaterials)
                SaveAssetIfNeeded(m, folder, ".mat");

        AssetDatabase.SaveAssets();

        string path = AssetDatabase.GenerateUniqueAssetPath($"{folder}/{gameObject.name}.prefab");
        PrefabUtility.SaveAsPrefabAsset(gameObject, path);
        Debug.Log($"ExplosionFX baked to {path}", this);
    }

    static void SaveAssetIfNeeded(Object obj, string folder, string ext)
    {
        if (!obj || AssetDatabase.Contains(obj)) return;
        string path = AssetDatabase.GenerateUniqueAssetPath($"{folder}/{obj.name}{ext}");
        AssetDatabase.CreateAsset(obj, path);
    }
#endif
}