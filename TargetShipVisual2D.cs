using UnityEngine;

/// <summary>
/// Визуализация целевого корабля с люком сверху
/// Прикрепите к GameObject большого корабля
/// </summary>
public class TargetShipVisual2D : MonoBehaviour
{
    [Header("Параметры люка")]
    [Tooltip("Позиция люка относительно центра корабля")]
    public Vector2 dockingPortLocalPosition = new Vector2(0, 2f);
    
    [Tooltip("Радиус зоны стыковки")]
    public float dockingRadius = 0.5f;

    [Header("Визуализация")]
    public bool showDockingPort = true;
    public bool showInGameView = true; // НОВОЕ: показывать в игре
    public Color dockingPortColor = Color.green;
    public Color dockingZoneColor = new Color(0, 1, 0, 0.3f);
    public Color directionArrowColor = Color.blue;

    // Компоненты для отображения в Game view
    private LineRenderer hatchCircle;
    private LineRenderer directionArrow;
    private GameObject hatchVisuals;

    void Start()
    {
        if (showInGameView)
        {
            CreateHatchVisuals();
        }
    }

    void Update()
    {
        if (showInGameView && hatchVisuals != null)
        {
            UpdateHatchVisuals();
        }
    }

    /// <summary>
    /// Создает визуальное представление люка для Game view
    /// </summary>
    void CreateHatchVisuals()
    {
        // Родительский объект для всех визуальных элементов
        hatchVisuals = new GameObject("HatchVisuals");
        hatchVisuals.transform.SetParent(transform);
        hatchVisuals.transform.localPosition = dockingPortLocalPosition;
        hatchVisuals.transform.localRotation = Quaternion.identity;

        // Создаём круг люка
        GameObject circleObj = new GameObject("HatchCircle");
        circleObj.transform.SetParent(hatchVisuals.transform);
        circleObj.transform.localPosition = Vector3.zero;
        
        hatchCircle = circleObj.AddComponent<LineRenderer>();
        hatchCircle.material = new Material(Shader.Find("Sprites/Default"));
        hatchCircle.startColor = dockingPortColor;
        hatchCircle.endColor = dockingPortColor;
        hatchCircle.startWidth = 0.1f;
        hatchCircle.endWidth = 0.1f;
        hatchCircle.useWorldSpace = false;
        hatchCircle.loop = true;

        // Рисуем круг
        int segments = 32;
        hatchCircle.positionCount = segments;
        for (int i = 0; i < segments; i++)
        {
            float angle = (float)i / segments * Mathf.PI * 2f;
            float x = Mathf.Cos(angle) * dockingRadius;
            float y = Mathf.Sin(angle) * dockingRadius;
            hatchCircle.SetPosition(i, new Vector3(x, y, 0));
        }

        // Создаём стрелку направления
        GameObject arrowObj = new GameObject("DirectionArrow");
        arrowObj.transform.SetParent(hatchVisuals.transform);
        arrowObj.transform.localPosition = Vector3.zero;
        
        directionArrow = arrowObj.AddComponent<LineRenderer>();
        directionArrow.material = new Material(Shader.Find("Sprites/Default"));
        directionArrow.startColor = directionArrowColor;
        directionArrow.endColor = directionArrowColor;
        directionArrow.startWidth = 0.15f;
        directionArrow.endWidth = 0.15f;
        directionArrow.useWorldSpace = false;

        // Форма стрелки: линия + наконечник
        directionArrow.positionCount = 5;
        float arrowLength = 1.5f;
        directionArrow.SetPosition(0, Vector3.zero);
        directionArrow.SetPosition(1, new Vector3(0, arrowLength, 0));
        // Наконечник
        directionArrow.SetPosition(2, new Vector3(-0.2f, arrowLength - 0.3f, 0));
        directionArrow.SetPosition(3, new Vector3(0, arrowLength, 0));
        directionArrow.SetPosition(4, new Vector3(0.2f, arrowLength - 0.3f, 0));

        Debug.Log($"Люк создан в Game view на позиции {dockingPortLocalPosition}");
    }

    /// <summary>
    /// Обновляет визуалы люка (на случай изменения параметров в рантайме)
    /// </summary>
    void UpdateHatchVisuals()
    {
        if (hatchVisuals != null)
        {
            hatchVisuals.transform.localPosition = dockingPortLocalPosition;
        }
    }

    // Gizmos для Scene view (оставляем для отладки)
    void OnDrawGizmos()
    {
        if (showDockingPort)
        {
            Vector2 worldDockingPos = transform.TransformPoint(dockingPortLocalPosition);

            // Зона стыковки (полупрозрачная)
            Gizmos.color = dockingZoneColor;
            DrawCircleGizmo(worldDockingPos, dockingRadius, 32);

            // Контур люка
            Gizmos.color = dockingPortColor;
            DrawCircleGizmo(worldDockingPos, dockingRadius, 32);

            // Направление люка
            Gizmos.color = directionArrowColor;
            Vector2 direction = transform.up;
            Gizmos.DrawLine(worldDockingPos, worldDockingPos + direction * 1.5f);
            DrawArrowGizmo(worldDockingPos, direction, 1.5f);
        }
    }

    void DrawCircleGizmo(Vector2 center, float radius, int segments)
    {
        float angleStep = 360f / segments;
        Vector2 prevPoint = center + new Vector2(radius, 0);
        
        for (int i = 1; i <= segments; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;
            Vector2 newPoint = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
            Gizmos.DrawLine(prevPoint, newPoint);
            prevPoint = newPoint;
        }
    }

    void DrawArrowGizmo(Vector2 start, Vector2 direction, float length)
    {
        Vector2 end = start + direction * length;
        Vector2 perpendicular = new Vector2(-direction.y, direction.x);
        
        float arrowHeadLength = 0.3f;
        float arrowHeadWidth = 0.2f;
        
        Vector2 arrowLeft = end - direction * arrowHeadLength + perpendicular * arrowHeadWidth;
        Vector2 arrowRight = end - direction * arrowHeadLength - perpendicular * arrowHeadWidth;
        
        Gizmos.DrawLine(end, arrowLeft);
        Gizmos.DrawLine(end, arrowRight);
    }

    /// <summary>
    /// Получить мировую позицию люка
    /// </summary>
    public Vector2 GetDockingPortWorldPosition()
    {
        return transform.TransformPoint(dockingPortLocalPosition);
    }

    /// <summary>
    /// Получить направление люка (нормаль)
    /// </summary>
    public Vector2 GetDockingPortDirection()
    {
        return transform.up;
    }

    /// <summary>
    /// Получить угол люка в градусах
    /// </summary>
    public float GetDockingPortAngle()
    {
        return transform.eulerAngles.z;
    }

    /// <summary>
    /// Проверить, находится ли точка в зоне стыковки
    /// </summary>
    public bool IsInDockingZone(Vector2 position)
    {
        float distance = Vector2.Distance(position, GetDockingPortWorldPosition());
        return distance <= dockingRadius;
    }
}
