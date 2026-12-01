using UnityEngine;

// Жизни врага. Максимум - в ассете, текущие - на самом враге.
// Пуля игрока (Bullet) вызывает TakeHit.
public class EnemyHealth : MonoBehaviour
{
    const float EffectLifeTime = 2f;           // только картинка: сколько живёт взрыв
    const float HitHeight = 0.8f;              // НОВОЕ (13): искры на уровне тела, а не у копыт

    [SerializeField] EnemyStats stats;         // НОВОЕ: тот же ассет, что у AI этого врага
    [SerializeField] GameObject deathEffect;   // необязательно: префаб Explosion

    int hp;                                    // текущие жизни ИМЕННО ЭТОГО врага

    void Start()
    {
        hp = stats.maxHp;                      // НОВОЕ: было поле hp = 3
    }

    public void TakeHit()
    {
        hp--;                                  // никогда не stats.maxHp-- : это ранило бы всех таких врагов
        Vector3 point = transform.position + Vector3.up * HitHeight;
        HitFlash.Flash(gameObject);            // НОВОЕ (13): белая вспышка
        Juice.EnemyHit(point);                 // НОВОЕ (13): искры + лёгкая тряска
        if (hp > 0) return;
        Juice.EnemyKilled(point);              // НОВОЕ (13): взрыв частиц, тряска, hit stop
        if (deathEffect != null)
        {
            GameObject fx = Instantiate(deathEffect, transform.position, Quaternion.identity);
            Destroy(fx, EffectLifeTime);
        }
        Destroy(gameObject);
    }
}
