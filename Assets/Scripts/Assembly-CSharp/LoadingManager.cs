using UnityEngine;

public class LoadingManager : MonoBehaviour
{
    private static LoadingManager instance;

    // 0xceb074
    public static LoadingManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = Instantiate((GameObject)Resources.Load("LoadingManager"), Vector3.zero, Quaternion.identity).GetComponent<LoadingManager>();
                DontDestroyOnLoad(instance.gameObject);
                instance.gameObject.name = "LoadingManager";
            }
            return instance;
        }
    }

    // 0xceb2c8
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
    }

    // 0xceb390
    private void OnDestroy()
    {
        if (instance != null && instance == this)
        {
            instance = null;
        }
    }

    // 0xceb474
    public void SetState(bool state)
    {
        gameObject.SetActive(state);
    }
}
