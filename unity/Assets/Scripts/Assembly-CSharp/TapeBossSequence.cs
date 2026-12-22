using System;

[Serializable]
public struct TapeBossSequence
{
    public TapeBossSequenceInstruction[] instructions;
    public float targetValue;
    public float completionTime;
}
