using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Вешается на текст (TextMeshPro или старый UI Text). Ставит перевод по ключу и обновляется при смене языка.
// Ключи добавляет инструмент Eggscape -> Localization -> Attach Localized Texts.
[DisallowMultipleComponent]
public class LocalizedText : MonoBehaviour
{
    [SerializeField] string key;

    public string Key
    {
        get => key;
        set { key = value; Apply(); }
    }

    void OnEnable()
    {
        L10n.Changed += Apply;
        Apply();
    }

    void OnDisable()
    {
        L10n.Changed -= Apply;
    }

    public void Apply()
    {
        if (string.IsNullOrEmpty(key)) return;
        string s = L10n.Get(key);
        TMP_Text tmp = GetComponent<TMP_Text>();
        if (tmp != null) { tmp.text = s; return; }
        Text legacy = GetComponent<Text>();
        if (legacy != null) legacy.text = s;
    }
}
