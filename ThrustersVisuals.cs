using UnityEngine;

public class ThrusterVisuals : MonoBehaviour
{
    [Header("Ссылки на компоненты")]
    public SpaceshipController2D shipController;

    [Header("Двигатели")]
    public Transform mainThruster;
    public Transform leftThruster;
    public Transform rightThruster;

    [Header("Particle Systems - Главный двигатель")]
    public ParticleSystem mainThrusterFlame;

    [Header("Particle Systems - Левый двигатель (двусторонний)")]
    public ParticleSystem leftThrusterFlameForward;
    public ParticleSystem leftThrusterFlameBackward;

    [Header("Particle Systems - Правый двигатель (двусторонний)")]
    public ParticleSystem rightThrusterFlameForward;
    public ParticleSystem rightThrusterFlameBackward;

    [Header("Настройки эффектов")]
    [Range(0f, 5f)]
    public float maxFlameIntensity = 2f;
    public Color mainFlameColor = new Color(0.3f, 0.6f, 1f, 1f);
    public Color controlFlameColor = new Color(1f, 0.3f, 0.2f, 1f);

    [Header("Размеры двигателей")]
    public Vector2 mainThrusterSize = new Vector2(0.15f, 0.2f);
    public Vector2 controlThrusterSize = new Vector2(0.12f, 0.18f);

    [Header("Дизайн")]
    public bool useDetailedDesign = true;
    public Color nozzleOutlineColor = new Color(0.2f, 0.2f, 0.2f, 1f);
    public Color nozzleGlowColor = new Color(1f, 0.8f, 0.3f, 0.5f);

    private SpriteRenderer mainThrusterSprite;
    private SpriteRenderer mainThrusterGlow;
    private SpriteRenderer leftThrusterGlowForward;
    private SpriteRenderer leftThrusterGlowBackward;
    private SpriteRenderer rightThrusterGlowForward;
    private SpriteRenderer rightThrusterGlowBackward;

    void Start()
    {
        if (shipController == null)
        {
            shipController = GetComponent<SpaceshipController2D>();
        }

        if (shipController == null)
        {
            Debug.LogError("⚠️ SpaceshipController2D не найден!");
            return;
        }

        CreateThrusterVisuals();
        Debug.Log("✓ Визуализация двигателей инициализирована (RCS режим)");
    }

    void Update()
    {
        if (shipController == null) return;

        UpdateFlameEffects();
        UpdateThrusterGlow();
    }

    void CreateThrusterVisuals()
    {
        GameObject thrustersParent = new GameObject("Thrusters");
        thrustersParent.transform.SetParent(transform);
        thrustersParent.transform.localPosition = Vector3.zero;
        thrustersParent.transform.localRotation = Quaternion.identity;

        // Главный двигатель (одностороннее сопло)
        Vector2 mainPos = new Vector2(0, -0.55f);
        mainThruster = CreateSingleThruster(
            "MainThruster",
            mainPos,
            mainThrusterSize,
            new Color(0.6f, 0.8f, 1f),
            mainFlameColor,
            thrustersParent.transform,
            out mainThrusterSprite,
            out mainThrusterGlow,
            out mainThrusterFlame
        );

        // Левый двигатель (ДВУСТОРОННЕЕ сопло)
        Vector2 leftPos = new Vector2(-shipController.controlThrusterDistance * 0.5f, -0.45f);
        leftThruster = CreateDualThruster(
            "LeftThruster",
            leftPos,
            controlThrusterSize,
            new Color(1f, 0.4f, 0.4f),
            controlFlameColor,
            thrustersParent.transform,
            out leftThrusterGlowForward,
            out leftThrusterGlowBackward,
            out leftThrusterFlameForward,
            out leftThrusterFlameBackward
        );

        // Правый двигатель (ДВУСТОРОННЕЕ сопло)
        Vector2 rightPos = new Vector2(shipController.controlThrusterDistance * 0.5f, -0.45f);
        rightThruster = CreateDualThruster(
            "RightThruster",
            rightPos,
            controlThrusterSize,
            new Color(1f, 0.4f, 0.4f),
            controlFlameColor,
            thrustersParent.transform,
            out rightThrusterGlowForward,
            out rightThrusterGlowBackward,
            out rightThrusterFlameForward,
            out rightThrusterFlameBackward
        );
    }

    /// <summary>
    /// Создаёт одностороннее сопло
    /// </summary>
    Transform CreateSingleThruster(
        string name,
        Vector2 localPosition,
        Vector2 size,
        Color nozzleColor,
        Color flameColor,
        Transform parent,
        out SpriteRenderer spriteRenderer,
        out SpriteRenderer glowRenderer,
        out ParticleSystem particleSystem)
    {
        GameObject thruster = new GameObject(name);
        thruster.transform.SetParent(parent);
        thruster.transform.localPosition = localPosition;

        // Спрайт сопла
        GameObject spriteObj = new GameObject("Nozzle");
        spriteObj.transform.SetParent(thruster.transform);
        spriteObj.transform.localPosition = Vector3.zero;

        spriteRenderer = spriteObj.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = CreateNozzleSprite(size, false);
        spriteRenderer.color = nozzleColor;
        spriteRenderer.sortingOrder = -2;

        // Свечение
        GameObject glowObj = new GameObject("Glow");
        glowObj.transform.SetParent(thruster.transform);
        glowObj.transform.localPosition = new Vector3(0, -size.y * 0.3f, 0);
        
        glowRenderer = glowObj.AddComponent<SpriteRenderer>();
        glowRenderer.sprite = CreateCircleSprite(size.x * 0.8f);
        glowRenderer.color = new Color(nozzleGlowColor.r, nozzleGlowColor.g, nozzleGlowColor.b, 0f);
        glowRenderer.sortingOrder = -1;

        // Пламя
        GameObject flameObj = new GameObject("FlameEffect");
        flameObj.transform.SetParent(thruster.transform);
        flameObj.transform.localPosition = new Vector3(0, -size.y * 0.9f, 0);

        particleSystem = flameObj.AddComponent<ParticleSystem>();
        ConfigureFlameParticles(particleSystem, size, 90);
        SetFlameColor(particleSystem, flameColor);

        return thruster.transform;
    }

    /// <summary>
    /// СИММЕТРИЧНОЕ сопло (ромб ◊) с огнём в обе стороны
    /// </summary>
    Transform CreateDualThruster(
        string name,
        Vector2 localPosition,
        Vector2 size,
        Color nozzleColor,
        Color flameColor,
        Transform parent,
        out SpriteRenderer glowForward,
        out SpriteRenderer glowBackward,
        out ParticleSystem flameForward,
        out ParticleSystem flameBackward)
    {
        GameObject thruster = new GameObject(name);
        thruster.transform.SetParent(parent);
        thruster.transform.localPosition = localPosition;

        // Основное сопло (ромб)
        GameObject nozzleObj = new GameObject("Nozzle");
        nozzleObj.transform.SetParent(thruster.transform);
        nozzleObj.transform.localPosition = Vector3.zero;

        SpriteRenderer nozzleSprite = nozzleObj.AddComponent<SpriteRenderer>();
        nozzleSprite.sprite = CreateDiamondSprite(size);
        nozzleSprite.color = nozzleColor;
        nozzleSprite.sortingOrder = -2;

        // === СВЕЧЕНИЕ ВВЕРХУ ===
        GameObject glowTopObj = new GameObject("GlowTop");
        glowTopObj.transform.SetParent(thruster.transform);
        glowTopObj.transform.localPosition = new Vector3(0, size.y * 0.4f, 0);
        
        glowForward = glowTopObj.AddComponent<SpriteRenderer>();
        glowForward.sprite = CreateCircleSprite(size.x * 0.6f);
        glowForward.color = new Color(nozzleGlowColor.r, nozzleGlowColor.g, nozzleGlowColor.b, 0f);
        glowForward.sortingOrder = -1;

        // === СВЕЧЕНИЕ ВНИЗУ ===
        GameObject glowBottomObj = new GameObject("GlowBottom");
        glowBottomObj.transform.SetParent(thruster.transform);
        glowBottomObj.transform.localPosition = new Vector3(0, -size.y * 0.4f, 0);
        
        glowBackward = glowBottomObj.AddComponent<SpriteRenderer>();
        glowBackward.sprite = CreateCircleSprite(size.x * 0.6f);
        glowBackward.color = new Color(nozzleGlowColor.r, nozzleGlowColor.g, nozzleGlowColor.b, 0f);
        glowBackward.sortingOrder = -1;

        // === ПЛАМЯ ВВЕРХ ===
        GameObject flameUpObj = new GameObject("FlameUp");
        flameUpObj.transform.SetParent(thruster.transform);
        flameUpObj.transform.localPosition = new Vector3(0, size.y * 0.6f, 0);

        flameForward = flameUpObj.AddComponent<ParticleSystem>();
        ConfigureFlameParticles(flameForward, size * 0.8f, -90);
        SetFlameColor(flameForward, flameColor);

        // === ПЛАМЯ ВНИЗ ===
        GameObject flameDownObj = new GameObject("FlameDown");
        flameDownObj.transform.SetParent(thruster.transform);
        flameDownObj.transform.localPosition = new Vector3(0, -size.y * 0.6f, 0);

        flameBackward = flameDownObj.AddComponent<ParticleSystem>();
        ConfigureFlameParticles(flameBackward, size * 0.8f, 90);
        SetFlameColor(flameBackward, flameColor);

        return thruster.transform;
    }

    /// <summary>
    /// Создаёт симметричный ромб (◊)
    /// </summary>
    Sprite CreateDiamondSprite(Vector2 size)
    {
        int width = 32;
        int height = 32;
        Texture2D texture = new Texture2D(width, height);
        Color[] pixels = new Color[width * height];

        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.clear;
        }

        int centerX = width / 2;
        int centerY = height / 2;
        
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float distX = Mathf.Abs(x - centerX) / (float)centerX;
                float distY = Mathf.Abs(y - centerY) / (float)centerY;
                
                if (distX + distY <= 1.0f)
                {
                    pixels[y * width + x] = Color.white;
                }
            }
        }

        texture.SetPixels(pixels);
        texture.filterMode = FilterMode.Point;
        texture.Apply();

        return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 32f / size.y);
    }

    void ConfigureFlameParticles(ParticleSystem ps, Vector2 thrusterSize, float rotationX)
    {
        var main = ps.main;
        main.startLifetime = 0.25f;
        main.startSpeed = 2.5f;
        main.startSize = thrusterSize.x * 1.2f;
        main.maxParticles = 30;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.gravityModifier = 0f;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.enabled = true;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 12f;
        shape.radius = thrusterSize.x * 0.3f;
        shape.rotation = new Vector3(rotationX, 0, 0);

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve curve = new AnimationCurve();
        curve.AddKey(0f, 0.5f);
        curve.AddKey(0.3f, 1f);
        curve.AddKey(1f, 0.2f);
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, curve);

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(new Color(1f, 0.9f, 0.6f), 0.3f),
                new GradientColorKey(new Color(1f, 0.6f, 0.3f), 0.7f),
                new GradientColorKey(Color.white, 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0.9f, 0.5f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.material = new Material(Shader.Find("Particles/Standard Unlit"));
        renderer.sortingOrder = 5;
        
        renderer.material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        renderer.material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.One);

        ps.Stop();
    }

    void SetFlameColor(ParticleSystem ps, Color color)
    {
        var main = ps.main;
        main.startColor = color;
    }

    void UpdateFlameEffects()
    {
        float mainThrust = shipController.MainThrustInput;
        UpdateSingleFlame(mainThrusterFlame, mainThrust);

        float leftForward = shipController.LeftForwardThrust;
        float leftBackward = shipController.LeftBackwardThrust;
        UpdateSingleFlame(leftThrusterFlameForward, leftForward);
        UpdateSingleFlame(leftThrusterFlameBackward, leftBackward);

        float rightForward = shipController.RightForwardThrust;
        float rightBackward = shipController.RightBackwardThrust;
        UpdateSingleFlame(rightThrusterFlameForward, rightForward);
        UpdateSingleFlame(rightThrusterFlameBackward, rightBackward);
    }

    void UpdateSingleFlame(ParticleSystem ps, float thrustInput)
    {
        if (ps == null) return;

        if (thrustInput > 0.01f)
        {
            if (!ps.isPlaying) ps.Play();

            var emission = ps.emission;
            emission.rateOverTime = thrustInput * maxFlameIntensity * 60f;

            var main = ps.main;
            main.startSpeed = 2f + thrustInput * 2.5f;
        }
        else
        {
            if (ps.isPlaying) ps.Stop();
        }
    }

    void UpdateThrusterGlow()
    {
        UpdateSingleGlow(mainThrusterGlow, shipController.MainThrustInput);
        UpdateSingleGlow(leftThrusterGlowForward, shipController.LeftForwardThrust);
        UpdateSingleGlow(leftThrusterGlowBackward, shipController.LeftBackwardThrust);
        UpdateSingleGlow(rightThrusterGlowForward, shipController.RightForwardThrust);
        UpdateSingleGlow(rightThrusterGlowBackward, shipController.RightBackwardThrust);
    }

    void UpdateSingleGlow(SpriteRenderer glowRenderer, float thrustInput)
    {
        if (glowRenderer == null) return;

        Color currentColor = glowRenderer.color;
        float targetAlpha = thrustInput * nozzleGlowColor.a;
        currentColor.a = Mathf.Lerp(currentColor.a, targetAlpha, Time.deltaTime * 10f);
        glowRenderer.color = currentColor;
    }

    Sprite CreateNozzleSprite(Vector2 size, bool isOutline)
    {
        int width = 32;
        int height = 32;
        Texture2D texture = new Texture2D(width, height);
        Color[] pixels = new Color[width * height];

        for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.clear;

        for (int y = 0; y < height; y++)
        {
            float t = (float)y / height;
            float currentWidth = Mathf.Lerp(0.6f, 1.0f, t);
            int leftEdge = Mathf.RoundToInt((width / 2) - (width * currentWidth / 2));
            int rightEdge = Mathf.RoundToInt((width / 2) + (width * currentWidth / 2));

            for (int x = leftEdge; x < rightEdge; x++)
            {
                if (x >= 0 && x < width) pixels[y * width + x] = Color.white;
            }
        }

        if (isOutline)
        {
            Color[] outlinePixels = (Color[])pixels.Clone();
            for (int y = 1; y < height - 1; y++)
            {
                for (int x = 1; x < width - 1; x++)
                {
                    if (pixels[y * width + x] == Color.clear)
                    {
                        bool hasNeighbor = 
                            pixels[y * width + (x - 1)] != Color.clear ||
                            pixels[y * width + (x + 1)] != Color.clear ||
                            pixels[(y - 1) * width + x] != Color.clear ||
                            pixels[(y + 1) * width + x] != Color.clear;

                        if (hasNeighbor) outlinePixels[y * width + x] = Color.white;
                    }
                }
            }
            pixels = outlinePixels;
        }

        texture.SetPixels(pixels);
        texture.filterMode = FilterMode.Point;
        texture.Apply();

        return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 32f / size.y);
    }

    Sprite CreateCircleSprite(float diameter)
    {
        int size = 32;
        Texture2D texture = new Texture2D(size, size);
        Color[] pixels = new Color[size * size];

        float radius = size / 2f;
        Vector2 center = new Vector2(radius, radius);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                if (distance < radius)
                {
                    float alpha = Mathf.Pow(1f - (distance / radius), 2);
                    pixels[y * size + x] = new Color(1, 1, 1, alpha);
                }
                else
                {
                    pixels[y * size + x] = Color.clear;
                }
            }
        }

        texture.SetPixels(pixels);
        texture.filterMode = FilterMode.Bilinear;
        texture.Apply();

        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size / diameter);
    }

    Sprite CreateRectangleSprite(Vector2 size)
    {
        Texture2D texture = new Texture2D(10, 10);
        Color[] pixels = new Color[100];
        for (int i = 0; i < 100; i++) pixels[i] = Color.white;
        texture.SetPixels(pixels);
        texture.Apply();

        return Sprite.Create(texture, new Rect(0, 0, 10, 10), new Vector2(0.5f, 0.5f), 10f);
    }
}
