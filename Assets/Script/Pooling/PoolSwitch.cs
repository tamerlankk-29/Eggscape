using UnityEngine;

// Выключатель пулов для замера "до / после" в ОДНОМ билде:
// POOL OFF = старый путь Instantiate / Destroy, POOL ON = ObjectPool.
// Кнопка POOL внизу экрана (FpsCounter, только Development Build) или клавиша P в редакторе.
public static class PoolSwitch
{
    public static bool On = true;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { On = true; }

    public static void Toggle()
    {
        On = !On;
        FpsCounter.RefreshLabel();
        Debug.Log("Object pools " + (On ? "ON" : "OFF"));
    }
}
