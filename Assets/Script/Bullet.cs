using UnityEngine;
using UnityEngine.Pool;

// Пуля яйца. Скорость и время жизни передаёт Shooter из PlayerStats.
public class Bullet : MonoBehaviour
{
    [System.NonSerialized] public ObjectPool<Bullet> pool;   // НОВОЕ (14): ставит Shooter. Пусто = пуля без пула (POOL OFF)
    float life;                       // сколько ещё жить, с

    // НОВОЕ: вместо Start с числами 12 и 3
    public void Launch(float speed, float lifeTime)
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.linearVelocity = transform.forward * speed;
        rb.angularVelocity = Vector3.zero;
        life = lifeTime;
        if (pool == null) Destroy(gameObject, lifeTime);   // старый путь
    }

    // НОВОЕ (14): пуля из пула не уничтожается, а возвращается через lifeTime
    void Update()
    {
        if (pool == null) return;
        life -= Time.deltaTime;
        if (life <= 0f) Despawn();
    }

    // НОВОЕ (14): вместо Destroy(gameObject). Проверка activeSelf - защита от двойного Release
    void Despawn()
    {
        if (pool == null) { Destroy(gameObject); return; }
        if (gameObject.activeSelf) pool.Release(this);
    }

    void OnTriggerEnter(Collider other)
    {
        Boss boss = other.GetComponentInParent<Boss>();
        if (boss != null)
        {
            boss.TakeHit();
            Despawn();                           // НОВОЕ (14): было Destroy(gameObject)
            return;
        }

        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();
        if (enemy != null)
        {
            enemy.TakeHit();
            Despawn();                           // НОВОЕ (14): было Destroy(gameObject)
            return;
        }

        Hazard h = other.GetComponent<Hazard>();
        if (h != null && !(h is Heart))
        {
            Juice.EnemyHit(transform.position);   // НОВОЕ (13): камень или бомба сбиты - искры
            Destroy(other.gameObject);
            Despawn();                           // НОВОЕ (14): было Destroy(gameObject)
        }
    }
}
