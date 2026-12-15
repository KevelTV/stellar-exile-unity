using System;
using UnityEngine;
using UnityEngine.EventSystems;

// Камера карты: тянешь пальцем, и карта едет за пальцем, а после отпускания плавно тормозит.
// Щипок двумя пальцами меняет масштаб. FocusOn плавно подводит камеру к зданию.
// Границы не дают уехать в пустоту. Касание поверх интерфейса карту не двигает
[DefaultExecutionOrder(-100)]
public class MapCamera : MonoBehaviour
{
    // --- Настройки: размер = половина высоты экрана в игровых единицах ---
    public const float DefaultSize = 4.8f;   // стартовый масштаб
    public const float MinSize = 3.2f;       // максимальное приближение
    public const float MaxSize = 8.5f;       // максимальное отдаление: видна почти вся карта
    const float Friction = 4.5f;             // как быстро гаснет инерция (в секунду)
    const float PanLimit = 7.8f;             // как далеко от центра можно уехать
    const float FocusSmooth = 0.28f;         // время подлёта к зданию, секунды

    // Истина, если текущее касание уже стало перетаскиванием или щипком.
    // Здания и реактор по такому касанию не должны реагировать на тап
    public static bool SuppressTap { get; private set; }

    public event Action DragStarted;

    Camera cam;
    CameraShake shake;
    Vector3 focus;        // точка на земле в центре экрана
    Vector3 velocity;     // инерция, единиц в секунду
    float size = DefaultSize;

    Vector3 goal, goalVel;
    float goalSize, sizeVel;
    bool hasGoal;

    bool pressed, pressOverUi, moved;
    Vector2 startPos, prevPos;
    float prevPinch;

    public void Init(Camera camera, CameraShake shaker)
    {
        cam = camera;
        shake = shaker;
        cam.orthographicSize = size;
    }

    // Плавно подвести камеру к точке p. Здание ставим выше центра: снизу его закроет карточка
    public void FocusOn(Vector3 p, float zoom = 4.6f)
    {
        if (cam == null) return;
        goalSize = Mathf.Clamp(zoom, MinSize, MaxSize);
        float sin = Mathf.Sin(SceneRig.Pitch * Mathf.Deg2Rad);
        goal = ClampPoint(p - GroundForward() * (goalSize * 0.28f / sin));
        goalVel = Vector3.zero;
        sizeVel = 0f;
        velocity = Vector3.zero;
        hasGoal = true;
    }

    void Update()
    {
        if (cam == null) return;
        float dt = Time.unscaledDeltaTime;

        if (Input.touchCount >= 2)
        {
            HandlePinch();
        }
        else
        {
            prevPinch = 0f;
            if (Input.touchCount == 1) HandleTouch(Input.GetTouch(0));
            else if (!Application.isMobilePlatform) HandleMouse();
            else pressed = false;
        }

        if (!pressed)
        {
            if (hasGoal) FollowGoal(dt);
            else
            {
                focus += velocity * dt;
                velocity *= Mathf.Exp(-Friction * dt);
            }
        }

        Vector3 c = ClampPoint(focus);
        if ((c - focus).sqrMagnitude > 0.0001f) velocity = Vector3.zero;
        focus = c;
        cam.orthographicSize = size;
    }

    // Позицию ставим в конце кадра, когда тряска уже посчитана
    void LateUpdate()
    {
        if (cam == null) return;
        Vector3 sh = shake != null ? shake.Offset : Vector3.zero;
        cam.transform.position = focus - cam.transform.forward * SceneRig.Distance + sh;
    }

    // ---------------------------------------------------------------- ввод

    void HandleTouch(Touch t)
    {
        switch (t.phase)
        {
            case TouchPhase.Began:
                Press(t.position, EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(t.fingerId));
                break;
            case TouchPhase.Moved:
            case TouchPhase.Stationary:
                Drag(t.position);
                break;
            default:
                pressed = false;   // палец отпущен
                break;
        }
    }

    // Мышь нужна только для проверки в редакторе
    void HandleMouse()
    {
        if (Input.GetMouseButtonDown(0))
            Press(Input.mousePosition, EventSystem.current != null && EventSystem.current.IsPointerOverGameObject());
        else if (Input.GetMouseButton(0)) Drag(Input.mousePosition);
        else pressed = false;

        float wheel = Input.mouseScrollDelta.y;
        if (wheel != 0f) size = Mathf.Clamp(size - wheel * 0.6f, MinSize, MaxSize);
    }

    void HandlePinch()
    {
        pressed = false;
        velocity = Vector3.zero;
        hasGoal = false;
        SuppressTap = true;

        Touch a = Input.GetTouch(0), b = Input.GetTouch(1);
        var es = EventSystem.current;
        if (es != null && (es.IsPointerOverGameObject(a.fingerId) || es.IsPointerOverGameObject(b.fingerId))) return;

        float d = Vector2.Distance(a.position, b.position);
        if (prevPinch > 1f && d > 1f) size = Mathf.Clamp(size * prevPinch / d, MinSize, MaxSize);
        prevPinch = d;
    }

    void Press(Vector2 pos, bool overUi)
    {
        pressed = true;
        pressOverUi = overUi;
        moved = false;
        startPos = prevPos = pos;
        SuppressTap = false;
        velocity = Vector3.zero;
        hasGoal = false;
    }

    void Drag(Vector2 pos)
    {
        if (!pressed || pressOverUi) return;

        Vector2 d;
        if (!moved)
        {
            // Пока палец не ушёл дальше порога, это ещё тап, а не перетаскивание
            float thr = Mathf.Max(14f, Screen.height * 0.008f);
            if ((pos - startPos).sqrMagnitude < thr * thr) return;
            moved = true;
            SuppressTap = true;
            DragStarted?.Invoke();
            d = pos - startPos;
        }
        else d = pos - prevPos;
        prevPos = pos;

        Vector3 w = ScreenToGround(d);
        focus += w;
        float dt = Mathf.Max(Time.unscaledDeltaTime, 0.001f);
        velocity = Vector3.Lerp(velocity, w / dt, 0.35f);
    }

    // ---------------------------------------------------------------- геометрия

    void FollowGoal(float dt)
    {
        focus = Vector3.SmoothDamp(focus, goal, ref goalVel, FocusSmooth, Mathf.Infinity, dt);
        size = Mathf.SmoothDamp(size, goalSize, ref sizeVel, FocusSmooth, Mathf.Infinity, dt);
        if ((focus - goal).sqrMagnitude < 0.0004f && Mathf.Abs(size - goalSize) < 0.01f) hasGoal = false;
    }

    Vector3 GroundForward()
    {
        Vector3 f = cam.transform.forward;
        f.y = 0f;
        return f.normalized;
    }

    // Сдвиг пальца в пикселях -> сдвиг камеры по земле. Карта следует за пальцем,
    // поэтому знак минус. По вертикали земля сжата синусом угла наклона камеры
    Vector3 ScreenToGround(Vector2 d)
    {
        float perPixel = 2f * size / Screen.height;
        Vector3 right = cam.transform.right;
        right.y = 0f;
        right.Normalize();
        float sin = Mathf.Sin(SceneRig.Pitch * Mathf.Deg2Rad);
        return (-right * d.x - GroundForward() * (d.y / sin)) * perPixel;
    }

    static Vector3 ClampPoint(Vector3 p)
    {
        p.y = 0f;
        float m = p.magnitude;
        return m > PanLimit ? p * (PanLimit / m) : p;
    }
}
