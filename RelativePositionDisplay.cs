using UnityEngine;

public class RelativePositionDisplay : MonoBehaviour
{
    [Header("Ссылки")]
    [Tooltip("Целевой корабль с компонентом TargetShipVisual2D")]
    public TargetShipVisual2D targetShip;

    [Header("Визуализация")]
    public bool showRelativeInfo = true;
    public bool drawConnectionLine = true;
    public bool drawAlignmentIndicator = true;

    private Rigidbody2D rb;
    
    // LineRenderer для Game view
    private LineRenderer connectionLine;
    private LineRenderer shipDirectionLine;
    private LineRenderer targetDirectionLine;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        if (targetShip == null)
        {
            Debug.LogWarning("⚠️ TargetShip НЕ НАЗНАЧЕН! Перетащите большой корабль в Inspector → Target Ship");
        }
        else
        {
            Debug.Log($"✓ Target Ship назначен: {targetShip.gameObject.name}");
        }

        // Создаём LineRenderer для Game view
        if (drawConnectionLine)
        {
            CreateConnectionLine();
        }

        if (drawAlignmentIndicator)
        {
            CreateAlignmentLines();
        }
    }

    void Update()
    {
        if (targetShip == null) return;

        // Обновляем линии в Game view
        if (drawConnectionLine && connectionLine != null)
        {
            UpdateConnectionLine();
        }

        if (drawAlignmentIndicator && shipDirectionLine != null)
        {
            UpdateAlignmentLines();
        }
    }

    void CreateConnectionLine()
    {
        GameObject lineObj = new GameObject("ConnectionLine");
        lineObj.transform.SetParent(transform);
        
        connectionLine = lineObj.AddComponent<LineRenderer>();
        connectionLine.material = new Material(Shader.Find("Sprites/Default"));
        connectionLine.startWidth = 0.1f;
        connectionLine.endWidth = 0.1f;
        connectionLine.positionCount = 2;
        connectionLine.useWorldSpace = true;
    }

    void CreateAlignmentLines()
    {
        // Линия направления малого корабля (красная)
        GameObject shipLineObj = new GameObject("ShipDirectionLine");
        shipLineObj.transform.SetParent(transform);
        
        shipDirectionLine = shipLineObj.AddComponent<LineRenderer>();
        shipDirectionLine.material = new Material(Shader.Find("Sprites/Default"));
        shipDirectionLine.startColor = Color.red;
        shipDirectionLine.endColor = Color.red;
        shipDirectionLine.startWidth = 0.12f;
        shipDirectionLine.endWidth = 0.12f;
        shipDirectionLine.positionCount = 2;
        shipDirectionLine.useWorldSpace = true;

        // Линия направления цели (зелёная)
        GameObject targetLineObj = new GameObject("TargetDirectionLine");
        targetLineObj.transform.SetParent(transform);
        
        targetDirectionLine = targetLineObj.AddComponent<LineRenderer>();
        targetDirectionLine.material = new Material(Shader.Find("Sprites/Default"));
        targetDirectionLine.startColor = Color.green;
        targetDirectionLine.endColor = Color.green;
        targetDirectionLine.startWidth = 0.12f;
        targetDirectionLine.endWidth = 0.12f;
        targetDirectionLine.positionCount = 2;
        targetDirectionLine.useWorldSpace = true;
    }

    void UpdateConnectionLine()
    {
        Vector2 dockingPos = targetShip.GetDockingPortWorldPosition();
        Vector2 shipPos = transform.position;
        float distance = Vector2.Distance(shipPos, dockingPos);

        // Цвет зависит от расстояния
        Color lineColor = Color.cyan;
        if (distance < 1f)
            lineColor = Color.green;
        else if (distance < 5f)
            lineColor = Color.yellow;
        else
            lineColor = Color.red;

        connectionLine.startColor = lineColor;
        connectionLine.endColor = lineColor;
        connectionLine.SetPosition(0, shipPos);
        connectionLine.SetPosition(1, dockingPos);
    }

    void UpdateAlignmentLines()
    {
        Vector2 shipPos = transform.position;
        Vector2 shipDirection = -transform.up; // Люк снизу
        Vector2 targetDirection = targetShip.GetDockingPortDirection();

        // Красная линия - направление малого корабля
        shipDirectionLine.SetPosition(0, shipPos);
        shipDirectionLine.SetPosition(1, shipPos + shipDirection * 2f);

        // Зелёная линия - куда должен смотреть (инвертированное направление люка цели)
        targetDirectionLine.SetPosition(0, shipPos);
        targetDirectionLine.SetPosition(1, shipPos - targetDirection * 2f);

        // Цвет зависит от выравнивания
        float angle = Vector2.Angle(shipDirection, -targetDirection);
        
        Color alignmentColor;
        if (angle < 5f)
            alignmentColor = Color.green;
        else if (angle < 15f)
            alignmentColor = Color.yellow;
        else
            alignmentColor = Color.red;

        shipDirectionLine.startColor = shipDirectionLine.endColor = alignmentColor;
    }

    void OnGUI()
    {
        if (showRelativeInfo && targetShip != null)
        {
            DisplayRelativeInfo();
        }
    }

    void OnDrawGizmos()
    {
        // Дублируем для Scene view
        if (targetShip == null) return;

        Vector2 dockingPos = targetShip.GetDockingPortWorldPosition();
        Vector2 shipPos = transform.position;

        if (drawConnectionLine)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(shipPos, dockingPos);
        }

        if (drawAlignmentIndicator)
        {
            Vector2 targetDirection = targetShip.GetDockingPortDirection();
            Vector2 shipDirection = -transform.up;

            Gizmos.color = Color.red;
            Gizmos.DrawLine(shipPos, shipPos + shipDirection * 2f);

            Gizmos.color = Color.green;
            Gizmos.DrawLine(shipPos, shipPos - targetDirection * 2f);

            float angle = Vector2.Angle(shipDirection, -targetDirection);
            
            if (angle < 5f)
                Gizmos.color = Color.green;
            else if (angle < 15f)
                Gizmos.color = Color.yellow;
            else
                Gizmos.color = Color.red;

            DrawCircle(shipPos, 0.5f, 16);
        }
    }

    void DisplayRelativeInfo()
    {
        if (rb == null || targetShip == null) return;

        GUIStyle style = new GUIStyle();
        style.fontSize = 14;
        style.normal.textColor = Color.yellow;

        Vector2 dockingPos = targetShip.GetDockingPortWorldPosition();
        Vector2 shipPos = rb.position;

        float distance = Vector2.Distance(shipPos, dockingPos);
        Vector2 relativePos = dockingPos - shipPos;
        Vector2 relativeVelocity = rb.linearVelocity;

        Vector2 targetDirection = targetShip.GetDockingPortDirection();
        Vector2 shipDirection = -transform.up;
        float alignmentAngle = Vector2.Angle(shipDirection, -targetDirection);

        Vector2 approachVector = relativePos.normalized;
        float approachAngle = Vector2.Angle(approachVector, -targetDirection);

        int yOffset = 100;
        int lineHeight = 20;

        GUI.Label(new Rect(10, yOffset, 500, 20),
            "=== ОТНОСИТЕЛЬНО ЦЕЛИ ===", style);
        yOffset += lineHeight;

        GUI.Label(new Rect(10, yOffset, 500, 20),
            $"Расстояние до люка: {distance:F2} м", style);
        yOffset += lineHeight;

        GUI.Label(new Rect(10, yOffset, 500, 20),
            $"Относительная позиция: ({relativePos.x:F2}, {relativePos.y:F2})", style);
        yOffset += lineHeight;

        GUI.Label(new Rect(10, yOffset, 500, 20),
            $"Относительная скорость: {relativeVelocity.magnitude:F2} м/с", style);
        yOffset += lineHeight;

        style.normal.textColor = alignmentAngle < 5f ? Color.green :
                                 alignmentAngle < 15f ? Color.yellow : Color.red;

        GUI.Label(new Rect(10, yOffset, 500, 20),
            $"Выравнивание: {alignmentAngle:F1}° {GetAlignmentStatus(alignmentAngle)}", style);
        yOffset += lineHeight;

        style.normal.textColor = Color.yellow;
        GUI.Label(new Rect(10, yOffset, 500, 20),
            $"Угол подлета: {approachAngle:F1}°", style);
    }

    string GetAlignmentStatus(float angle)
    {
        if (angle < 5f) return "✓ Отлично";
        if (angle < 15f) return "~ Приемлемо";
        if (angle < 45f) return "✗ Плохо";
        return "✗✗ Очень плохо";
    }

    void DrawCircle(Vector2 center, float radius, int segments)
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

    public float GetDistanceToDockingPort()
    {
        if (targetShip == null) return float.MaxValue;
        return Vector2.Distance(transform.position, targetShip.GetDockingPortWorldPosition());
    }

    public float GetAlignmentAngle()
    {
        if (targetShip == null) return 180f;
        Vector2 targetDirection = targetShip.GetDockingPortDirection();
        Vector2 shipDirection = -transform.up;
        return Vector2.Angle(shipDirection, -targetDirection);
    }

    public Vector2 GetRelativePosition()
    {
        if (targetShip == null) return Vector2.zero;
        return targetShip.GetDockingPortWorldPosition() - (Vector2)transform.position;
    }
}
