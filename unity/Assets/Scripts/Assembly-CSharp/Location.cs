using UnityEngine;

public class Location : BaseBehaviour
{
    public string locationName;
    public Interaction enterInteraction;
    public Interaction exitInteraction;
    public Interaction[] locationInteractions;

    // 0xcea28c
    public LocationData GetLocationData()
    {
        InteractionData[] interactionData = new InteractionData[locationInteractions.Length];
        for (int i = 0; i < interactionData.Length; i++)
        {
            interactionData[i] = locationInteractions[i].GetInteractionData();
        }
        LocationData data = ScriptableObject.CreateInstance<LocationData>();
        data.Initialize(id, locationName, enterInteraction != null ? enterInteraction.GetInteractionData() : null,
            exitInteraction != null ? exitInteraction.GetInteractionData() : null, interactionData);
        return data;
    }
}
