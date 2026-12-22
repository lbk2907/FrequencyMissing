using UnityEngine;

public class LoadNextScene : MonoBehaviour
{
    // 0xceb4a4
    private void Awake()
    {
        Application.LoadLevel(Application.loadedLevel + 1);
    }
}
