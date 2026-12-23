using System;

[Serializable]
public class LocationData : InclusiveBase
{
    public string locationName;
    public InteractionData enterInteraction;
    public InteractionData exitInteraction;
    public InteractionData[] locationInteractions;

    // 0xce9180
    public void Initialize(int id, string locationName, InteractionData enterInteraction, InteractionData exitInteraction, InteractionData[] locationInteractions)
    {
        Initialize(id);
        this.locationName = locationName;
        this.enterInteraction = enterInteraction;
        this.exitInteraction = exitInteraction;
        this.locationInteractions = locationInteractions;
    }
}
