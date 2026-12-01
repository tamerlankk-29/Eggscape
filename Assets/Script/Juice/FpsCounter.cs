using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

// Счётчик FPS и кнопка FX ON/OFF внизу по центру (между джойстиком и кнопками).
// Интерфейс строится кодом, поэтому в сценах ничего добавлять не нужно.
// Виден только в редакторе и в Development Build: в обычном билде его нет.
public class FpsCounter : MonoBehaviour
{
    static FpsCounter I;

    TMP_Text label;
    float timer;
    int frames;
    int fps;

    void Awake()
    {
        I = this;
        Application.targetFrameRate = 60;     // телефоны по умолчанию держат 30
        if (Debug.isDebugBuild) BuildUi();
    }

    void Update()
    {
        // J в редакторе = то же, что кнопка FX
        if (Keyboard.current != null && Keyboard.current.jKey.wasPressedThisFrame) JuiceSwitch.Toggle();

        frames++;
        timer += Time.unscaledDeltaTime;      // реальное время: верно и во время hit stop
        if (timer < 0.5f) return;             // новый текст 2 раза в секунду
        fps = Mathf.RoundToInt(frames / timer);
        frames = 0;
        timer = 0f;
        RefreshLabel();
    }

    public static void RefreshLabel()
    {
        if (I == null || I.label == null) return;
        I.label.text = I.fps + " FPS  |  FX " + (JuiceSwitch.On ? "ON" : "OFF");
    }

    void BuildUi()
    {
        GameObject canvasGo = new GameObject("FpsCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.transform.SetParent(transform, false);
        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;            // поверх HUD и меню паузы
        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject button = new GameObject("FxToggle", typeof(RectTransform), typeof(Image), typeof(Button));
        button.transform.SetParent(canvasGo.transform, false);
        RectTransform rt = button.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, 24f);
        rt.sizeDelta = new Vector2(320f, 56f);
        button.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.45f);
        button.GetComponent<Button>().onClick.AddListener(JuiceSwitch.Toggle);

        GameObject text = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        text.transform.SetParent(button.transform, false);
        RectTransform trt = text.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;
        TextMeshProUGUI tmp = text.GetComponent<TextMeshProUGUI>();
        tmp.fontSize = 28f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.raycastTarget = false;
        label = tmp;
        label.text = "-- FPS  |  FX ON";
    }
}
