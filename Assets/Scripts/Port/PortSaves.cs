using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using UnityEngine;

// PORT: not part of the original game, which saves with Unity's PlayerPrefs. On a phone Unity keeps those in a file, on
// Windows in the registry. This class has the same calls and keeps the values in a file again: saves.txt, next to
// Unity's log. The game's code calls it wherever it called PlayerPrefs.
//
// The file is written after a frame in which something changed: one step of the story saves many values at once. A
// thread of its own writes it, because a write can take longer than a frame; closing the game waits for it. The file is
// written whole under another name first and then put in place, so a crash cannot leave half a file.
// Each line is one value: "int" or "text", the name and the value, with a tab between them.
public class PortSaves : MonoBehaviour
{
	private static readonly Dictionary<string, object> s_Values = new Dictionary<string, object>();

	private static bool s_Loaded;

	private static bool s_Changed;

	// the file is there but could not be read: it is kept under another name instead of being replaced
	private static bool s_Unread;

	// after a failed write, when to try again
	private static float s_NextTry;

	private static Thread s_Writer;

	// what went wrong in the writer's last write; null when it went well
	private static string s_Failure;

	private static string SavesFile
	{
		get { return Path.Combine(Application.persistentDataPath, "saves.txt"); }
	}

	private static string UnreadFile
	{
		get { return Path.Combine(Application.persistentDataPath, "saves-unread.txt"); }
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Begin()
	{
		GameObject own = new GameObject("PortSaves");
		DontDestroyOnLoad(own);
		own.AddComponent<PortSaves>();
	}

	public static int GetInt(string key, int defaultValue)
	{
		object value;
		Load();
		return s_Values.TryGetValue(key, out value) && value is int ? (int)value : defaultValue;
	}

	public static string GetString(string key, string defaultValue)
	{
		object value;
		Load();
		return s_Values.TryGetValue(key, out value) && value is string ? (string)value : defaultValue;
	}

	public static void SetInt(string key, int value)
	{
		Set(key, value);
	}

	public static void SetString(string key, string value)
	{
		Set(key, value ?? "");
	}

	public static void DeleteKey(string key)
	{
		Load();
		s_Changed |= s_Values.Remove(key);
	}

	public static void DeleteAll()
	{
		Load();
		s_Changed |= s_Values.Count > 0;
		s_Values.Clear();
	}

	private static void Set(string key, object value)
	{
		object old;
		Load();
		if (!s_Values.TryGetValue(key, out old) || !old.Equals(value))
		{
			s_Values[key] = value;
			s_Changed = true;
		}
	}

	private void LateUpdate()
	{
		if (s_Writer != null && !s_Writer.IsAlive)
		{
			Finish();
		}
		if (s_Changed && s_Writer == null && Time.unscaledTime >= s_NextTry)
		{
			Write();
		}
	}

	private void OnApplicationQuit()
	{
		Finish();
		if (s_Changed)
		{
			Write();
			Finish();
		}
	}

	private static void Load()
	{
		if (s_Loaded)
		{
			return;
		}
		s_Loaded = true;
		try
		{
			if (!File.Exists(SavesFile))
			{
				return;
			}
			foreach (string line in File.ReadAllLines(SavesFile, Encoding.UTF8))
			{
				string[] parts = line.Split('\t');
				int number;
				if (parts.Length != 3)
				{
					continue;
				}
				if (parts[0] == "text")
				{
					s_Values[Unescape(parts[1])] = Unescape(parts[2]);
				}
				else if (parts[0] == "int" && int.TryParse(parts[2], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out number))
				{
					s_Values[Unescape(parts[1])] = number;
				}
			}
		}
		catch (Exception e)
		{
			s_Unread = true;
			Debug.LogWarning("PortSaves: the saves were not read: " + e.Message);
		}
	}

	private static void Write()
	{
		StringBuilder text = new StringBuilder();
		foreach (KeyValuePair<string, object> pair in s_Values)
		{
			bool number = pair.Value is int;
			text.Append(number ? "int\t" : "text\t").Append(Escape(pair.Key)).Append('\t');
			text.Append(number ? ((int)pair.Value).ToString(CultureInfo.InvariantCulture) : Escape((string)pair.Value)).Append('\n');
		}
		byte[] bytes = new UTF8Encoding(false).GetBytes(text.ToString());
		string path = SavesFile;
		string aside = s_Unread ? UnreadFile : null;
		s_Changed = false;
		s_Writer = new Thread(delegate() { s_Failure = Put(bytes, path, aside); });
		s_Writer.IsBackground = true;
		s_Writer.Start();
	}

	// waits for the writer; what it could not write is tried again later
	private static void Finish()
	{
		if (s_Writer == null)
		{
			return;
		}
		s_Writer.Join();
		s_Writer = null;
		if (s_Failure == null)
		{
			s_Unread = false;
			return;
		}
		s_Changed = true;
		s_NextTry = Time.unscaledTime + 5f;
		Debug.LogWarning("PortSaves: the saves were not written: " + s_Failure);
	}

	private static string Put(byte[] bytes, string path, string aside)
	{
		try
		{
			using (FileStream file = new FileStream(path + ".new", FileMode.Create, FileAccess.Write))
			{
				file.Write(bytes, 0, bytes.Length);
				file.Flush(true);
			}
			if (File.Exists(path))
			{
				File.Replace(path + ".new", path, aside);
			}
			else
			{
				File.Move(path + ".new", path);
			}
			return null;
		}
		catch (Exception e)
		{
			return e.Message;
		}
	}

	private static string Escape(string text)
	{
		return text.Replace("\\", "\\\\").Replace("\t", "\\t").Replace("\n", "\\n").Replace("\r", "\\r");
	}

	private static string Unescape(string text)
	{
		if (text.IndexOf('\\') < 0)
		{
			return text;
		}
		StringBuilder plain = new StringBuilder();
		for (int i = 0; i < text.Length; i++)
		{
			char c = text[i];
			if (c == '\\' && i + 1 < text.Length)
			{
				c = text[++i];
				c = c == 't' ? '\t' : c == 'n' ? '\n' : c == 'r' ? '\r' : c;
			}
			plain.Append(c);
		}
		return plain.ToString();
	}
}
