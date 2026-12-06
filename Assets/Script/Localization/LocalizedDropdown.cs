using TMPro;
using UnityEngine;

// Пункты выпадающего списка (цвет яйца: красный / синий / зелёный) на текущем языке
[DisallowMultipleComponent]
public class LocalizedDropdown : MonoBehaviour
{
    [SerializeField] string[] keys;   // по одному ключу на пункт, в том же порядке

    void OnEnable()
    {
        L10n.Changed += Apply;
        Apply();
    }

    void OnDisable()
    {
        L10n.Changed -= Apply;
    }

    void Apply()
    {
        TMP_Dropdown d = GetComponent<TMP_Dropdown>();
        if (d == null || keys == null) return;
        for (int i = 0; i < keys.Length && i < d.options.Count; i++)
            d.options[i].text = L10n.Get(keys[i]);
        d.RefreshShownValue();
    }
}
