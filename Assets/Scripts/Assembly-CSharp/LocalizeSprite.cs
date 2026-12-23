using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class LocalizeSprite : MonoBehaviour
{
    public string localizePath;

    // 0xceb5e4
    private void Start()
    {
        GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>(LocationManager.instance.language + "/" + localizePath);
    }
}
