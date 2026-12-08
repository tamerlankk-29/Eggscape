using UnityEngine;
using UnityEngine.SceneManagement;

// Создаётся сам до первой сцены и живёт всю игру (как Audio и Juice).
// 1) запускает согласие + рекламу, 2) решает, где виден баннер: только в меню и на экране победы.
public class AdsBoot : MonoBehaviour
{
    static readonly string[] MenuScenes = { "main menu", "Win" };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Create()
    {
        GameObject go = new GameObject("Ads");
        DontDestroyOnLoad(go);
        go.AddComponent<AdsBoot>();
    }

    void Awake()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Первая сцена: в редакторе sceneLoaded для неё не приходит (выключена перезагрузка сцены)
    void Start()
    {
        Ads.Init();
        ApplyBanner(SceneManager.GetActiveScene());
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyBanner(scene);
    }

    static void ApplyBanner(Scene scene)
    {
        if (System.Array.IndexOf(MenuScenes, scene.name) >= 0) Ads.ShowBanner();
        else Ads.HideBanner();
    }
}
