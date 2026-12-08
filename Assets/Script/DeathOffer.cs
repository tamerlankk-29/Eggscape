using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Экран смерти с выбором: "+1 жизнь (реклама)" или "Заново".
// Показывается, только когда жизни кончились, rewarded-реклама уже загружена и в этой попытке ещё не было +1.
// Игрок выбирает сам. Жизнь даётся ТОЛЬКО в reward-колбэке (досмотрел до конца), закрыл раньше - рестарт.
// Интерфейс строится кодом: в сценах ничего добавлять не нужно.
public class DeathOffer : MonoBehaviour
{
    static DeathOffer open;

    Health health;
    bool rewarded;
    Button watchButton, restartButton;

    public static void Show(Health h)
    {
        if (open != null) return;
        open = Build();
        open.health = h;
        Time.timeScale = 0f;                     // игра стоит, пока игрок думает и смотрит рекламу
    }

    void Watch()
    {
        watchButton.interactable = false;
        restartButton.interactable = false;
        Ads.ShowRewarded(
            onReward: () => { rewarded = true; health.Revive(); },   // досмотрел - +1 жизнь
            onClosed: Finish);                                       // закрыл - дальше
    }

    void Restart()
    {
        rewarded = false;
        Finish();
    }

    void Finish()
    {
        Time.timeScale = 1f;
        open = null;
        Destroy(gameObject);
        if (!rewarded) health.Restart();         // закрыл рекламу раньше или выбрал "Заново"
    }

    // ---------- интерфейс ----------
    static DeathOffer Build()
    {
        GameObject root = new GameObject("DeathOffer", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 450;               // поверх HUD, под счётчиком FPS
        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject dim = NewUi("Dim", root.transform, typeof(Image));
        Stretch(dim.GetComponent<RectTransform>());
        dim.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.7f);   // заодно ловит нажатия мимо кнопок

        Label(root.transform, "death_title", new Vector2(0f, 180f), new Vector2(1200f, 120f), 80f);

        DeathOffer offer = root.AddComponent<DeathOffer>();
        offer.watchButton = MakeButton(root.transform, "btn_extra_life", new Vector2(0f, 10f), new Color(1f, 0.38f, 0f, 1f));
        offer.restartButton = MakeButton(root.transform, "btn_restart", new Vector2(0f, -150f), new Color(0.25f, 0.25f, 0.25f, 0.95f));
        offer.watchButton.onClick.AddListener(offer.Watch);
        offer.restartButton.onClick.AddListener(offer.Restart);
        return offer;
    }

    static GameObject NewUi(string name, Transform parent, params System.Type[] components)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        foreach (System.Type t in components) go.AddComponent(t);
        go.transform.SetParent(parent, false);
        return go;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static void Label(Transform parent, string key, Vector2 pos, Vector2 size, float fontSize)
    {
        GameObject go = NewUi("Label_" + key, parent, typeof(TextMeshProUGUI));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        TextMeshProUGUI t = go.GetComponent<TextMeshProUGUI>();
        t.fontSize = fontSize;
        t.enableAutoSizing = true;                      // длинный перевод уменьшается, а не вылезает
        t.fontSizeMax = fontSize;
        t.fontSizeMin = fontSize * 0.45f;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.alignment = TextAlignmentOptions.Center;
        t.color = Color.white;
        t.raycastTarget = false;
        go.AddComponent<LocalizedText>().Key = key;
    }

    static Button MakeButton(Transform parent, string key, Vector2 pos, Color color)
    {
        GameObject go = NewUi("Btn_" + key, parent, typeof(Image), typeof(Button));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(640f, 120f);
        go.GetComponent<Image>().color = color;
        Button b = go.GetComponent<Button>();
        b.onClick.AddListener(SoundManager.Click);   // кнопки, созданные кодом, SoundManager сам не находит
        Label(go.transform, key, Vector2.zero, new Vector2(620f, 110f), 48f);
        return b;
    }
}
