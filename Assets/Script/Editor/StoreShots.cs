using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Только редактор. Eggscape -> Store -> Take Screenshot (или F12) во время Play:
// снимок окна Game в его разрешении (поставь 1920x1080) в папку Docs/store/screenshots.
// Счётчик FPS и кнопки FX / POOL на снимок не попадают: на пару кадров они прячутся.
public static class StoreShots
{
    const string Folder = "Docs/store/screenshots";

    [MenuItem("Eggscape/Store/Take Screenshot _F12")]
    static void Take()
    {
        if (!EditorApplication.isPlaying)
        {
            Debug.LogWarning("Screenshot: press Play first, then F12");
            return;
        }
        Directory.CreateDirectory(Folder);
        string path = Path.Combine(Folder, "shot_" + System.DateTime.Now.ToString("HHmmss") + ".png");

        var hidden = new List<GameObject>();
        foreach (Canvas c in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            if (c.gameObject.name == "FpsCanvas" && c.gameObject.activeSelf)
            {
                c.gameObject.SetActive(false);
                hidden.Add(c.gameObject);
            }

        ScreenCapture.CaptureScreenshot(path);

        int frames = 0;
        EditorApplication.CallbackFunction restore = null;
        restore = () =>
        {
            if (++frames < 10) return;
            foreach (GameObject go in hidden) if (go != null) go.SetActive(true);
            EditorApplication.update -= restore;
        };
        EditorApplication.update += restore;
        Debug.Log("Screenshot saved: " + path);
    }
}
