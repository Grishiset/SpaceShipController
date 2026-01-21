using UnityEngine;

public class SpaceshipController2D : MonoBehaviour
{
    [Header("Физические параметры")]
    public float mass = 1000f;
    public float momentOfInertia = 500f;

    [Header("Двигатели")]
    public float mainThrustForce = 5000f;
    public float controlThrustForce = 600f;
    public float controlThrusterDistance = 1.5f;

    [Header("Автопилот")]
    public bool autopilotMode = false; // НОВОЕ: флаг режима автопилота

    [Header("Визуализация")]
    public bool showDebugInfo = true;
    public bool showThrustVectors = true;

    [Header("Клавиши управления")]
    public KeyCode mainThrustKey = KeyCode.W;
    public KeyCode leftThrustKey = KeyCode.A;
    public KeyCode rightThrustKey = KeyCode.D;
    public KeyCode brakeKey = KeyCode.S;
    public KeyCode emergencyBrakeKey = KeyCode.Space;

    private Rigidbody2D rb;
    private Vector2 mainThrusterLocalPos = new Vector2(0, -1f);
    private Vector2 leftThrusterLocalPos;
    private Vector2 rightThrusterLocalPos;

    private float mainThrustInput = 0f;
    private float leftThrustInput = 0f;
    private float rightThrustInput = 0f;

    private float leftForwardThrust = 0f;
    private float leftBackwardThrust = 0f;
    private float rightForwardThrust = 0f;
    private float rightBackwardThrust = 0f;

    private LineRenderer mainThrustLine;
    private LineRenderer leftThrustLine;
    private LineRenderer rightThrustLine;
    private LineRenderer velocityLine;
    private LineRenderer directionLine;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody2D не найден!");
            return;
        }

        rb.mass = mass;
        rb.inertia = momentOfInertia;
        rb.gravityScale = 0;
        rb.linearDamping = 0;
        rb.angularDamping = 0;

        CalculateThrusterPositions();

        if (showThrustVectors)
        {
            CreateThrustVisuals();
        }

        Debug.Log($"Корабль инициализирован: масса={mass}кг, инерция={momentOfInertia}");
    }
    // Add this public method to SpaceshipController2D.cs
    public void ApplyAutopilotControls(
        float main,
        float leftFwd, float leftBwd,
        float rightFwd, float rightBwd)
    {
        mainThrustInput     = main;
        leftForwardThrust   = leftFwd;
        leftBackwardThrust  = leftBwd;
        rightForwardThrust  = rightFwd;
        rightBackwardThrust = rightBwd;
    }
    void Update()
    {
        // ИСПРАВЛЕНО: Пропускаем ручной ввод если активен автопилот
        if (!autopilotMode)
        {
            HandleInput();
        }

        if (showThrustVectors)
        {
            UpdateThrustVisuals();
        }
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

    void OnDrawGizmos()
    {
        if (showThrustVectors && Application.isPlaying && rb != null)
        {
            DrawThrustGizmos();
        }
    }

    void CalculateThrusterPositions()
    {
        leftThrusterLocalPos = new Vector2(-controlThrusterDistance, -0.5f);
        rightThrusterLocalPos = new Vector2(controlThrusterDistance, -0.5f);
    }

    void HandleInput()
    {
        mainThrustInput = Input.GetKey(mainThrustKey) ? 1f : 0f;

        bool isBraking = Input.GetKey(brakeKey);
        bool isEmergencyBrake = Input.GetKey(emergencyBrakeKey);

        if (isBraking || isEmergencyBrake)
        {
            ApplyBraking(isEmergencyBrake);
        }
        else
        {
            if (Input.GetKey(leftThrustKey))
            {
                leftForwardThrust = 0f;
                leftBackwardThrust = 1f;
                rightForwardThrust = 1f;
                rightBackwardThrust = 0f;
            }
            else if (Input.GetKey(rightThrustKey))
            {
                leftForwardThrust = 1f;
                leftBackwardThrust = 0f;
                rightForwardThrust = 0f;
                rightBackwardThrust = 1f;
            }
            else
            {
                leftForwardThrust = 0f;
                leftBackwardThrust = 0f;
                rightForwardThrust = 0f;
                rightBackwardThrust = 0f;
            }

            leftThrustInput = Mathf.Max(leftForwardThrust, leftBackwardThrust);
            rightThrustInput = Mathf.Max(rightForwardThrust, rightBackwardThrust);
        }
    }

    void ApplyBraking(bool emergency)
    {
        float brakeStrength = emergency ? 1f : 0.7f;
        Vector2 localVelocity = transform.InverseTransformDirection(rb.linearVelocity);
        float angularVel = rb.angularVelocity;

        if (localVelocity.magnitude > 0.1f)
        {
            leftForwardThrust = brakeStrength;
            leftBackwardThrust = 0f;
            rightForwardThrust = brakeStrength;
            rightBackwardThrust = 0f;
        }
        else if (Mathf.Abs(angularVel) > 1f)
        {
            if (angularVel > 0)
            {
                leftForwardThrust = 0f;
                leftBackwardThrust = brakeStrength * 0.5f;
                rightForwardThrust = brakeStrength * 0.5f;
                rightBackwardThrust = 0f;
            }
            else
            {
                leftForwardThrust = brakeStrength * 0.5f;
                leftBackwardThrust = 0f;
                rightForwardThrust = 0f;
                rightBackwardThrust = brakeStrength * 0.5f;
            }
        }
        else
        {
            leftForwardThrust = 0f;
            leftBackwardThrust = 0f;
            rightForwardThrust = 0f;
            rightBackwardThrust = 0f;
        }
    }

    void ApplyThrust()
    {
        if (rb == null) return;

        if (mainThrustInput > 0)
        {
            Vector2 thrustDirection = transform.up;
            Vector2 thrustForce = thrustDirection * mainThrustForce * mainThrustInput;
            Vector2 worldThrusterPos = transform.TransformPoint(mainThrusterLocalPos);
            rb.AddForceAtPosition(thrustForce, worldThrusterPos, ForceMode2D.Force);
        }

        Vector2 leftWorldPos = transform.TransformPoint(leftThrusterLocalPos);
        Vector2 rightWorldPos = transform.TransformPoint(rightThrusterLocalPos);

        if (leftForwardThrust > 0)
        {
            Vector2 force = -transform.up * controlThrustForce * leftForwardThrust;
            rb.AddForceAtPosition(force, leftWorldPos, ForceMode2D.Force);
        }

        if (leftBackwardThrust > 0)
        {
            Vector2 force = transform.up * controlThrustForce * leftBackwardThrust;
            rb.AddForceAtPosition(force, leftWorldPos, ForceMode2D.Force);
        }

        if (rightForwardThrust > 0)
        {
            Vector2 force = -transform.up * controlThrustForce * rightForwardThrust;
            rb.AddForceAtPosition(force, rightWorldPos, ForceMode2D.Force);
        }

        if (rightBackwardThrust > 0)
        {
            Vector2 force = transform.up * controlThrustForce * rightBackwardThrust;
            rb.AddForceAtPosition(force, rightWorldPos, ForceMode2D.Force);
        }
    }

    void CreateThrustVisuals()
    {
        mainThrustLine = CreateLine("MainThrustLine", Color.yellow, 0.1f);
        leftThrustLine = CreateLine("LeftThrustLine", Color.cyan, 0.08f);
        rightThrustLine = CreateLine("RightThrustLine", Color.magenta, 0.08f);
        velocityLine = CreateLine("VelocityLine", Color.green, 0.12f);
        directionLine = CreateLine("DirectionLine", Color.red, 0.1f);
    }

    LineRenderer CreateLine(string name, Color color, float width)
    {
        GameObject lineObj = new GameObject(name);
        lineObj.transform.SetParent(transform);
        LineRenderer line = lineObj.AddComponent<LineRenderer>();
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = color;
        line.endColor = color;
        line.startWidth = width;
        line.endWidth = width;
        line.positionCount = 2;
        line.useWorldSpace = true;
        return line;
    }

    void UpdateThrustVisuals()
    {
        if (rb == null) return;

        float visualScale = 0.001f;

        Vector2 mainPos = transform.TransformPoint(mainThrusterLocalPos);
        if (mainThrustInput > 0)
        {
            mainThrustLine.enabled = true;
            mainThrustLine.SetPosition(0, mainPos);
            mainThrustLine.SetPosition(1, mainPos + (Vector2)transform.up * mainThrustForce * mainThrustInput * visualScale);
        }
        else
        {
            mainThrustLine.enabled = false;
        }

        Vector2 leftPos = transform.TransformPoint(leftThrusterLocalPos);
        if (leftThrustInput > 0)
        {
            leftThrustLine.enabled = true;
            leftThrustLine.SetPosition(0, leftPos);
            leftThrustLine.SetPosition(1, leftPos + (Vector2)transform.up * controlThrustForce * leftThrustInput * visualScale);
        }
        else
        {
            leftThrustLine.enabled = false;
        }

        Vector2 rightPos = transform.TransformPoint(rightThrusterLocalPos);
        if (rightThrustInput > 0)
        {
            rightThrustLine.enabled = true;
            rightThrustLine.SetPosition(0, rightPos);
            rightThrustLine.SetPosition(1, rightPos + (Vector2)transform.up * controlThrustForce * rightThrustInput * visualScale);
        }
        else
        {
            rightThrustLine.enabled = false;
        }

        velocityLine.SetPosition(0, rb.position);
        velocityLine.SetPosition(1, rb.position + rb.linearVelocity * 0.5f);

        directionLine.SetPosition(0, transform.position);
        directionLine.SetPosition(1, (Vector2)transform.position + (Vector2)transform.up * 2f);
    }

    void DrawThrustGizmos()
    {
        float visualScale = 0.001f;

        if (mainThrustInput > 0)
        {
            Vector2 worldPos = transform.TransformPoint(mainThrusterLocalPos);
            Vector2 direction = transform.up;
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(worldPos, worldPos + direction * mainThrustForce * mainThrustInput * visualScale);
            Gizmos.DrawSphere(worldPos, 0.1f);
        }

        if (leftThrustInput > 0)
        {
            Vector2 worldPos = transform.TransformPoint(leftThrusterLocalPos);
            Vector2 direction = transform.up;
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(worldPos, worldPos + direction * controlThrustForce * leftThrustInput * visualScale);
            Gizmos.DrawSphere(worldPos, 0.1f);
        }

        if (rightThrustInput > 0)
        {
            Vector2 worldPos = transform.TransformPoint(rightThrusterLocalPos);
            Vector2 direction = transform.up;
            Gizmos.color = Color.magenta;
            Gizmos.DrawLine(worldPos, worldPos + direction * controlThrustForce * rightThrustInput * visualScale);
            Gizmos.DrawSphere(worldPos, 0.1f);
        }

        Gizmos.color = Color.green;
        Gizmos.DrawLine(rb.position, rb.position + rb.linearVelocity * 0.5f);

        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, (Vector2)transform.position + (Vector2)transform.up * 2f);
    }

    void DisplayDebugInfo()
    {
        if (rb == null) return;

        GUIStyle style = new GUIStyle();
        style.fontSize = 14;
        style.normal.textColor = Color.white;

        int yOffset = 10;
        int lineHeight = 20;

        GUI.Label(new Rect(10, yOffset, 400, 20),
            $"Позиция: ({rb.position.x:F2}, {rb.position.y:F2})", style);
        yOffset += lineHeight;

        GUI.Label(new Rect(10, yOffset, 400, 20),
            $"Скорость: {rb.linearVelocity.magnitude:F2} м/с ({rb.linearVelocity.x:F2}, {rb.linearVelocity.y:F2})", style);
        yOffset += lineHeight;

        GUI.Label(new Rect(10, yOffset, 400, 20),
            $"Угол: {transform.eulerAngles.z:F2}°", style);
        yOffset += lineHeight;

        GUI.Label(new Rect(10, yOffset, 400, 20),
            $"Угловая скорость: {rb.angularVelocity:F2}°/с", style);
        yOffset += lineHeight;

        GUI.Label(new Rect(10, yOffset, 400, 20),
            $"Двигатели: Основной={mainThrustInput:F1} Левый={leftThrustInput:F1} Правый={rightThrustInput:F1}", style);
        yOffset += lineHeight;

        style.normal.textColor = Color.cyan;
        GUI.Label(new Rect(10, yOffset, 500, 20),
            $"RCS: LF={leftForwardThrust:F1} LB={leftBackwardThrust:F1} RF={rightForwardThrust:F1} RB={rightBackwardThrust:F1}", style);
        yOffset += lineHeight;

        // НОВОЕ: Показываем режим автопилота
        if (autopilotMode)
        {
            style.normal.textColor = Color.yellow;
            GUI.Label(new Rect(10, yOffset, 400, 20), "⚠️ РЕЖИМ АВТОПИЛОТА", style);
        }
    }

    // ========== ПУБЛИЧНЫЕ МЕТОДЫ ==========

    /// <summary>
    /// НОВОЕ: Метод для управления из автопилота (все 5 параметров)
    /// </summary>
    public void SetAutopilotControl(float main, float leftFwd, float leftBwd, float rightFwd, float rightBwd)
    {
        autopilotMode = true;

        mainThrustInput = Mathf.Clamp01(main);
        leftForwardThrust = Mathf.Clamp01(leftFwd);
        leftBackwardThrust = Mathf.Clamp01(leftBwd);
        rightForwardThrust = Mathf.Clamp01(rightFwd);
        rightBackwardThrust = Mathf.Clamp01(rightBwd);

        leftThrustInput = Mathf.Max(leftForwardThrust, leftBackwardThrust);
        rightThrustInput = Mathf.Max(rightForwardThrust, rightBackwardThrust);
    }

    /// <summary>
    /// НОВОЕ: Выключить режим автопилота
    /// </summary>
    public void DisableAutopilot()
    {
        autopilotMode = false;
    }

    public void SetThrustInputs(float main, float left, float right)
    {
        mainThrustInput = Mathf.Clamp01(main);
        leftThrustInput = Mathf.Clamp01(left);
        rightThrustInput = Mathf.Clamp01(right);
    }

    public Vector2 GetVelocity()
    {
        return rb != null ? rb.linearVelocity : Vector2.zero;
    }

    public float GetAngularVelocity()
    {
        return rb != null ? rb.angularVelocity : 0f;
    }

    public float MainThrustInput => mainThrustInput;
    public float LeftThrustInput => leftThrustInput;
    public float RightThrustInput => rightThrustInput;
    public float LeftForwardThrust => leftForwardThrust;
    public float LeftBackwardThrust => leftBackwardThrust;
    public float RightForwardThrust => rightForwardThrust;
    public float RightBackwardThrust => rightBackwardThrust;
}