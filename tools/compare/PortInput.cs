// A stand-in for the port's own unity\Assets\Scripts\Port\PortInput.cs, so the game's code compiles here: the real one
// uses parts of Unity that the original game does not, and the stand-ins only know those.
public static class PortInput
{
    public static UnityEngine.Touch[] touches { get { throw null; } }
    public static bool SkipPressed { get { throw null; } }
    public static bool GetMouseButton(int button) { throw null; }
    public static bool GetMouseButtonDown(int button) { throw null; }
}
