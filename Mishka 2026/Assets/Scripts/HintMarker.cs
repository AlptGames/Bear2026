using UnityEngine;
using TMPro;

public class HintMarker : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform target;              // Цель
    public Transform player;              // Игрок
    public Camera mainCamera;             // Камера

    [Header("Marker Prefab")]
    public RectTransform markerPrefab;    // Префаб с Image + TMP_Text
    private RectTransform markerUI;       // Копия префаба
    private TMP_Text distanceTMP;         // Текст внутри префаба

    [Header("Marker Offset")]
    public Vector3 offset = new Vector3(0, 2, 0);

    [Header("Scale Settings")]
    public float maxSize = 1.5f;
    public float minSize = 0.5f;
    public float distanceScaleFactor = 0.05f;

    [Header("Screen Edge Settings")]
    public float edgeBuffer = 50f;

    [Header("Hide Marker Settings")]
    public float hideDistance = 2.0f;
    public float screenOverlapThreshold = 30f;

    void Start()
    {
        if (markerPrefab == null)
        {
            Debug.LogError("Marker Prefab is not assigned!");
            return;
        }

        // Отключаем оригинал
        markerPrefab.gameObject.SetActive(false);

        // Создаём копию
        markerUI = Instantiate(markerPrefab, markerPrefab.parent);
        markerUI.gameObject.SetActive(true);

        // Находим TMP_Text внутри
        distanceTMP = markerUI.GetComponentInChildren<TMP_Text>();
    }

    void Update()
    {
        if (target == null || markerUI == null || mainCamera == null || player == null)
            return;

        Vector3 worldPos = target.position + offset;
        Vector3 screenPos = mainCamera.WorldToScreenPoint(worldPos);
        float distanceToTarget = Vector3.Distance(player.position, target.position);

        // Скрываем, если слишком близко или перекрывает игрока
        Vector3 playerScreenPos = mainCamera.WorldToScreenPoint(player.position);
        bool closeOnScreen = Vector2.Distance(playerScreenPos, screenPos) < screenOverlapThreshold;
        if (distanceToTarget < hideDistance || closeOnScreen)
        {
            markerUI.gameObject.SetActive(false);
            return;
        }

        // Проверка, если цель позади камеры
        bool isBehindCamera = screenPos.z < 0;
        if (isBehindCamera)
        {
            screenPos *= -1;
            screenPos.z = 0.01f;
        }

        float screenWidth = Screen.width;
        float screenHeight = Screen.height;
        Vector2 screenCenter = new Vector2(screenWidth / 2f, screenHeight / 2f);

        // На экране ли цель
        bool isOnScreen = screenPos.z > 0 &&
                          screenPos.x >= 0 && screenPos.x <= screenWidth &&
                          screenPos.y >= 0 && screenPos.y <= screenHeight;

        // Логика "врезания" в края
        Vector2 clampedScreenPos;
        if (isOnScreen)
        {
            clampedScreenPos = screenPos;
        }
        else
        {
            Vector2 fromCenter = new Vector2(screenPos.x, screenPos.y) - screenCenter;
            Vector2 dir = fromCenter.normalized;

            float halfWidth = (screenWidth / 2f) - edgeBuffer;
            float halfHeight = (screenHeight / 2f) - edgeBuffer;

            float slope = dir.y / dir.x;
            Vector2 edgeHit = screenCenter;

            if (Mathf.Abs(slope) < (halfHeight / halfWidth))
            {
                // Достигаем боковой границы
                edgeHit.x += Mathf.Sign(dir.x) * halfWidth;
                edgeHit.y += Mathf.Sign(dir.x) * halfWidth * slope;
            }
            else
            {
                // Достигаем верхней/нижней границы
                edgeHit.y += Mathf.Sign(dir.y) * halfHeight;
                edgeHit.x += Mathf.Sign(dir.y) * halfHeight / slope;
            }

            clampedScreenPos = new Vector2(
                Mathf.Clamp(edgeHit.x, edgeBuffer, screenWidth - edgeBuffer),
                Mathf.Clamp(edgeHit.y, edgeBuffer, screenHeight - edgeBuffer)
            );
        }

        // Устанавливаем позицию маркера
        markerUI.position = clampedScreenPos;
        markerUI.gameObject.SetActive(true);

        // Масштаб
        float scale = Mathf.Clamp(1 / (distanceToTarget * distanceScaleFactor), minSize, maxSize);
        markerUI.localScale = Vector3.one * scale;

        // Поворот
        if (!isOnScreen)
        {
            Vector2 directionToTarget = clampedScreenPos - screenCenter;
            float angle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg;
            markerUI.rotation = Quaternion.Euler(0, 0, angle - 90);
        }
        else
        {
            markerUI.rotation = Quaternion.identity;
        }

        // Текст дистанции
        if (distanceTMP != null)
        {
            distanceTMP.text = $"{Mathf.RoundToInt(distanceToTarget)}m";
        }
    }
}

