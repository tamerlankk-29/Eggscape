using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;

// Стрельба яйца. Перезарядка, скорость и время жизни пули - в PlayerStats.
public class Shooter : MonoBehaviour
{
    // Геометрия: пуля появляется перед яйцом (радиус 0.5 + запас) и чуть выше центра
    const float SpawnForward = 0.9f;
    const float SpawnUp = 0.1f;

    public PlayerStats stats;            // НОВОЕ: Player_Stats
    public GameObject bulletPrefab;
    public AudioClip shootClip;

    float nextShot;
    AudioSource src;
    Player3D player;
    ObjectPool<Bullet> pool;             // НОВОЕ (14): пули создаются один раз и переиспользуются

    void Awake()
    {
        pool = new ObjectPool<Bullet>(
            createFunc: () =>
            {
                Bullet b = Instantiate(bulletPrefab).GetComponent<Bullet>();
                b.gameObject.SetActive(false);
                b.pool = pool;
                return b;
            },
            actionOnGet: null,                                   // включаем сами, после переноса к яйцу
            actionOnRelease: b => b.gameObject.SetActive(false),
            actionOnDestroy: b => Destroy(b.gameObject),         // только если пул переполнен
            collectionCheck: true, defaultCapacity: 10, maxSize: 30);
    }

    void Start()
    {
        src = GetComponent<AudioSource>();
        player = GetComponent<Player3D>();
    }

    public void OnFire(InputValue value)
    {
        if (value.isPressed) Shoot();
    }

    public void Shoot()
    {
        if (Time.time < nextShot) return;
        nextShot = Time.time + stats.shootCooldown;                     // НОВОЕ: stats

        Vector3 aim = player.aim;
        Vector3 spawnPos = transform.position + aim * SpawnForward + Vector3.up * SpawnUp;
        Quaternion rot = Quaternion.LookRotation(aim);
        Bullet b;
        if (PoolSwitch.On)                                      // НОВОЕ (14): пул
        {
            b = pool.Get();
            b.transform.SetPositionAndRotation(spawnPos, rot);
            b.gameObject.SetActive(true);
        }
        else                                                    // POOL OFF: старый путь для замера "до"
        {
            b = Instantiate(bulletPrefab, spawnPos, rot).GetComponent<Bullet>();
        }
        b.Launch(stats.bulletSpeed, stats.bulletLifeTime);
        src.PlayVaried(shootClip);
    }
}
