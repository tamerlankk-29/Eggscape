using System.Collections;
using UnityEngine;

// Hit stop: вся игра замирает на 0.05 с в момент сильного удара.
// Главное правило - время ВСЕГДА возвращается к 1, кроме случая, когда игрок сам нажал паузу.
public class HitStop : MonoBehaviour
{
    static HitStop I;
    bool frozen;

    void Awake() { I = this; }

    public static void Freeze(float seconds)
    {
        if (I == null || !JuiceSwitch.On) return;
        if (I.frozen || Time.timeScale == 0f) return;   // уже замерли или стоит пауза
        I.StartCoroutine(I.FreezeRoutine(seconds));
    }

    IEnumerator FreezeRoutine(float seconds)
    {
        frozen = true;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(seconds);   // реальное время: WaitForSeconds при 0 не кончился бы никогда
        if (!PauseMenu.Paused) Time.timeScale = 1f;         // игрок нажал паузу во время заморозки - не снимаем её
        frozen = false;
    }

    // Объект выключили посреди заморозки: никогда не оставляем игру замороженной
    void OnDisable()
    {
        if (!frozen) return;
        if (!PauseMenu.Paused) Time.timeScale = 1f;
        frozen = false;
    }
}
