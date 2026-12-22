using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LocationManager : MonoBehaviour
{
    [Serializable]
    public class OverrideSaveData
    {
        public string name;
        public SaveData saveData;
    }

    public delegate void UpdateInteractionState();

    public delegate void UpdateConditionState(string condition, bool state);

    public delegate void UpdateNodeID(int id);

    public bool autoRun = true;
    public string levelName = "C01";
    public DataContainer dataContainer;
    public string startLocation;
    public Transform mainCameraTransform;
    public Image fadeRenderer;
    public string overrideString;
    public OverrideSaveData[] overrideSaveData;
    private string transitionAudioID = "";
    private LocationData currentLocation;
    private CharacterManager characterManager;
    private bool canSave = true;
    private Dictionary<string, LocationBehaviour> locationDictionary = new Dictionary<string, LocationBehaviour>();
    private Dictionary<string, LocationData> locationData = new Dictionary<string, LocationData>();
    private Dictionary<string, InteractionData> interactionData = new Dictionary<string, InteractionData>();
    private Dictionary<int, InteractionFlowNode> nodeDictionary = new Dictionary<int, InteractionFlowNode>();
    public static LocationManager instance;

    // 0xcebc60, 0xcebc68
    public string language { get; private set; }

    // 0xcebc70, 0xcebd2c
    public static event UpdateInteractionState onUpdateInteraction;

    // 0xcebde8, 0xcebea4
    public static event UpdateConditionState onUpdateCondition;

    // 0xcebf60, 0xcec01c
    public static event UpdateNodeID onUpdateNodeID;

    // 0xcec0d8
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        language = Resources.Load<AdventureSettings>("AdventureSettings").language;
        Localization.Load(Resources.Load<TextAsset>(levelName + "_" + language));
        instance = this;
        if (!string.IsNullOrEmpty(overrideString))
        {
            SaveManager.SetOverrideString(overrideString);
        }
        if (SaveManager.overrideString != null && overrideSaveData != null)
        {
            for (int i = 0; i < overrideSaveData.Length; i++)
            {
                if (overrideSaveData[i].name == SaveManager.overrideString)
                {
                    ApplySaveSettings(overrideSaveData[i].saveData.currentLocation, overrideSaveData[i].saveData.conditions, overrideSaveData[i].saveData.completed, SaveManager.overrideString);
                    break;
                }
            }
        }
        foreach (LocationBehaviour location in GetComponentsInChildren<LocationBehaviour>(true))
        {
            locationDictionary.Add(location.gameObject.name, location);
            foreach (InteractablePlayInteraction interactable in location.GetComponentsInChildren<InteractablePlayInteraction>())
            {
                interactable.Initialize(location.gameObject.name);
            }
            location.gameObject.SetActive(false);
        }
        characterManager = FindObjectOfType<CharacterManager>();
        WorldData worldData = dataContainer.worldData;
        if (worldData == null)
        {
            return;
        }
        for (int i = 0; i < worldData.locations.Length; i++)
        {
            locationData.Add(worldData.locations[i].locationName, worldData.locations[i]);
            if (worldData.locations[i].enterInteraction != null)
            {
                interactionData.Add(worldData.locations[i].locationName + "/" + worldData.locations[i].enterInteraction.interactionName, worldData.locations[i].enterInteraction);
                for (int j = 0; j < worldData.locations[i].enterInteraction.flowNodes.Length; j++)
                {
                    nodeDictionary.Add(worldData.locations[i].enterInteraction.flowNodes[j].id, worldData.locations[i].enterInteraction.flowNodes[j]);
                }
            }
            if (worldData.locations[i].exitInteraction != null)
            {
                interactionData.Add(worldData.locations[i].locationName + "/" + worldData.locations[i].exitInteraction.interactionName, worldData.locations[i].exitInteraction);
                for (int j = 0; j < worldData.locations[i].exitInteraction.flowNodes.Length; j++)
                {
                    nodeDictionary.Add(worldData.locations[i].exitInteraction.flowNodes[j].id, worldData.locations[i].exitInteraction.flowNodes[j]);
                }
            }
            for (int j = 0; j < worldData.locations[i].locationInteractions.Length; j++)
            {
                interactionData.Add(worldData.locations[i].locationName + "/" + worldData.locations[i].locationInteractions[j].interactionName, worldData.locations[i].locationInteractions[j]);
                for (int k = 0; k < worldData.locations[i].locationInteractions[j].flowNodes.Length; k++)
                {
                    nodeDictionary.Add(worldData.locations[i].locationInteractions[j].flowNodes[k].id, worldData.locations[i].locationInteractions[j].flowNodes[k]);
                }
            }
        }
        if (autoRun)
        {
            StartCoroutine(Run());
        }
    }

    // 0xcecd3c
    private void OnDestroy()
    {
        if (instance != this)
        {
            return;
        }
        instance = null;
        SaveManager.ClearTemporarySaves();
    }

    // 0xceccd0, MoveNext 0xcf0324
    public IEnumerator Run()
    {
        yield return null;
        AnalyticsManager.Instance.LogCritPath(levelName + "_LOADED");
        fadeRenderer.enabled = true;
        fadeRenderer.color = new Color(0f, 0f, 0f, 1f);
        InputManager.suspended++;
        LoadingManager.Instance.SetState(false);
        yield return ChangeLocation(GetStartLocation());
        InputManager.suspended--;
    }

    // 0xcecee4
    public void SetTransitionAudio(string transitionAudioID)
    {
        this.transitionAudioID = transitionAudioID;
    }

    // 0xce8dd4
    public Coroutine ChangeLocation(string location)
    {
        if (currentLocation != null && currentLocation.locationName == location)
        {
            return null;
        }
        if (!string.IsNullOrEmpty(location) && !locationData.ContainsKey(location))
        {
            return null;
        }
        return StartCoroutine("ChangeLocationRoutine", location);
    }

    // 0xceceec, MoveNext 0xceeab0
    private IEnumerator ChangeLocationRoutine(string location)
    {
        float lerpValue = 0f;
        InputManager.suspended++;
        yield return characterManager.Hide(false);
        InputManager.suspended--;
        bool targetValid = !string.IsNullOrEmpty(location);
        if (!string.IsNullOrEmpty(transitionAudioID))
        {
            AudioManager.instance.Play(transitionAudioID);
        }
        if (currentLocation != null)
        {
            fadeRenderer.enabled = true;
            AudioManager.instance.FadeMixerGroup(currentLocation.locationName, 0f, 1f);
            while (lerpValue < 1f)
            {
                lerpValue += Time.deltaTime;
                fadeRenderer.color = new Color(0f, 0f, 0f, Mathf.Lerp(0f, 1f, lerpValue));
                yield return null;
            }
            lerpValue = 0f;
            if (locationDictionary.ContainsKey(currentLocation.locationName))
            {
                locationDictionary[currentLocation.locationName].gameObject.SetActive(false);
            }
        }
        if (targetValid)
        {
            locationDictionary[location].gameObject.SetActive(true);
            mainCameraTransform.position = locationDictionary[location].transform.position;
            AudioManager.instance.FadeMixerGroup(location, 1f, 1f);
            while (lerpValue < 1f)
            {
                lerpValue += Time.deltaTime;
                fadeRenderer.color = new Color(0f, 0f, 0f, Mathf.Lerp(1f, 0f, lerpValue));
                yield return null;
            }
            fadeRenderer.enabled = false;
            currentLocation = locationData[location];
            SetActiveNodeID(currentLocation.id);
            SaveManager.SetString(levelName + "_LOCATION", location, false);
            yield return StartCoroutine(PlayInteractionRoutine(locationData[location].enterInteraction, "", true));
        }
        else
        {
            currentLocation = null;
        }
        if (targetValid && !locationDictionary[location].HasBeenActivated())
        {
            AnalyticsManager.Instance.LogCritPath(levelName + "_" + location);
        }
    }

    // 0xcecf9c
    public Coroutine PlayInteraction(string interaction, string characterName, bool setAudio = false, string transitionAudioID = "", bool overrideSaves = false)
    {
        if (currentLocation == null)
        {
            return null;
        }
        string key = currentLocation.locationName + "/" + interaction;
        if (!interactionData.ContainsKey(key))
        {
            return null;
        }
        if (setAudio)
        {
            this.transitionAudioID = transitionAudioID;
        }
        return StartCoroutine(PlayInteractionRoutine(interactionData[key], characterName, overrideSaves));
    }

    // 0xced110, MoveNext 0xcef91c
    private IEnumerator PlayInteractionRoutine(InteractionData interaction, string characterName, bool overrideSaves)
    {
        InputManager.suspended++;
        if (!string.IsNullOrEmpty(characterName))
        {
            yield return characterManager.Show(characterName);
        }
        int nextNodeID = interaction.GetPlayID();
        while (nextNodeID >= 0 && nodeDictionary.ContainsKey(nextNodeID))
        {
            SetActiveNodeID(nextNodeID);
            Coroutine nodeCoroutine = nodeDictionary[nextNodeID].Play(this, newID => nextNodeID = newID);
            if (nodeCoroutine != null)
            {
                yield return nodeCoroutine;
            }
        }
        if (currentLocation != null)
        {
            SetActiveNodeID(currentLocation.id);
        }
        if (!string.IsNullOrEmpty(characterName))
        {
            yield return characterManager.Hide(false);
        }
        InputManager.suspended--;
        if (InputManager.suspended <= 0 && !overrideSaves && canSave)
        {
            SaveManager.ApplySaveData();
        }
    }

    // 0xced1e8
    public string GetCurrentLocationName()
    {
        return currentLocation != null ? currentLocation.locationName : "";
    }

    // 0xce8ca0
    public void UpdateInteractions()
    {
        onUpdateInteraction?.Invoke();
    }

    // 0xce87b8
    public void SetCondition(string condition, bool state)
    {
        SaveManager.SetBool(levelName + "_" + condition, state, false);
        onUpdateCondition?.Invoke(condition, state);
    }

    // 0xce8728
    public bool GetCondition(string condition)
    {
        return SaveManager.GetBool(levelName + "_" + condition);
    }

    // 0xced27c
    public bool InteractionHasConditions(string interaction)
    {
        return interactionData.ContainsKey(interaction) && interactionData[interaction].conditions.Length != 0;
    }

    // 0xced324
    public bool EvaluateInteraction(string interaction)
    {
        if (InteractionHasConditions(interaction))
        {
            return interactionData[interaction].EvaluateCondition();
        }
        return true;
    }

    // 0xced3a4
    public void SetActiveNodeID(int nodeID)
    {
        onUpdateNodeID?.Invoke(nodeID);
    }

    // 0xced410
    private string GetStartLocation()
    {
        string location = SaveManager.GetString(levelName + "_LOCATION");
        return string.IsNullOrEmpty(location) ? startLocation : location;
    }

    // 0xced688
    public void ApplySaveSettings(string currentLocation, Dictionary<string, bool> conditions, bool completed, string overrideString = "")
    {
        SaveManager.SetBool(levelName + "_COMPLETED", completed, true, overrideString);
        SaveManager.SetString(levelName + "_LOCATION", currentLocation, true, overrideString);
        if (conditions == null)
        {
            return;
        }
        List<string> keys = new List<string>();
        foreach (string key in conditions.Keys)
        {
            keys.Add(key);
        }
        for (int i = 0; i < keys.Count; i++)
        {
            SaveManager.SetBool(levelName + "_" + keys[i], conditions[keys[i]], true, overrideString);
        }
    }

    // 0xcecb38
    public void ApplySaveSettings(string currentLocation, SaveData.SaveCondition[] conditions, bool completed, string overrideString = "")
    {
        SaveManager.SetBool(levelName + "_COMPLETED", completed, true, overrideString);
        SaveManager.SetString(levelName + "_LOCATION", currentLocation, true, overrideString);
        if (conditions == null)
        {
            return;
        }
        for (int i = 0; i < conditions.Length; i++)
        {
            SaveManager.SetBool(levelName + "_" + conditions[i].id, conditions[i].state, true, overrideString);
        }
    }

    // 0xcedd50
    public void CreateOverrideSettings(string currentLocation, Dictionary<string, bool> conditions, bool completed, string overrideString)
    {
        if (string.IsNullOrEmpty(overrideString))
        {
            return;
        }
        for (int i = 0; i < overrideSaveData.Length; i++)
        {
            if (overrideSaveData[i].name == overrideString)
            {
                if (overrideSaveData[i].saveData == null)
                {
                    overrideSaveData[i].saveData = ScriptableObject.CreateInstance<SaveData>();
                }
                overrideSaveData[i].saveData.currentLocation = currentLocation;
                overrideSaveData[i].saveData.conditions = GetConditionsFromDictionary(conditions);
                overrideSaveData[i].saveData.completed = completed;
                return;
            }
        }
        List<OverrideSaveData> settings = new List<OverrideSaveData>(overrideSaveData);
        OverrideSaveData newSettings = new OverrideSaveData();
        newSettings.name = overrideString;
        newSettings.saveData = ScriptableObject.CreateInstance<SaveData>();
        newSettings.saveData.currentLocation = currentLocation;
        newSettings.saveData.conditions = GetConditionsFromDictionary(conditions);
        newSettings.saveData.completed = completed;
        settings.Add(newSettings);
        overrideSaveData = settings.ToArray();
    }

    // 0xcee0d8
    public SaveData.SaveCondition[] GetConditionsFromDictionary(Dictionary<string, bool> conditions)
    {
        List<string> keys = new List<string>();
        foreach (string key in conditions.Keys)
        {
            keys.Add(key);
        }
        List<SaveData.SaveCondition> saveConditions = new List<SaveData.SaveCondition>();
        for (int i = 0; i < keys.Count; i++)
        {
            saveConditions.Add(new SaveData.SaveCondition(keys[i], conditions[keys[i]]));
        }
        return saveConditions.ToArray();
    }

    // 0xcee4e0
    public Coroutine EndChapter()
    {
        return StartCoroutine(EndChapterRoutine());
    }

    // 0xcee500, MoveNext 0xcef39c
    private IEnumerator EndChapterRoutine()
    {
        AnalyticsManager.Instance.LogCritPath(levelName + "_COMPLETED");
        SaveManager.SetBool(levelName + "_COMPLETED", true, true);
        instance.SetTransitionAudio("");
        MusicManager.Instance.SetMusicSettings("ChapterEnd");
        yield return instance.ChangeLocation("");
        LoadingManager.Instance.SetState(true);
        yield return new WaitForSeconds(1f);
        Application.LoadLevel("SplashScreen");
    }

    // 0xcee594
    public void SetCanSave(bool state)
    {
        canSave = state;
    }
}
