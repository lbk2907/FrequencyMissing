using System;

[Serializable]
public class ActLine : InclusiveBase
{
    public string character;
    public string textID;
    public string audioID;

    // 0xce8ee4
    public void Initialize(int id, string character, string textID, string audioID)
    {
        Initialize(id);
        this.character = character;
        this.textID = textID;
        this.audioID = audioID;
    }
}
