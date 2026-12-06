using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Только редактор. Eggscape -> Localization -> Attach Localized Texts:
// проходит по всем префабам и сценам из Build Profiles и вешает LocalizedText на каждый текст,
// который есть в таблице strings.txt (ищет по en / ru / kk). Остальное пишет в Console списком.
// Тексты, которые меняет код (кнопки уровней, монеты, сообщение сброса), он не трогает - их переводит код.
public static class L10nTools
{
    [MenuItem("Eggscape/Localization/Attach Localized Texts")]
    static void Attach()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var setup = EditorSceneManager.GetSceneManagerSetup();
        int added = 0;
        var skipped = new List<string>();

        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.EndsWith(".prefab")) continue;
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            int n = Process(root, path, skipped);
            if (n > 0) PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
            added += n;
        }

        foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
        {
            if (!s.enabled) continue;
            var scene = EditorSceneManager.OpenScene(s.path, OpenSceneMode.Single);
            int n = 0;
            foreach (GameObject root in scene.GetRootGameObjects()) n += Process(root, scene.name, skipped);
            if (n > 0)
            {
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
            added += n;
        }

        if (setup != null && setup.Length > 0) EditorSceneManager.RestoreSceneManagerSetup(setup);
        Debug.Log("Localization: added " + added + " LocalizedText / LocalizedDropdown components");
        foreach (string s in skipped) Debug.Log("Localization: not in strings.txt (left as is): " + s);
    }

    static int Process(GameObject root, string where, List<string> skipped)
    {
        int n = 0;

        foreach (TMP_Dropdown d in root.GetComponentsInChildren<TMP_Dropdown>(true))
        {
            if (d.GetComponent<LocalizedDropdown>() != null || d.options.Count == 0) continue;
            var keys = new List<string>();
            foreach (TMP_Dropdown.OptionData o in d.options)
                if (L10n.TryFindKey(o.text, out string k)) keys.Add(k);
            if (keys.Count != d.options.Count) { skipped.Add(where + ": dropdown " + d.name); continue; }
            SerializedObject so = new SerializedObject(d.gameObject.AddComponent<LocalizedDropdown>());
            SerializedProperty arr = so.FindProperty("keys");
            arr.arraySize = keys.Count;
            for (int i = 0; i < keys.Count; i++) arr.GetArrayElementAtIndex(i).stringValue = keys[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            n++;
        }

        foreach (TMP_Text t in root.GetComponentsInChildren<TMP_Text>(true))
            n += AddIfKnown(t.gameObject, t.text, where, skipped);
        foreach (Text t in root.GetComponentsInChildren<Text>(true))
            n += AddIfKnown(t.gameObject, t.text, where, skipped);
        return n;
    }

    static int AddIfKnown(GameObject go, string text, string where, List<string> skipped)
    {
        if (go.GetComponent<LocalizedText>() != null) return 0;
        if (go.GetComponentInParent<TMP_Dropdown>(true) != null) return 0;   // подпись списка ставит сам список
        if (string.IsNullOrWhiteSpace(text)) return 0;
        if (!L10n.TryFindKey(text, out string key))
        {
            skipped.Add(where + ": " + go.name + " = \"" + Short(text) + "\"");
            return 0;
        }
        SerializedObject so = new SerializedObject(go.AddComponent<LocalizedText>());
        so.FindProperty("key").stringValue = key;
        so.ApplyModifiedPropertiesWithoutUndo();
        return 1;
    }

    static string Short(string s)
    {
        s = s.Replace("\n", " ").Replace("\r", "");
        return s.Length > 40 ? s.Substring(0, 40) + "..." : s;
    }
}
