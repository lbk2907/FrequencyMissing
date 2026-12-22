using System;
using UnityEngine;

[Serializable]
public struct TapeBossSequenceInstruction
{
    public enum TargetVariable
    {
        Pitch,
        CutOff,
        DistWet,
        Volume
    }

    public TargetVariable targetVariable;
    public AnimationCurve targetCurve;
    public AudioSource targetAudioSource;
    public string audioID;
}
