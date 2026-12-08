using UnityEngine;
using UnityEngine.SceneManagement;

// Неделя 8-9. Пауза: Time.timeScale = 0 останавливает физику, движение и всё, что идёт по Time.deltaTime.
// Restart и Menu всегда возвращают timeScale = 1, иначе следующая сцена начнётся замороженной.
// Неделя 12: в паузе музыка тише и глуше (снапшот Paused). Неделя 13: HitStop читает Paused.
public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;   // dark full-screen panel with Resume / Restart / Menu
    public GameObject pauseButton;  // the II button in the HUD

    public static bool Paused { get; private set; }   // week 13: HitStop must not unpause the game

    void Start()
    {
        SetPaused(false);           // the level always starts unpaused
    }

    public void Pause()  { SetPaused(true); }
    public void Resume() { SetPaused(false); }

    void SetPaused(bool paused)
    {
        pausePanel.SetActive(paused);
        pauseButton.SetActive(!paused);
        Paused = paused;
        Time.timeScale = paused ? 0f : 1f;   // physics and movement stop
        VolumeSettings.SetPaused(paused);     // week 12: Paused snapshot (music quieter + lowpass)
    }

    public void Restart()
    {
        Paused = false;
        Time.timeScale = 1f;                  // otherwise the new level starts frozen
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ToMenu()
    {
        Paused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene("main menu");
    }
}