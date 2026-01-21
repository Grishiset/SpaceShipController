using UnityEngine;

/// <summary>
/// Улучшенный непрозрачный дизайн большого корабля
/// Замените существующий Hull компонент или добавьте новый
/// </summary>
public class ImprovedLargeShipHull : MonoBehaviour
{
    [Header("Размеры")]
    public Vector2 shipSize = new Vector2(3f, 4f);
    
    [Header("Цветовая схема")]
    public Color primaryColor = new Color(0.2f, 0.25f, 0.35f, 1f); // Полностью непрозрачный
    public Color secondaryColor = new Color(0.28f, 0.33f, 0.45f, 1f);
    public Color accentColor = new Color(0.4f, 0.6f, 0.9f, 1f);
    public Color panelLineColor = new Color(0.1f, 0.12f, 0.18f, 1f);
    public Color windowColor = new Color(0.3f, 0.5f, 0.8f, 0.9f);
    
    [Header("Детали")]
    public bool addPanelLines = true;
    public bool addNavigationLights = true;
    public bool addAntenna = true;

    void Start()
    {
        GenerateHull();
    }

    void GenerateHull()
    {
        foreach (Transform child in transform)
        {
            if (child.name == "Hull") Destroy(child.gameObject);
        }

        GameObject hullParent = new GameObject("Hull");
        hullParent.transform.SetParent(transform);
        hullParent.transform.localPosition = Vector3.zero;

        // ОСНОВНОЙ КОРПУС - массивный, непрозрачный
        CreatePart("MainHull", hullParent.transform, Vector3.zero,
            new Vector2(shipSize.x * 0.85f, shipSize.y * 0.75f),
            primaryColor, -15, ShapeType.RoundedHexagon);

        // ПЕРЕДНЯЯ СЕКЦИЯ
        CreatePart("BowSection", hullParent.transform,
            new Vector3(0, shipSize.y * 0.28f, 0),
            new Vector2(shipSize.x * 0.7f, shipSize.y * 0.35f),
            secondaryColor, -14, ShapeType.TrapezoidTop);

        // КОМАНДНЫЙ МОСТИК - выступающий
        CreatePart("Bridge", hullParent.transform,
            new Vector3(0, shipSize.y * 0.18f, 0),
            new Vector2(shipSize.x * 0.35f, shipSize.y * 0.2f),
            secondaryColor, -13, ShapeType.RoundedRect);

        // ОКНА МОСТИКА
        float windowSpacing = shipSize.x * 0.1f;
        for (int i = -2; i <= 2; i++)
        {
            CreatePart($"BridgeWindow{i}", hullParent.transform,
                new Vector3(i * windowSpacing, shipSize.y * 0.18f, 0),
                new Vector2(shipSize.x * 0.06f, shipSize.y * 0.08f),
                windowColor, -12, ShapeType.Rectangle);
        }

        // БОКОВЫЕ МОДУЛИ - массивные
        CreatePart("LeftModule", hullParent.transform,
            new Vector3(-shipSize.x * 0.42f, -shipSize.y * 0.05f, 0),
            new Vector2(shipSize.x * 0.22f, shipSize.y * 0.55f),
            new Color(primaryColor.r * 0.95f, primaryColor.g * 0.95f, primaryColor.b * 0.95f, 1f),
            -16, ShapeType.RoundedRect);

        CreatePart("RightModule", hullParent.transform,
            new Vector3(shipSize.x * 0.42f, -shipSize.y * 0.05f, 0),
            new Vector2(shipSize.x * 0.22f, shipSize.y * 0.55f),
            new Color(primaryColor.r * 0.95f, primaryColor.g * 0.95f, primaryColor.b * 0.95f, 1f),
            -16, ShapeType.RoundedRect);

        // ПАНЕЛЬНЫЕ ЛИНИИ
        if (addPanelLines)
        {
            // Горизонтальные секции
            CreatePart("HullSeam1", hullParent.transform,
                new Vector3(0, shipSize.y * 0.08f, 0),
                new Vector2(shipSize.x * 0.7f, shipSize.y * 0.018f),
                panelLineColor, -11, ShapeType.Rectangle);

            CreatePart("HullSeam2", hullParent.transform,
                new Vector3(0, -shipSize.y * 0.15f, 0),
                new Vector2(shipSize.x * 0.75f, shipSize.y * 0.018f),
                panelLineColor, -11, ShapeType.Rectangle);

            CreatePart("HullSeam3", hullParent.transform,
                new Vector3(0, -shipSize.y * 0.32f, 0),
                new Vector2(shipSize.x * 0.8f, shipSize.y * 0.018f),
                panelLineColor, -11, ShapeType.Rectangle);

            // Вертикальные секции
            CreatePart("VerticalSeam1", hullParent.transform,
                new Vector3(-shipSize.x * 0.18f, 0, 0),
                new Vector2(shipSize.x * 0.012f, shipSize.y * 0.6f),
                panelLineColor, -11, ShapeType.Rectangle);

            CreatePart("VerticalSeam2", hullParent.transform,
                new Vector3(shipSize.x * 0.18f, 0, 0),
                new Vector2(shipSize.x * 0.012f, shipSize.y * 0.6f),
                panelLineColor, -11, ShapeType.Rectangle);
        }

        // ЭНЕРГЕТИЧЕСКИЕ ПОЛОСЫ (акцентные)
        CreatePart("PowerStripe1", hullParent.transform,
            new Vector3(0, -shipSize.y * 0.25f, 0),
            new Vector2(shipSize.x * 0.55f, shipSize.y * 0.025f),
            accentColor, -10, ShapeType.Rectangle);

        CreatePart("PowerStripe2", hullParent.transform,
            new Vector3(0, -shipSize.y * 0.35f, 0),
            new Vector2(shipSize.x * 0.5f, shipSize.y * 0.02f),
            new Color(accentColor.r, accentColor.g, accentColor.b, 0.8f),
            -10, ShapeType.Rectangle);

        // НАВИГАЦИОННЫЕ ОГНИ
        if (addNavigationLights)
        {
            CreatePart("NavLightLeft", hullParent.transform,
                new Vector3(-shipSize.x * 0.52f, shipSize.y * 0.18f, 0),
                new Vector2(shipSize.x * 0.04f, shipSize.x * 0.04f),
                new Color(1f, 0.3f, 0.3f, 1f), -9, ShapeType.Circle);

            CreatePart("NavLightRight", hullParent.transform,
                new Vector3(shipSize.x * 0.52f, shipSize.y * 0.18f, 0),
                new Vector2(shipSize.x * 0.04f, shipSize.x * 0.04f),
                new Color(0.3f, 1f, 0.3f, 1f), -9, ShapeType.Circle);

            CreatePart("NavLightTop", hullParent.transform,
                new Vector3(0, shipSize.y * 0.45f, 0),
                new Vector2(shipSize.x * 0.03f, shipSize.x * 0.03f),
                new Color(1f, 1f, 1f, 1f), -9, ShapeType.Circle);
        }

        // АНТЕННЫ
        if (addAntenna)
        {
            CreatePart("Antenna1", hullParent.transform,
                new Vector3(-shipSize.x * 0.12f, shipSize.y * 0.28f, 0),
                new Vector2(shipSize.x * 0.012f, shipSize.y * 0.1f),
                accentColor, -10, ShapeType.Rectangle);

            CreatePart("Antenna2", hullParent.transform,
                new Vector3(shipSize.x * 0.12f, shipSize.y * 0.28f, 0),
                new Vector2(shipSize.x * 0.012f, shipSize.y * 0.1f),
                accentColor, -10, ShapeType.Rectangle);

            // Кончики антенн
            CreatePart("AntennaTop1", hullParent.transform,
                new Vector3(-shipSize.x * 0.12f, shipSize.y * 0.33f, 0),
                new Vector2(shipSize.x * 0.025f, shipSize.x * 0.025f),
                new Color(accentColor.r, accentColor.g, accentColor.b, 0.9f), -9, ShapeType.Circle);

            CreatePart("AntennaTop2", hullParent.transform,
                new Vector3(shipSize.x * 0.12f, shipSize.y * 0.33f, 0),
                new Vector2(shipSize.x * 0.025f, shipSize.x * 0.025f),
                new Color(accentColor.r, accentColor.g, accentColor.b, 0.9f), -9, ShapeType.Circle);
        }

        Debug.Log("✓ Улучшенный непрозрачный корпус большого корабля создан");
    }

    enum ShapeType
    {
        Rectangle, RoundedRect, RoundedHexagon, TrapezoidTop, Circle
    }

    GameObject CreatePart(string name, Transform parent, Vector3 localPos,
        Vector2 size, Color color, int sortingOrder, ShapeType shape)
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
        int res = 64;
        Texture2D tex = new Texture2D(res, res);
        Color[] pixels = new Color[res * res];

        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = Color.clear;

        int cx = res / 2;
        int cy = res / 2;

        switch (shape)
        {
            case ShapeType.Rectangle:
                DrawRectangle(pixels, res, cx, cy, 0.9f, 0.9f);
                break;
            case ShapeType.RoundedRect:
                DrawRoundedRectangle(pixels, res, cx, cy, 0.85f, 0.85f, 0.12f);
                break;
            case ShapeType.RoundedHexagon:
                DrawRoundedHexagon(pixels, res, cx, cy);
                break;
            case ShapeType.TrapezoidTop:
                DrawTrapezoidTop(pixels, res, cx, cy);
                break;
            case ShapeType.Circle:
                DrawCircle(pixels, res, cx, cy);
                break;
        }

        tex.SetPixels(pixels);
        tex.filterMode = FilterMode.Bilinear;
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, res, res),
            Vector2.one * 0.5f, res / Mathf.Max(size.x, size.y));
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
                
                if (Mathf.Abs(dx) <= halfW && Mathf.Abs(dy) <= halfH)
                {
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

    void DrawRoundedHexagon(Color[] pixels, int res, int cx, int cy)
    {
        // Шестиугольник с закругленными углами
        float radius = res * 0.42f;
        
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                int dx = x - cx;
                int dy = y - cy;
                
                // Проверка внутри шестиугольника
                float angle = Mathf.Atan2(dy, dx);
                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                
                float sectorAngle = Mathf.PI / 3f; // 60 градусов
                float normalizedAngle = (angle + Mathf.PI) / sectorAngle;
                float cornerAngle = Mathf.Round(normalizedAngle) * sectorAngle - Mathf.PI;
                float maxDistance = radius / Mathf.Cos(Mathf.PI / 6f);
                
                if (distance <= maxDistance * 0.92f)
                {
                    pixels[y * res + x] = Color.white;
                }
            }
        }
    }

    void DrawTrapezoidTop(Color[] pixels, int res, int cx, int cy)
    {
        // Трапеция, расширяющаяся вниз
        int topY = (int)(res * 0.1f);
        int bottomY = (int)(res * 0.9f);
        
        for (int y = topY; y < bottomY; y++)
        {
            float t = (float)(y - topY) / (bottomY - topY);
            float width = Mathf.Lerp(0.6f, 0.85f, t);
            int halfWidth = (int)(res * width * 0.5f);
            
            for (int x = cx - halfWidth; x <= cx + halfWidth; x++)
            {
                if (x >= 0 && x < res)
                    pixels[y * res + x] = Color.white;
            }
        }
    }

    void DrawCircle(Color[] pixels, int res, int cx, int cy)
    {
        float radius = res * 0.44f;
        
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float dx = x - cx;
                float dy = y - cy;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                
                if (dist <= radius)
                {
                    float alpha = 1f - Mathf.Clamp01((dist - radius + 2f) / 2f);
                    pixels[y * res + x] = new Color(1, 1, 1, alpha);
                }
            }
        }
    }
}