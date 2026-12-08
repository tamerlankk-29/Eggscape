using UnityEngine;
using UnityEngine.Pool;

// Висит на частицах из пула Juice. Stop Action = Callback: когда последняя искра погасла,
// Unity зовёт OnParticleSystemStopped, и мы возвращаем объект в пул вместо Destroy.
public class PooledParticle : MonoBehaviour
{
    [System.NonSerialized] public ObjectPool<ParticleSystem> pool;
    bool released;

    void OnEnable()
    {
        released = false;
    }

    void OnParticleSystemStopped()
    {
        if (released || pool == null) return;   // защита от двойного Release
        released = true;
        pool.Release(GetComponent<ParticleSystem>());
    }
}
