// A stand-in for the port's own unity\Assets\Scripts\Port\PortSaves.cs (see PortInput.cs here). Its calls have the names
// of Unity's PlayerPrefs, which the original calls, so they are still compared.
public static class PortSaves
{
    public static int GetInt(string key, int defaultValue) { throw null; }
    public static string GetString(string key, string defaultValue) { throw null; }
    public static void SetInt(string key, int value) { throw null; }
    public static void SetString(string key, string value) { throw null; }
    public static void DeleteKey(string key) { throw null; }
    public static void DeleteAll() { throw null; }
}
