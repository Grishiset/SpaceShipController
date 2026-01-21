using UnityEngine;

public class DualShipCamera : MonoBehaviour
{
    [Header("Корабли")]
    public Transform playerShip;
    public Transform largeShip;

    [Header("Настройки камеры")]
    public float smoothSpeed = 5f;
    public float zoomMargin = 3f; // Отступ от краев
    public float minZoom = 5f;
    public float maxZoom = 30f;
    public float zoomSmoothness = 2f;

    [Header("Границы")]
    public bool useBounds = false;
    public Vector2 minBounds = new Vector2(-50, -50);
    public Vector2 maxBounds = new Vector2(50, 50);

    private Camera cam;
    private float targetZoom;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (cam == null)
        {
            Debug.LogError("DualShipCamera: Camera не найдена!");
        }

        targetZoom = cam.orthographicSize;
    }

    void LateUpdate()
    {
        if (playerShip == null || largeShip == null) return;

        UpdateCameraPosition();
        UpdateCameraZoom();
    }

    /// <summary>
    /// Обновляет позицию камеры - центр между двумя кораблями
    /// </summary>
    void UpdateCameraPosition()
    {
        // Вычисляем центр между кораблями
        Vector3 centerPoint = (playerShip.position + largeShip.position) / 2f;

        // Применяем границы если нужно
        if (useBounds)
        {
            centerPoint.x = Mathf.Clamp(centerPoint.x, minBounds.x, maxBounds.x);
            centerPoint.y = Mathf.Clamp(centerPoint.y, minBounds.y, maxBounds.y);
        }

        // Сохраняем Z координату камеры
        centerPoint.z = transform.position.z;

        // Плавно двигаем камеру
        transform.position = Vector3.Lerp(transform.position, centerPoint, smoothSpeed * Time.deltaTime);
    }

    /// <summary>
    /// Автоматически подбирает зум чтобы оба корабля были видны
    /// </summary>
    void UpdateCameraZoom()
    {
        // Расстояние между кораблями
        float distance = Vector3.Distance(playerShip.position, largeShip.position);

        // Вычисляем нужный зум
        // distance / 2 = половина расстояния
        // + zoomMargin = отступы
        // Учитываем aspect ratio камеры
        float aspectRatio = cam.aspect; // ширина / высота
        float verticalDistance = distance / 2f;
        float horizontalDistance = distance / (2f * aspectRatio);

        // Берем максимум (что больше нуждается в зуме)
        float requiredZoom = Mathf.Max(verticalDistance, horizontalDistance) + zoomMargin;

        // Ограничиваем
        targetZoom = Mathf.Clamp(requiredZoom, minZoom, maxZoom);

        // Плавно меняем зум
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetZoom, zoomSmoothness * Time.deltaTime);
    }

    /// <summary>
    /// Визуализация границ и центра
    /// </summary>
    void OnDrawGizmos()
    {
        if (playerShip != null && largeShip != null)
        {
            // Центр между кораблями
            Vector3 center = (playerShip.position + largeShip.position) / 2f;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(center, 0.5f);

            // Линия между кораблями
            Gizmos.color = Color.green;
            Gizmos.DrawLine(playerShip.position, largeShip.position);
        }

        // Границы
        if (useBounds)
        {
            Gizmos.color = Color.red;
            Vector3 bottomLeft = new Vector3(minBounds.x, minBounds.y, 0);
            Vector3 topRight = new Vector3(maxBounds.x, maxBounds.y, 0);
            Vector3 topLeft = new Vector3(minBounds.x, maxBounds.y, 0);
            Vector3 bottomRight = new Vector3(maxBounds.x, minBounds.y, 0);

            Gizmos.DrawLine(bottomLeft, topLeft);
            Gizmos.DrawLine(topLeft, topRight);
            Gizmos.DrawLine(topRight, bottomRight);
            Gizmos.DrawLine(bottomRight, bottomLeft);
        }
    }
}
