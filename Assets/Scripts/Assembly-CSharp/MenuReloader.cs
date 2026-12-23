using UnityEngine;

public class MenuReloader : MonoBehaviour
{
    // 0xcf335c
    private void OnApplicationFocus(bool focusStatus)
    {
        if (focusStatus && !SaveManager.GetBool("C05_playedBefore"))
        {
            Application.LoadLevel(Application.loadedLevel);
        }
    }
}
