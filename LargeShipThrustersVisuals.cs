using UnityEngine;

public class ImprovedLargeShipThrusterVisuals : MonoBehaviour
{
    [Header("Ссылки")]
    public LargeShipController shipController;

    [Header("Размеры двигателей")]
    public Vector2 mainThrusterSize = new Vector2(0.6f, 0.8f);
    public Vector2 controlThrusterSize = new Vector2(0.45f, 0.65f);

    [Header("Цвета")]
    public Color mainFlameColor = new Color(0.3f, 0.6f, 1f, 1f);
    public Color controlFlameColor = new Color(1f, 0.4f, 0.2f, 1f);
    public Color nozzleColor = new Color(0.3f, 0.35f, 0.45f, 1f);
    public Color nozzleRimColor = new Color(0.5f, 0.55f, 0.65f, 1f);
    public Color nozzleGlowColor = new Color(1f, 0.8f, 0.3f, 0.6f);

    [Header("Эффекты")]
    [Range(0f, 5f)]
    public float maxFlameIntensity = 3f;

    private Transform mainThruster;
    private Transform leftThruster;
    private Transform rightThruster;

    private ParticleSystem mainThrusterFlame;
    private ParticleSystem leftThrusterFlameForward;
    private ParticleSystem leftThrusterFlameBackward;
    private ParticleSystem rightThrusterFlameForward;
    private ParticleSystem rightThrusterFlameBackward;

    private SpriteRenderer mainThrusterGlow;
    private SpriteRenderer leftThrusterGlowForward;
    private SpriteRenderer leftThrusterGlowBackward;
    private SpriteRenderer rightThrusterGlowForward;
    private SpriteRenderer rightThrusterGlowBackward;

    void Start()
    {
        if (shipController == null)
        {
            shipController = GetComponent<LargeShipController>();
        }

        CreateThrusterVisuals();
        Debug.Log("✓ Улучшенная визуализация двигателей большого корабля создана");
    }

    void Update()
    {
        if (shipController == null) return;

        UpdateFlameEffects();
        UpdateThrusterGlow();
    }

    void CreateThrusterVisuals()
    {
        GameObject thrustersParent = new GameObject("LargeShipThrusters");
        thrustersParent.transform.SetParent(transform);
        thrustersParent.transform.localPosition = Vector3.zero;

        // ГЛАВНЫЙ ДВИГАТЕЛЬ
        mainThruster = CreateMainThruster(
            "MainThruster",
            new Vector2(0, -1.4f),
            mainThrusterSize,
            thrustersParent.transform,
            out mainThrusterGlow,
            out mainThrusterFlame
        );

        // ЛЕВЫЙ УПРАВЛЯЮЩИЙ ДВИГАТЕЛЬ
        leftThruster = CreateControlThruster(
            "LeftThruster",
            new Vector2(-shipController.controlThrusterDistance * 0.5f, -1.1f),
            controlThrusterSize,
            thrustersParent.transform,
            out leftThrusterGlowForward,
            out leftThrusterGlowBackward,
            out leftThrusterFlameForward,
            out leftThrusterFlameBackward
        );

        // ПРАВЫЙ УПРАВЛЯЮЩИЙ ДВИГАТЕЛЬ
        rightThruster = CreateControlThruster(
            "RightThruster",
            new Vector2(shipController.controlThrusterDistance * 0.5f, -1.1f),
            controlThrusterSize,
            thrustersParent.transform,
            out rightThrusterGlowForward,
            out rightThrusterGlowBackward,
            out rightThrusterFlameForward,
            out rightThrusterFlameBackward
        );
    }

    /// <summary>
    /// Создаёт главный двигатель с детализированным соплом
    /// </summary>
    Transform CreateMainThruster(
        string name,
        Vector2 localPosition,
        Vector2 size,
        Transform parent,
        out SpriteRenderer glowRenderer,
        out ParticleSystem particleSystem)
    {
        GameObject thruster = new GameObject(name);
        thruster.transform.SetParent(parent);
        thruster.transform.localPosition = localPosition;

        // Внешний кожух сопла
        GameObject outerNozzle = new GameObject("OuterNozzle");
        outerNozzle.transform.SetParent(thruster.transform);
        SpriteRenderer outerSprite = outerNozzle.AddComponent<SpriteRenderer>();
        outerSprite.sprite = CreateDetailedNozzle(size, true);
        outerSprite.color = nozzleColor;
        outerSprite.sortingOrder = -3;

        // Внутреннее сопло
        GameObject innerNozzle = new GameObject("InnerNozzle");
        innerNozzle.transform.SetParent(thruster.transform);
        SpriteRenderer innerSprite = innerNozzle.AddComponent<SpriteRenderer>();
        innerSprite.sprite = CreateDetailedNozzle(size * 0.75f, false);
        innerSprite.color = new Color(nozzleColor.r * 0.7f, nozzleColor.g * 0.7f, nozzleColor.b * 0.7f);
        innerSprite.sortingOrder = -2;

        // Обод сопла
        GameObject nozzleRim = new GameObject("NozzleRim");
        nozzleRim.transform.SetParent(thruster.transform);
        nozzleRim.transform.localPosition = new Vector3(0, -size.y * 0.02f, 0);
        SpriteRenderer rimSprite = nozzleRim.AddComponent<SpriteRenderer>();
        rimSprite.sprite = CreateCircleSprite(size.x * 1.1f);
        rimSprite.color = nozzleRimColor;
        rimSprite.sortingOrder = -4;

        // Свечение
        GameObject glowObj = new GameObject("Glow");
        glowObj.transform.SetParent(thruster.transform);
        glowObj.transform.localPosition = new Vector3(0, -size.y * 0.4f, 0);
        glowRenderer = glowObj.AddComponent<SpriteRenderer>();
        glowRenderer.sprite = CreateCircleSprite(size.x * 0.9f);
        glowRenderer.color = new Color(nozzleGlowColor.r, nozzleGlowColor.g, nozzleGlowColor.b, 0f);
        glowRenderer.sortingOrder = -1;

        // Пламя
        GameObject flameObj = new GameObject("Flame");
        flameObj.transform.SetParent(thruster.transform);
        flameObj.transform.localPosition = new Vector3(0, -size.y * 1.1f, 0);
        particleSystem = flameObj.AddComponent<ParticleSystem>();
        ConfigureFlameParticles(particleSystem, size, 90);
        SetFlameColor(particleSystem, mainFlameColor);

        return thruster.transform;
    }

    /// <summary>
    /// Создаёт управляющий двигатель с детализированным двусторонним соплом
    /// </summary>
    Transform CreateControlThruster(
        string name,
        Vector2 localPosition,
        Vector2 size,
        Transform parent,
        out SpriteRenderer glowForward,
        out SpriteRenderer glowBackward,
        out ParticleSystem flameForward,
        out ParticleSystem flameBackward)
    {
        GameObject thruster = new GameObject(name);
        thruster.transform.SetParent(parent);
        thruster.transform.localPosition = localPosition;

        // КОРПУС ДВИГАТЕЛЯ - непрозрачный шестиугольник
        GameObject body = new GameObject("ThrusterBody");
        body.transform.SetParent(thruster.transform);
        SpriteRenderer bodySprite = body.AddComponent<SpriteRenderer>();
        bodySprite.sprite = CreateHexagonSprite(size);
        bodySprite.color = nozzleColor;
        bodySprite.sortingOrder = -3;

        // ВЕРХНЕЕ СОПЛО
        GameObject topNozzle = new GameObject("TopNozzle");
        topNozzle.transform.SetParent(thruster.transform);
        topNozzle.transform.localPosition = new Vector3(0, size.y * 0.45f, 0);
        SpriteRenderer topSprite = topNozzle.AddComponent<SpriteRenderer>();
        topSprite.sprite = CreateConicalNozzle(size * 0.6f);
        topSprite.color = new Color(nozzleColor.r * 0.85f, nozzleColor.g * 0.85f, nozzleColor.b * 0.85f);
        topSprite.sortingOrder = -2;

        // НИЖНЕЕ СОПЛО
        GameObject bottomNozzle = new GameObject("BottomNozzle");
        bottomNozzle.transform.SetParent(thruster.transform);
        bottomNozzle.transform.localPosition = new Vector3(0, -size.y * 0.45f, 0);
        bottomNozzle.transform.localRotation = Quaternion.Euler(0, 0, 180);
        SpriteRenderer bottomSprite = bottomNozzle.AddComponent<SpriteRenderer>();
        bottomSprite.sprite = CreateConicalNozzle(size * 0.6f);
        bottomSprite.color = new Color(nozzleColor.r * 0.85f, nozzleColor.g * 0.85f, nozzleColor.b * 0.85f);
        bottomSprite.sortingOrder = -2;

        // ОБОДЫ
        GameObject topRim = new GameObject("TopRim");
        topRim.transform.SetParent(thruster.transform);
        topRim.transform.localPosition = new Vector3(0, size.y * 0.5f, 0);
        SpriteRenderer topRimSprite = topRim.AddComponent<SpriteRenderer>();
        topRimSprite.sprite = CreateCircleSprite(size.x * 0.7f);
        topRimSprite.color = nozzleRimColor;
        topRimSprite.sortingOrder = -4;

        GameObject bottomRim = new GameObject("BottomRim");
        bottomRim.transform.SetParent(thruster.transform);
        bottomRim.transform.localPosition = new Vector3(0, -size.y * 0.5f, 0);
        SpriteRenderer bottomRimSprite = bottomRim.AddComponent<SpriteRenderer>();
        bottomRimSprite.sprite = CreateCircleSprite(size.x * 0.7f);
        bottomRimSprite.color = nozzleRimColor;
        bottomRimSprite.sortingOrder = -4;

        // СВЕЧЕНИЕ ВВЕРХ
        GameObject glowTopObj = new GameObject("GlowTop");
        glowTopObj.transform.SetParent(thruster.transform);
        glowTopObj.transform.localPosition = new Vector3(0, size.y * 0.5f, 0);
        glowForward = glowTopObj.AddComponent<SpriteRenderer>();
        glowForward.sprite = CreateCircleSprite(size.x * 0.65f);
        glowForward.color = new Color(nozzleGlowColor.r, nozzleGlowColor.g, nozzleGlowColor.b, 0f);
        glowForward.sortingOrder = -1;

        // СВЕЧЕНИЕ ВНИЗ
        GameObject glowBottomObj = new GameObject("GlowBottom");
        glowBottomObj.transform.SetParent(thruster.transform);
        glowBottomObj.transform.localPosition = new Vector3(0, -size.y * 0.5f, 0);
        glowBackward = glowBottomObj.AddComponent<SpriteRenderer>();
        glowBackward.sprite = CreateCircleSprite(size.x * 0.65f);
        glowBackward.color = new Color(nozzleGlowColor.r, nozzleGlowColor.g, nozzleGlowColor.b, 0f);
        glowBackward.sortingOrder = -1;

        // ПЛАМЯ ВВЕРХ
        GameObject flameUpObj = new GameObject("FlameUp");
        flameUpObj.transform.SetParent(thruster.transform);
        flameUpObj.transform.localPosition = new Vector3(0, size.y * 0.75f, 0);
        flameForward = flameUpObj.AddComponent<ParticleSystem>();
        ConfigureFlameParticles(flameForward, size * 0.85f, -90);
        SetFlameColor(flameForward, controlFlameColor);

        // ПЛАМЯ ВНИЗ
        GameObject flameDownObj = new GameObject("FlameDown");
        flameDownObj.transform.SetParent(thruster.transform);
        flameDownObj.transform.localPosition = new Vector3(0, -size.y * 0.75f, 0);
        flameBackward = flameDownObj.AddComponent<ParticleSystem>();
        ConfigureFlameParticles(flameBackward, size * 0.85f, 90);
        SetFlameColor(flameBackward, controlFlameColor);

        // ДЕКОРАТИВНЫЕ ДЕТАЛИ
        // Болты/крепления
        for (int i = -1; i <= 1; i += 2)
        {
            GameObject bolt = new GameObject($"Bolt{i}");
            bolt.transform.SetParent(thruster.transform);
            bolt.transform.localPosition = new Vector3(i * size.x * 0.35f, 0, 0);
            SpriteRenderer boltSprite = bolt.AddComponent<SpriteRenderer>();
            boltSprite.sprite = CreateCircleSprite(size.x * 0.08f);
            boltSprite.color = nozzleRimColor;
            boltSprite.sortingOrder = -2;
        }

        return thruster.transform;
    }

    void ConfigureFlameParticles(ParticleSystem ps, Vector2 size, float rotation)
    {
        var main = ps.main;
        main.startLifetime = 0.35f;
        main.startSpeed = 3.5f;
        main.startSize = size.x * 1.3f;
        main.maxParticles = 80;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = 0;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 14f;
        shape.radius = size.x * 0.35f;
        shape.rotation = new Vector3(rotation, 0, 0);

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve curve = new AnimationCurve();
        curve.AddKey(0f, 0.6f);
        curve.AddKey(0.3f, 1.1f);
        curve.AddKey(1f, 0.3f);
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, curve);

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(new Color(1f, 0.9f, 0.7f), 0.3f),
                new GradientColorKey(new Color(1f, 0.5f, 0.3f), 0.7f),
                new GradientColorKey(Color.white, 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0.95f, 0.5f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.material = new Material(Shader.Find("Particles/Standard Unlit"));
        renderer.sortingOrder = 5;

        ps.Stop();
    }

    void SetFlameColor(ParticleSystem ps, Color color)
    {
        var main = ps.main;
        main.startColor = color;
    }

    void UpdateFlameEffects()
    {
        UpdateSingleFlame(mainThrusterFlame, shipController.MainThrustInput);
        UpdateSingleFlame(leftThrusterFlameForward, shipController.LeftForwardThrust);
        UpdateSingleFlame(leftThrusterFlameBackward, shipController.LeftBackwardThrust);
        UpdateSingleFlame(rightThrusterFlameForward, shipController.RightForwardThrust);
        UpdateSingleFlame(rightThrusterFlameBackward, shipController.RightBackwardThrust);
    }

    void UpdateSingleFlame(ParticleSystem ps, float thrust)
    {
        if (ps == null) return;

        if (thrust > 0.01f)
        {
            if (!ps.isPlaying) ps.Play();
            var emission = ps.emission;
            emission.rateOverTime = thrust * maxFlameIntensity * 100f;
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

    void UpdateSingleGlow(SpriteRenderer glow, float thrust)
    {
        if (glow == null) return;
        Color c = glow.color;
        c.a = Mathf.Lerp(c.a, thrust * nozzleGlowColor.a, Time.deltaTime * 12f);
        glow.color = c;
    }

    // ==================== SPRITE CREATION ====================

    Sprite CreateDetailedNozzle(Vector2 size, bool isOuter)
    {
        int width = 48, height = 48;
        Texture2D tex = new Texture2D(width, height);
        Color[] pixels = new Color[width * height];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.clear;

        for (int y = 0; y < height; y++)
        {
            float t = (float)y / height;
            float w = Mathf.Lerp(0.5f, 1.0f, Mathf.Pow(t, 0.7f));
            int left = Mathf.RoundToInt((width / 2) - (width * w / 2));
            int right = Mathf.RoundToInt((width / 2) + (width * w / 2));
            
            for (int x = left; x < right; x++)
            {
                if (x >= 0 && x < width)
                {
                    // Добавляем текстуру - вертикальные линии
                    if (isOuter && x % 4 == 0)
                        pixels[y * width + x] = new Color(1, 1, 1, 0.7f);
                    else
                        pixels[y * width + x] = Color.white;
                }
            }
        }

        tex.SetPixels(pixels);
        tex.filterMode = FilterMode.Point;
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, width, height), Vector2.one * 0.5f, 48f / size.y);
    }

    Sprite CreateHexagonSprite(Vector2 size)
    {
        int res = 48;
        Texture2D tex = new Texture2D(res, res);
        Color[] pixels = new Color[res * res];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.clear;

        int cx = res / 2, cy = res / 2;
        float radius = res * 0.4f;
        
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                int dx = x - cx;
                int dy = y - cy;
                float angle = Mathf.Atan2(dy, dx);
                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                
                float sectorAngle = Mathf.PI / 3f;
                float maxDistance = radius / Mathf.Cos(Mathf.PI / 6f);
                
                if (distance <= maxDistance * 0.9f)
                    pixels[y * res + x] = Color.white;
            }
        }

        tex.SetPixels(pixels);
        tex.filterMode = FilterMode.Bilinear;
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, res, res), Vector2.one * 0.5f, res / size.y);
    }

    Sprite CreateConicalNozzle(Vector2 size)
    {
        int width = 32, height = 24;
        Texture2D tex = new Texture2D(width, height);
        Color[] pixels = new Color[width * height];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.clear;

        for (int y = 0; y < height; y++)
        {
            float t = (float)y / height;
            float w = Mathf.Lerp(0.4f, 0.9f, t);
            int left = Mathf.RoundToInt((width / 2) - (width * w / 2));
            int right = Mathf.RoundToInt((width / 2) + (width * w / 2));
            
            for (int x = left; x < right; x++)
                if (x >= 0 && x < width) pixels[y * width + x] = Color.white;
        }

        tex.SetPixels(pixels);
        tex.filterMode = FilterMode.Point;
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, width, height), Vector2.one * 0.5f, 32f / size.y);
    }

    Sprite CreateCircleSprite(float diameter)
    {
        int size = 32;
        Texture2D tex = new Texture2D(size, size);
        Color[] pixels = new Color[size * size];
        float r = size / 2f;
        Vector2 center = new Vector2(r, r);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);
                if (dist < r)
                {
                    float alpha = Mathf.Pow(1f - (dist / r), 2.2f);
                    pixels[y * size + x] = new Color(1, 1, 1, alpha);
                }
                else pixels[y * size + x] = Color.clear;
            }
        }

        tex.SetPixels(pixels);
        tex.filterMode = FilterMode.Bilinear;
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), Vector2.one * 0.5f, size / diameter);
    }
}