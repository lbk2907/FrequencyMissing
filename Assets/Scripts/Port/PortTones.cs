using UnityEngine;

public enum PortTone
{
	AutoCenterOn,
	AutoCenterOff,
	KeepHoldingOn,
	KeepHoldingOff,
	KeepHoldingOffReleased,
	Holding,
	Released
}

// PORT: not part of the original game. Plays the tones for the keyboard's switches (see PortInput), made here, so the
// port adds no recordings to the game's. Two notes are a switch: rising is on, falling is off, and keep holding is
// higher than auto-center. One short note is the finger with keep holding: high is down, low is lifted. Keep holding
// switched off with the finger down is both, one after the other: the two falling notes, then the low one.
//
// It lives on an object of its own from the game's start to its end, and asks PortInput every frame, so that a key
// counts even while nothing in the game reads the finger.
public class PortTones : MonoBehaviour
{
	private const int Rate = 44100;

	private const float Loudness = 0.25f;

	// each tone's notes in Hz, in PortTone's order
	private static readonly float[][] Notes =
	{
		new float[] { 392f, 587f },
		new float[] { 587f, 392f },
		new float[] { 659f, 988f },
		new float[] { 988f, 659f },
		new float[] { 988f, 659f, 330f },
		new float[] { 1319f },
		new float[] { 330f }
	};

	private static PortTones s_Instance;

	private AudioSource source;

	private AudioClip[] clips;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Begin()
	{
		GameObject own = new GameObject("PortTones");
		DontDestroyOnLoad(own);
		s_Instance = own.AddComponent<PortTones>();
	}

	public static void Play(PortTone tone)
	{
		if (s_Instance != null)
		{
			s_Instance.source.PlayOneShot(s_Instance.clips[(int)tone]);
		}
	}

	private void Awake()
	{
		source = gameObject.AddComponent<AudioSource>();
		source.playOnAwake = false;
		source.spatialBlend = 0f;
		clips = new AudioClip[Notes.Length];
		for (int i = 0; i < clips.Length; i++)
		{
			float[] samples = Samples(Notes[i]);
			clips[i] = AudioClip.Create(((PortTone)i).ToString(), samples.Length, 1, Rate, false);
			clips[i].SetData(samples, 0);
		}
	}

	private void Update()
	{
		PortInput.Refresh();
	}

	// notes of 0.09 seconds one after another, each faded in and out over 0.01 seconds so that it does not click
	private static float[] Samples(float[] notes)
	{
		int length = Rate * 9 / 100;
		int fade = Rate / 100;
		float[] samples = new float[length * notes.Length];
		for (int n = 0; n < notes.Length; n++)
		{
			for (int i = 0; i < length; i++)
			{
				float edge = Mathf.Min(1f, Mathf.Min(i, length - 1 - i) / (float)fade);
				samples[n * length + i] = Mathf.Sin(2f * Mathf.PI * notes[n] * i / Rate) * edge * Loudness;
			}
		}
		return samples;
	}
}
