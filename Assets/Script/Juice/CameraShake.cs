using UnityEngine;

// Тряска камеры. Камеру каждый кадр ставит CameraFollow, поэтому тряска не двигает камеру сама,
// а только считает смещение Offset. CameraFollow прибавляет его ПОСЛЕ LookAt:
// иначе камера снова смотрела бы точно на яйцо и тряски не было бы видно.
public class CameraShake : MonoBehaviour
{
    public static Vector3 Offset { get; private set; }
    static CameraShake I;

    float duration;     // сколько длится текущая тряска
    float timeLeft;     // сколько осталось
    float strength;     // сила в метрах в начале (0.05 - чуть-чуть, 0.2 - сильный удар)

    void Awake()
    {
        I = this;
        Offset = Vector3.zero;
    }

    // Слабая тряска не перебивает сильную, которая ещё идёт
    public static void Shake(float time, float force)
    {
        if (I == null || !JuiceSwitch.On) return;
        float current = I.timeLeft > 0f ? I.strength * (I.timeLeft / I.duration) : 0f;
        if (force < current) return;
        I.duration = time;
        I.timeLeft = time;
        I.strength = force;
    }

    void Update()
    {
        if (timeLeft <= 0f) { Offset = Vector3.zero; return; }
        timeLeft -= Time.deltaTime;                       // scaled: в паузе и в hit stop тряска замирает
        float k = Mathf.Clamp01(timeLeft / duration);     // 1 -> 0: тряска затухает
        Offset = Random.insideUnitSphere * strength * k * k;
    }
}
