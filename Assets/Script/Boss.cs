using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Босс-корова: смотрит на игрока, дрожит (предупреждение), стреляет веером помидоров.
// Во второй фазе чаще и шире. Все числа - в BossStats (Cow_Stats).
public class Boss : MonoBehaviour
{
    // Картинка и геометрия, не баланс
    const float ShakeAmount = 0.15f;   // ±15% размера при дрожи
    const float ShakeSpeed = 20f;
    const float SpawnForward = 2f;     // м, помидор появляется перед коровой, а не внутри
    const float SpawnUp = 1f;
    const float HitHeight = 1.5f;      // НОВОЕ (13): искры на уровне тела коровы

    public BossStats stats;               // НОВОЕ: Cow_Stats
    public Transform player;
    public GameObject projectilePrefab;   // Tomato
    public Slider hpBar;
    public AudioClip windUpClip;          // НОВОЕ (12): звук в начале предупреждения (дрожь)

    AudioSource src;                      // НОВОЕ (12): AudioSource на корове, Output = SFX

    int hp;
    bool dead;
    Collider[] cowColliders;              // НОВОЕ: коллайдеры самой коровы

    void Start()
    {
        hp = stats.maxHp;
        hpBar.maxValue = stats.maxHp;
        hpBar.value = hp;
        src = GetComponent<AudioSource>();
        cowColliders = GetComponentsInChildren<Collider>();
        StartCoroutine(AttackLoop());
    }

    void Update()
    {
        Vector3 look = player.position - transform.position;
        look.y = 0f;
        if (look.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(look);
    }

    public void TakeHit()
    {
        if (dead) return;
        hp--;
        hpBar.value = hp;
        Vector3 point = transform.position + Vector3.up * HitHeight;
        HitFlash.Flash(gameObject);       // НОВОЕ (13)
        Juice.EnemyHit(point);            // НОВОЕ (13)
        if (hp <= 0)
        {
            dead = true;
            Juice.EnemyKilled(point);     // НОВОЕ (13)
            StopAllCoroutines();
            if (LevelLoader.Current != null) LevelLoader.Current.Complete();   // НОВОЕ: очки + сохранение + Win
            else Debug.LogWarning("No LevelLoader in Level3");
        }
    }

    IEnumerator AttackLoop()
    {
        yield return new WaitForSeconds(stats.startDelay);
        while (true)
        {
            bool phase2 = hp <= stats.maxHp * stats.phase2At;     // НОВОЕ: было maxHp / 2

            yield return Telegraph(stats.telegraphTime);

            int count = phase2 ? stats.phase2Count : stats.phase1Count;
            float spread = phase2 ? stats.phase2Spread : stats.phase1Spread;
            Vector3 toPlayer = player.position - transform.position;
            toPlayer.y = 0f;
            toPlayer.Normalize();

            for (int i = 0; i < count; i++)
            {
                float angle = count > 1 ? Mathf.Lerp(-spread, spread, i / (float)(count - 1)) : 0f;
                Vector3 dir = Quaternion.Euler(0f, angle, 0f) * toPlayer;
                Vector3 pos = transform.position + dir * SpawnForward + Vector3.up * SpawnUp;
                GameObject p = Instantiate(projectilePrefab, pos, Quaternion.identity);
                IgnoreCow(p);                 // НОВОЕ: помидор не застревает в самой корове
                p.GetComponent<Rigidbody>().linearVelocity = dir * stats.projectileSpeed;
            }

            yield return new WaitForSeconds(phase2 ? stats.phase2Pause : stats.phase1Pause);
        }
    }

    // Баг: коллайдер коровы (капсула ~9.4 м) торчит вперёд дальше точки появления помидора (2 м).
    // Помидор рождался ВНУТРИ коровы, физика выталкивала его вниз, и центральный падал на землю.
    // Решение: помидоры не сталкиваются с коровой, только с игроком и миром.
    void IgnoreCow(GameObject projectile)
    {
        foreach (Collider pc in projectile.GetComponentsInChildren<Collider>())
            foreach (Collider cc in cowColliders)
                if (cc != null) Physics.IgnoreCollision(pc, cc);
    }

    IEnumerator Telegraph(float time)
    {
        src.PlayVaried(windUpClip);       // НОВОЕ (12): звук в первый кадр предупреждения
        Vector3 s = transform.localScale;
        float e = 0f;
        while (e < time)
        {
            e += Time.deltaTime;
            transform.localScale = s * (1f + ShakeAmount * Mathf.Sin(e * ShakeSpeed));
            yield return null;
        }
        transform.localScale = s;
    }
}
