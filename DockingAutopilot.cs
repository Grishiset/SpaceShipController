using UnityEngine;

/// <summary>
/// Автопилот с вектором направления из носа и стабилизацией
/// ЛОГИКА: 
/// - Корабль крутится пока НЕ выполнены ОБА условия:
///   1. Цель в конусе (dot product > threshold)
///   2. Нос смотрит в правильное направление (headingError мал)
/// - Только при выполнении ОБОИХ условий включается тяга
/// </summary>
public class DockingAutopilot : MonoBehaviour
{
    [Header("Ссылки")]
    public SpaceshipController2D shipController;
    public RelativePositionDisplay positionDisplay;
    public TargetShipVisual2D targetShip;

    [Header("Управление")]
    public KeyCode activateKey = KeyCode.T;
    public KeyCode cancelKey = KeyCode.Escape;
    public bool autopilotActive = false;

    [Header("Параметры стыковки")]
    [Tooltip("Максимальное расстояние активации")]
    public float maxDistance = 50f;

    [Tooltip("Минимальное расстояние (стоп)")]
    public float minDistance = 2f;

    [Tooltip("Максимальная скорость сближения")]
    public float maxApproachSpeed = 5f;

    [Tooltip("Время удержания позиции для успеха")]
    public float holdTime = 3f;

    [Header("Коэффициенты управления")]
    [Range(0.1f, 10f)]
    [Tooltip("Усиление подруливания")]
    public float rotationKp = 3.0f;

    [Range(0f, 1f)]
    [Tooltip("Коэффициент демпфирования")]
    public float angularDampingKp = 0.15f;

    [Header("Параметры стабилизации")]
    [Range(0.1f, 5f)]
    [Tooltip("Усиление стабилизации ориентации")]
    public float stabilizationKp = 2.0f;

    [Range(0f, 1f)]
    [Tooltip("Коэффициент гашения инерции вращения")]
    public float inertiaCompensationKp = 0.3f;

    [Header("Параметры коррекции курса")]
    [Tooltip("Угол конуса допустимого отклонения (градусы)")]
    [Range(1f, 30f)]
    public float coneAngle = 10f;

    [Tooltip("Допустимая ошибка направления для включения тяги (градусы)")]
    [Range(0.5f, 10f)]
    public float headingTolerance = 3f;

    [Tooltip("Дистанция начала финальной подстройки люка (зона стыковки)")]
    public float finalAlignmentDistance = 1.5f;

    [Header("Допуски")]
    public float positionTolerance = 1f;
    public float angleTolerance = 10f;
    public float velocityTolerance = 0.5f;
    public float angularVelocityTolerance = 3f;

    [Header("Визуализация")]
    public bool showDebugInfo = true;
    public bool showGizmos = true;

    // Внутренние переменные
    private Rigidbody2D rb;
    private LargeShipController targetController;
    private float holdTimer = 0f;
    private bool isAligned = false;

    // СТАБИЛИЗАЦИЯ
    private bool stabilizationActive = false;
    private float targetHeadingAngle = 0f;

    // Управляющие сигналы
    private float mainThrust = 0f;
    private float leftForward = 0f;
    private float leftBackward = 0f;
    private float rightForward = 0f;
    private float rightBackward = 0f;

    // DEBUG
    private float debugHeadingError = 0f;
    private float debugDockAngleError = 0f;
    private float debugAngularVelocity = 0f;
    private float debugDotProduct = 0f;
    private bool debugInsideCone = false;
    private bool debugHeadingGood = false;
    private string debugPhase = "";
    private string debugRotationDirection = "";
    private float debugRelativeVelocity = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (shipController == null)
            shipController = GetComponent<SpaceshipController2D>();

        if (positionDisplay == null)
            positionDisplay = GetComponent<RelativePositionDisplay>();

        if (targetShip != null)
        {
            targetController = targetShip.GetComponent<LargeShipController>();
            if (targetController == null)
            {
                Debug.LogError("⚠️ У целевого корабля нет LargeShipController!");
                enabled = false;
                return;
            }
        }

        ValidateComponents();
    }

    void ValidateComponents()
    {
        bool valid = true;

        if (rb == null)
        {
            Debug.LogError("❌ Rigidbody2D не найден!");
            valid = false;
        }

        if (shipController == null)
        {
            Debug.LogError("❌ SpaceshipController2D не найден!");
            valid = false;
        }

        if (targetShip == null)
        {
            Debug.LogError("❌ TargetShipVisual2D не назначен!");
            valid = false;
        }

        if (positionDisplay == null)
        {
            Debug.LogError("❌ RelativePositionDisplay не найден!");
            valid = false;
        }

        if (!valid)
        {
            enabled = false;
            return;
        }

        Debug.Log("✅ Автопилот инициализирован");
    }

    void Update()
    {
        HandleInput();
        if (autopilotActive)
            UpdateAutopilot();
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(activateKey) && !autopilotActive)
            ActivateAutopilot();

        if (Input.GetKeyDown(cancelKey) && autopilotActive)
            DeactivateAutopilot();
    }

    void ActivateAutopilot()
    {
        float distance = positionDisplay.GetDistanceToDockingPort();
        if (distance > maxDistance)
        {
            Debug.LogWarning($"⚠️ Слишком далеко: {distance:F1}м (макс: {maxDistance}м)");
            return;
        }

        autopilotActive = true;
        holdTimer = 0f;
        isAligned = false;
        stabilizationActive = false;
        
        Debug.Log("🚀 АВТОПИЛОТ АКТИВИРОВАН");
    }

    void DeactivateAutopilot()
    {
        autopilotActive = false;
        holdTimer = 0f;
        stabilizationActive = false;
        ResetControl();
        shipController.DisableAutopilot();
        Debug.Log("⚠️ АВТОПИЛОТ ДЕАКТИВИРОВАН");
    }

    void UpdateAutopilot()
    {
        // 1. Получаем данные о позиции
        Vector2 dockingPortPos = targetShip.GetDockingPortWorldPosition();
        Vector2 shipPos = rb.position;
        Vector2 toTarget = dockingPortPos - shipPos;
        float distance = toTarget.magnitude;

        // ВЕКТОР НАПРАВЛЕНИЯ МАЛЕНЬКОГО КОРАБЛЯ (выходит из носа наружу)
        Vector2 shipHeading = (Vector2)transform.up;
        
        // Текущая угловая скорость
        float currentAngularVel = rb.angularVelocity;
        debugAngularVelocity = currentAngularVel;

        // Относительная скорость
        Vector2 targetVelocity = targetController.GetVelocity();
        Vector2 relativeVelocity = rb.linearVelocity - targetVelocity;
        debugRelativeVelocity = relativeVelocity.magnitude;

        // RESET управляющих сигналов
        ResetControl();

        // 2. Определяем режим работы в зависимости от дистанции
        
        if (distance > finalAlignmentDistance)
        {
            // ===== РЕЖИМ 1: ПОЛЕТ К ЦЕЛИ (НОС К ТОЧКЕ СТЫКОВКИ) =====
            
            // Вычисляем угол отклонения между вектором носа и линией к цели
            float headingError = CalculateHeadingError(toTarget);
            debugHeadingError = headingError;
            
            // ПРОВЕРКА УСЛОВИЯ 1: Находится ли цель в конусе через dot product?
            Vector2 targetDirection = toTarget.normalized;
            float dotProduct = Vector2.Dot(shipHeading, targetDirection);
            debugDotProduct = dotProduct;
            
            // Конус определяется через cos(coneAngle)
            float coneAngleRad = coneAngle * Mathf.Deg2Rad;
            float coneDotThreshold = Mathf.Cos(coneAngleRad);
            
            // УСЛОВИЕ 1: ЦЕЛЬ ВПЕРЕДИ В КОНУСЕ
            bool targetInCone = dotProduct > coneDotThreshold;
            debugInsideCone = targetInCone;
            
            // УСЛОВИЕ 2: НОС СМОТРИТ В ПРАВИЛЬНОЕ НАПРАВЛЕНИЕ
            bool headingGood = Mathf.Abs(headingError) < headingTolerance;
            debugHeadingGood = headingGood;
            
            // ОБА УСЛОВИЯ ДОЛЖНЫ ВЫПОЛНЯТЬСЯ ОДНОВРЕМЕННО
            bool readyForThrust = targetInCone && headingGood;
            
            if (!readyForThrust)
            {
                // === НЕ ГОТОВЫ К ТЯГЕ: ПРОДОЛЖАЕМ ИСКАТЬ НАПРАВЛЕНИЕ ===
                
                if (stabilizationActive)
                {
                    DeactivateStabilization();
                }
                
                if (!targetInCone && !headingGood)
                {
                    debugPhase = $"РЕЖИМ 1: ПОИСК - НЕ В КОНУСЕ И НЕ ВЫРОВНЕН";
                }
                else if (!targetInCone)
                {
                    debugPhase = $"РЕЖИМ 1: ПОИСК - НЕ В КОНУСЕ (dot={dotProduct:F3})";
                }
                else if (!headingGood)
                {
                    debugPhase = $"РЕЖИМ 1: ПОИСК - НЕ ВЫРОВНЕН (ошибка={headingError:F1}°)";
                }
                
                // Активная коррекция курса - ПОВОРОТ НОСОМ К ТОЧКЕ СТЫКОВКИ
                ApplyCourseCorrection(headingError);
                
                // Тяга ЗАПРЕЩЕНА пока не выполнены оба условия
                mainThrust = 0f;
            }
            else
            {
                // === ОБА УСЛОВИЯ ВЫПОЛНЕНЫ: СТАБИЛИЗАЦИЯ + ТЯГА ===
                
                if (!stabilizationActive)
                {
                    ActivateStabilization();
                }
                
                debugPhase = $"РЕЖИМ 1: ПОЛЕТ К ЦЕЛИ (дист={distance:F1}м)";
                debugRotationDirection = "✓ ЗАФИКСИРОВАНА";
                
                // Применяем стабилизацию
                ApplyStabilization();
                
                // Главный двигатель работает
                mainThrust = Mathf.Clamp01(maxApproachSpeed * 0.3f);
            }
        }
        else
        {
            // ===== РЕЖИМ 2: ФИНАЛЬНАЯ СТЫКОВКА =====
            debugPhase = "РЕЖИМ 2: ФИНАЛЬНАЯ СТЫКОВКА";
            
            if (stabilizationActive)
            {
                DeactivateStabilization();
            }
            
            // ТЕПЕРЬ ВЫРАВНИВАЕМ ЛЮКИ
            float dockAngleError = CalculateDockAlignmentError();
            debugDockAngleError = dockAngleError;
            
            // Точная коррекция угла стыковки
            ApplyCourseCorrection(dockAngleError);
            
            // Медленное сближение
            ApplyFinalApproach(distance);
            
            // Проверка условий стыковки
            CheckCompletion(distance);
        }

        // 3. Применяем управление
        shipController.SetAutopilotControl(mainThrust, leftForward, leftBackward, rightForward, rightBackward);
    }

    /// <summary>
    /// Активирует стабилизацию - фиксирует текущую ориентацию
    /// </summary>
    void ActivateStabilization()
    {
        stabilizationActive = true;
        targetHeadingAngle = transform.eulerAngles.z;
        Debug.Log($"🔒 СТАБИЛИЗАЦИЯ АКТИВИРОВАНА! Зафиксирован угол: {targetHeadingAngle:F1}°");
    }

    /// <summary>
    /// Деактивирует стабилизацию
    /// </summary>
    void DeactivateStabilization()
    {
        stabilizationActive = false;
        Debug.Log("🔓 СТАБИЛИЗАЦИЯ ДЕАКТИВИРОВАНА");
    }

    /// <summary>
    /// Система стабилизации - держит зафиксированную ориентацию
    /// </summary>
    void ApplyStabilization()
    {
        float currentHeadingAngle = transform.eulerAngles.z;
        float orientationError = Mathf.DeltaAngle(currentHeadingAngle, targetHeadingAngle);
        
        float currentAngularVel = rb.angularVelocity;
        float targetAngularVel = targetController.GetAngularVelocity();
        float angularVelError = currentAngularVel - targetAngularVel;
        
        // ПРИОРИТЕТ 1: Компенсация инерции вращения
        if (Mathf.Abs(angularVelError) > 0.5f)
        {
            ApplyInertiaCompensation(angularVelError);
        }
        
        // ПРИОРИТЕТ 2: Коррекция отклонения ориентации
        if (Mathf.Abs(orientationError) > 0.5f)
        {
            ApplyOrientationCorrection(orientationError);
        }
    }

    /// <summary>
    /// Активная компенсация инерции вращения
    /// </summary>
    void ApplyInertiaCompensation(float angularVelError)
    {
        float compensationControl = Mathf.Clamp(angularVelError * inertiaCompensationKp, -1.0f, 1.0f);
        
        if (Mathf.Abs(compensationControl) < 0.05f)
            return;
        
        if (compensationControl > 0)
        {
            leftBackward = Mathf.Max(leftBackward, Mathf.Abs(compensationControl));
            rightForward = Mathf.Max(rightForward, Mathf.Abs(compensationControl));
        }
        else
        {
            leftForward = Mathf.Max(leftForward, Mathf.Abs(compensationControl));
            rightBackward = Mathf.Max(rightBackward, Mathf.Abs(compensationControl));
        }
    }

    /// <summary>
    /// Коррекция отклонения от зафиксированной ориентации
    /// </summary>
    void ApplyOrientationCorrection(float orientationError)
    {
        float correctionControl = Mathf.Clamp(orientationError * stabilizationKp * 0.01f, -0.3f, 0.3f);
        
        if (Mathf.Abs(correctionControl) < 0.02f)
            return;
        
        if (correctionControl > 0)
        {
            leftBackward = Mathf.Max(leftBackward, Mathf.Abs(correctionControl));
            rightForward = Mathf.Max(rightForward, Mathf.Abs(correctionControl));
        }
        else
        {
            leftForward = Mathf.Max(leftForward, Mathf.Abs(correctionControl));
            rightBackward = Mathf.Max(rightBackward, Mathf.Abs(correctionControl));
        }
    }

    /// <summary>
    /// Вычисляет угол отклонения носа от линии к цели
    /// </summary>
    float CalculateHeadingError(Vector2 toTarget)
    {
        Vector2 shipHeading = (Vector2)transform.up;
        Vector2 targetDirection = toTarget.normalized;
        
        return Vector2.SignedAngle(shipHeading, targetDirection);
    }

    /// <summary>
    /// Вычисляет угол для выравнивания люка к люку
    /// Используется ТОЛЬКО в режиме финальной стыковки
    /// </summary>
    float CalculateDockAlignmentError()
    {
        // Направление люка большого корабля (куда смотрит его люк)
        Vector2 targetDockDirection = targetShip.GetDockingPortDirection();
        
        // Направление нашего люка (противоположное носу, т.к. люк "внизу")
        Vector2 shipDockDirection = -(Vector2)transform.up;
        
        // Целевое направление - противоположное направлению люка цели
        // Чтобы люки смотрели друг на друга
        Vector2 desiredDirection = -targetDockDirection;
        
        // Угол между нашим текущим направлением люка и желаемым
        float angleError = Vector2.SignedAngle(shipDockDirection, desiredDirection);
        
        return angleError;
    }

    /// <summary>
    /// Коррекция курса через RCS
    /// </summary>
    void ApplyCourseCorrection(float angleError)
    {
        if (Mathf.Abs(angleError) < 0.5f)
        {
            if (debugRotationDirection == "" || debugRotationDirection.Contains("ВЛЕВО") || debugRotationDirection.Contains("ВПРАВО"))
            {
                debugRotationDirection = "Нет коррекции";
            }
            return;
        }

        // Вычисляем интенсивность
        float rcsCommand = Mathf.Abs(angleError) * 0.025f;
        rcsCommand = Mathf.Clamp(rcsCommand, 0.15f, 1.0f);
        
        if (Mathf.Abs(angleError) > 90f)
        {
            rcsCommand = 1.0f;
        }

        // Выбор направления по знаку угла
        // angleError > 0 => нужно повернуть влево (против часовой)
        // angleError < 0 => нужно повернуть вправо (по часовой)
        if (angleError > 0)
        {
            // ПОВОРОТ ВЛЕВО (против часовой стрелки)
            if (debugRotationDirection == "" || debugRotationDirection == "Нет коррекции")
            {
                debugRotationDirection = $"⬅ ВЛЕВО {angleError:F0}°";
            }
            // Левый двигатель назад, правый вперед => поворот влево
            leftBackward = Mathf.Max(leftBackward, rcsCommand);
            rightForward = Mathf.Max(rightForward, rcsCommand);
        }
        else
        {
            // ПОВОРОТ ВПРАВО (по часовой стрелке)
            if (debugRotationDirection == "" || debugRotationDirection == "Нет коррекции")
            {
                debugRotationDirection = $"➡ ВПРАВО {Mathf.Abs(angleError):F0}°";
            }
            // Левый двигатель вперед, правый назад => поворот вправо
            leftForward = Mathf.Max(leftForward, rcsCommand);
            rightBackward = Mathf.Max(rightBackward, rcsCommand);
        }
        
        // Гашение избыточной угловой скорости
        float currentAngularVel = rb.angularVelocity;
        float targetAngularVel = targetController.GetAngularVelocity();
        float angularVelError = currentAngularVel - targetAngularVel;
        
        if (Mathf.Abs(angularVelError) > 15f)
        {
            ApplyAngularDamping(angularVelError * 0.6f);
        }
    }

    void ApplyAngularDamping(float angularVelError)
    {
        float dampingControl = Mathf.Clamp(angularVelError * angularDampingKp, -0.8f, 0.8f);

        if (dampingControl > 0.05f)
        {
            // Вращаемся по часовой => тормозим
            leftBackward = Mathf.Max(leftBackward, Mathf.Abs(dampingControl));
            rightForward = Mathf.Max(rightForward, Mathf.Abs(dampingControl));
        }
        else if (dampingControl < -0.05f)
        {
            // Вращаемся против часовой => тормозим
            leftForward = Mathf.Max(leftForward, Mathf.Abs(dampingControl));
            rightBackward = Mathf.Max(rightBackward, Mathf.Abs(dampingControl));
        }
    }

    void ApplyFinalApproach(float distance)
    {
        if (distance > positionTolerance)
        {
            // Очень медленное сближение
            mainThrust = 0.08f;
        }
        else
        {
            mainThrust = 0f;
        }
    }

    void CheckCompletion(float distance)
    {
        bool positionGood = distance < positionTolerance;
        
        float dockAngleError = CalculateDockAlignmentError();
        bool angleGood = Mathf.Abs(dockAngleError) < angleTolerance;
        
        Vector2 relativeVelocity = rb.linearVelocity - targetController.GetVelocity();
        bool velocityGood = relativeVelocity.magnitude < velocityTolerance;
        
        float currentAngularVel = rb.angularVelocity;
        float targetAngularVel = targetController.GetAngularVelocity();
        bool angularVelGood = Mathf.Abs(currentAngularVel - targetAngularVel) < angularVelocityTolerance;

        isAligned = angleGood && angularVelGood;

        if (positionGood && velocityGood && angleGood && angularVelGood)
        {
            holdTimer += Time.deltaTime;
            if (holdTimer >= holdTime)
            {
                Debug.Log("✅ СТЫКОВКА УСПЕШНО ЗАВЕРШЕНА!");
                DeactivateAutopilot();
            }
        }
        else
        {
            holdTimer = 0f;
        }
    }

    void ResetControl()
    {
        mainThrust = 0f;
        leftForward = 0f;
        leftBackward = 0f;
        rightForward = 0f;
        rightBackward = 0f;
    }

    void OnGUI()
    {
        if (!showDebugInfo) return;

        GUIStyle headerStyle = new GUIStyle();
        headerStyle.fontSize = 18;
        headerStyle.normal.textColor = autopilotActive ? Color.cyan : Color.gray;
        headerStyle.fontStyle = FontStyle.Bold;

        GUIStyle style = new GUIStyle();
        style.fontSize = 14;
        style.normal.textColor = Color.white;

        int x = Screen.width - 900;
        int y = 150;
        int h = 22;

        GUI.color = new Color(0, 0, 0, 0.7f);
        GUI.Box(new Rect(x - 10, y - 10, 890, autopilotActive ? 420 : 80), "");
        GUI.color = Color.white;

        GUI.Label(new Rect(x, y, 870, 25),
            $"🚀 АВТОПИЛОТ [{(autopilotActive ? "ВКЛ" : "ВЫКЛ")}]", headerStyle);
        y += h + 3;

        if (autopilotActive)
        {
            float distance = positionDisplay.GetDistanceToDockingPort();
            float coneAngleRad = coneAngle * Mathf.Deg2Rad;
            float coneDotThreshold = Mathf.Cos(coneAngleRad);

            // Режим
            style.normal.textColor = Color.yellow;
            GUI.Label(new Rect(x, y, 870, 20), debugPhase, style);
            y += h;

            // Расстояние
            style.normal.textColor = Color.cyan;
            string distanceInfo = $"Расстояние: {distance:F2}м";
            if (distance > finalAlignmentDistance)
            {
                distanceInfo += " (ПОЛЕТ К ЦЕЛИ)";
                style.normal.textColor = Color.green;
            }
            else
            {
                distanceInfo += " (СТЫКОВКА)";
                style.normal.textColor = Color.magenta;
            }
            GUI.Label(new Rect(x, y, 870, 20), distanceInfo, style);
            y += h;

            // Относительная скорость
            style.normal.textColor = debugRelativeVelocity < velocityTolerance ? Color.green : Color.yellow;
            GUI.Label(new Rect(x, y, 870, 20), 
                $"⚡ Относительная скорость: {debugRelativeVelocity:F2}м/с", style);
            y += h;

            // Для режима полета к цели
            if (debugPhase.Contains("РЕЖИМ 1"))
            {
                // УСЛОВИЕ 1: DOT PRODUCT
                style.normal.textColor = debugInsideCone ? Color.green : Color.red;
                GUI.Label(new Rect(x, y, 870, 20),
                    $"📍 УСЛОВИЕ 1 - В конусе: {(debugInsideCone ? "✓ ДА" : "✗ НЕТ")} (dot={debugDotProduct:F3}, порог={coneDotThreshold:F3})", style);
                y += h;

                // УСЛОВИЕ 2: HEADING ERROR
                style.normal.textColor = debugHeadingGood ? Color.green : Color.red;
                GUI.Label(new Rect(x, y, 870, 20),
                    $"📐 УСЛОВИЕ 2 - Выровнен: {(debugHeadingGood ? "✓ ДА" : "✗ НЕТ")} (ошибка={debugHeadingError:F1}°, допуск={headingTolerance:F1}°)", style);
                y += h;

                // ОБА УСЛОВИЯ
                bool readyForThrust = debugInsideCone && debugHeadingGood;
                style.normal.textColor = readyForThrust ? Color.green : Color.red;
                style.fontStyle = FontStyle.Bold;
                GUI.Label(new Rect(x, y, 870, 20),
                    $"🎯 ОБА УСЛОВИЯ: {(readyForThrust ? "✓ ВЫПОЛНЕНЫ - ТЯГА РАЗРЕШЕНА" : "✗ НЕ ВЫПОЛНЕНЫ - ПОИСК НАПРАВЛЕНИЯ")}", style);
                style.fontStyle = FontStyle.Normal;
                y += h;

                // Стабилизация
                if (stabilizationActive)
                {
                    style.normal.textColor = Color.green;
                    GUI.Label(new Rect(x, y, 870, 20), $"🔒 Стабилизация: АКТИВНА (угол {targetHeadingAngle:F1}°)", style);
                    y += h;
                }
            }

            // Отклонение
            if (debugPhase.Contains("РЕЖИМ 2"))
            {
                // В режиме стыковки показываем ошибку люка
                style.normal.textColor = Mathf.Abs(debugDockAngleError) < angleTolerance ? Color.green : Color.red;
                GUI.Label(new Rect(x, y, 870, 20), $"Ошибка выравнивания люка: {debugDockAngleError:F1}°", style);
                y += h;
            }
            else
            {
                // В режиме 1 показываем отклонение носа
                style.normal.textColor = Mathf.Abs(debugHeadingError) <= headingTolerance ? Color.green : Color.yellow;
                GUI.Label(new Rect(x, y, 870, 20), $"Отклонение носа: {debugHeadingError:F1}°", style);
                y += h;
            }

            // Поворот
            if (debugRotationDirection != "" && debugRotationDirection != "Нет коррекции" && debugRotationDirection != "✓ ЗАФИКСИРОВАНА")
            {
                style.normal.textColor = Color.yellow;
                GUI.Label(new Rect(x, y, 870, 20), $"Управление: {debugRotationDirection}", style);
                y += h;
            }

            // Угловая скорость
            style.normal.textColor = Mathf.Abs(debugAngularVelocity) < 3f ? Color.green : Color.yellow;
            GUI.Label(new Rect(x, y, 870, 20), $"Угл. скорость: {debugAngularVelocity:F1}°/с", style);
            y += h;

            // Тяга
            style.normal.textColor = mainThrust > 0 ? Color.green : Color.gray;
            GUI.Label(new Rect(x, y, 870, 20),
                $"Главный двигатель: {(mainThrust > 0 ? $"✓ {mainThrust:F2}" : "⚪ ВЫКЛ")}", style);
            y += h;

            // Скорость
            Vector2 currentVel = rb.linearVelocity;
            style.normal.textColor = Color.cyan;
            GUI.Label(new Rect(x, y, 870, 20), $"Абсолютная скорость: {currentVel.magnitude:F2}м/с", style);
            y += h;

            if (holdTimer > 0)
            {
                style.normal.textColor = Color.green;
                GUI.Label(new Rect(x, y, 870, 20), $"Удержание позиции: {holdTimer:F1}s / {holdTime:F1}s", style);
                y += h;
            }

            style.fontSize = 12;
            style.normal.textColor = Color.gray;
            GUI.Label(new Rect(x, y, 870, 20),
                $"RCS: LF={leftForward:F2} LB={leftBackward:F2} RF={rightForward:F2} RB={rightBackward:F2}", style);
            y += h;

            style.normal.textColor = Color.gray;
            GUI.Label(new Rect(x, y, 870, 20), $"[{cancelKey}] - Отмена", style);
        }
        else
        {
            style.normal.textColor = Color.gray;
            GUI.Label(new Rect(x, y, 870, 20), $"[{activateKey}] - Активировать", style);
        }
    }

    void OnDrawGizmos()
    {
        if (!showGizmos || !autopilotActive || targetShip == null || rb == null)
            return;

        Vector2 shipPos = rb.position;
        Vector2 targetPos = targetShip.GetDockingPortWorldPosition();
        Vector2 toTarget = targetPos - shipPos;
        float distance = toTarget.magnitude;
        
        // ВЕКТОР НАПРАВЛЕНИЯ ИЗ НОСА
        Vector2 shipHeading = (Vector2)transform.up;

        // Линия к цели (голубая)
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(shipPos, targetPos);

        // ВЕКТОР НАПРАВЛЕНИЯ ИЗ НОСА (зеленая стрелка)
        Gizmos.color = Color.green;
        Vector2 nosePosition = shipPos + shipHeading * 1.5f;
        Gizmos.DrawLine(shipPos, nosePosition + shipHeading * 4f);
        
        // Стрелка на конце вектора
        Vector2 arrowEnd = nosePosition + shipHeading * 4f;
        Gizmos.DrawLine(arrowEnd, arrowEnd - RotateVector(shipHeading, 0.3f) * 0.5f);
        Gizmos.DrawLine(arrowEnd, arrowEnd - RotateVector(shipHeading, -0.3f) * 0.5f);

        // ВЕКТОР НАПРАВЛЕНИЯ ЛЮКА (красная стрелка, противоположная носу)
        Vector2 shipDockDirection = -shipHeading;
        Gizmos.color = Color.red;
        Gizmos.DrawLine(shipPos, shipPos + shipDockDirection * 2f);

        // ЦЕЛЕВОЕ НАПРАВЛЕНИЕ ЛЮКА (желтая стрелка)
        Vector2 targetDockDirection = targetShip.GetDockingPortDirection();
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(targetPos, targetPos + targetDockDirection * 2f);

        // КОНУС ВПЕРЕДИ ОТ НОСА
        float coneAngleRad = coneAngle * Mathf.Deg2Rad;
        float coneDotThreshold = Mathf.Cos(coneAngleRad);
        float dotProduct = Vector2.Dot(shipHeading, toTarget.normalized);
        bool targetInCone = dotProduct > coneDotThreshold;
        
        Gizmos.color = targetInCone ? new Color(0, 1, 0, 0.5f) : new Color(1, 0, 0, 0.3f);
        
        // Рисуем конус из носа корабля
        Vector2 coneOrigin = nosePosition;
        float coneLength = Mathf.Min(toTarget.magnitude, 8f);
        
        Vector2 upperBound = coneOrigin + RotateVector(shipHeading, coneAngleRad) * coneLength;
        Vector2 lowerBound = coneOrigin + RotateVector(shipHeading, -coneAngleRad) * coneLength;
        
        Gizmos.DrawLine(coneOrigin, upperBound);
        Gizmos.DrawLine(coneOrigin, lowerBound);
        Gizmos.DrawLine(upperBound, lowerBound);

        // Нос корабля (цвет зависит от статуса)
        if (distance <= finalAlignmentDistance)
        {
            Gizmos.color = Color.magenta;  // Финальная стыковка
        }
        else if (stabilizationActive)
        {
            Gizmos.color = Color.green;  // Оба условия выполнены - стабилизация + тяга
        }
        else if (targetInCone)
        {
            Gizmos.color = Color.yellow;  // В конусе, но не выровнен
        }
        else
        {
            Gizmos.color = Color.red;  // Не в конусе - поиск
        }
        Gizmos.DrawLine(shipPos, shipPos + shipHeading * 2f);

        // Вектор относительной скорости (если есть)
        Vector2 relativeVel = rb.linearVelocity - targetController.GetVelocity();
        if (relativeVel.magnitude > 0.1f)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawLine(shipPos, shipPos + relativeVel.normalized * 3f);
        }

        // ЗОНА СТЫКОВКИ (магента окружность)
        Gizmos.color = new Color(1, 0, 1, 0.5f);
        DrawCircle(targetPos, finalAlignmentDistance, 24);

        // Допуск позиции (синяя)
        Gizmos.color = new Color(0, 0.5f, 1, 0.3f);
        DrawCircle(targetPos, positionTolerance, 16);
    }

    Vector2 RotateVector(Vector2 v, float angleRad)
    {
        float cos = Mathf.Cos(angleRad);
        float sin = Mathf.Sin(angleRad);
        return new Vector2(v.x * cos - v.y * sin, v.x * sin + v.y * cos);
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
}
