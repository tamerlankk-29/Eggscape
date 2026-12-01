using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Game feel всей игры в одном месте. Скрипты игры не знают, какие частицы, какая тряска
// и какой hit stop: они только говорят "что случилось" (Juice.EnemyHit, Juice.PlayerHurt ...).
// Сила каждого события - в таблице методов ниже: большое событие = большой эффект.
// Объект Juice создаётся сам до первой сцены (как Audio) и живёт всю игру.
public class Juice : MonoBehaviour
{
    public static Juice I { get; private set; }

    [Header("Particles: Looping off, Stop Action = Destroy")]
    [SerializeField] ParticleSystem hitFx;          // искры: пуля попала
    [SerializeField] ParticleSystem enemyDeathFx;   // взрыв: враг побеждён, бомба
    [SerializeField] ParticleSystem hurtFx;         // осколки скорлупы: яйцу больно
    [SerializeField] ParticleSystem pickupFx;       // золотые искры: монета, сердце
    [SerializeField] ParticleSystem dustFx;         // пыль: приземление после прыжка
    [SerializeField] ParticleSystem winFx;          // конфетти: уровень пройден

    [Header("Hit flash: material made from the HitFlash Shader Graph")]
    [SerializeField] Material flashMaterial;

    [Header("Post-processing: child PostVolume (Bloom, Color Adjustments, Vignette)")]
    [SerializeField] Volume postVolume;

    public Material FlashMaterial => flashMaterial;

    // Префаб Assets/Resources/Juice.prefab создаётся сам до первой сцены
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Create()
    {
        GameObject prefab = Resources.Load<GameObject>("Juice");
        if (prefab == null)
        {
            Debug.LogWarning("No Assets/Resources/Juice.prefab: run Eggscape -> Juice -> Build Juice Assets");
            return;
        }
        GameObject go = Instantiate(prefab);
        go.name = "Juice";
        DontDestroyOnLoad(go);
    }

    void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (I == this) I = null;
    }

    // Первая сцена: в редакторе sceneLoaded для неё не приходит (выключена перезагрузка сцены)
    void Start() { ApplySwitch(); }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode) { ApplySwitch(); }

    // Галочка Post Processing у камеры каждой сцены + сам Volume следуют за JuiceSwitch.
    // Без галочки у камеры Volume ничего не показывает (частая ошибка из лекции)
    public void ApplySwitch()
    {
        if (postVolume != null) postVolume.enabled = JuiceSwitch.On;
        foreach (Camera cam in Camera.allCameras)
        {
            UniversalAdditionalCameraData data = cam.GetUniversalAdditionalCameraData();
            if (data != null) data.renderPostProcessing = JuiceSwitch.On;
        }
    }

    // ---------- События игры: частицы + тряска (время, сила) + hit stop (секунды) ----------

    public static void EnemyHit(Vector3 point)    { if (I == null) return; Burst(I.hitFx, point);        CameraShake.Shake(0.10f, 0.05f); }
    public static void EnemyKilled(Vector3 point) { if (I == null) return; Burst(I.enemyDeathFx, point); CameraShake.Shake(0.20f, 0.15f); HitStop.Freeze(0.05f); }
    public static void PlayerHurt(Vector3 point)  { if (I == null) return; Burst(I.hurtFx, point);       CameraShake.Shake(0.25f, 0.20f); HitStop.Freeze(0.06f); }
    public static void Explosion(Vector3 point)   { if (I == null) return; Burst(I.enemyDeathFx, point); CameraShake.Shake(0.15f, 0.10f); }
    public static void Pickup(Vector3 point)      { if (I == null) return; Burst(I.pickupFx, point); }   // мелкое событие: без тряски
    public static void Land(Vector3 point)        { if (I == null) return; Burst(I.dustFx, point); }
    public static void Win(Vector3 point)         { if (I == null) return; Burst(I.winFx, point);        HitStop.Freeze(0.08f); }

    // Частицы сами удаляются (Stop Action = Destroy), пул будет на неделе 14
    static void Burst(ParticleSystem prefab, Vector3 point)
    {
        if (prefab == null || !JuiceSwitch.On) return;
        Instantiate(prefab, point, Quaternion.identity);
    }
}
