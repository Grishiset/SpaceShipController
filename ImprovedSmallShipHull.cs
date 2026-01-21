using UnityEngine;

/// <summary>
/// Улучшенный острый дизайн маленького корабля
/// Замените ImprovedSpaceshipHull на PlayerShipHull или добавьте новый компонент
/// </summary>
public class ImprovedSmallShipHull : MonoBehaviour
{
    [Header("Размеры")]
    public Vector2 shipSize = new Vector2(1f, 1.5f);
    
    [Header("Цветовая схема")]
    public Color primaryColor = new Color(0.12f, 0.15f, 0.22f);
    public Color secondaryColor = new Color(0.18f, 0.22f, 0.32f);
    public Color accentColor = new Color(0.3f, 0.5f, 0.9f);
    public Color cockpitColor = new Color(0.2f, 0.4f, 0.8f, 0.85f);
    public Color edgeColor = new Color(0.25f, 0.3f, 0.4f);
    
    [Header("Детали")]
    public bool addPanelLines = true;
    public bool addNavigationLights = true;
    public bool addWeaponHardpoints = true;

    void Start()
    {
        GenerateHull();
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

        // ОСНОВНОЙ КОРПУС - вытянутый острый
        CreatePart("MainFuselage", hullParent.transform, Vector3.zero,
            new Vector2(shipSize.x * 0.35f, shipSize.y * 0.95f),
            primaryColor, -10, ShapeType.SharpFuselage);

        // ОЧЕНЬ ОСТРЫЙ НОС
        CreatePart("SharpNose", hullParent.transform, 
            new Vector3(0, shipSize.y * 0.42f, 0),
            new Vector2(shipSize.x * 0.28f, shipSize.y * 0.4f),
            secondaryColor, -9, ShapeType.SharpTriangle);

        // КАБИНА - небольшая, вытянутая
        CreatePart("Cockpit", hullParent.transform,
            new Vector3(0, shipSize.y * 0.28f, 0),
            new Vector2(shipSize.x * 0.22f, shipSize.y * 0.15f),
            cockpitColor, -8, ShapeType.Capsule);

        // БОКОВЫЕ КРЫЛЬЯ - агрессивные, острые
        CreatePart("LeftWing", hullParent.transform,
            new Vector3(-shipSize.x * 0.32f, shipSize.y * 0.08f, 0),
            new Vector2(shipSize.x * 0.3f, shipSize.y * 0.35f),
            primaryColor, -11, ShapeType.AggressiveWing);

        GameObject rightWing = CreatePart("RightWing", hullParent.transform,
            new Vector3(shipSize.x * 0.32f, shipSize.y * 0.08f, 0),
            new Vector2(shipSize.x * 0.3f, shipSize.y * 0.35f),
            primaryColor, -11, ShapeType.AggressiveWing);
        rightWing.transform.localScale = new Vector3(-1, 1, 1);

        // КАНАРДЫ (передние стабилизаторы)
        CreatePart("LeftCanard", hullParent.transform,
            new Vector3(-shipSize.x * 0.18f, shipSize.y * 0.32f, 0),
            new Vector2(shipSize.x * 0.15f, shipSize.y * 0.12f),
            edgeColor, -9, ShapeType.SmallWing);

        GameObject rightCanard = CreatePart("RightCanard", hullParent.transform,
            new Vector3(shipSize.x * 0.18f, shipSize.y * 0.32f, 0),
            new Vector2(shipSize.x * 0.15f, shipSize.y * 0.12f),
            edgeColor, -9, ShapeType.SmallWing);
        rightCanard.transform.localScale = new Vector3(-1, 1, 1);

        // ХВОСТОВОЕ ОПЕРЕНИЕ - тройное
        CreatePart("CenterTailFin", hullParent.transform,
            new Vector3(0, -shipSize.y * 0.38f, 0),
            new Vector2(shipSize.x * 0.18f, shipSize.y * 0.22f),
            secondaryColor, -9, ShapeType.SharpTriangle);

        CreatePart("LeftTailFin", hullParent.transform,
            new Vector3(-shipSize.x * 0.15f, -shipSize.y * 0.35f, 0),
            new Vector2(shipSize.x * 0.12f, shipSize.y * 0.15f),
            edgeColor, -9, ShapeType.SmallWing);

        CreatePart("RightTailFin", hullParent.transform,
            new Vector3(shipSize.x * 0.15f, -shipSize.y * 0.35f, 0),
            new Vector2(shipSize.x * 0.12f, shipSize.y * 0.15f),
            edgeColor, -9, ShapeType.SmallWing);

        // ПАНЕЛЬНЫЕ ЛИНИИ
        if (addPanelLines)
        {
            // Центральная линия
            CreatePart("CenterLine", hullParent.transform, Vector3.zero,
                new Vector2(shipSize.x * 0.015f, shipSize.y * 0.75f),
                new Color(0.05f, 0.05f, 0.1f, 0.7f), -7, ShapeType.Rectangle);

            // Горизонтальные швы
            CreatePart("PanelSeam1", hullParent.transform,
                new Vector3(0, shipSize.y * 0.15f, 0),
                new Vector2(shipSize.x * 0.3f, shipSize.y * 0.012f),
                new Color(0.05f, 0.05f, 0.1f, 0.6f), -7, ShapeType.Rectangle);

            CreatePart("PanelSeam2", hullParent.transform,
                new Vector3(0, -shipSize.y * 0.1f, 0),
                new Vector2(shipSize.x * 0.3f, shipSize.y * 0.012f),
                new Color(0.05f, 0.05f, 0.1f, 0.6f), -7, ShapeType.Rectangle);
        }

        // АКЦЕНТНЫЕ ПОЛОСЫ
        CreatePart("AccentStripe1", hullParent.transform,
            new Vector3(-shipSize.x * 0.08f, shipSize.y * 0.2f, 0),
            new Vector2(shipSize.x * 0.02f, shipSize.y * 0.35f),
            accentColor, -7, ShapeType.Rectangle);

        CreatePart("AccentStripe2", hullParent.transform,
            new Vector3(shipSize.x * 0.08f, shipSize.y * 0.2f, 0),
            new Vector2(shipSize.x * 0.02f, shipSize.y * 0.35f),
            accentColor, -7, ShapeType.Rectangle);

        // НАВИГАЦИОННЫЕ ОГНИ
        if (addNavigationLights)
        {
            // Красный - левый борт
            CreatePart("NavLightLeft", hullParent.transform,
                new Vector3(-shipSize.x * 0.45f, shipSize.y * 0.08f, 0),
                new Vector2(shipSize.x * 0.06f, shipSize.x * 0.06f),
                new Color(1f, 0.2f, 0.2f, 0.9f), -6, ShapeType.Circle);

            // Зеленый - правый борт
            CreatePart("NavLightRight", hullParent.transform,
                new Vector3(shipSize.x * 0.45f, shipSize.y * 0.08f, 0),
                new Vector2(shipSize.x * 0.06f, shipSize.x * 0.06f),
                new Color(0.2f, 1f, 0.2f, 0.9f), -6, ShapeType.Circle);

            // Белый - хвост
            CreatePart("NavLightTail", hullParent.transform,
                new Vector3(0, -shipSize.y * 0.45f, 0),
                new Vector2(shipSize.x * 0.05f, shipSize.x * 0.05f),
                new Color(1f, 1f, 1f, 0.95f), -6, ShapeType.Circle);
        }

        // ТОЧКИ КРЕПЛЕНИЯ ОРУЖИЯ
        if (addWeaponHardpoints)
        {
            CreatePart("WeaponHardpointLeft", hullParent.transform,
                new Vector3(-shipSize.x * 0.25f, shipSize.y * 0.22f, 0),
                new Vector2(shipSize.x * 0.08f, shipSize.y * 0.06f),
                edgeColor, -8, ShapeType.Rectangle);

            CreatePart("WeaponHardpointRight", hullParent.transform,
                new Vector3(shipSize.x * 0.25f, shipSize.y * 0.22f, 0),
                new Vector2(shipSize.x * 0.08f, shipSize.y * 0.06f),
                edgeColor, -8, ShapeType.Rectangle);
        }

        Debug.Log("✓ Улучшенный острый корпус маленького корабля создан");
    }

    enum ShapeType
    {
        Rectangle, SharpFuselage, SharpTriangle, Capsule,
        AggressiveWing, SmallWing, Circle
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
                DrawRectangle(pixels, res, cx, cy, 0.85f, 0.85f);
                break;
            case ShapeType.SharpFuselage:
                DrawSharpFuselage(pixels, res, cx, cy);
                break;
            case ShapeType.SharpTriangle:
                DrawSharpTriangle(pixels, res, cx, cy);
                break;
            case ShapeType.Capsule:
                DrawCapsule(pixels, res, cx, cy);
                break;
            case ShapeType.AggressiveWing:
                DrawAggressiveWing(pixels, res, cx, cy);
                break;
            case ShapeType.SmallWing:
                DrawSmallWing(pixels, res, cx, cy);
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

    void DrawSharpFuselage(Color[] pixels, int res, int cx, int cy)
    {
        // Вытянутый острый фюзеляж с сужением к носу и хвосту
        for (int y = 0; y < res; y++)
        {
            float t = (float)y / res;
            float width;
            
            if (t < 0.3f) // Острый нос
            {
                width = Mathf.Lerp(0.2f, 0.85f, t / 0.3f);
            }
            else if (t > 0.75f) // Сужение к хвосту
            {
                width = Mathf.Lerp(0.85f, 0.5f, (t - 0.75f) / 0.25f);
            }
            else // Центральная часть
            {
                width = 0.85f;
            }
            
            int halfWidth = (int)(res * width * 0.5f);
            for (int x = cx - halfWidth; x <= cx + halfWidth; x++)
            {
                if (x >= 0 && x < res)
                    pixels[y * res + x] = Color.white;
            }
        }
    }

    void DrawSharpTriangle(Color[] pixels, int res, int cx, int cy)
    {
        // Очень острый треугольник
        int baseY = (int)(res * 0.9f);
        int topY = (int)(res * 0.05f);
        
        for (int y = topY; y < baseY; y++)
        {
            float t = (float)(y - topY) / (baseY - topY);
            int halfWidth = (int)(res * 0.4f * t * t); // Квадратичное расширение
            
            for (int x = cx - halfWidth; x <= cx + halfWidth; x++)
            {
                if (x >= 0 && x < res)
                    pixels[y * res + x] = Color.white;
            }
        }
    }

    void DrawCapsule(Color[] pixels, int res, int cx, int cy)
    {
        int halfW = (int)(res * 0.4f);
        int halfH = (int)(res * 0.18f);
        
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                int dx = x - cx;
                int dy = y - cy;
                
                if (Mathf.Abs(dy) <= halfH && Mathf.Abs(dx) <= halfW)
                {
                    pixels[y * res + x] = Color.white;
                }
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

    void DrawAggressiveWing(Color[] pixels, int res, int cx, int cy)
    {
        // Агрессивное острое крыло
        for (int y = 0; y < res; y++)
        {
            float t = (float)y / res;
            int wingWidth = (int)(res * 0.8f * (1f - Mathf.Pow(t, 1.5f)));
            
            for (int x = 0; x < wingWidth; x++)
            {
                if (x >= 0 && x < res && y >= 0 && y < res)
                {
                    float edgeFade = Mathf.Clamp01(x / 4f);
                    pixels[y * res + x] = new Color(1, 1, 1, edgeFade);
                }
            }
        }
    }

    void DrawSmallWing(Color[] pixels, int res, int cx, int cy)
    {
        // Маленькое крыло/стабилизатор
        for (int y = 0; y < res; y++)
        {
            float t = (float)y / res;
            int wingWidth = (int)(res * 0.6f * (1f - t));
            
            for (int x = 0; x < wingWidth; x++)
            {
                if (x >= 0 && x < res)
                    pixels[y * res + x] = Color.white;
            }
        }
    }

    void DrawCircle(Color[] pixels, int res, int cx, int cy)
    {
        float radius = res * 0.42f;
        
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