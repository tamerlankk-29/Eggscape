using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Неделя 8-9. HUD: сердца, счётчик монет и (необязательно) таймер.
// Каждый кадр читает жизни из Health и монеты из Player3D. Цель уровня - из LevelData (неделя 11):
// на уровне с боссом вместо монет пишет "Победи корову!" (неделя 14: на выбранном языке).
public class Hud : MonoBehaviour
{
    public Image[] hearts;
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI timeText;     // НОВОЕ, необязательно: секунды до конца лимита

    Health health;
    Player3D player;

    void Start()
    {
        health = FindAnyObjectByType<Health>();
        player = FindAnyObjectByType<Player3D>();
    }

    void Update()
    {
        if (health == null || player == null) return;
        for (int i = 0; i < hearts.Length; i++)
            hearts[i].enabled = i < health.hp;
        bool bossLevel = LevelLoader.Current != null && LevelLoader.Current.Level.goal == LevelGoal.DefeatBoss;
        coinText.text = bossLevel ? L10n.Get("hud_boss") : "x " + player.coins + " / " + player.coinsNeeded;  // НОВОЕ: цель из LevelData
        if (timeText != null && LevelLoader.Current != null)
            timeText.text = Mathf.CeilToInt(LevelLoader.Current.TimeLeft).ToString();
    }
}
