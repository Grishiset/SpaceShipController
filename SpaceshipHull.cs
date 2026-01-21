using UnityEngine;
using System.Collections.Generic;

public class ImprovedSpaceshipHull : MonoBehaviour
{
    [Header("Тип корабля")]
    public ShipType shipType = ShipType.Fighter;
    
    [Header("Размеры")]
    public Vector2 shipSize = new Vector2(1f, 1.5f);
    
    [Header("Цветовая схема")]
    public Color primaryColor = new Color(0.15f, 0.2f, 0.3f); // Темный корпус
    public Color secondaryColor = new Color(0.25f, 0.3f, 0.4f); // Светлее
    public Color accentColor = new Color(0.4f, 0.6f, 0.9f); // Синие акценты
    public Color panelLineColor = new Color(0.05f, 0.05f, 0.1f, 0.6f); // Темные линии
    
    [Header("Детали")]
    public bool addPanelLines = true;
    public bool addNavigationLights = true;
    public bool addEngineGlow = true;
    public bool addAntenna = true;
    
    [Header("Анимация")]
    public bool animateLights = true;
    public float lightBlinkSpeed = 1.5f;

    public enum ShipType
    {
        Fighter,    // Истребитель - острый, агрессивный
        Cruiser,    // Крейсер - массивный, мощный
        Shuttle,    // Шаттл - утилитарный, коробчатый
        Interceptor // Перехватчик - очень острый, быстрый
    }

    private List<SpriteRenderer> navigationLights = new List<SpriteRenderer>();
    private float lightTimer = 0f;

    void Start()
    {
        GenerateHull();
    }

    void Update()
    {
        if (animateLights && navigationLights.Count > 0)
        {
            AnimateNavigationLights();
        }
    }

    void GenerateHull()
    {
        // Очистка старых элементов
        foreach (Transform child in transform)
        {
            if (child.name == "Hull") Destroy(child.gameObject);
        }

        GameObject hullParent = new GameObject("Hull");
        hullParent.transform.SetParent(transform);
        hullParent.transform.localPosition = Vector3.zero;
        hullParent.transform.localRotation = Quaternion.identity;

        switch (shipType)
        {
            case ShipType.Fighter:
                CreateFighterHull(hullParent.transform);
                break;
            case ShipType.Cruiser:
                CreateCruiserHull(hullParent.transform);
                break;
            case ShipType.Shuttle:
                CreateShuttleHull(hullParent.transform);
                break;
            case ShipType.Interceptor:
                CreateInterceptorHull(hullParent.transform);
                break;
        }

        Debug.Log($"✓ Улучшенный корпус корабля создан: {shipType}");
    }

    /// <summary>
    /// Истребитель - классический дизайн с крыльями
    /// </summary>
    void CreateFighterHull(Transform parent)
    {
        // ОСНОВНОЙ КОРПУС - вытянутый фюзеляж
        CreatePart("MainFuselage", parent, Vector3.zero, 
            new Vector2(shipSize.x * 0.4f, shipSize.y), 
            primaryColor, -10, ShapeType.RoundedRect);

        // НОСОВАЯ ЧАСТЬ - острый нос
        CreatePart("Nose", parent, new Vector3(0, shipSize.y * 0.4f, 0),
            new Vector2(shipSize.x * 0.3f, shipSize.y * 0.3f),
            secondaryColor, -9, ShapeType.Triangle);

        // КАБИНА
        CreatePart("Cockpit", parent, new Vector3(0, shipSize.y * 0.25f, 0),
            new Vector2(shipSize.x * 0.25f, shipSize.y * 0.15f),
            new Color(0.2f, 0.4f, 0.7f, 0.7f), -8, ShapeType.Capsule);

        // КРЫЛЬЯ - характерная деталь истребителя
        // Левое крыло
        CreatePart("LeftWing", parent, new Vector3(-shipSize.x * 0.35f, shipSize.y * 0.05f, 0),
            new Vector2(shipSize.x * 0.35f, shipSize.y * 0.4f),
            primaryColor, -11, ShapeType.Wing);
        
        // Правое крыло
        GameObject rightWing = CreatePart("RightWing", parent, new Vector3(shipSize.x * 0.35f, shipSize.y * 0.05f, 0),
            new Vector2(shipSize.x * 0.35f, shipSize.y * 0.4f),
            primaryColor, -11, ShapeType.Wing);
        rightWing.transform.localScale = new Vector3(-1, 1, 1); // Отзеркалить

        // ХВОСТОВОЕ ОПЕРЕНИЕ
        CreatePart("TailFin", parent, new Vector3(0, -shipSize.y * 0.35f, 0),
            new Vector2(shipSize.x * 0.2f, shipSize.y * 0.2f),
            secondaryColor, -9, ShapeType.Triangle);

        // ДЕТАЛИ
        if (addPanelLines)
        {
            // Центральная линия
            CreatePart("CenterLine", parent, Vector3.zero,
                new Vector2(shipSize.x * 0.02f, shipSize.y * 0.7f),
                panelLineColor, -7, ShapeType.Rectangle);
            
            // Горизонтальные швы
            CreatePart("PanelSeam1", parent, new Vector3(0, shipSize.y * 0.1f, 0),
                new Vector2(shipSize.x * 0.35f, shipSize.y * 0.015f),
                panelLineColor, -7, ShapeType.Rectangle);
            CreatePart("PanelSeam2", parent, new Vector3(0, -shipSize.y * 0.15f, 0),
                new Vector2(shipSize.x * 0.35f, shipSize.y * 0.015f),
                panelLineColor, -7, ShapeType.Rectangle);
        }

        // СВЕЧЕНИЕ ДВИГАТЕЛЕЙ
        if (addEngineGlow)
        {
            CreatePart("EngineGlowLeft", parent, new Vector3(-shipSize.x * 0.15f, -shipSize.y * 0.45f, 0),
                new Vector2(shipSize.x * 0.12f, shipSize.y * 0.08f),
                new Color(0.3f, 0.6f, 1f, 0.6f), -8, ShapeType.Circle);
            CreatePart("EngineGlowRight", parent, new Vector3(shipSize.x * 0.15f, -shipSize.y * 0.45f, 0),
                new Vector2(shipSize.x * 0.12f, shipSize.y * 0.08f),
                new Color(0.3f, 0.6f, 1f, 0.6f), -8, ShapeType.Circle);
        }

        // НАВИГАЦИОННЫЕ ОГНИ
        if (addNavigationLights)
        {
            // Красный - левый борт
            var leftLight = CreatePart("NavLightLeft", parent, new Vector3(-shipSize.x * 0.6f, shipSize.y * 0.05f, 0),
                new Vector2(shipSize.x * 0.08f, shipSize.x * 0.08f),
                new Color(1f, 0.2f, 0.2f, 0.8f), -6, ShapeType.Circle);
            navigationLights.Add(leftLight.GetComponent<SpriteRenderer>());

            // Зеленый - правый борт
            var rightLight = CreatePart("NavLightRight", parent, new Vector3(shipSize.x * 0.6f, shipSize.y * 0.05f, 0),
                new Vector2(shipSize.x * 0.08f, shipSize.x * 0.08f),
                new Color(0.2f, 1f, 0.2f, 0.8f), -6, ShapeType.Circle);
            navigationLights.Add(rightLight.GetComponent<SpriteRenderer>());

            // Белый - хвост
            var tailLight = CreatePart("NavLightTail", parent, new Vector3(0, -shipSize.y * 0.48f, 0),
                new Vector2(shipSize.x * 0.06f, shipSize.x * 0.06f),
                new Color(1f, 1f, 1f, 0.9f), -6, ShapeType.Circle);
            navigationLights.Add(tailLight.GetComponent<SpriteRenderer>());
        }

        // АНТЕННА
        if (addAntenna)
        {
            CreatePart("Antenna", parent, new Vector3(shipSize.x * 0.1f, shipSize.y * 0.15f, 0),
                new Vector2(shipSize.x * 0.02f, shipSize.y * 0.1f),
                accentColor, -7, ShapeType.Rectangle);
        }
    }

    /// <summary>
    /// Крейсер - массивный военный корабль
    /// </summary>
    void CreateCruiserHull(Transform parent)
    {
        // ОСНОВНОЙ КОРПУС - широкий, массивный
        CreatePart("MainHull", parent, Vector3.zero,
            new Vector2(shipSize.x, shipSize.y * 0.8f),
            primaryColor, -10, ShapeType.Hexagon);

        // ПЕРЕДНЯЯ СЕКЦИЯ
        CreatePart("BowSection", parent, new Vector3(0, shipSize.y * 0.3f, 0),
            new Vector2(shipSize.x * 0.8f, shipSize.y * 0.35f),
            secondaryColor, -9, ShapeType.Pentagon);

        // КОМАНДНЫЙ МОСТИК
        CreatePart("Bridge", parent, new Vector3(0, shipSize.y * 0.2f, 0),
            new Vector2(shipSize.x * 0.4f, shipSize.y * 0.18f),
            secondaryColor, -8, ShapeType.RoundedRect);

        // ОКНА МОСТИКА
        float windowSpacing = shipSize.x * 0.12f;
        for (int i = -1; i <= 1; i++)
        {
            CreatePart($"BridgeWindow{i}", parent, new Vector3(i * windowSpacing, shipSize.y * 0.2f, 0),
                new Vector2(shipSize.x * 0.08f, shipSize.y * 0.08f),
                new Color(0.3f, 0.5f, 0.8f, 0.7f), -7, ShapeType.Rectangle);
        }

        // БОКОВЫЕ МОДУЛИ (характерная деталь крупных кораблей)
        CreatePart("LeftModule", parent, new Vector3(-shipSize.x * 0.45f, -shipSize.y * 0.05f, 0),
            new Vector2(shipSize.x * 0.2f, shipSize.y * 0.5f),
            new Color(primaryColor.r * 0.9f, primaryColor.g * 0.9f, primaryColor.b * 0.9f), 
            -11, ShapeType.RoundedRect);
        CreatePart("RightModule", parent, new Vector3(shipSize.x * 0.45f, -shipSize.y * 0.05f, 0),
            new Vector2(shipSize.x * 0.2f, shipSize.y * 0.5f),
            new Color(primaryColor.r * 0.9f, primaryColor.g * 0.9f, primaryColor.b * 0.9f),
            -11, ShapeType.RoundedRect);

        // ПАНЕЛЬНЫЕ ЛИНИИ
        if (addPanelLines)
        {
            // Горизонтальные швы
            CreatePart("HullSeam1", parent, new Vector3(0, shipSize.y * 0.08f, 0),
                new Vector2(shipSize.x * 0.7f, shipSize.y * 0.02f),
                panelLineColor, -7, ShapeType.Rectangle);
            CreatePart("HullSeam2", parent, new Vector3(0, -shipSize.y * 0.15f, 0),
                new Vector2(shipSize.x * 0.8f, shipSize.y * 0.02f),
                panelLineColor, -7, ShapeType.Rectangle);
            
            // Вертикальные секции
            CreatePart("VerticalSeam1", parent, new Vector3(-shipSize.x * 0.2f, 0, 0),
                new Vector2(shipSize.x * 0.015f, shipSize.y * 0.6f),
                panelLineColor, -7, ShapeType.Rectangle);
            CreatePart("VerticalSeam2", parent, new Vector3(shipSize.x * 0.2f, 0, 0),
                new Vector2(shipSize.x * 0.015f, shipSize.y * 0.6f),
                panelLineColor, -7, ShapeType.Rectangle);
        }

        // ЭНЕРГЕТИЧЕСКИЕ ПОЛОСЫ (sci-fi деталь)
        if (addEngineGlow)
        {
            CreatePart("PowerStripe1", parent, new Vector3(0, -shipSize.y * 0.25f, 0),
                new Vector2(shipSize.x * 0.6f, shipSize.y * 0.025f),
                accentColor, -7, ShapeType.Rectangle);
            CreatePart("PowerStripe2", parent, new Vector3(0, -shipSize.y * 0.35f, 0),
                new Vector2(shipSize.x * 0.55f, shipSize.y * 0.02f),
                new Color(accentColor.r, accentColor.g, accentColor.b, accentColor.a * 0.7f),
                -7, ShapeType.Rectangle);
        }

        // НАВИГАЦИОННЫЕ ОГНИ
        if (addNavigationLights)
        {
            var light1 = CreatePart("NavLight1", parent, new Vector3(-shipSize.x * 0.48f, shipSize.y * 0.2f, 0),
                new Vector2(shipSize.x * 0.05f, shipSize.x * 0.05f),
                new Color(1f, 0.3f, 0.3f, 0.8f), -6, ShapeType.Circle);
            navigationLights.Add(light1.GetComponent<SpriteRenderer>());

            var light2 = CreatePart("NavLight2", parent, new Vector3(shipSize.x * 0.48f, shipSize.y * 0.2f, 0),
                new Vector2(shipSize.x * 0.05f, shipSize.x * 0.05f),
                new Color(0.3f, 1f, 0.3f, 0.8f), -6, ShapeType.Circle);
            navigationLights.Add(light2.GetComponent<SpriteRenderer>());
        }

        // АНТЕННЫ
        if (addAntenna)
        {
            CreatePart("Antenna1", parent, new Vector3(-shipSize.x * 0.15f, shipSize.y * 0.3f, 0),
                new Vector2(shipSize.x * 0.015f, shipSize.y * 0.08f),
                accentColor, -7, ShapeType.Rectangle);
            CreatePart("Antenna2", parent, new Vector3(shipSize.x * 0.15f, shipSize.y * 0.3f, 0),
                new Vector2(shipSize.x * 0.015f, shipSize.y * 0.08f),
                accentColor, -7, ShapeType.Rectangle);
        }
    }

    /// <summary>
    /// Шаттл - утилитарный, коробчатый дизайн
    /// </summary>
    void CreateShuttleHull(Transform parent)
    {
        // ОСНОВНОЙ КОРПУС - коробка с закругленными краями
        CreatePart("MainBody", parent, Vector3.zero,
            new Vector2(shipSize.x * 0.7f, shipSize.y),
            primaryColor, -10, ShapeType.RoundedRect);

        // ПЕРЕДНЯЯ КАБИНА
        CreatePart("Cockpit", parent, new Vector3(0, shipSize.y * 0.35f, 0),
            new Vector2(shipSize.x * 0.6f, shipSize.y * 0.25f),
            secondaryColor, -9, ShapeType.Capsule);

        // БОЛЬШОЕ ОКНО
        CreatePart("CockpitWindow", parent, new Vector3(0, shipSize.y * 0.38f, 0),
            new Vector2(shipSize.x * 0.45f, shipSize.y * 0.15f),
            new Color(0.25f, 0.45f, 0.7f, 0.6f), -8, ShapeType.RoundedRect);

        // ГРУЗОВЫЕ ОТСЕКИ (характерно для шаттлов)
        CreatePart("CargoSection1", parent, new Vector3(0, -shipSize.y * 0.1f, 0),
            new Vector2(shipSize.x * 0.65f, shipSize.y * 0.3f),
            new Color(primaryColor.r * 1.1f, primaryColor.g * 1.1f, primaryColor.b * 1.1f),
            -9, ShapeType.Rectangle);

        // ПОСАДОЧНЫЕ ОПОРЫ
        CreatePart("LandingGearLeft", parent, new Vector3(-shipSize.x * 0.3f, -shipSize.y * 0.45f, 0),
            new Vector2(shipSize.x * 0.08f, shipSize.y * 0.08f),
            secondaryColor, -9, ShapeType.Rectangle);
        CreatePart("LandingGearRight", parent, new Vector3(shipSize.x * 0.3f, -shipSize.y * 0.45f, 0),
            new Vector2(shipSize.x * 0.08f, shipSize.y * 0.08f),
            secondaryColor, -9, ShapeType.Rectangle);

        // ПАНЕЛЬНЫЕ ЛИНИИ
        if (addPanelLines)
        {
            // Горизонтальные швы (как у реальных шаттлов)
            for (int i = -2; i <= 2; i++)
            {
                if (i == 0) continue;
                CreatePart($"PanelLine{i}", parent, new Vector3(0, i * shipSize.y * 0.15f, 0),
                    new Vector2(shipSize.x * 0.65f, shipSize.y * 0.015f),
                    panelLineColor, -7, ShapeType.Rectangle);
            }
        }

        // ОГНИ
        if (addNavigationLights)
        {
            var light1 = CreatePart("NavLight1", parent, new Vector3(-shipSize.x * 0.35f, shipSize.y * 0.3f, 0),
                new Vector2(shipSize.x * 0.06f, shipSize.x * 0.06f),
                new Color(1f, 0.4f, 0.4f, 0.8f), -6, ShapeType.Circle);
            navigationLights.Add(light1.GetComponent<SpriteRenderer>());

            var light2 = CreatePart("NavLight2", parent, new Vector3(shipSize.x * 0.35f, shipSize.y * 0.3f, 0),
                new Vector2(shipSize.x * 0.06f, shipSize.x * 0.06f),
                new Color(0.4f, 1f, 0.4f, 0.8f), -6, ShapeType.Circle);
            navigationLights.Add(light2.GetComponent<SpriteRenderer>());
        }
    }

    /// <summary>
    /// Перехватчик - очень острый и быстрый
    /// </summary>
    void CreateInterceptorHull(Transform parent)
    {
        // ОСНОВНОЙ КОРПУС - тонкий и длинный
        CreatePart("MainFuselage", parent, Vector3.zero,
            new Vector2(shipSize.x * 0.3f, shipSize.y * 1.1f),
            primaryColor, -10, ShapeType.RoundedRect);

        // ОЧЕНЬ ОСТРЫЙ НОС
        CreatePart("SharpNose", parent, new Vector3(0, shipSize.y * 0.5f, 0),
            new Vector2(shipSize.x * 0.25f, shipSize.y * 0.35f),
            secondaryColor, -9, ShapeType.Triangle);

        // МАЛЕНЬКАЯ КАБИНА
        CreatePart("Cockpit", parent, new Vector3(0, shipSize.y * 0.3f, 0),
            new Vector2(shipSize.x * 0.2f, shipSize.y * 0.12f),
            new Color(0.3f, 0.5f, 0.8f, 0.7f), -8, ShapeType.Capsule);

        // ТОНКИЕ КРЫЛЬЯ
        CreatePart("LeftWing", parent, new Vector3(-shipSize.x * 0.3f, shipSize.y * 0.1f, 0),
            new Vector2(shipSize.x * 0.25f, shipSize.y * 0.3f),
            primaryColor, -11, ShapeType.Wing);
        
        GameObject rightWing = CreatePart("RightWing", parent, new Vector3(shipSize.x * 0.3f, shipSize.y * 0.1f, 0),
            new Vector2(shipSize.x * 0.25f, shipSize.y * 0.3f),
            primaryColor, -11, ShapeType.Wing);
        rightWing.transform.localScale = new Vector3(-1, 1, 1);

        // СТАБИЛИЗАТОРЫ
        CreatePart("Stabilizer1", parent, new Vector3(-shipSize.x * 0.12f, -shipSize.y * 0.4f, 0),
            new Vector2(shipSize.x * 0.15f, shipSize.y * 0.15f),
            secondaryColor, -9, ShapeType.Triangle);
        CreatePart("Stabilizer2", parent, new Vector3(shipSize.x * 0.12f, -shipSize.y * 0.4f, 0),
            new Vector2(shipSize.x * 0.15f, shipSize.y * 0.15f),
            secondaryColor, -9, ShapeType.Triangle);

        // АКЦЕНТНЫЕ ПОЛОСЫ
        CreatePart("AccentStripe", parent, new Vector3(0, shipSize.y * 0.05f, 0),
            new Vector2(shipSize.x * 0.25f, shipSize.y * 0.02f),
            accentColor, -7, ShapeType.Rectangle);

        // ДВИГАТЕЛИ
        if (addEngineGlow)
        {
            CreatePart("EngineGlow1", parent, new Vector3(-shipSize.x * 0.08f, -shipSize.y * 0.5f, 0),
                new Vector2(shipSize.x * 0.1f, shipSize.y * 0.08f),
                new Color(0.4f, 0.7f, 1f, 0.7f), -8, ShapeType.Circle);
            CreatePart("EngineGlow2", parent, new Vector3(shipSize.x * 0.08f, -shipSize.y * 0.5f, 0),
                new Vector2(shipSize.x * 0.1f, shipSize.y * 0.08f),
                new Color(0.4f, 0.7f, 1f, 0.7f), -8, ShapeType.Circle);
        }

        // ОГНИ
        if (addNavigationLights)
        {
            var light = CreatePart("NavLight", parent, new Vector3(0, shipSize.y * 0.55f, 0),
                new Vector2(shipSize.x * 0.05f, shipSize.x * 0.05f),
                new Color(1f, 1f, 1f, 0.9f), -6, ShapeType.Circle);
            navigationLights.Add(light.GetComponent<SpriteRenderer>());
        }
    }

    // ============ ВСПОМОГАТЕЛЬНЫЕ ФУНКЦИИ ============

    enum ShapeType
    {
        Rectangle,
        RoundedRect,
        Triangle,
        Pentagon,
        Hexagon,
        Circle,
        Capsule,
        Wing
    }

    GameObject CreatePart(string name, Transform parent, Vector3 localPos, Vector2 size, 
        Color color, int sortingOrder, ShapeType shape)
    {
        GameObject part = new GameObject(name);
        part.transform.SetParent(parent);
        part.transform.localPosition = localPos;

        SpriteRenderer sr = part.AddComponent<SpriteRenderer>();
        sr.sprite = CreateShapeSprite(shape, size);
        sr.color = color;
        sr.sortingOrder = sortingOrder;

        return part;
    }

    Sprite CreateShapeSprite(ShapeType shape, Vector2 size)
    {
        int resolution = 64;
        Texture2D tex = new Texture2D(resolution, resolution);
        Color[] pixels = new Color[resolution * resolution];

        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = Color.clear;

        int cx = resolution / 2;
        int cy = resolution / 2;

        switch (shape)
        {
            case ShapeType.Rectangle:
                DrawRectangle(pixels, resolution, cx, cy, 0.8f, 0.8f);
                break;
            case ShapeType.RoundedRect:
                DrawRoundedRectangle(pixels, resolution, cx, cy, 0.8f, 0.8f, 0.15f);
                break;
            case ShapeType.Triangle:
                DrawTriangle(pixels, resolution, cx, cy);
                break;
            case ShapeType.Pentagon:
                DrawPolygon(pixels, resolution, cx, cy, 5);
                break;
            case ShapeType.Hexagon:
                DrawPolygon(pixels, resolution, cx, cy, 6);
                break;
            case ShapeType.Circle:
                DrawCircle(pixels, resolution, cx, cy);
                break;
            case ShapeType.Capsule:
                DrawCapsule(pixels, resolution, cx, cy);
                break;
            case ShapeType.Wing:
                DrawWing(pixels, resolution, cx, cy);
                break;
        }

        tex.SetPixels(pixels);
        tex.filterMode = FilterMode.Bilinear;
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, resolution, resolution), 
            Vector2.one * 0.5f, resolution / Mathf.Max(size.x, size.y));
    }

    void DrawRectangle(Color[] pixels, int res, int cx, int cy, float widthRatio, float heightRatio)
    {
        int halfW = (int)(res * widthRatio * 0.5f);
        int halfH = (int)(res * heightRatio * 0.5f);
        
        for (int y = cy - halfH; y < cy + halfH; y++)
        {
            for (int x = cx - halfW; x < cx + halfW; x++)
            {
                if (x >= 0 && x < res && y >= 0 && y < res)
                    pixels[y * res + x] = Color.white;
            }
        }
    }

    void DrawRoundedRectangle(Color[] pixels, int res, int cx, int cy, float widthRatio, float heightRatio, float cornerRadius)
    {
        int halfW = (int)(res * widthRatio * 0.5f);
        int halfH = (int)(res * heightRatio * 0.5f);
        float radius = res * cornerRadius;
        
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                int dx = x - cx;
                int dy = y - cy;
                
                // Проверяем, находится ли точка внутри прямоугольника
                if (Mathf.Abs(dx) <= halfW && Mathf.Abs(dy) <= halfH)
                {
                    // Проверяем углы
                    if (Mathf.Abs(dx) > halfW - radius && Mathf.Abs(dy) > halfH - radius)
                    {
                        float cornerX = Mathf.Sign(dx) * (halfW - radius);
                        float cornerY = Mathf.Sign(dy) * (halfH - radius);
                        float dist = Mathf.Sqrt((dx - cornerX) * (dx - cornerX) + (dy - cornerY) * (dy - cornerY));
                        
                        if (dist <= radius)
                            pixels[y * res + x] = Color.white;
                    }
                    else
                    {
                        pixels[y * res + x] = Color.white;
                    }
                }
            }
        }
    }

    void DrawTriangle(Color[] pixels, int res, int cx, int cy)
    {
        int baseY = (int)(res * 0.85f);
        int topY = (int)(res * 0.15f);
        
        for (int y = topY; y < baseY; y++)
        {
            float t = (float)(y - topY) / (baseY - topY);
            int halfWidth = (int)(res * 0.35f * t);
            
            for (int x = cx - halfWidth; x <= cx + halfWidth; x++)
            {
                if (x >= 0 && x < res && y >= 0 && y < res)
                    pixels[y * res + x] = Color.white;
            }
        }
    }

    void DrawPolygon(Color[] pixels, int res, int cx, int cy, int sides)
    {
        float radius = res * 0.4f;
        
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                if (IsInsidePolygon(x - cx, y - cy, radius, sides))
                    pixels[y * res + x] = Color.white;
            }
        }
    }

    bool IsInsidePolygon(float x, float y, float radius, int sides)
    {
        float angle = Mathf.Atan2(y, x);
        float distance = Mathf.Sqrt(x * x + y * y);
        float sectorAngle = 2f * Mathf.PI / sides;
        float normalizedAngle = (angle + Mathf.PI) / sectorAngle;
        float cornerAngle = Mathf.Round(normalizedAngle) * sectorAngle - Mathf.PI;
        float maxDistance = radius / Mathf.Cos(Mathf.PI / sides);
        
        return distance <= maxDistance * 0.95f;
    }

    void DrawCircle(Color[] pixels, int res, int cx, int cy)
    {
        float radius = res * 0.4f;
        
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float dx = x - cx;
                float dy = y - cy;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                
                if (dist <= radius)
                {
                    // Soft edge
                    float alpha = 1f - Mathf.Clamp01((dist - radius + 1f) / 1f);
                    pixels[y * res + x] = new Color(1, 1, 1, alpha);
                }
            }
        }
    }

    void DrawCapsule(Color[] pixels, int res, int cx, int cy)
    {
        int halfW = (int)(res * 0.35f);
        int halfH = (int)(res * 0.15f);
        
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                int dx = x - cx;
                int dy = y - cy;
                
                // Центральная часть
                if (Mathf.Abs(dy) <= halfH && Mathf.Abs(dx) <= halfW)
                {
                    pixels[y * res + x] = Color.white;
                }
                // Закругленные концы
                else if (Mathf.Abs(dx) > halfW)
                {
                    float capCenterX = Mathf.Sign(dx) * halfW;
                    float dist = Mathf.Sqrt((dx - capCenterX) * (dx - capCenterX) + dy * dy);
                    
                    if (dist <= halfH)
                        pixels[y * res + x] = Color.white;
                }
            }
        }
    }

    void DrawWing(Color[] pixels, int res, int cx, int cy)
    {
        // Треугольное крыло с закругленной передней кромкой
        for (int y = 0; y < res; y++)
        {
            float t = (float)y / res;
            int wingWidth = (int)(res * 0.7f * (1f - t * t)); // Квадратичное сужение
            
            for (int x = 0; x < wingWidth; x++)
            {
                if (x >= 0 && x < res && y >= 0 && y < res)
                {
                    // Мягкая передняя кромка
                    float edgeFade = Mathf.Clamp01(x / 3f);
                    pixels[y * res + x] = new Color(1, 1, 1, edgeFade);
                }
            }
        }
    }

    void AnimateNavigationLights()
    {
        lightTimer += Time.deltaTime * lightBlinkSpeed;
        
        // Пульсация огней
        float brightness = 0.5f + 0.5f * Mathf.Sin(lightTimer * Mathf.PI);
        
        foreach (SpriteRenderer light in navigationLights)
        {
            if (light != null)
            {
                Color currentColor = light.color;
                currentColor.a = Mathf.Lerp(0.6f, 1f, brightness);
                light.color = currentColor;
            }
        }
    }
}