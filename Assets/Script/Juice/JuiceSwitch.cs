using UnityEngine;

// Выключатель всех эффектов для видео "до / после": один и тот же момент с FX OFF и FX ON.
// Кнопка FX внизу экрана (FpsCounter) или клавиша J в редакторе.
public static class JuiceSwitch
{
    public static bool On = true;

    // В проекте выключена перезагрузка домена: static живёт между Play. Каждый Play начинаем с ON
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { On = true; }

    public static void Toggle()
    {
        On = !On;
        if (Juice.I != null) Juice.I.ApplySwitch();   // Volume и Post Processing камеры
        FpsCounter.RefreshLabel();
        Debug.Log("Juice " + (On ? "ON" : "OFF"));
    }
}
