using UnityEngine;

public class InteractablePlayInteraction : InteractableInteractionBase
{
    public string interactionName;
    public string characterName;
    public bool setTransitionAudio;
    public string transitionAudioID;
    private bool controlledByTutorial;
    private bool isSubscribed;
    private string location;

    // 0xce74a0
    public void Initialize(string location)
    {
        this.location = location;
    }

    // 0xce74a8
    private void Start()
    {
        if (LocationManager.instance.InteractionHasConditions(location + "/" + interactionName))
        {
            isSubscribed = true;
            LocationManager.onUpdateInteraction += UpdateState;
            UpdateState();
        }
    }

    // 0xce7728
    private void OnDestroy()
    {
        if (isSubscribed)
        {
            isSubscribed = false;
            LocationManager.onUpdateInteraction -= UpdateState;
        }
    }

    // 0xce77b8
    public override void Trigger()
    {
        LocationManager.instance.PlayInteraction(interactionName, characterName, setTransitionAudio, transitionAudioID, false);
        if (SaveManager.GetBool(LocationManager.instance.levelName + "_" + interactionName))
        {
            // an empty analytics call stood here
            _ = AnalyticsManager.Instance;
        }
        else
        {
            _ = AnalyticsManager.Instance;
            SaveManager.SetBool(LocationManager.instance.levelName + "_" + interactionName, true, false);
        }
        LoseHover();
        highlightSubscriber.SetAlpha(0f);
    }

    // 0xce75ac
    private void UpdateState()
    {
        bool state = LocationManager.instance.EvaluateInteraction(location + "/" + interactionName);
        if (!controlledByTutorial)
        {
            interactableCircCollider.enabled = state;
        }
        foreach (SpriteRenderer interactableSprite in interactableSprites)
        {
            interactableSprite.enabled = state;
        }
        foreach (AudioBase audioBase in interactableAudio)
        {
            if (!state)
            {
                audioBase.Stop();
            }
            audioBase.enabled = state;
        }
        interactableState = state;
    }

    // 0xce7920
    public void SetColliderControlledByTutorial()
    {
        controlledByTutorial = true;
    }
}
