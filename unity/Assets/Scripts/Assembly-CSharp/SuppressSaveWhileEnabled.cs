using UnityEngine;

public class SuppressSaveWhileEnabled : MonoBehaviour
{
    // 0xcf366c
    private void OnEnable()
    {
        if (LocationManager.instance != null)
        {
            LocationManager.instance.SetCanSave(false);
        }
    }

    // 0xcf3704
    private void OnDisable()
    {
        if (LocationManager.instance != null)
        {
            LocationManager.instance.SetCanSave(true);
        }
    }
}
