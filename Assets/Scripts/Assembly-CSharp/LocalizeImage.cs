using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class LocalizeImage : MonoBehaviour
{
    public string localizePath;

    // 0xceb508
    private void Start()
    {
        GetComponent<Image>().sprite = Resources.Load<Sprite>(LocationManager.instance.language + "/" + localizePath);
    }
}
