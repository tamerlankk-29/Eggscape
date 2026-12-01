using System.Collections;
using UnityEngine;

// Белая вспышка при ударе. Модели животных и яйца - FBX с несколькими встроенными материалами,
// поэтому на 0.08 с все материалы рендереров заменяются ОДНИМ общим материалом HitFlash
// (наш Shader Graph), потом возвращаются исходные. Новые материалы не создаются, память не растёт.
// Компонент добавляется сам при первом ударе: HitFlash.Flash(gameObject).
public class HitFlash : MonoBehaviour
{
    const float FlashTime = 0.08f;   // как в лекции; в hit stop держится дольше (scaled time)

    Renderer[] rends;
    Material[][] original;           // исходные материалы каждого рендерера
    Material[][] flashed;            // те же места, но везде материал вспышки

    public static void Flash(GameObject target)
    {
        if (target == null || !JuiceSwitch.On) return;
        if (Juice.I == null || Juice.I.FlashMaterial == null) return;
        HitFlash f = target.GetComponent<HitFlash>();
        if (f == null) f = target.AddComponent<HitFlash>();
        f.Play();
    }

    void Init()
    {
        Material flash = Juice.I.FlashMaterial;
        var list = new System.Collections.Generic.List<Renderer>();
        foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
        {
            if (!(r is MeshRenderer) && !(r is SkinnedMeshRenderer)) continue;   // частицы, линии - нет
            if (r.GetComponent<TMPro.TMP_Text>() != null) continue;              // 3D-текст "!" над врагом - нет
            list.Add(r);
        }
        rends = list.ToArray();
        original = new Material[rends.Length][];
        flashed = new Material[rends.Length][];
        for (int i = 0; i < rends.Length; i++)
        {
            original[i] = rends[i].sharedMaterials;
            flashed[i] = new Material[original[i].Length];
            for (int m = 0; m < flashed[i].Length; m++) flashed[i][m] = flash;
        }
    }

    void Play()
    {
        if (rends == null) Init();
        StopAllCoroutines();
        StartCoroutine(Routine());
    }

    IEnumerator Routine()
    {
        Set(true);
        yield return new WaitForSeconds(FlashTime);
        Set(false);
    }

    void Set(bool on)
    {
        for (int i = 0; i < rends.Length; i++)
            if (rends[i] != null) rends[i].sharedMaterials = on ? flashed[i] : original[i];
    }

    // Выключили посреди вспышки - вернуть исходные материалы
    void OnDisable()
    {
        if (rends != null) Set(false);
    }
}
