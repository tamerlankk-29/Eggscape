using UnityEngine;

// Неделя 8-9. Панель SafeArea: кнопки и текст не залезают под вырез (notch) и закруглённые углы.
// Screen.safeArea даёт видимый прямоугольник в пикселях. Делим на ширину и высоту экрана ->
// получаем якоря 0..1, и углы панели совпадают с видимой частью экрана. Код из лекции 8-9.
[RequireComponent(typeof(RectTransform))]
public class SafeArea : MonoBehaviour
{
    RectTransform panel;
    Rect last;

    void Awake() { panel = GetComponent<RectTransform>(); Apply(); }
    void Update() { if (Screen.safeArea != last) Apply(); }

    void Apply()
    {
        last = Screen.safeArea;
        Vector2 min = last.position;
        Vector2 max = last.position + last.size;
        min.x /= Screen.width;  min.y /= Screen.height;
        max.x /= Screen.width;  max.y /= Screen.height;
        panel.anchorMin = min;   // the panel's corners follow
        panel.anchorMax = max;   // the visible part of the screen
    }
}