using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// PORT: PlayerPrefs became PortSaves here, which keeps the saves in a file instead of the Windows registry
public class SaveManager : MonoBehaviour
{
    [Serializable]
    public class SaveGameData
    {
        public string overrideString;
        public int levelIndex;
    }

    public enum MainMenuMode
    {
        Debug,
        Regular
    }

    public MainMenuMode mainMenuMode;
    public string[] levels;
    public SaveGameData[] saveGames;
    public GameObject audioRoot;
    public GameObject regularMenuRoot;
    public Image fadeRenderer;
    public static bool playingSession = false;
    private bool chosen;
    public static Dictionary<string, bool> boolsToApply = new Dictionary<string, bool>();
    public static Dictionary<string, string> stringsToApply = new Dictionary<string, string>();

    // 0xcf10d4, 0xcf112c
    public static string overrideString { get; private set; }

    // 0xcf118c
    private void Start()
    {
        fadeRenderer.enabled = true;
        fadeRenderer.color = new Color(0f, 0f, 0f, 1f);
        if (mainMenuMode == MainMenuMode.Debug && !playingSession)
        {
            audioRoot.SetActive(true);
        }
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        regularMenuRoot.SetActive(false);
        if (playingSession)
        {
            bool allCompleted = true;
            for (int i = 0; i < levels.Length; i++)
            {
                allCompleted &= PortSaves.GetInt(levels[i] + "_COMPLETED" + overrideString, 0) == 1;
            }
            if (!allCompleted)
            {
                Continue();
                return;
            }
            playingSession = false;
            ClearSaves();
            SetBool("C05_playedBefore", true, true);
        }
        if (!playingSession && mainMenuMode == MainMenuMode.Regular)
        {
            regularMenuRoot.SetActive(true);
            LocationManager.instance.StartCoroutine(LocationManager.instance.Run());
        }
    }

    // 0xcf1494: the developers' own menu, shown only in Debug mode
    private void OnGUI()
    {
        if (chosen || playingSession || mainMenuMode != MainMenuMode.Debug)
        {
            return;
        }
        GUILayout.BeginArea(new Rect(Screen.width * 0.1f, Screen.height * 0.1f, Screen.width * 0.8f, Screen.height * 0.8f));
        if (GUILayout.Button("New Game", GUILayout.ExpandHeight(true)))
        {
            audioRoot.SetActive(false);
            ClearSaves();
            mainMenuMode = MainMenuMode.Regular;
            regularMenuRoot.SetActive(true);
        }
        if (GUILayout.Button("Continue", GUILayout.ExpandHeight(true)))
        {
            audioRoot.SetActive(false);
            Continue();
        }
        GUILayout.BeginHorizontal();
        GUILayout.BeginVertical();
        bool secondColumn = false;
        for (int i = 0; i < saveGames.Length; i++)
        {
            if (GUILayout.Button("Save Game " + saveGames[i].overrideString, GUILayout.ExpandHeight(true)))
            {
                audioRoot.SetActive(false);
                ChooseSaveGame(i);
            }
            if (!secondColumn && i >= saveGames.Length / 2 - 1)
            {
                GUILayout.EndVertical();
                GUILayout.BeginVertical();
                secondColumn = true;
            }
        }
        GUILayout.EndVertical();
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
    }

    // 0xcf19e0
    public void NewGame()
    {
        ClearSaves();
        SetBool("C05_playedBefore", true, true);
        SetBool(LocationManager.instance.levelName + "_hasSaveData", true, true);
        Continue();
    }

    // 0xcf1458
    public void Continue()
    {
        chosen = true;
        if (!PickLevel())
        {
            ClearSaves();
            PickLevel();
        }
    }

    // 0xcf191c
    private void ChooseSaveGame(int saveGameIndex)
    {
        chosen = true;
        SetOverrideString(saveGames[saveGameIndex].overrideString);
        PickLevel(saveGames[saveGameIndex].levelIndex);
    }

    // 0xcf1ab8
    private bool PickLevel()
    {
        for (int i = 0; i < levels.Length; i++)
        {
            if (PortSaves.GetInt(levels[i] + "_COMPLETED" + overrideString, 0) != 1)
            {
                LoadingManager.Instance.SetState(true);
                playingSession = true;
                regularMenuRoot.SetActive(false);
                Application.LoadLevelAsync(levels[i]);
                return true;
            }
        }
        return false;
    }

    // 0xcf1c64
    private bool PickLevel(int index)
    {
        if (levels.Length <= index)
        {
            return false;
        }
        for (int i = 0; i < index; i++)
        {
            PortSaves.SetInt(levels[i] + "_COMPLETED" + overrideString, 1);
        }
        playingSession = true;
        regularMenuRoot.SetActive(false);
        LoadingManager.Instance.SetState(true);
        Application.LoadLevelAsync(levels[index]);
        return true;
    }

    // 0xcecaa8
    public static void SetOverrideString(string newOverrideString)
    {
        overrideString = newOverrideString;
    }

    // 0xceb82c
    public static bool GetBool(string id)
    {
        if (boolsToApply.ContainsKey(id + overrideString))
        {
            return boolsToApply[id + overrideString];
        }
        return PortSaves.GetInt(id + overrideString, 0) == 1;
    }

    // 0xceb9f8
    public static void SetBool(string id, bool value, bool immediate)
    {
        if (immediate)
        {
            PortSaves.SetInt(id + overrideString, value ? 1 : 0);
        }
        else if (boolsToApply.ContainsKey(id + overrideString))
        {
            boolsToApply[id + overrideString] = value;
        }
        else
        {
            boolsToApply.Add(id + overrideString, value);
        }
    }

    // 0xceda30
    public static void SetBool(string id, bool value, bool immediate, string manualOverride)
    {
        if (immediate)
        {
            PortSaves.SetInt(id + manualOverride, value ? 1 : 0);
        }
        else if (boolsToApply.ContainsKey(id + manualOverride))
        {
            boolsToApply[id + manualOverride] = value;
        }
        else
        {
            boolsToApply.Add(id + manualOverride, value);
        }
    }

    // 0xced4b4
    public static string GetString(string id)
    {
        if (stringsToApply.ContainsKey(id + overrideString))
        {
            return stringsToApply[id + overrideString];
        }
        return PortSaves.GetString(id + overrideString, "");
    }

    // 0xcef0f0
    public static void SetString(string id, string value, bool immediate)
    {
        if (immediate)
        {
            PortSaves.SetString(id + overrideString, value);
        }
        else if (stringsToApply.ContainsKey(id + overrideString))
        {
            stringsToApply[id + overrideString] = value;
        }
        else
        {
            stringsToApply.Add(id + overrideString, value);
        }
    }

    // 0xcedbc0
    public static void SetString(string id, string value, bool immediate, string manualOverride)
    {
        if (immediate)
        {
            PortSaves.SetString(id + manualOverride, value);
        }
        else if (stringsToApply.ContainsKey(id + manualOverride))
        {
            stringsToApply[id + manualOverride] = value;
        }
        else
        {
            stringsToApply.Add(id + manualOverride, value);
        }
    }

    // 0xcefd28
    public static void ApplySaveData()
    {
        List<string> boolKeys = new List<string>();
        foreach (string key in boolsToApply.Keys)
        {
            boolKeys.Add(key);
        }
        for (int i = 0; i < boolKeys.Count; i++)
        {
            PortSaves.SetInt(boolKeys[i], boolsToApply[boolKeys[i]] ? 1 : 0);
        }
        List<string> stringKeys = new List<string>();
        foreach (string key in stringsToApply.Keys)
        {
            stringKeys.Add(key);
        }
        for (int i = 0; i < stringKeys.Count; i++)
        {
            PortSaves.SetString(stringKeys[i], stringsToApply[stringKeys[i]]);
        }
        ClearTemporarySaves();
    }

    // 0xcece18
    public static void ClearTemporarySaves()
    {
        boolsToApply.Clear();
        stringsToApply.Clear();
    }

    // 0xcf148c
    public static void ClearSaves()
    {
        PortSaves.DeleteAll();
    }
}
