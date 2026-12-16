using UnityEngine;

/// <summary>
/// Simple "object breaks" effect built entirely with Unity's ParticleSystem.
/// - Debris: a burst of small tumbling cube chunks with gravity, world collision and bounce.
/// - Dust:   a soft puff that expands and fades out (child particle system).
///
/// Usage:
///   1) Drop this on an empty GameObject and press Play (or right-click the component > "Play"), or
///   2) From code: BreakParticleEffect.Spawn(transform.position, myColor);
/// </summary>
[DisallowMultipleComponent]
public class BreakParticleEffect : MonoBehaviour
{
    [Header("Look")]
    [Tooltip("Base colour of the debris chunks. Match this to the object that broke.")]
    public Color debrisColor = new Color(0.55f, 0.45f, 0.35f, 1f);
    public Color dustColor = new Color(0.85f, 0.8f, 0.75f, 0.6f);
    [Tooltip("Optional. If empty, a default particle material is created at runtime.")]
    public Material debrisMaterial;
    [Tooltip("Optional. If empty, a soft alpha-blended material is created at runtime.")]
    public Material dustMaterial;

    [Header("Debris")]
    [Min(1)] public int debrisCount = 24;
    public Vector2 debrisSpeed = new Vector2(3f, 7f);
    public Vector2 debrisSize = new Vector2(0.06f, 0.18f);
    public Vector2 debrisLifetime = new Vector2(1.0f, 1.8f);
    [Tooltip("Gravity multiplier. 1 = Physics.gravity.")]
    public float gravity = 1.5f;
    [Tooltip("Radius of the sphere the pieces spawn from (roughly the size of the broken object).")]
    [Min(0f)] public float spawnRadius = 0.25f;
    [Tooltip("Lets debris bounce off colliders in the scene.")]
    public bool collideWithWorld = true;
    [Range(0f, 1f)] public float bounce = 0.3f;

    [Header("Dust")]
    public bool includeDust = true;
    [Min(0)] public int dustCount = 10;
    public Vector2 dustSize = new Vector2(0.4f, 0.9f);
    public Vector2 dustLifetime = new Vector2(0.6f, 1.0f);

    [Header("Behaviour")]
    public bool playOnStart = true;
    [Tooltip("Destroys this GameObject once every particle is gone (play mode only).")]
    public bool destroyWhenDone = true;

    private ParticleSystem debris;
    private ParticleSystem dust;

    // Shared, generated once and reused by every spawned effect.
    private static Mesh cubeMesh;
    private static Texture2D softTexture;
    private static Material defaultDebrisMaterial;
    private static Material defaultDustMaterial;

    private const float Duration = 1f;

    // ------------------------------------------------------------------
    // Public API
    // ------------------------------------------------------------------

    /// <summary>Creates a break effect at a position and plays it. The effect cleans itself up.</summary>
    public static BreakParticleEffect Spawn(Vector3 position, Color color, float scale = 1f)
    {
        var go = new GameObject("BreakFX");
        go.transform.position = position;
        go.transform.localScale = Vector3.one * scale;

        // Keep it inactive while setting fields so Awake/Start see the right values.
        go.SetActive(false);
        var fx = go.AddComponent<BreakParticleEffect>();
        fx.debrisColor = color;
        go.SetActive(true);
        return fx;
    }

    [ContextMenu("Play")]
    public void Play()
    {
        if (debris == null) Build();

        debris.Play(true); // true = also plays the dust child

        if (destroyWhenDone && Application.isPlaying)
        {
            float longest = Mathf.Max(debrisLifetime.y, includeDust ? dustLifetime.y : 0f);
            Destroy(gameObject, Duration + longest + 0.25f);
        }
    }

    [ContextMenu("Rebuild")]
    public void Build()
    {
        debris = GetOrAdd<ParticleSystem>(gameObject);
        debris.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ConfigureDebris(debris);

        Transform dustChild = transform.Find("Dust");
        if (includeDust)
        {
            if (dustChild == null)
            {
                dustChild = new GameObject("Dust").transform;
                dustChild.SetParent(transform, false);
            }
            dust = GetOrAdd<ParticleSystem>(dustChild.gameObject);
            dust.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ConfigureDust(dust);
        }
        else if (dustChild != null)
        {
            if (Application.isPlaying) Destroy(dustChild.gameObject);
            else DestroyImmediate(dustChild.gameObject);
        }
    }

    // ------------------------------------------------------------------
    // Unity callbacks
    // ------------------------------------------------------------------

    private void Awake()
    {
        if (Application.isPlaying) Build();
    }

    private void Start()
    {
        if (Application.isPlaying && playOnStart) Play();
    }

    // ------------------------------------------------------------------
    // Debris: tumbling cube chunks
    // ------------------------------------------------------------------

    private void ConfigureDebris(ParticleSystem ps)
    {
        var main = ps.main;
        main.duration = Duration;
        main.loop = false;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.scalingMode = ParticleSystemScalingMode.Hierarchy;
        main.maxParticles = debrisCount + 8;
        main.startLifetime = new ParticleSystem.MinMaxCurve(debrisLifetime.x, debrisLifetime.y);
        main.startSpeed = new ParticleSystem.MinMaxCurve(debrisSpeed.x, debrisSpeed.y);
        main.startSize3D = false;
        main.startSize = new ParticleSystem.MinMaxCurve(debrisSize.x, debrisSize.y);
        main.gravityModifier = gravity;

        // Random 3D orientation so the cubes don't all line up.
        main.startRotation3D = true;
        var fullTurn = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startRotationX = fullTurn;
        main.startRotationY = fullTurn;
        main.startRotationZ = fullTurn;

        // Slight shade variation between pieces.
        Color dark = debrisColor * 0.6f;
        dark.a = debrisColor.a;
        main.startColor = new ParticleSystem.MinMaxGradient(dark, debrisColor);

        // One burst, no continuous emission.
        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, new ParticleSystem.MinMaxCurve(debrisCount)) });

        // Fly outward from a small sphere.
        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = spawnRadius;
        shape.radiusThickness = 1f;

        // Tumble while flying (radians per second).
        var rotation = ps.rotationOverLifetime;
        rotation.enabled = true;
        rotation.separateAxes = true;
        float spin = 540f * Mathf.Deg2Rad;
        rotation.x = new ParticleSystem.MinMaxCurve(-spin, spin);
        rotation.y = new ParticleSystem.MinMaxCurve(-spin, spin);
        rotation.z = new ParticleSystem.MinMaxCurve(-spin, spin);

        // Hold full size, then shrink away at the end instead of popping out.
        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        var shrink = new AnimationCurve(
            new Keyframe(0f, 1f),
            new Keyframe(0.7f, 1f),
            new Keyframe(1f, 0f));
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, shrink);

        // Bounce off the floor/walls.
        var collision = ps.collision;
        collision.enabled = collideWithWorld;
        collision.type = ParticleSystemCollisionType.World;
        collision.mode = ParticleSystemCollisionMode.Collision3D;
        collision.quality = ParticleSystemCollisionQuality.Medium;
        collision.bounce = bounce;
        collision.dampen = 0.35f;
        collision.lifetimeLoss = 0f;
        collision.radiusScale = 0.5f;

        // Render the particles as small cubes.
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Mesh;
        renderer.mesh = GetCubeMesh();
        renderer.alignment = ParticleSystemRenderSpace.World;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        renderer.receiveShadows = true;
        renderer.sharedMaterial = debrisMaterial != null ? debrisMaterial : GetDefaultDebrisMaterial();
    }

    // ------------------------------------------------------------------
    // Dust: soft expanding puff
    // ------------------------------------------------------------------

    private void ConfigureDust(ParticleSystem ps)
    {
        var main = ps.main;
        main.duration = Duration;
        main.loop = false;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.scalingMode = ParticleSystemScalingMode.Hierarchy;
        main.maxParticles = dustCount + 4;
        main.startLifetime = new ParticleSystem.MinMaxCurve(dustLifetime.x, dustLifetime.y);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 1.5f);
        main.startSize = new ParticleSystem.MinMaxCurve(dustSize.x, dustSize.y);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startColor = dustColor;
        main.gravityModifier = -0.05f; // drifts up very slightly

        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, new ParticleSystem.MinMaxCurve(dustCount)) });

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = spawnRadius;

        // Quickly slow down after the initial pop.
        var limitVelocity = ps.limitVelocityOverLifetime;
        limitVelocity.enabled = true;
        limitVelocity.drag = 3f;

        // Grow as it dissipates.
        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        var grow = new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(1f, 1f));
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1.5f, grow);

        // Slow lazy spin.
        var rotation = ps.rotationOverLifetime;
        rotation.enabled = true;
        float spin = 45f * Mathf.Deg2Rad;
        rotation.z = new ParticleSystem.MinMaxCurve(-spin, spin);

        // Fade in fast, fade out slowly.
        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        var fade = new Gradient();
        fade.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.1f), new GradientAlphaKey(0f, 1f) });
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(fade);

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        renderer.sharedMaterial = dustMaterial != null ? dustMaterial : GetDefaultDustMaterial();
    }

    // ------------------------------------------------------------------
    // Shared resources
    // ------------------------------------------------------------------

    private static T GetOrAdd<T>(GameObject go) where T : Component
    {
        var c = go.GetComponent<T>();
        return c != null ? c : go.AddComponent<T>();
    }

    private static Mesh GetCubeMesh()
    {
        if (cubeMesh != null) return cubeMesh;

        // Borrow Unity's built-in cube mesh from a temporary primitive.
        var temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cubeMesh = temp.GetComponent<MeshFilter>().sharedMesh;
        if (Application.isPlaying) Destroy(temp);
        else DestroyImmediate(temp);
        return cubeMesh;
    }

    private static Texture2D GetSoftTexture()
    {
        if (softTexture != null) return softTexture;

        // Procedural soft round blob so the dust isn't drawn as hard squares.
        const int size = 64;
        softTexture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "BreakFX_SoftCircle",
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.DontSave
        };

        var pixels = new Color32[size * size];
        float center = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float dist = Mathf.Sqrt(dx * dx + dy * dy) / center;
                float alpha = Mathf.Clamp01(1f - dist);
                alpha *= alpha; // smoother falloff
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
            }
        }
        softTexture.SetPixels32(pixels);
        softTexture.Apply();
        return softTexture;
    }

    private static Material GetDefaultDebrisMaterial()
    {
        if (defaultDebrisMaterial != null) return defaultDebrisMaterial;

        // Tries URP first, then Built-in, then a shader that always exists.
        Shader shader =
            Shader.Find("Universal Render Pipeline/Particles/Lit") ??
            Shader.Find("Particles/Standard Surface") ??
            Shader.Find("Sprites/Default");

        defaultDebrisMaterial = new Material(shader)
        {
            name = "BreakFX_Debris",
            hideFlags = HideFlags.DontSave
        };
        return defaultDebrisMaterial;
    }

    private static Material GetDefaultDustMaterial()
    {
        if (defaultDustMaterial != null) return defaultDustMaterial;

        // Sprites/Default is alpha blended, uses vertex colour, and works in Built-in and URP.
        defaultDustMaterial = new Material(Shader.Find("Sprites/Default"))
        {
            name = "BreakFX_Dust",
            hideFlags = HideFlags.DontSave,
            mainTexture = GetSoftTexture()
        };
        return defaultDustMaterial;
    }
}