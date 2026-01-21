using UnityEngine;

public class LargeShipController : MonoBehaviour
{
    [Header("Физические параметры")]
    public float mass = 5000f;
    public float momentOfInertia = 2500f;

    [Header("Двигатели")]
    public float mainThrustForce = 15000f;
    public float controlThrustForce = 2000f;
    public float controlThrusterDistance = 3f;

    [Header("РЕЖИМ ПОЛЁТА")]
    public FlightMode flightMode = FlightMode.Random;
    
    [Header("Настройки Random режима")]
    public float movementChangeInterval = 8f;
    public float rotationChangeInterval = 6f;
    public float thrustSmoothness = 0.8f;
    
    [Header("Настройки Straight режима")]
    public float straightSpeed = 0.6f; // Постоянная тяга
    
    [Header("Настройки Sine режима")]
    public float sineAmplitude = 5f; // Амплитуда колебаний
    public float sineFrequency = 0.5f; // Частота колебаний
    public float sineBaseSpeed = 0.5f; // Базовая скорость вперёд
    
    [Header("Ограничения")]
    public float maxSpeed = 15f;
    public float maxAngularVelocity = 20f;
    
    [Header("Визуализация")]
    public bool showDebugInfo = false;

    public enum FlightMode
    {
        Random,      // Случайные паттерны (как было)
        Straight,    // Просто летит прямо
        Sine,        // Летит по синусоиде
        Circle,      // Летит по кругу
        Figure8      // Летит восьмёркой
    }

    private Rigidbody2D rb;
    private Vector2 mainThrusterLocalPos = new Vector2(0, -2f);
    private Vector2 leftThrusterLocalPos;
    private Vector2 rightThrusterLocalPos;

    // Текущие входы двигателей
    private float mainThrustInput = 0f;
    private float leftForwardThrust = 0f;
    private float leftBackwardThrust = 0f;
    private float rightForwardThrust = 0f;
    private float rightBackwardThrust = 0f;

    // Целевые значения тяги
    private float targetMainThrust = 0f;
    private float targetLeftForward = 0f;
    private float targetLeftBackward = 0f;
    private float targetRightForward = 0f;
    private float targetRightBackward = 0f;

    // Для Random режима
    private float movementTimer = 0f;
    private float rotationTimer = 0f;
    private MovementMode currentMode = MovementMode.Cruise;
    private RotationMode currentRotationMode = RotationMode.Stable;
    private float noiseOffsetMain;
    private float noiseOffsetRotation;
    private float noiseSpeed = 0.5f;

    // Для Sine/Circle режимов
    private float trajectoryTime = 0f;
    private Vector2 initialPosition;
    private float initialAngle;

    private enum MovementMode { Idle, Cruise, Accelerate, Decelerate }
    private enum RotationMode { Stable, DriftLeft, DriftRight, Correct }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }

        rb.mass = mass;
        rb.inertia = momentOfInertia;
        rb.gravityScale = 0;
        rb.linearDamping = 0;
        rb.angularDamping = 0.1f;

        CalculateThrusterPositions();

        // Инициализация для Random режима
        noiseOffsetMain = Random.Range(0f, 100f);
        noiseOffsetRotation = Random.Range(0f, 100f);
        movementTimer = Random.Range(0f, movementChangeInterval * 0.5f);
        rotationTimer = Random.Range(0f, rotationChangeInterval * 0.5f);
        currentMode = MovementMode.Cruise;
        currentRotationMode = RotationMode.Stable;

        // Инициализация для траекторных режимов
        initialPosition = transform.position;
        initialAngle = transform.eulerAngles.z;

        Debug.Log($"Большой корабль: режим полёта = {flightMode}");
    }

    void CalculateThrusterPositions()
    {
        leftThrusterLocalPos = new Vector2(-controlThrusterDistance, -1.5f);
        rightThrusterLocalPos = new Vector2(controlThrusterDistance, -1.5f);
    }

    void Update()
    {
        switch (flightMode)
        {
            case FlightMode.Random:
                UpdateRandomMode();
                break;
            case FlightMode.Straight:
                UpdateStraightMode();
                break;
            case FlightMode.Sine:
                UpdateSineMode();
                break;
            case FlightMode.Circle:
                UpdateCircleMode();
                break;
            case FlightMode.Figure8:
                UpdateFigure8Mode();
                break;
        }

        SmoothThrustInputs();
        LimitVelocities();
    }

    void FixedUpdate()
    {
        ApplyThrust();
    }

    void OnGUI()
    {
        if (showDebugInfo)
        {
            DisplayDebugInfo();
        }
    }

    // ============ RANDOM MODE ============
    void UpdateRandomMode()
    {
        UpdateMovementPattern();
        UpdateRotationPattern();
    }

    void UpdateMovementPattern()
    {
        movementTimer += Time.deltaTime;
        if (movementTimer >= movementChangeInterval)
        {
            movementTimer = 0f;
            ChangeMovementMode();
        }

        noiseOffsetMain += Time.deltaTime * noiseSpeed;
        float noiseValue = Mathf.PerlinNoise(noiseOffsetMain, 0f);

        switch (currentMode)
        {
            case MovementMode.Idle:
                targetMainThrust = 0f;
                break;
            case MovementMode.Cruise:
                targetMainThrust = 0.4f + (noiseValue - 0.5f) * 0.15f;
                break;
            case MovementMode.Accelerate:
                targetMainThrust = 0.7f + (noiseValue - 0.5f) * 0.2f;
                break;
            case MovementMode.Decelerate:
                targetMainThrust = 0.15f + (noiseValue - 0.5f) * 0.1f;
                break;
        }
        targetMainThrust = Mathf.Clamp01(targetMainThrust);
    }

    void UpdateRotationPattern()
    {
        rotationTimer += Time.deltaTime;
        if (rotationTimer >= rotationChangeInterval)
        {
            rotationTimer = 0f;
            ChangeRotationMode();
        }

        noiseOffsetRotation += Time.deltaTime * noiseSpeed * 0.7f;
        float rotNoise = Mathf.PerlinNoise(noiseOffsetRotation, 10f);
        float currentAngularVel = rb.angularVelocity;

        switch (currentRotationMode)
        {
            case RotationMode.Stable:
                if (Mathf.Abs(currentAngularVel) > 2f)
                    ApplyStabilization(0.2f);
                else
                    ClearRotationThrust();
                break;
            case RotationMode.DriftLeft:
                float leftIntensity = 0.2f + (rotNoise - 0.5f) * 0.1f;
                targetLeftBackward = leftIntensity;
                targetRightForward = leftIntensity;
                targetLeftForward = 0f;
                targetRightBackward = 0f;
                break;
            case RotationMode.DriftRight:
                float rightIntensity = 0.2f + (rotNoise - 0.5f) * 0.1f;
                targetLeftForward = rightIntensity;
                targetRightBackward = rightIntensity;
                targetLeftBackward = 0f;
                targetRightForward = 0f;
                break;
            case RotationMode.Correct:
                ApplyStabilization(0.5f);
                break;
        }
    }

    void ChangeMovementMode()
    {
        float rand = Random.value;
        if (rand < 0.1f) currentMode = MovementMode.Idle;
        else if (rand < 0.6f) currentMode = MovementMode.Cruise;
        else if (rand < 0.8f) currentMode = MovementMode.Accelerate;
        else currentMode = MovementMode.Decelerate;
        Debug.Log($"Большой корабль: режим движения = {currentMode}");
    }

    void ChangeRotationMode()
    {
        float rand = Random.value;
        if (rand < 0.6f) currentRotationMode = RotationMode.Stable;
        else if (rand < 0.75f) currentRotationMode = RotationMode.DriftLeft;
        else if (rand < 0.9f) currentRotationMode = RotationMode.DriftRight;
        else currentRotationMode = RotationMode.Correct;
        Debug.Log($"Большой корабль: режим вращения = {currentRotationMode}");
    }

    // ============ STRAIGHT MODE ============
    void UpdateStraightMode()
    {
        targetMainThrust = straightSpeed;
        StabilizeRotation();
    }

    // ============ SINE MODE ============
    void UpdateSineMode()
    {
        trajectoryTime += Time.deltaTime;
        
        // Базовое движение вперёд
        targetMainThrust = sineBaseSpeed;
        
        // Синусоидальное отклонение (управление боковыми двигателями)
        float sineValue = Mathf.Sin(trajectoryTime * sineFrequency * Mathf.PI * 2f);
        
        // Поворот корабля по синусоиде
        if (sineValue > 0.1f)
        {
            // Поворот вправо
            targetLeftForward = sineValue * 0.3f;
            targetRightBackward = sineValue * 0.3f;
            targetLeftBackward = 0f;
            targetRightForward = 0f;
        }
        else if (sineValue < -0.1f)
        {
            // Поворот влево
            targetLeftBackward = -sineValue * 0.3f;
            targetRightForward = -sineValue * 0.3f;
            targetLeftForward = 0f;
            targetRightBackward = 0f;
        }
        else
        {
            // Стабилизация
            StabilizeRotation();
        }
    }

    // ============ CIRCLE MODE ============
    void UpdateCircleMode()
    {
        trajectoryTime += Time.deltaTime;
        
        targetMainThrust = 0.5f;
        
        // Постоянный поворот (круг)
        float turnIntensity = 0.25f;
        targetLeftBackward = turnIntensity;
        targetRightForward = turnIntensity;
        targetLeftForward = 0f;
        targetRightBackward = 0f;
    }

    // ============ FIGURE 8 MODE ============
    void UpdateFigure8Mode()
    {
        trajectoryTime += Time.deltaTime;
        
        targetMainThrust = 0.5f;
        
        // Восьмёрка = синусоида поворота с удвоенной частотой
        float figure8Value = Mathf.Sin(trajectoryTime * 0.3f * Mathf.PI * 2f);
        
        if (figure8Value > 0)
        {
            float intensity = figure8Value * 0.4f;
            targetLeftBackward = intensity;
            targetRightForward = intensity;
            targetLeftForward = 0f;
            targetRightBackward = 0f;
        }
        else
        {
            float intensity = -figure8Value * 0.4f;
            targetLeftForward = intensity;
            targetRightBackward = intensity;
            targetLeftBackward = 0f;
            targetRightForward = 0f;
        }
    }

    // ============ HELPER METHODS ============
    void StabilizeRotation()
    {
        float angularVel = rb.angularVelocity;
        if (Mathf.Abs(angularVel) > 2f)
        {
            ApplyStabilization(0.3f);
        }
        else
        {
            ClearRotationThrust();
        }
    }

    void ApplyStabilization(float intensity)
    {
        float angularVel = rb.angularVelocity;
        if (Mathf.Abs(angularVel) > 1f)
        {
            if (angularVel > 0)
            {
                targetLeftBackward = intensity * 0.5f;
                targetRightForward = intensity * 0.5f;
                targetLeftForward = 0f;
                targetRightBackward = 0f;
            }
            else
            {
                targetLeftForward = intensity * 0.5f;
                targetRightBackward = intensity * 0.5f;
                targetLeftBackward = 0f;
                targetRightForward = 0f;
            }
        }
        else
        {
            ClearRotationThrust();
        }
    }

    void ClearRotationThrust()
    {
        targetLeftForward = 0f;
        targetLeftBackward = 0f;
        targetRightForward = 0f;
        targetRightBackward = 0f;
    }

    void SmoothThrustInputs()
    {
        float smoothSpeed = thrustSmoothness * Time.deltaTime;
        mainThrustInput = Mathf.Lerp(mainThrustInput, targetMainThrust, smoothSpeed);
        leftForwardThrust = Mathf.Lerp(leftForwardThrust, targetLeftForward, smoothSpeed);
        leftBackwardThrust = Mathf.Lerp(leftBackwardThrust, targetLeftBackward, smoothSpeed);
        rightForwardThrust = Mathf.Lerp(rightForwardThrust, targetRightForward, smoothSpeed);
        rightBackwardThrust = Mathf.Lerp(rightBackwardThrust, targetRightBackward, smoothSpeed);
    }

    void LimitVelocities()
    {
        if (rb == null) return;
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
        if (Mathf.Abs(rb.angularVelocity) > maxAngularVelocity)
        {
            rb.angularVelocity = Mathf.Sign(rb.angularVelocity) * maxAngularVelocity;
        }
    }

    void ApplyThrust()
    {
        if (rb == null) return;

        if (mainThrustInput > 0.01f)
        {
            Vector2 thrustDirection = transform.up;
            Vector2 thrustForce = thrustDirection * mainThrustForce * mainThrustInput;
            Vector2 worldThrusterPos = transform.TransformPoint(mainThrusterLocalPos);
            rb.AddForceAtPosition(thrustForce, worldThrusterPos, ForceMode2D.Force);
        }

        Vector2 leftWorldPos = transform.TransformPoint(leftThrusterLocalPos);
        Vector2 rightWorldPos = transform.TransformPoint(rightThrusterLocalPos);

        if (leftForwardThrust > 0.01f)
            rb.AddForceAtPosition(-transform.up * controlThrustForce * leftForwardThrust, leftWorldPos, ForceMode2D.Force);
        if (leftBackwardThrust > 0.01f)
            rb.AddForceAtPosition(transform.up * controlThrustForce * leftBackwardThrust, leftWorldPos, ForceMode2D.Force);
        if (rightForwardThrust > 0.01f)
            rb.AddForceAtPosition(-transform.up * controlThrustForce * rightForwardThrust, rightWorldPos, ForceMode2D.Force);
        if (rightBackwardThrust > 0.01f)
            rb.AddForceAtPosition(transform.up * controlThrustForce * rightBackwardThrust, rightWorldPos, ForceMode2D.Force);
    }

    void DisplayDebugInfo()
    {
        if (rb == null) return;
        GUIStyle style = new GUIStyle();
        style.fontSize = 14;
        style.normal.textColor = Color.cyan;

        int y = 10, h = 20;
        GUI.Label(new Rect(Screen.width - 450, y, 450, 20), $"БОЛЬШОЙ КОРАБЛЬ - Режим: {flightMode}", style);
        y += h;
        GUI.Label(new Rect(Screen.width - 450, y, 450, 20), $"Скорость: {rb.linearVelocity.magnitude:F2} м/с", style);
        y += h;
        GUI.Label(new Rect(Screen.width - 450, y, 450, 20), $"Угл. скорость: {rb.angularVelocity:F1}°/с", style);
        y += h;
        GUI.Label(new Rect(Screen.width - 450, y, 450, 20), $"Главный двигатель: {mainThrustInput:F2}", style);
    }

    public float MainThrustInput => mainThrustInput;
    public float LeftForwardThrust => leftForwardThrust;
    public float LeftBackwardThrust => leftBackwardThrust;
    public float RightForwardThrust => rightForwardThrust;
    public float RightBackwardThrust => rightBackwardThrust;

    public Vector2 GetVelocity() => rb != null ? rb.linearVelocity : Vector2.zero;
    public float GetAngularVelocity() => rb != null ? rb.angularVelocity : 0f;

}
