using UnityEngine;

public class LocationBehaviour : MonoBehaviour
{
    // 0xceb6c0
    public bool HasBeenActivated()
    {
        bool visited = SaveManager.GetBool(LocationManager.instance.levelName + "_" + gameObject.name + "_VISITED");
        if (!visited)
        {
            SaveManager.SetBool(LocationManager.instance.levelName + "_" + gameObject.name + "_VISITED", true, false);
        }
        return visited;
    }
}
